using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// One PC controller, evaluated on the shared normalized clock. Keep the
// extracted legacy avatar out of Mecanim and sample its original clip paths.
public sealed class WindowsPartner : MonoBehaviour
{
    public int sceneId;
    public Transform head, left, right;
    public GameObject rig, thirdHead;
    public Camera eye;
    public Transform[] bones;
    public SkinnedMeshRenderer[] parts;
    public Shader surface;
    public Animator machine;
    public bool sampled { get; private set; }
    public string currentState { get; private set; }

    Transform anchor;
    Vector3[] positions, scales, fromPosition;
    Quaternion[] fromRotation;
    Quaternion[] rotations;
    readonly List<AnimatorClipInfo> clips=new List<AnimatorClipInfo>(24);
    readonly HashSet<int> floats=new HashSet<int>();
    readonly HashSet<string> missing=new HashSet<string>();
    readonly List<Material> copies=new List<Material>();
    static readonly int Pose=Animator.StringToHash("pose");
    static readonly int SpeedW=Animator.StringToHash("speed_W");
    static readonly int SpeedS=Animator.StringToHash("speed_S");
    static readonly int Motion=Animator.StringToHash("motion");
    int hash;
    bool ready;

    void Awake()
    {
        // Also support already-exported scenes built before the sampling
        // Animator was attached to p_cm_anim. Never put this on BodyTop.
        var sampler=rig.GetComponent<Animator>();
        if (!sampler) sampler=rig.AddComponent<Animator>();
        sampler.applyRootMotion=false;
        sampler.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        sampler.enabled=false;
        Debug.Log($"PC_PARTNER sampler={sampler.name} root={rig.name} controller={machine.name}");
        positions=new Vector3[bones.Length];
        fromPosition=new Vector3[bones.Length];
        fromRotation=new Quaternion[bones.Length];
        scales=new Vector3[bones.Length];
        rotations=new Quaternion[bones.Length];
        if (sceneId==19) return;
        // The exported MaleBodyShader is an opaque dummy. Respect the supplied
        // otokonuki texture's mask, cutoff and tint on both original meshes.
        foreach (var part in parts)
        {
            var src=part.sharedMaterial;
            var mat=new Material(surface) { mainTexture=src.mainTexture, color=src.color };
            mat.mainTextureOffset=src.mainTextureOffset;
            mat.mainTextureScale=src.mainTextureScale;
            mat.SetFloat("_Clip",src.GetFloat("_Cutoff"));
            mat.SetFloat("_Transparent",1);
            mat.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_Cull",(int)CullMode.Back);
            mat.SetInt("_ZWrite",1);
            mat.renderQueue=(int)RenderQueue.Transparent;
            part.sharedMaterial=mat;
            copies.Add(mat);
        }
    }

    public void Configure(RuntimeAnimatorController graph,Transform anchor)
    {
        Show(false);
        ready=false;
        currentState=null;
        this.anchor=anchor;
        floats.Clear();
        missing.Clear();
        if (!graph || !anchor)
        {
            Debug.LogWarning($"PC_PARTNER missing controller or anchor scene={sceneId}");
            return;
        }
        Follow();
        machine.runtimeAnimatorController=graph;
        machine.Rebind();
        machine.speed=0;
        machine.Update(0);
        foreach (var item in machine.parameters)
            if (item.type==AnimatorControllerParameterType.Float) floats.Add(item.nameHash);
        ready=true;
        Debug.Log($"PC_PARTNER configured scene={sceneId} graph={graph.name} root={transform.position:F3} yaw={transform.eulerAngles.y:F2}");
    }

    void Follow()
    {
        transform.SetPositionAndRotation(anchor.position,anchor.rotation);
    }

    void Show(bool value)
    {
        sampled=value;
        foreach (var part in parts) part.enabled=value;
        // The first person variants do not instantiate a visible head. In
        // third person avoid crossing the original 125 mm + 50 mm HMD spheres.
        if (thirdHead)
        {
            bool visible=value && (!eye || (eye.transform.position-head.position).sqrMagnitude>.175f*.175f);
            if (thirdHead.activeSelf!=visible) thirdHead.SetActive(visible);
        }
    }

    bool Missing(string state)
    {
        Show(false);
        currentState=null;
        if (missing.Add(state))
            Debug.LogWarning($"PC_PARTNER no matching motion graph={machine.runtimeAnimatorController.name} state={state}");
        return false;
    }

    public bool Sample(string state,float normalizedTime,float pose,float speedW,float speedS,float motion)
    {
        if (!ready || !anchor) return false;
        Follow();
        if (string.IsNullOrEmpty(state)) return Missing("<empty>");
        bool changed=currentState!=state;
        if (changed)
        {
            hash=Animator.StringToHash(state.StartsWith("Base Layer.") ? state : "Base Layer."+state);
            if (!machine.HasState(0,hash)) return Missing(state);
        }
        if (floats.Contains(Pose)) machine.SetFloat(Pose,pose);
        if (floats.Contains(SpeedW)) machine.SetFloat(SpeedW,speedW);
        if (floats.Contains(SpeedS)) machine.SetFloat(SpeedS,speedS);
        if (floats.Contains(Motion)) machine.SetFloat(Motion,motion);
        float time=Mathf.Max(0,normalizedTime);
        machine.Play(hash,0,time);
        machine.Update(0);
        clips.Clear();
        machine.GetCurrentAnimatorClipInfo(0,clips);
        float total=0;
        foreach (var info in clips)
        {
            var clip=info.clip;
            if (!clip || info.weight<.0001f) continue;
            if (total>0)
                for (int i=0;i<bones.Length;i++)
                {
                    var b=bones[i];
                    positions[i]=b.localPosition;
                    rotations[i]=b.localRotation;
                    scales[i]=b.localScale;
                }
            float u=clip.isLooping ? Mathf.Repeat(time,1) : Mathf.Clamp01(time);
            clip.SampleAnimation(rig,u*clip.length);
            if (total>0)
            {
                float w=info.weight/(total+info.weight);
                for (int i=0;i<bones.Length;i++)
                {
                    var b=bones[i];
                    b.SetLocalPositionAndRotation(Vector3.Lerp(positions[i],b.localPosition,w),
                        Quaternion.Slerp(rotations[i],b.localRotation,w));
                    b.localScale=Vector3.Lerp(scales[i],b.localScale,w);
                }
            }
            total+=info.weight;
        }
        if (total<=0) return Missing(state);
        currentState=state;
        Show(true);
        if (changed)
            Debug.Log($"PC_PARTNER sample state={state} nt={normalizedTime:F3} clips={clips.Count} head={head.position:F3} L={left.position:F3} R={right.position:F3}");
        return true;
    }

    public void Capture()
    {
        for(int i=0;i<bones.Length;i++)
        {
            fromPosition[i]=bones[i].localPosition;
            fromRotation[i]=bones[i].localRotation;
        }
    }

    public void BlendTransition(float amount)
    {
        for(int i=0;i<bones.Length;i++)
        {
            var joint=bones[i];
            joint.SetLocalPositionAndRotation(Vector3.Lerp(fromPosition[i],joint.localPosition,amount),
                Quaternion.Slerp(fromRotation[i],joint.localRotation,amount));
        }
    }

    void OnDestroy()
    {
        foreach (var copy in copies) if (copy) Destroy(copy);
    }
}
