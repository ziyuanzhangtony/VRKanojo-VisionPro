using System;
using UnityEngine;
using UnityEngine.UI;
using Label = UnityEngine.UI.Text;

// Daytime ADV vk_adv_00_000_01, question 2 through End_7.
[DefaultExecutionOrder(150)]
public sealed class LessonPlayer : MonoBehaviour
{
    public Camera eye;
    public Transform panel, head;
    public GameObject body;
    public LessonBooks books;
    public LessonIcons icons;
    public LessonScript[] scripts;
    public GameObject face;
    public EyeLookController look;
    public Transform seat;
    public AnimationClip[] expressions;
    LessonScript Script => scripts[state - 14];
    public AudioClip selectSound, chair, ambient;
    public Font font;
    public Texture2D bubble;
    public AnimationClip[] hClips;
    public bool windowsFlow, interactiveLoop;
    public System.Action completed;
    bool hMode;
    int hIndex;
    float hTime;
    readonly LessonGesture gesture = new LessonGesture();
    AudioSource voice, effects;
    Label subtitle, question;
    int state;
    float since;
    bool spoken, chairPlayed, waiting, ready;
    string test;


    void Start()
    {
        voice = Source();
        effects = Source();
        var room = Source();
        room.clip = ambient;
        room.volume = .15f;
        room.loop = true;
        room.Play();
        question = CreateLabel("Question", new Vector3(-.25f, .188f, .756f), 1020, 173, 50, true);
        subtitle = CreateLabel("Subtitles", new Vector3(-.25f, -.124f, .756f), 780, 88, 46, false);
        icons.Hide();
        test = Environment.GetEnvironmentVariable("VRK_LESSON_TEST");
        UnityEngine.Debug.Log($"LESSON_READY font={font.name} test={test}");
        if (test == "h") StartH();
        else Enter(interactiveLoop ? 18 : 14);
    }

    AudioSource Source()
    {
        var src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 0;
        return src;
    }

    Label CreateLabel(string title, Vector3 pos, float w, float h, int size, bool prompt)
    {
        var go = new GameObject(title, typeof(RectTransform), typeof(Canvas), typeof(RawImage));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(panel, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.localScale = Vector3.one * .00058f;
        rect.localPosition = pos;
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = eye;
        var background = go.GetComponent<RawImage>();
        background.raycastTarget = false;
        if (prompt) background.texture = bubble;
        background.color = prompt ? new Color(.493f, .586f, 1, 1) : new Color(.023f, .042f, .066f, .69f);
        var label = new GameObject("Text", typeof(RectTransform), typeof(Label)).GetComponent<Label>();
        label.rectTransform.SetParent(rect, false);
        label.rectTransform.sizeDelta = new Vector2(w-20, h);
        label.rectTransform.anchoredPosition = Vector2.up * (prompt ? 10 : 2);
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;
        label.supportRichText = false;
        var shadow = label.gameObject.AddComponent<Shadow>();
        shadow.effectDistance = new Vector2(1.2f, -1.5f);
        shadow.effectColor = new Color(0, 0, 0, .55f);
        go.SetActive(false);
        return label;
    }

    static void Set(Label label, string line)
    {
        if (label.text == line) return;
        label.text = line;
        label.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(line));
        if (!string.IsNullOrEmpty(line)) UnityEngine.Debug.Log("LESSON_LINE " + line);
    }

    void Enter(int number)
    {
        state = number;
        since = Time.unscaledTime;
        waiting = spoken = chairPlayed = ready = false;
        gesture.Reset();
        voice.Stop();
        if (number != 16 && number != 17) icons.Hide();
        Set(question, "");
        Set(subtitle, "");
        Sample(0);
        UnityEngine.Debug.Log($"LESSON_STATE {state} head={head.position:F3} motion={Script.motion.length:F2}");
    }

    void Sample(float t)
    {
        var clip = Script.motion;
        float local = state == 15 || state == 18 ? Mathf.Repeat(t, clip.length) : Mathf.Min(t, clip.length);
        clip.SampleAnimation(body, local);
        books.Sample(state, local);
        var expression = expressions[state-14];
        float voiceTime = Mathf.Max(0, t - Script.voiceAt);
        float blendTime = state == 15 || state == 18 ? Mathf.Repeat(voiceTime, expression.length) : Mathf.Min(voiceTime, expression.length);
        expression.SampleAnimation(face, blendTime);
        foreach (var key in Script.gaze)
        {
            if (key.time > local) break;
            look.ptnNo = key.mode;
            look.target = key.target == "f_chair_01" ? seat :
                key.target == "im_book_map" ? books.bindings[0].book : eye.transform;
        }
    }

    void Update()
    {
        if (hMode)
        {
            if (hClips == null || hClips.Length == 0 || !hClips[hIndex]) return;
            hTime += Time.unscaledDeltaTime;
            AnimationClip hClip = hClips[hIndex];
            if (hTime >= hClip.length)
            {
                hIndex = (hIndex + 1) % hClips.Length;
                hTime = 0f;
                hClip = hClips[hIndex];
            }
            hClip.SampleAnimation(body, hTime);
            return;
        }
        float t = Time.unscaledTime - since;
        if (state == 14 && t >= Script.duration) { Enter(15); return; }
        if ((state == 16 || state == 17) && t >= Script.duration) { Enter(18); return; }

        Sample(t);
        if (interactiveLoop) return;
        if (!spoken && t >= Script.voiceAt)
        {
            spoken = true;
            voice.clip = Script.voice;
            voice.loop = state == 15 || state == 18;
            voice.Play();
            UnityEngine.Debug.Log($"LESSON_AUDIO {voice.clip.name} seconds={voice.clip.length:F2} playing={voice.isPlaying}");
        }
        if (!chairPlayed && t >= Script.chairAt)
        {
            chairPlayed = true;
            effects.PlayOneShot(chair, .45f);
        }
        Set(subtitle, windowsFlow && state==15 && waiting ? "" : Script.Caption(t));
        if (state == 15 && !waiting && t >= Script.selectAt)
        {
            waiting = true;
            icons.Show();
            Set(question, Script.question);
            UnityEngine.Debug.Log($"LESSON_SELECT 2 head={head.position:F3}");
        }
        if (state == 18 && !waiting && t >= Script.duration)
        {
            waiting = true;
            if(windowsFlow)
            {
                voice.Stop();
                UnityEngine.Debug.Log("LESSON_END 7 -> Interactive");
                enabled=false;
                completed?.Invoke();
                return;
            }
            Set(question, "点头进入下一段");
            UnityEngine.Debug.Log("LESSON_END 7");
        }
    }

    void LateUpdate()
    {
        if (hMode) return;
        if (!waiting) return;
        float t = Time.unscaledTime - since;
        if (!ready && state == 15 && t > 1.65f)
        {
            ready = true;
            UnityEngine.Debug.Log($"LESSON_UI head={head.position:F3} eye={eye.transform.position:F3}");
        }
        var euler = eye.transform.localEulerAngles;
        // Optional pose replay enters the same recognizer as the live XR pose.
        if (state == 15 && (test == "nod" || test == "shake") && t > 5)
        {
            float phase = Mathf.Repeat(t - 5, 1.25f);
            float swing = 18 * Mathf.Sin(Mathf.PI * Mathf.Clamp01(phase / .21f));
            if (test == "nod") euler.x += swing;
            else euler.y -= swing;
        }
        int input = gesture.Push(t, euler.x, euler.y);
        if (Input.GetKeyDown(KeyCode.Y) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) input = 1;
        if (Input.GetKeyDown(KeyCode.N) || Input.GetMouseButtonDown(1)) input = -1;
        string check = Environment.GetEnvironmentVariable("VRK_PC_CHECK");
        if (input==0 && state==15 && t>4.0f && (WindowsShell.AutoInput || WindowsShell.Tour || check=="question" || check=="question-no" || check=="arrival" || check=="arrival-no" || check=="reading"))
            input = WindowsShell.Replay(gesture,t,WindowsShell.AutoNo);
        if (state == 18)
        {
            if (input == 1) StartH();
            return;
        }
        if (input == 0) return;
        icons.Choose(input > 0);
        Set(question, "");
        Set(subtitle, "");
        effects.PlayOneShot(selectSound, .65f);
        UnityEngine.Debug.Log($"LESSON_CHOICE {(input > 0 ? "YES" : "NO")} pitch={euler.x:F1} yaw={euler.y:F1}");
        Enter(input > 0 ? 16 : 17);
    }

    void StartH()
    {
        hMode = true;
        waiting = false;
        voice.Stop();
        icons.Hide();
        Set(question, "");
        Set(subtitle, "");
        // Match the standalone HScene framing/orientation: body at origin facing
        // the camera, camera back at (0, 1.2, -2), looking slightly down.
        if (eye != null)
        {
            Transform origin = eye.transform.parent;
            if (origin != null)
            {
                var roomOrigin = origin.GetComponent<VisionRoomOrigin>();
                if (roomOrigin) roomOrigin.enabled = false;
                origin.SetPositionAndRotation(new Vector3(0f, 1.2f, -2f),
                    Quaternion.LookRotation(new Vector3(0f, 0.9f, 0f) - new Vector3(0f, 1.2f, -2f)));
            }
            eye.transform.localPosition = Vector3.zero;
            eye.transform.localRotation = Quaternion.identity;
        }
        body.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, 180f, 0f));
        foreach (var r in body.GetComponentsInChildren<Renderer>(true))
        {
            string n = r.name;
            if (n.StartsWith("cf_o_top_pajama") || n.StartsWith("cf_o_bot_pajama") || n.StartsWith("cf_O_socks") || n.StartsWith("im_book"))
                r.enabled = false;
            else if (n == "cf_O_body_00" || n == "cf_O_body_01")
                r.enabled = true;
        }
        if (books != null)
        {
            books.enabled = false;
            foreach (var binding in books.bindings)
                if (binding.root) binding.root.SetActive(false);
        }
        hIndex = 0;
        hTime = 0f;
        if (hClips != null && hClips.Length > 0 && hClips[0]) hClips[0].SampleAnimation(body, 0f);
        foreach (var r in body.GetComponentsInChildren<Renderer>(true))
            if (r.name == "cf_O_body_00" || r.name == "cf_O_body_01")
                UnityEngine.Debug.Log("LESSON_H_BODY " + r.name + " enabled=" + r.enabled + " mat=" + (r.sharedMaterial ? r.sharedMaterial.name : "null"));
        UnityEngine.Debug.Log("LESSON_H start clips=" + (hClips != null ? hClips.Length : 0));
    }
}
