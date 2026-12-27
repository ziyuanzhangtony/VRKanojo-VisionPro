using UnityEngine;

public class HScenePlayer : MonoBehaviour
{
    public GameObject target;
    public AnimationClip clip;
    public AnimationClip[] clips;
    public float speed = 1f;
    private float t;
    private int clipIndex;

    private void Start()
    {
        if (target != null)
        {
            Animator anim = target.GetComponentInChildren<Animator>();
            if (anim != null) anim.enabled = false;
            foreach (var smr in target.GetComponentsInChildren<SkinnedMeshRenderer>())
                smr.updateWhenOffscreen = true;
            var alphaShader = Shader.Find("VRK/FaceAlpha");
            if (alphaShader != null)
            {
                string[] alphaNames = { "mayuge", "matuge", "hohoaka", "namida", "eye_hi", "eye_shadow" };
                foreach (var r in target.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.materials)
                    {
                        if (m == null) continue;
                        foreach (var n in alphaNames)
                        {
                            if (m.name.Contains(n)) { m.shader = alphaShader; break; }
                        }
                    }
                }
            }
        }
        if (clips != null && clips.Length > 0) clip = clips[0];
        if (clip != null && target != null)
        {
            clip.wrapMode = WrapMode.ClampForever;
            clip.SampleAnimation(target, 0f);
        }
    }

    private void Update()
    {
        if (clip == null || target == null) return;
        t += Time.deltaTime * speed;
        if (clip.length > 0.01f && t >= clip.length)
        {
            if (clips != null && clips.Length > 1)
            {
                clipIndex = (clipIndex + 1) % clips.Length;
                clip = clips[clipIndex];
                t = 0f;
            }
            else t %= clip.length;
        }
        clip.SampleAnimation(target, t);
    }
}
