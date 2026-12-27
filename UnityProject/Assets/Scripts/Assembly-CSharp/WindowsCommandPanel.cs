using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Independent of the Windows-only OVR event system. Animation and scene
// transitions belong to the owner of command, never to the HUD.
[DefaultExecutionOrder(155)]
public sealed class WindowsCommandPanel : MonoBehaviour
{
    public const int Pose=0, Primary=1, Secondary=2, Faster=3, Slower=4, Exit=5;
    public Action<int> command;
    public int id;
    public Camera eye;
    public RectTransform panel;
    public Image[] buttons;
    public Sprite normal, highlighted;
    public Text[] labels;
    public Text speedText;
    public GameObject finish, gauge;
    public AnimationClip countdown, idle;
    public Animator pulse;
    public SkinnedMeshRenderer heart;
    public Transform[] anchors;
    public bool firstVisit;
    public float wheelDelta { get; private set; }
    public bool visible => panel && panel.gameObject.activeSelf;

    WindowsPlay host;
    readonly List<Material> copies = new List<Material>();
    readonly LessonGesture gesture = new LessonGesture();
    Material inner;
    bool alternate, loop, show, leaving;
    int hovered=-1, lastSpeed=-1, action=-1;
    float held, started, nextGesture, lastValue=-1;
    Vector3 mouse;
    bool pointer, simulator, placed;

    void Start()
    {
        host=GetComponent<WindowsPlay>();
        var shell=GetComponent<WindowsShell>();
        simulator=shell && shell.simulator;
        started=Time.unscaledTime;
        nextGesture=started+.8f;
        mouse=Input.mousePosition;
        // The extracted Standard shader ignores both color and alpha.
        // Retain the original meshes, textures and colors on local materials.
        foreach (var renderer in finish.GetComponentsInChildren<MeshRenderer>(true))
            Surface(renderer);
        if (gauge)
            foreach (var renderer in gauge.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mat=Surface(renderer);
                if (renderer==heart) inner=mat;
            }
        idle.SampleAnimation(finish,0);
        show=true;
        Paint();
    }

    Material Surface(Renderer renderer)
    {
        var source=renderer.sharedMaterial;
        if (!source) return null;
        var copy=new Material(Graphic.defaultGraphicMaterial);
        if (source.HasProperty("_MainTex")) copy.mainTexture=source.mainTexture;
        if (source.HasProperty("_Color")) copy.color=source.color;
        renderer.sharedMaterial=copy;
        copies.Add(copy);
        return copy;
    }

    void OnDestroy()
    {
        foreach (var copy in copies) if (copy) Destroy(copy);
    }

    public void Refresh(string state,float progress,float speed,bool pose)
    {
        bool ready=state=="OLoop" || state=="D_OLoop";
        if (loop!=ready || alternate!=pose)
        {
            loop=ready;
            alternate=pose;
            Paint();
        }
        int value=Mathf.RoundToInt(Mathf.Clamp01(speed)*100);
        if (value!=lastSpeed)
        {
            lastSpeed=value;
            speedText.text="速度 "+value+"%";
        }
        if (!gauge) return;
        progress=Mathf.Clamp01(progress);
        if (pulse) pulse.speed=progress*10;
        if (inner && !Mathf.Approximately(progress,lastValue))
        {
            lastValue=progress;
            Color c=inner.color;
            c.a=progress;
            inner.color=c;
        }
        if (gauge.activeSelf!=(visible && !firstVisit)) gauge.SetActive(visible && !firstVisit);
    }

    void Paint()
    {
        labels[Pose].text=alternate ? "恢复动作" : "切换动作";
        labels[Primary].text=loop ? "左键" : "开始";
        for (int i=0;i<buttons.Length;i++)
        {
            bool selected=i==hovered || (i==Pose && alternate);
            buttons[i].sprite=selected ? highlighted : normal;
        }
    }

    public void Hover(int target)
    {
        if (target==hovered) return;
        hovered=target;
        held=0;
        idle.SampleAnimation(finish,0);
        Paint();
    }

    public void TogglePanel()
    {
        show=!show;
        Hover(-1);
        if(show) Place(true);
        else
        {
            panel.gameObject.SetActive(false);
            if(gauge) gauge.SetActive(false);
        }
    }

    public void SelectCommand(int value)
    {
        wheelDelta=0;
        Emit(value);
    }

    public void HandPress(int value,float axisStep)
    {
        if(!host || !host.HandActive || leaving || command==null) return;
        if(value==Faster || value==Slower)
        {
            wheelDelta=axisStep;
            command(value);
            wheelDelta=0;
        }
        else SelectCommand(value);
    }

    void Emit(int value)
    {
        if (leaving || command==null) return;
        if (value==Exit) leaving=true;
        nextGesture=Time.unscaledTime+.5f;
        gesture.Reset();
        UnityEngine.Debug.Log($"PC_HUD_INPUT index={id} command={value}");
        command(value);
    }

    // The two PC lists include absolute world-space panel transforms per
    // camera. For stale coordinates (notably the extra room) and the
    // simulator's reframed camera, place the same UI inside the view once.
    void Place(bool recenter)
    {
        action=host ? host.action : 0;
        placed=true;
        int slot=action>=0 && action<anchors.Length/2 ? action*2 : 0;
        var commandPose=anchors[slot];
        var heartPose=anchors[slot+1];
        panel.SetPositionAndRotation(commandPose.position,commandPose.rotation);
        panel.localScale=Vector3.one*.001f;
        if (gauge) gauge.transform.SetPositionAndRotation(heartPose.position,heartPose.rotation);
        bool adapt=recenter || (host && host.HandMode) || WindowsShell.AutoInput || !Fits();
        if (adapt)
        {
            // Derive a fixed room-space surface. A head-locked surface
            // would move away whenever the user looked at a button.
            var eyeTr=eye.transform;
            float height=2*Mathf.Tan(Mathf.Clamp(eye.fieldOfView,40,100)*Mathf.Deg2Rad*.5f);
            float width=height*Mathf.Clamp(eye.aspect,.75f,2);
            float distance=host && host.HandMode?.50f:.56f;
            float size=Mathf.Min(.00072f,distance*width*.23f/300,distance*height*.55f/panel.rect.height);
            var offset=new Vector3(Mathf.Min(.31f,distance*width*.285f),-distance*height*.04f,distance);
            if(host && host.HandMode)
            {
                offset=new Vector3(.196f,-.068f,distance);
                size=.00056f;
            }
            panel.SetPositionAndRotation(eyeTr.TransformPoint(offset),eyeTr.rotation*Quaternion.Euler(0,14,0));
            panel.localScale=Vector3.one*size;
            if (gauge)
            {
                offset.x=-offset.x;
                gauge.transform.SetPositionAndRotation(eyeTr.TransformPoint(offset),eyeTr.rotation*Quaternion.Euler(0,-14,0));
                gauge.transform.localScale=Vector3.one*Mathf.Min(.52f,size*620);
            }
        }
        else if (gauge) gauge.transform.localScale=Vector3.one;
        panel.gameObject.SetActive(show);
        if (gauge) gauge.SetActive(show && !firstVisit);
        UnityEngine.Debug.Log($"PC_HUD index={id} action={action} adapted={adapt} buttons={buttons.Length}");
    }

    bool Fits()
    {
        var corners=new Vector3[4];
        panel.GetWorldCorners(corners);
        foreach (var corner in corners)
        {
            var v=eye.WorldToViewportPoint(corner);
            if (v.z<.3f || v.z>1.5f || v.x<.04f || v.x>.96f || v.y<.04f || v.y>.96f)
                return false;
        }
        if (gauge)
        {
            var v=eye.WorldToViewportPoint(gauge.transform.position);
            if (v.z<.3f || v.z>1.5f || v.x<.08f || v.x>.92f || v.y<.08f || v.y>.92f)
                return false;
        }
        return true;
    }

    // -2 consumes clicks on the frame without passing them to the scene.
    public int Hit(Ray ray)
    {
        if (!visible) return -1;
        if (!new Plane(panel.forward,panel.position).Raycast(ray,out float d)) return -1;
        Vector3 point=ray.GetPoint(d);
        if (!panel.rect.Contains((Vector2)panel.InverseTransformPoint(point))) return -1;
        for (int i=0;i<buttons.Length;i++)
        {
            var r=buttons[i].rectTransform;
            if (r.gameObject.activeInHierarchy && r.rect.Contains((Vector2)r.InverseTransformPoint(point))) return i;
        }
        return -2;
    }

    void Update()
    {
        if (command==null || leaving || (host && !host.ready)) return;
        float now=Time.unscaledTime;
        if (now-started<.18f) return;
        if (!placed || (host && host.action!=action)) Place(false);
        if (host && host.HandMode) return;
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            TogglePanel();
            return;
        }
        bool tap=Input.GetMouseButtonDown(0);
        bool touched=Input.touchCount>0 && Input.GetTouch(0).phase==TouchPhase.Began;
        Vector3 pos=touched ? (Vector3)Input.GetTouch(0).position : Input.mousePosition;
        if ((pos-mouse).sqrMagnitude>1 || touched || tap)
        {
            mouse=pos;
            pointer=pos.sqrMagnitude>0;
        }
        bool desktop=pointer && !touched && simulator;
        bool usePointer=desktop || touched || (tap && pointer);
        var view=eye.transform;
        var ray=usePointer ? eye.ScreenPointToRay(pos) : new Ray(view.position,view.forward);
        int hit=Hit(ray);
        Hover(hit);
        bool auto=host && host.autoPlay;
        if (hit==Exit && !usePointer && !auto)
        {
            held+=Time.unscaledDeltaTime*.5f;
            countdown.SampleAnimation(finish,Mathf.Min(countdown.length,held));
            if (held>=.8333333f) { Emit(Exit); return; }
        }
        wheelDelta=0;
        if (Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.Backspace))
            { Emit(Exit); return; }
        if (Input.GetKeyDown(KeyCode.Space)) { Emit(Pose); return; }
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton1) ||
            Input.GetKeyDown(KeyCode.JoystickButton3)) { Emit(Secondary); return; }
        if (tap || touched || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetKeyDown(KeyCode.JoystickButton2))
        {
            if (hit!=-2) Emit(hit>=0 ? hit : Primary);
            return;
        }
        float wheel=Input.GetAxis("Mouse ScrollWheel");
        wheelDelta=wheel*4*(id==15?.2f:.05f);
        if (Input.GetKeyDown(KeyCode.UpArrow) || wheel>0) { Emit(Faster); return; }
        if (Input.GetKeyDown(KeyCode.DownArrow) || wheel<0) { Emit(Slower); return; }
        if (auto || now<nextGesture || WindowsShell.AutoInput) return;
        var angle=view.localEulerAngles;
        if (gesture.Push(now,angle.x,angle.y)>0 && hit!=-2) Emit(hit>=0 ? hit : Primary);
    }
}
