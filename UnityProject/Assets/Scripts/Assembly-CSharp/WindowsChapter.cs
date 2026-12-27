using System;
using UnityEngine;

// A menu visit owns only the original opening block. It never awards
// progression and never substitutes a different script for a missing ID.
[DefaultExecutionOrder(145)]
public sealed class WindowsChapter : MonoBehaviour
{
    [Serializable] public sealed class Item
    {
        public GameObject root;
        public AnimationClip clip;
        public Transform book;
        public SkinnedMeshRenderer[] pages;
    }

    [Serializable] public sealed class Part
    {
        public AnimationClip motion, expression;
        public Item[] items;
        public float duration, voiceAt;
        public AudioClip voice;
        public LessonScript.Cue[] lines;
    }

    [Serializable] public sealed class Entry
    {
        public string id;
        public Vector3 cameraPos, bodyPos;
        public Quaternion rotation;
        public Part[] parts;
    }

    public LessonPlayer player;
    public WindowsPrologue overlay;
    public AudioSource voice, room;
    public bool interactive;
    public Entry[] entries;
    Entry active;
    Action done;
    int index;
    bool spoken;
    float start, guard;
    readonly LessonGesture gesture = new LessonGesture();
    Part Current => active.parts[index];

    public void Begin(string id, Action finished)
    {
        if (active != null) Cancel();
        active = Array.Find(entries, e => e.id == id);
        if (active == null)
        {
            UnityEngine.Debug.LogError("PC_CHAPTER missing id=" + id);
            finished?.Invoke();
            return;
        }
        done = finished;
        player.enabled = false;
        player.icons.Hide();
        player.books.Sample(0, 0);
        player.body.transform.position = active.bodyPos;
        player.body.SetActive(true);
        if (overlay)
        {
            overlay.overlay.gameObject.SetActive(true);
            overlay.curtain.enabled = false;
            Caption("");
        }
        room.Play();
        enabled = true;
        Play(0);
    }

    // VisionRoomOrigin may get its first tracked pose after Start. Its
    // calibration restores the original panel pose. Rebase that pose once
    // without ever writing the headset transform itself.
    void LateUpdate()
    {
        if (active == null) return;
        if(WindowsShell.AutoInput)
        {
            var cam=player.eye.transform;
            var originSim=cam.parent;
            var to=player.head.position-Vector3.up*.08f-active.cameraPos;
            var pos=active.cameraPos;
            if(to.magnitude<.59f && to.sqrMagnitude>.001f)
                pos-=to.normalized*(.59f-to.magnitude);
            var goal=Quaternion.LookRotation(player.head.position-Vector3.up*.08f-pos,Vector3.up);
            var aim=Quaternion.Slerp(cam.rotation,goal,1-Mathf.Exp(-Time.unscaledDeltaTime*6));
            var qr=aim*Quaternion.Inverse(cam.localRotation);
            originSim.SetPositionAndRotation(pos-qr*cam.localPosition,qr);
            player.panel.SetPositionAndRotation(pos,aim);
            return;
        }
        var panel = player.panel;
        if (panel.position == active.cameraPos && panel.rotation == active.rotation) return;
        var origin = player.eye.transform.parent;
        var delta = active.rotation * Quaternion.Inverse(panel.rotation);
        origin.SetPositionAndRotation(active.cameraPos + delta * (origin.position - panel.position),
            delta * origin.rotation);
        panel.SetPositionAndRotation(active.cameraPos, active.rotation);
    }

    void Play(int next)
    {
        index = next;
        start = Time.unscaledTime;
        guard = start + .4f;
        gesture.Reset();
        spoken = false;
        voice.Stop();
        Caption("");
        foreach (var item in Current.items) item.root.SetActive(true);
        Sample(0);
        UnityEngine.Debug.Log($"PC_CHAPTER id={active.id} interactive={interactive} part={index} motion={Current.motion.name} camera={active.cameraPos:F3} captions={Current.lines.Length}");
    }

    void Caption(string value)
    {
        if (!overlay || overlay.subtitle.text == value) return;
        overlay.lettering.Stop();
        overlay.subtitle.text = value;
        if (value.Length == 0) return;
        overlay.lettering.duration = value.Length * .05f;
        overlay.lettering.Play();
    }

    void Sample(float time)
    {
        var part = Current;
        float t = interactive || index == 0 ? Mathf.Repeat(time, part.motion.length) : Mathf.Min(time, part.motion.length);
        part.motion.SampleAnimation(player.body, t);
        Item visible = null;
        float largest = .001f;
        foreach (var item in part.items)
        {
            item.clip.SampleAnimation(item.root, Mathf.Min(t, item.clip.length));
            if (!item.book || item.book.localScale.x <= largest) continue;
            largest = item.book.localScale.x;
            visible = item;
        }
        foreach (var item in part.items)
            if (item.book)
                foreach (var page in item.pages) page.enabled = item == visible;
        if (part.expression)
        {
            float faceTime = part.voice ? Mathf.Max(0, time - part.voiceAt) : t;
            part.expression.SampleAnimation(player.face, Mathf.Min(faceTime, part.expression.length));
        }
        if (!spoken && part.voice && time >= part.voiceAt)
        {
            spoken = true;
            voice.clip = part.voice;
            voice.Play();
        }
        string text = "";
        foreach (var line in part.lines)
            if (time >= line.start && time < line.end) { text = line.text; break; }
        Caption(text);
    }

    void Update()
    {
        if (active == null) return;
        float now = Time.unscaledTime, t = now - start;
        var angle = player.eye.transform.localEulerAngles;
        int gestureId = gesture.Push(t, angle.x, angle.y);
        bool back = Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.N) || gestureId < 0;
        bool advance = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0) || gestureId > 0;
        if ((now >= guard && (back || advance)) || (!interactive && t >= Current.duration))
        {
            foreach (var item in Current.items) item.root.SetActive(false);
            if (!back && index + 1 < active.parts.Length) Play(index + 1);
            else
            {
                var onFinish = done;
                Cancel();
                onFinish?.Invoke();
            }
            return;
        }
        Sample(t);
    }

    public void Cancel()
    {
        if (active == null) return;
        foreach (var item in Current.items) item.root.SetActive(false);
        voice.Stop();
        room.Stop();
        Caption("");
        if (overlay) overlay.overlay.gameObject.SetActive(false);
        player.body.SetActive(false);
        active = null;
        done = null;
        enabled = false;
    }
}
