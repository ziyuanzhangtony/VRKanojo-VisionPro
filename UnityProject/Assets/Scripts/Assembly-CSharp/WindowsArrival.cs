using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Interpreter for the PC introduction, ending before the book-search routes.
// The editor resolves media, attachment paths and jump labels from the ADV sheet.
[DefaultExecutionOrder(145)]
public sealed class WindowsArrival : MonoBehaviour
{
    public enum Op { Camera, Wait, Fade, Environment, Sound, Voice, Stop, Caption,
                     Motion, ClearProps, Prop, Look, Ask, Jump, Finish }
    [Serializable] public struct Focus { public float time; public int mode, eyelidCommand; public Transform target; }
    [Serializable] public sealed class Step
    {
        public Op op;
        public int yes, no;
        public float delay, duration;
        public bool loop;
        public string text;
        public Vector3 position;
        public AnimationClip clip;
        public AudioClip audio;
        public GameObject item;
        public Focus[] gaze;
    }

    public Action finished;
    public LessonPlayer player;
    public FaceBlendShape eyelids;
    int nextFocus;
    float lastFocusTime, lidStart, lidTarget;
    bool lidMoving;
    public Font font;
    public Step[] steps;
    public GameObject door, marker, badge, timer;
    public AnimationClip closed, count, idle, appear, pulse, focus;
    public AudioClip tick, select;
    public BoxCollider hitBox;

    readonly List<Step> props = new List<Step>(5);
    readonly List<LessonScript.Cue> captions = new List<LessonScript.Cue>();
    readonly LessonGesture gesture = new LessonGesture();
    AudioSource voice, ambience, fx, click;
    Text line, question;
    RawImage cover;
    VisionRoomOrigin rig;
    Transform origin;
    Vector3 previousPosition, anchor;
    Quaternion previousRotation;
    bool restoreRig, running, rehearsal, rehearsalNo;
    int pc;
    float waitUntil, entered, hover, beep, speechAt, motionAt, voiceAt, propsAt;
    Step block, motion, speech;
    float Now => Time.unscaledTime;

    public void Begin()
    {
        Cancel();
        if (!line) Setup();
        string test = Environment.GetEnvironmentVariable("VRK_PC_CHECK");
        rehearsal = WindowsShell.AutoInput || WindowsShell.Tour || test == "arrival" || test == "arrival-no";
        rehearsalNo = WindowsShell.AutoNo;
        player.enabled = false;
        player.icons.Hide();
        player.books.Sample(0, 0);
        origin = player.eye.transform.parent;
        rig = origin.GetComponent<VisionRoomOrigin>();
        restoreRig = rig && rig.enabled;
        previousPosition = origin.position;
        previousRotation = origin.rotation;
        if (rig) rig.enabled = false;
        // Offset the tracking origin, leaving the tracked stereo camera untouched.
        anchor = origin.rotation * player.eye.transform.localPosition;
        pc = 0;
        waitUntil = 0;
        block = motion = speech = null;
        Set(line, "");
        Set(question, "");
        White(1);
        player.body.SetActive(true);
        door.SetActive(true);
        closed.SampleAnimation(door, 0);
        running = true;
        enabled = true;
        UnityEngine.Debug.Log("PC_ARRIVAL begin script=vk_adv_00_000_00");
        Advance();
    }

    public void Cancel()
    {
        if (running) End(false);
    }

    void End(bool complete)
    {
        running = false;
        eyelids.EyesCtrl.OpenMax = 1f;
        lidMoving = false;
        enabled = false;
        HideProps();
        door.SetActive(false);
        marker.SetActive(false);
        player.icons.Hide();
        voice.Stop();
        fx.Stop();
        ambience.Stop();
        click.Stop();
        captions.Clear();
        Set(line, "");
        Set(question, "");
        White(0);
        origin.SetPositionAndRotation(previousPosition, previousRotation);
        if (rig) rig.enabled = restoreRig;
        if (!complete) player.body.SetActive(false);
        UnityEngine.Debug.Log(complete ? "PC_ARRIVAL end before lookSelect003" : "PC_ARRIVAL cancel");
        if (complete) finished?.Invoke();
    }

    void HideProps()
    {
        // Keep the animated door at its final pose when the tray is placed.
        foreach (var p in props) if (p.item != door) p.item.SetActive(false);
        props.Clear();
    }

    void Update()
    {
        if (running) Advance();
    }

    void Advance()
    {
        if (block != null && Poll()) block = null;
        while (running && block == null && Now >= waitUntil)
        {
            var s = steps[pc++];
            switch (s.op)
            {
                case Op.Finish: End(true); return;
                case Op.Jump: pc = s.yes; break;
                case Op.Camera:
                    origin.position = s.position - anchor;
                    UnityEngine.Debug.Log("PC_ARRIVAL camera " + s.position.ToString("F3"));
                    break;
                case Op.Wait: waitUntil = Now + s.duration; break;
                case Op.Environment:
                    ambience.clip = player.ambient;
                    ambience.Play();
                    break;
                case Op.Sound:
                    fx.transform.position = s.position;
                    fx.PlayOneShot(s.audio);
                    break;
                case Op.Voice:
                    voiceAt = speechAt = Now;
                    speech = s;
                    voice.clip = s.audio;
                    voice.loop = s.loop;
                    voice.Play();
                    break;
                case Op.Caption:
                    if (speech == null) speechAt = Now;
                    float start = speechAt + s.delay;
                    captions.Add(new LessonScript.Cue { start = start, end = start + s.duration, text = s.text });
                    break;
                case Op.Stop: voice.Stop(); speech = null; break;
                case Op.Motion:
                    motion = s;
                    nextFocus = 0;
                    lastFocusTime = -1;
                    motionAt = Now;
                    UnityEngine.Debug.Log("PC_ARRIVAL motion " + s.clip.name);
                    break;
                case Op.ClearProps:
                    HideProps();
                    propsAt = Now;
                    break;
                case Op.Prop:
                    s.item.SetActive(true);
                    props.Add(s);
                    break;
                case Op.Look:
                    hover = 0;
                    beep = Now + 1.3f;
                    marker.transform.position = s.position;
                    marker.SetActive(true);
                    UnityEngine.Debug.Log("PC_ARRIVAL look " + s.text);
                    goto case Op.Fade;
                case Op.Ask:
                    gesture.Reset();
                    player.icons.Show();
                    Set(question, s.text);
                    UnityEngine.Debug.Log("PC_ARRIVAL select 1");
                    goto case Op.Fade;
                case Op.Fade:
                    block = s;
                    entered = Now;
                    break;
            }
        }
        if (!running) return;
        if (motion != null)
        {
            float t = Sample(motion, player.body, Now - motionAt);
            if (t < lastFocusTime) nextFocus = 0;
            lastFocusTime = t;
            while (nextFocus < motion.gaze.Length && motion.gaze[nextFocus].time <= t)
            {
                var key = motion.gaze[nextFocus++];
                player.look.target = key.target ? key.target : player.eye.transform;
                player.look.ptnNo = key.mode;
                // CommandController.EyeControl sends 20/21 to the eyelids,
                // outside the gaze pattern table. Start once per cue.
                if (key.eyelidCommand != 0)
                {
                    lidTarget = key.eyelidCommand == 20 ? 1 : 0;
                    lidStart = Now;
                    lidMoving = true;
                    UnityEngine.Debug.Log($"PC_EYE command={key.eyelidCommand} gaze={key.mode} time={t:F2}");
                }
            }
        }
        if (lidMoving)
        {
            float u = Mathf.Clamp01((Now - lidStart) * 10);
            var eyes = eyelids.EyesCtrl;
            eyes.FixedRate = -1;
            eyes.OpenMax = Mathf.Lerp(eyes.OpenMax, lidTarget, u);
            lidMoving = u < 1;
        }
        foreach (var p in props) Sample(p, p.item, Now - propsAt);
        if (speech != null) Sample(speech, player.face, Now - voiceAt);
        string visible = "";
        for (int i = captions.Count - 1; i >= 0; i--)
        {
            var cue = captions[i];
            if (Now >= cue.end) captions.RemoveAt(i);
            else if (Now >= cue.start) { visible = cue.text; break; }
        }
        Set(line, visible);
    }

    static float Sample(Step step, GameObject target, float t)
    {
        t = step.loop ? Mathf.Repeat(t, step.clip.length) : Mathf.Min(t, step.clip.length);
        step.clip.SampleAnimation(target, t);
        return t;
    }

    bool Poll()
    {
        float elapsed = Now - entered;
        if (block.op == Op.Fade)
        {
            float u = Mathf.Clamp01(elapsed / block.duration);
            White(block.loop ? 1 - u : u);
            return u >= 1;
        }
        var eye = player.eye.transform;
        bool confirm = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
        if (block.op == Op.Ask)
        {
            var rot = eye.localEulerAngles;
            int result = gesture.Push(elapsed, rot.x, rot.y);
            if (confirm || Input.GetKeyDown(KeyCode.Y)) result = 1;
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.N)) result = -1;
            if (result == 0 && rehearsal && elapsed > 2f) result = WindowsShell.Replay(gesture,elapsed,rehearsalNo);
            if (result == 0) return false;
            pc = result > 0 ? block.yes : block.no;
            click.PlayOneShot(player.selectSound);
            player.icons.Choose(result > 0);
            Set(question, "");
            UnityEngine.Debug.Log("PC_ARRIVAL answer " + result);
            return true;
        }

        // PC DistansScale, TimeIconRoot and TimeIcon controller speeds.
        var tr = marker.transform;
        tr.LookAt(eye);
        tr.localScale = Vector3.one * (.4f * Vector3.Distance(tr.position, eye.position));
        var ray = new Ray(eye.position, eye.forward);
        if (rehearsal && elapsed > .6f) ray = new Ray(eye.position, tr.position - eye.position);
        // Intersect the authored box in local space without waiting for a physics tick.
        var box = hitBox.transform;
        var local = new Ray(box.InverseTransformPoint(ray.origin), box.InverseTransformVector(ray.direction));
        bool over = new Bounds(hitBox.center, hitBox.size).IntersectRay(local);
        hover = over ? hover + Time.unscaledDeltaTime : 0;
        if (over) focus.SampleAnimation(badge, 0);
        else if (elapsed * 2 < appear.length) appear.SampleAnimation(badge, elapsed * 2);
        else pulse.SampleAnimation(badge, Mathf.Repeat((elapsed - appear.length / 2) * .05f, pulse.length));
        if (over) count.SampleAnimation(timer, Mathf.Min(count.length, hover * .5f));
        else idle.SampleAnimation(timer, 0);
        if (Now >= beep)
        {
            click.PlayOneShot(tick);
            beep += 1.3f;
        }
        bool hit = confirm || hover * .5f >= count.length;
        if (!hit && (block.duration <= 0 || elapsed < block.duration)) return false;
        marker.SetActive(false);
        if (hit) click.PlayOneShot(select);
        pc = hit ? block.yes : block.no;
        UnityEngine.Debug.Log("PC_ARRIVAL " + (hit ? "hit " : "timeout ") + block.text);
        return true;
    }

    void Setup()
    {
        AudioSource Source(string title, Transform parent, float spatial)
        {
            var src = new GameObject(title).AddComponent<AudioSource>();
            src.transform.SetParent(parent, false);
            src.playOnAwake = false;
            src.spatialBlend = spatial;
            src.rolloffMode = AudioRolloffMode.Linear;
            src.maxDistance = 12;
            return src;
        }
        voice = Source("Arrival voice", player.head, .7f);
        ambience = Source("Arrival room", transform, 0);
        ambience.volume = .15f;
        ambience.loop = true;
        fx = Source("Arrival SE", null, 1);
        click = Source("Arrival selection", marker.transform, 0);
        // Selection clips must also play while the gaze marker is hidden.
        click.transform.SetParent(transform, false);
        line = Label("Arrival captions", player.eye.transform, new Vector3(0, -.245f, .9f), false);
        question = Label("Arrival question", player.panel, new Vector3(-.25f, .148f, .756f), true);
        var fade = new GameObject("ADV fade", typeof(RectTransform), typeof(Canvas), typeof(RawImage));
        fade.transform.SetParent(player.eye.transform, false);
        fade.transform.localPosition = Vector3.forward * Mathf.Max(.12f, player.eye.nearClipPlane + .02f);
        fade.GetComponent<RectTransform>().sizeDelta = new Vector2(4, 4);
        var overlay = fade.GetComponent<Canvas>();
        overlay.renderMode = RenderMode.WorldSpace;
        overlay.worldCamera = player.eye;
        overlay.sortingOrder = 200;
        cover = fade.GetComponent<RawImage>();
        cover.raycastTarget = false;
    }

    void White(float alpha)
    {
        cover.color = new Color(1, 1, 1, alpha);
        cover.enabled = alpha > 0;
    }

    Text Label(string title, Transform parent, Vector3 position, bool prompt)
    {
        var box = new GameObject(title, typeof(RectTransform), typeof(Canvas), typeof(RawImage));
        var r = box.GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.localPosition = position;
        r.localScale = Vector3.one * .00058f;
        r.sizeDelta = prompt ? new Vector2(790,180) : new Vector2(980,90);
        var canvas = box.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = player.eye;
        var bg = box.GetComponent<RawImage>();
        bg.raycastTarget = false;
        if (prompt) bg.texture = player.bubble;
        bg.color = prompt ? new Color(0,.541f,.809f,1) : new Color(.023f,.042f,.066f,.69f);
        var text = new GameObject("Text", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        text.rectTransform.SetParent(r, false);
        text.rectTransform.sizeDelta = r.sizeDelta - new Vector2(24,0);
        text.rectTransform.anchoredPosition = Vector2.up * (prompt ? 10 : 0);
        text.font = font;
        text.fontSize = prompt ? 50 : 44;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        text.supportRichText = false;
        box.SetActive(false);
        return text;
    }

    static void Set(Text label, string value)
    {
        if (label.text == value) return;
        label.text = value;
        label.transform.parent.gameObject.SetActive(value.Length > 0);
        if (value.Length > 0) UnityEngine.Debug.Log("PC_ARRIVAL line " + value);
    }
}
