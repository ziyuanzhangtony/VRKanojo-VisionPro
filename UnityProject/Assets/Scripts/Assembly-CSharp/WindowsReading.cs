using System;
using UnityEngine;

// First two motions of vk_adv_00_000_01. LessonPlayer owns the next
// motion (014), so this segment never starts a second set of answer controls.
[DefaultExecutionOrder(145)]
public sealed class WindowsReading : MonoBehaviour
{
    [Serializable] public sealed class Prop
    {
        public GameObject root;
        public AnimationClip opening, reading;
        public Transform book;
        public SkinnedMeshRenderer[] pages;
    }
    [Serializable] public struct Effect
    {
        public float at;
        public AudioClip sound;
        public AudioSource source;
    }
    struct Pose { public Vector3 p, scale; public Quaternion q; }

    public LessonPlayer player;
    public WindowsPrologue ui;
    public Action finished;
    public Vector3 cameraPos, cameraEuler, bodyPos;
    public float fadeAt, fadeTime, motionAt, voiceAt, crossTime, duration;
    public AnimationClip opening, reading, expression;
    public Transform[] skeleton;
    public WindowsArrival.Focus[] firstFocus, secondFocus;
    public AudioSource voice, room;
    public Prop[] props;
    public Effect[] effects;
    public LessonScript.Cue[] captions;
    float started;
    int nextEffect;
    bool running, spoken, changed;
    Pose[] previous;

    public void Begin()
    {
        Cancel();
        player.enabled = false;
        player.icons.Hide();
        player.body.SetActive(true);
        player.books.Sample(0, 0);
        player.body.transform.position = bodyPos;
        // Apply the script offset to the calibrated rig, never the tracked eye.
        var origin = player.eye.transform.parent;
        var delta = Quaternion.Euler(cameraEuler) * Quaternion.Inverse(player.panel.rotation);
        origin.SetPositionAndRotation(cameraPos + delta * (origin.position - player.panel.position),
            delta * origin.rotation);
        started = Time.unscaledTime;
        nextEffect = 0;
        spoken = changed = false;
        if (previous == null) previous = new Pose[skeleton.Length];
        ui.overlay.gameObject.SetActive(true);
        ui.subtitle.text = string.Empty;
        ui.curtain.color = Color.white;
        ui.curtain.enabled = true;
        room.Play();
        running = enabled = true;
        expression.SampleAnimation(player.face, 0);
        Animate(0);
        UnityEngine.Debug.Log($"PC_READING begin {opening.name} camera={cameraPos:F3} duration={duration:F2}");
    }

    public void Cancel()
    {
        if (running) End(false);
    }

    void End(bool complete)
    {
        running = false;
        enabled = false;
        voice.Stop();
        room.Stop();
        foreach (var e in effects) e.source.Stop();
        ui.lettering.Stop();
        ui.subtitle.text = string.Empty;
        ui.overlay.gameObject.SetActive(false);
        // 014 retains the tray and drink. Its own book hands take over.
        foreach (var p in props)
            if (!complete || p.book) p.root.SetActive(false);
        if (!complete) return;
        UnityEngine.Debug.Log("PC_READING end -> 014");
        finished?.Invoke();
    }

    void Update()
    {
        if (!running) return;
        float t = Time.unscaledTime - started;
        if (t >= duration) { End(true); return; }
        if (ui.curtain.enabled)
        {
            float alpha = 1f - Mathf.InverseLerp(fadeAt, fadeAt + fadeTime, t);
            ui.curtain.color = new Color(1, 1, 1, alpha);
            ui.curtain.enabled = alpha > 0;
        }
        Animate(t);
        if (t >= voiceAt)
        {
            if (!spoken)
            {
                spoken = true;
                voice.Play();
                UnityEngine.Debug.Log($"PC_READING voice={voice.clip.name} playing={voice.isPlaying}");
            }
            expression.SampleAnimation(player.face, Mathf.Min(t - voiceAt, expression.length));
        }
        while (nextEffect < effects.Length && t >= effects[nextEffect].at)
        {
            var e = effects[nextEffect++];
            e.source.PlayOneShot(e.sound);
            UnityEngine.Debug.Log($"PC_READING sound={e.sound.name} at={t:F2}");
        }
        string text = "";
        foreach (var c in captions)
            if (t >= c.start && t < c.end) { text = c.text; break; }
        if (ui.subtitle.text == text) return;
        ui.lettering.Stop();
        ui.subtitle.text = text;
        if (text.Length == 0) return;
        ui.lettering.duration = .05f * text.Length;
        ui.lettering.Play();
        UnityEngine.Debug.Log("PC_READING text=" + text);
    }

    void Animate(float t)
    {
        float local = t - motionAt;
        bool second = local >= 0;
        bool cross = second && local < crossTime;
        if (!second || cross)
            opening.SampleAnimation(player.body, Mathf.Repeat(t, opening.length));
        if (second)
        {
            if (!changed) UnityEngine.Debug.Log("PC_READING motion=" + reading.name);
            changed = true;
            if (cross)
                for (int i = 0; i < skeleton.Length; i++)
                {
                    var b = skeleton[i];
                    previous[i] = new Pose { p=b.localPosition, q=b.localRotation, scale=b.localScale };
                }
            reading.SampleAnimation(player.body, Mathf.Min(local, reading.length));
            // The original @play item anime Cross=1 blends body poses while
            // the new prop clips start immediately at their own frame zero.
            if (cross)
                for (int i = 0; i < skeleton.Length; i++)
                {
                    var b = skeleton[i];
                    var prior = previous[i];
                    float w = local / crossTime;
                    b.SetLocalPositionAndRotation(Vector3.Lerp(prior.p, b.localPosition, w),
                        Quaternion.Slerp(prior.q, b.localRotation, w));
                    b.localScale = Vector3.Lerp(prior.scale, b.localScale, w);
                }
        }
        float time = second ? local : t;
        Prop visible = null;
        float largest = .001f;
        foreach (var p in props)
        {
            var clip = second ? p.reading : p.opening;
            if (p.root.activeSelf != (clip != null)) p.root.SetActive(clip != null);
            if (!clip) continue;
            clip.SampleAnimation(p.root, Mathf.Min(time, clip.length));
            if (p.book && p.book.localScale.x > largest)
            {
                largest = p.book.localScale.x;
                visible = p;
            }
        }
        foreach (var p in props)
            if (p.book)
                foreach (var page in p.pages)
                    if (page.enabled != (visible == p)) page.enabled = visible == p;
        foreach (var key in second ? secondFocus : firstFocus)
        {
            if (key.time > time) break;
            player.look.target = key.target;
            player.look.ptnNo = key.mode;
        }
    }
}
