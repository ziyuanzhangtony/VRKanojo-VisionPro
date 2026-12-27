using System;
using UnityEngine;
using UnityEngine.UI;
using Label = UnityEngine.UI.Text;

// Generated from vk_adv_00_000_100. This component stays dormant until
// the title controller hands over the camera by calling Begin().
public sealed class WindowsPrologue : MonoBehaviour
{
    [Serializable]
    public struct Speech
    {
        public float at;
        public AudioClip clip;
    }

    public LessonPlayer lesson;
    public AudioSource dialogue, ambience;
    public Speech[] speech;
    public LessonScript.Cue[] captions;
    public float[] waitEnds;
    public float ambienceAt, fadeInAt, fadeInTime, skipFrom, fadeOutAt, fadeOutTime;
    public string nextFile;
    public Canvas overlay;
    public RawImage curtain;
    public Label subtitle;
    public TypefaceAnimator lettering;
    public Action finished;

    readonly LessonGesture gesture = new LessonGesture();
    float epoch, endAt;
    int nextVoice;
    bool playing, skipping, roomStarted;

    public void Begin()
    {
        if (playing) return;
        lesson.enabled = false;
        lesson.icons.Hide();
        lesson.body.SetActive(false); // The book attachments are its descendants.
        nextVoice = 0;
        epoch = Time.time;
        endAt = fadeOutAt;
        roomStarted = skipping = false;
        gesture.Reset();
        subtitle.text = string.Empty;
        curtain.color = Color.white;
        curtain.enabled = true;
        overlay.gameObject.SetActive(true);
        playing = enabled = true;
        UnityEngine.Debug.Log($"PC_PROLOGUE begin voices={speech.Length} captions={captions.Length}");
    }

    public bool RequestSkip()
    {
        float now = Time.time - epoch;
        if (!playing || skipping || now < skipFrom || now >= fadeOutAt) return false;
        // CommandController.SkipJumpToTag changes the next command, but the
        // current wait coroutine still runs to completion.
        foreach (float boundary in waitEnds)
        {
            if (boundary < now) continue;
            endAt = boundary;
            skipping = true;
            UnityEngine.Debug.Log($"PC_PROLOGUE skip at={now:F2} fade={endAt:F2}");
            return true;
        }
        return false;
    }

    void Update()
    {
        if (!playing) return;
        float t = Time.time - epoch;
        if (!roomStarted && t >= ambienceAt)
        {
            roomStarted = true;
            ambience.Play();
        }
        if (t >= endAt + fadeOutTime)
        {
            UnityEngine.Debug.Log($"PC_PROLOGUE next={nextFile} skipped={skipping} elapsed={t:F2}");
            enabled = false;
            finished?.Invoke();
            return;
        }
        if (t >= skipFrom && t < endAt && !skipping)
        {
            var pose = lesson.eye.transform.localEulerAngles;
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton0) ||
                Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) ||
                gesture.Push(t, pose.x, pose.y) == 1)
                RequestSkip();
        }
        float alpha = t >= endAt ? Mathf.InverseLerp(endAt, endAt + fadeOutTime, t)
            : 1f - Mathf.InverseLerp(fadeInAt, fadeInAt + fadeInTime, t);
        curtain.enabled = alpha > 0f;
        if (curtain.enabled) curtain.color = new Color(1, 1, 1, alpha);
        if (t >= endAt) return;
        while (nextVoice < speech.Length && speech[nextVoice].at <= t)
        {
            var line = speech[nextVoice++];
            dialogue.clip = line.clip;
            dialogue.Play();
            UnityEngine.Debug.Log($"PC_PROLOGUE voice={line.clip.name} at={t:F2} playing={dialogue.isPlaying}");
        }
        string visible = string.Empty;
        foreach (var cue in captions)
            if (t >= cue.start && t < cue.end) { visible = cue.text; break; }
        if (subtitle.text == visible) return;
        lettering.Stop();
        subtitle.text = visible;
        if (visible.Length == 0) return;
        lettering.duration = visible.Length * .05f; // ADVSystem.TextController.SetNextLine
        lettering.Play();
        UnityEngine.Debug.Log($"PC_PROLOGUE text={visible} at={t:F2}");
    }

    void OnDisable()
    {
        if (!playing) return;
        playing = false;
        dialogue.Stop();
        ambience.Stop();
        overlay.gameObject.SetActive(false);
    }
}
