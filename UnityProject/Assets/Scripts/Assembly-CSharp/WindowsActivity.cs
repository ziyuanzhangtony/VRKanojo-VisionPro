using System;
using UnityEngine;
using UnityEngine.UI;
using Label = UnityEngine.UI.Text;

[DefaultExecutionOrder(150)]
public sealed class WindowsActivity : MonoBehaviour
{
    public Action finished;
    public Action<string> selected;
    public Func<int, int, bool> canSelect;
    public int page = -1, category, action, map;
    public bool night;
    public int testPage;
    public string[] titles;
    public int[] categories, actions;
    public Label counter;
    public Sprite lockSprite;
    public GameObject daySwitch;
    Image locked;
    Label timeOfDay;
    readonly string[] destinations = { "beforeKiss", "beforeAibu", "beforeHoushi", "beforeSonyu" };
    public bool autoPlay, viewer;
    public LessonPlayer player;
    public Font font;
    public AnimationClip[] poses;
    public float[] speed;
    public Transform[] skeleton;
    public AudioSource room, effects;
    public Canvas canvas;
    public Button previous, next;
    Button leave, choose, day, focused;
    Button[] controls;
    Label heading, line, hint;
    readonly LessonGesture gesture = new LessonGesture();
    readonly string[] poseNames = { "自然站立", "脚尖站立", "双手叉腰" };
    int advances;
    float start, since, inputAfter;
    bool closed;
    bool sampled;
    struct Pose { public Vector3 position; public Quaternion rotation; }
    Pose[] rest, transition;
    AnimationClip Motion => poses[viewer ? page : 0];

    void Start()
    {
        player.enabled = false;
        player.icons.Hide();
        player.body.SetActive(true);
        var clothes=player.body.GetComponent<WindowsOutfit>();
        clothes.Begin(false);
        player.look.target = player.eye.transform;
        player.look.ptnNo = 1;
        rest = new Pose[skeleton.Length];
        transition = new Pose[skeleton.Length];
        Save(rest);
        BuildControls();
        room.Play();
        start = Time.unscaledTime;
        Enter(testPage>0 ? testPage-1 : 0);
    }

    void Save(Pose[] target)
    {
        for (int i = 0; i < skeleton.Length; ++i)
            target[i] = new Pose { position = skeleton[i].localPosition, rotation = skeleton[i].localRotation };
    }

    void Enter(int destination)
    {
        if (closed) return;
        if (page >= 0)
        {
            Save(transition);
            effects.PlayOneShot(player.selectSound);
            advances++;
        }
        page = viewer ? (destination + poses.Length) % poses.Length : Mathf.Clamp(destination, 0, titles.Length - 1);
        since = Time.unscaledTime;
        sampled = false;
        inputAfter = since + .35f;
        gesture.Reset();
        if (viewer)
        {
            heading.text = $"动作查看    {page + 1} / {poses.Length}";
            line.text = poseNames[page];
        }
        else
        {
            category = categories[page];
            action = actions[page];
            map = page >= 7 ? 3 : 0;
            if (map == 3) night = false;
            daySwitch.SetActive(map != 3);
            timeOfDay.text = night ? "夜晚" : "白天";
            counter.text = $"{page + 1:D2} / {titles.Length:D2}";
            previous.interactable = page > 0;
            next.interactable = page < titles.Length - 1;
            choose.interactable = selected != null && (canSelect == null || canSelect(category, action));
            locked.gameObject.SetActive(!choose.interactable);
            line.text = titles[page];
        }
        Sample(0);
        UnityEngine.Debug.Log($"PC_ACTIVITY scene={gameObject.scene.name} page={page+1} motion={Motion.name} " +
            $"changes={advances} head={player.head.position:F3}");
    }

    void SelectEntry()
    {
        if (closed || viewer || !choose.interactable || selected == null) return;
        effects.PlayOneShot(player.selectSound);
        string target = destinations[category];
        UnityEngine.Debug.Log($"PC_ACTIVITY select={target} page={page+1} category={category} action={action} night={night} map={map}");
        selected(target);
    }

    void Sample(float age)
    {
        if (viewer)
            for (int i = 0; i < skeleton.Length; ++i)
                skeleton[i].SetLocalPositionAndRotation(rest[i].position, rest[i].rotation);
        float clock = viewer ? age * speed[page] : Time.unscaledTime - start;
        Motion.SampleAnimation(player.body, Mathf.Repeat(clock, Motion.length));
        if (!viewer || advances == 0 || age >= .22f) return;
        float blend = Mathf.SmoothStep(0, 1, age / .22f);
        for (int i = 0; i < skeleton.Length; ++i)
        {
            var b = skeleton[i];
            b.SetLocalPositionAndRotation(Vector3.Lerp(transition[i].position, b.localPosition, blend),
                Quaternion.Slerp(transition[i].rotation, b.localRotation, blend));
        }
    }

    internal void SpatialMenu()
    {
        string position = $"{page+1} / {(viewer ? poses.Length : titles.Length)}";
        WindowsSpatialMenu.Begin($"{(viewer ? "动作查看" : "自由课程")} · {line.text}   {position}", page + 1);
        WindowsSpatialMenu.Add(viewer ? "上一个" : "上一页", previous);
        if (!viewer) WindowsSpatialMenu.Add("选择", choose);
        WindowsSpatialMenu.Add(viewer ? "下一个" : "下一页", next);
        if (!viewer && daySwitch.activeInHierarchy) WindowsSpatialMenu.Add(night ? "切换到白天" : "切换到夜晚", day);
        WindowsSpatialMenu.Add("返回标题", leave);
    }

    void Update()
    {
        float now = Time.unscaledTime;
        Sample(now - since);
        if (!sampled && now - since > .5f)
        {
            sampled = true;
            UnityEngine.Debug.Log($"PC_ACTIVITY sampled={Motion.name} page={page+1} head={player.head.position:F3} " +
                $"eye={player.eye.transform.position:F3} canvas={canvas.transform.position:F3}");
        }
        if (WindowsSpatialMenu.Active) { hint.enabled = false; return; }
        if (testPage>0 && !viewer && now-start>1.35f)
        {
            testPage=0;
            choose.onClick.Invoke();
            return;
        }
        if (autoPlay)
        {
            if (advances < 2 && now - start >= (advances + 1) * 2.5f) next.onClick.Invoke();
            else if (advances >= 2 && now - start >= 7.8f) Leave();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Backspace)) { Leave(); return; }
        bool click = Input.GetMouseButtonDown(0);
        var eye = player.eye;
        var ray = click && Input.mousePosition.sqrMagnitude > 0 ? eye.ScreenPointToRay(Input.mousePosition) :
            new Ray(eye.transform.position, eye.transform.forward);
        Button hover = null;
        foreach (var button in controls)
        {
            if (!button.isActiveAndEnabled || !button.interactable) continue;
            var r = (RectTransform)button.transform;
            if (new Plane(r.forward, r.position).Raycast(ray, out float dist) &&
                r.rect.Contains((Vector2)r.InverseTransformPoint(ray.GetPoint(dist)))) { hover = button; break; }
        }
        if (focused != hover)
        {
            if (focused) focused.targetGraphic.canvasRenderer.SetColor(Color.white);
            focused = hover;
            if (focused) focused.targetGraphic.canvasRenderer.SetColor(new Color(.6f, .9f, 1));
        }
        if (now < inputAfter) return;
        var angles = eye.transform.localEulerAngles;
        int motion = gesture.Push(now, angles.x, angles.y);
        if (Input.GetKeyDown(KeyCode.LeftArrow) && previous.interactable) previous.onClick.Invoke();
        else if (Input.GetKeyDown(KeyCode.RightArrow) && next.interactable) next.onClick.Invoke();
        else if (click || motion > 0 || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            if (hover) hover.onClick.Invoke();
            else if (next.interactable) next.onClick.Invoke();
            gesture.Reset();
            inputAfter = now + .38f;
        }
    }

    void Leave()
    {
        if (closed) return;
        closed = true;
        enabled = false;
        room.Stop();
        UnityEngine.Debug.Log($"PC_ACTIVITY finished={gameObject.scene.name} changes={advances} elapsed={Time.unscaledTime-start:F2}");
        finished?.Invoke();
    }

    static RectTransform Place(RectTransform child, Transform parent, float x, float y, float w, float h)
    {
        child.SetParent(parent, false);
        child.anchorMin = child.anchorMax = child.pivot = Vector2.one * .5f;
        child.localRotation = Quaternion.identity;
        child.localScale = Vector3.one;
        child.sizeDelta = new Vector2(w, h);
        child.localPosition = new Vector3(x, y, 0);
        return child;
    }

    Label TextAt(Transform parent, string text, float x, float y, float w, float h, int size)
    {
        var label = new GameObject("Label", typeof(RectTransform), typeof(Label)).GetComponent<Label>();
        Place(label.rectTransform, parent, x, y, w, h);
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    Button Control(Transform parent, string text, float x, float y, float width, Action action, Button existing = null)
    {
        var b = existing ? existing :
            new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Button>();
        var rect = Place((RectTransform)b.transform, parent, x, y, width, 86);
        b.interactable = true;
        b.targetGraphic = b.GetComponent<Image>();
        b.transition = Selectable.Transition.None;
        if (!existing) b.targetGraphic.color = new Color(.07f,.43f,.67f,1);
        if (existing)
        {
            var cover = rect.Find("Image Cover");
            if (cover) cover.gameObject.SetActive(false);
            rect.localRotation = Quaternion.Euler(0, 0, existing == previous ? -90 : 90);
        }
        if (text.Length > 0) TextAt(rect, text, 0, 0, width, 86, 41);
        b.onClick.AddListener(() => action());
        return b;
    }

    void BuildControls()
    {
        if (viewer)
        {
            canvas = new GameObject("Viewer", typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = player.eye;
            canvas.transform.SetParent(player.panel, false);
            var pos = new Vector3(0, -.104f, .30f);
            canvas.transform.SetLocalPositionAndRotation(pos, Quaternion.LookRotation(pos));
            canvas.transform.localScale = Vector3.one * .000256f;
        }
        var panel = new GameObject("Activity", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        var r = Place(panel.rectTransform, canvas.transform, 0, 0, 940, viewer ? 310 : 664);
        panel.color = new Color(.035f, .113f, .193f, viewer ? .93f : 1);
        if (!viewer)
        {
            r.localScale = Vector3.one * .23f;
            r.localPosition = Vector3.back * 2;
        }
        if (viewer)
        {
            heading = TextAt(r, "", -240, 90, 440, 80, 48);
            line = TextAt(r, "", 150, 90, 490, 80, 51);
            hint = TextAt(r, "点击或按空格切换动作    左右键切换", 0, -102, 900, 68, 35);
            previous = Control(r, "上一个", -294, -8, 264, () => Enter(page - 1));
            next = Control(r, "下一个", 294, -8, 264, () => Enter(page + 1));
            leave = Control(r, "返回标题", 0, -8, 248, Leave);
            controls = new[] { previous, next, leave };
            return;
        }
        Place(counter.rectTransform, r, 0, 239, 310, 80);
        counter.font = font;
        counter.fontSize = 48;
        counter.alignment = TextAnchor.MiddleCenter;
        counter.color = Color.white;
        counter.enabled = true;
        previous = Control(r, "", -392, 0, 340, () => Enter(page - 1), previous);
        next = Control(r, "", 392, 0, 340, () => Enter(page + 1), next);
        choose = Control(r, "", 0, 20, 568, SelectEntry);
        ((RectTransform)choose.transform).sizeDelta = new Vector2(568, 245);
        line = TextAt(choose.transform, "", 0, 0, 530, 116, 55);
        locked = new GameObject("LockImage", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Place(locked.rectTransform, choose.transform, 0, 78, 60, 60);
        locked.sprite = lockSprite;
        leave = Control(r, "返回标题", 286, 239, 248, Leave);
        Place((RectTransform)daySwitch.transform, r, -290, 239, 220, 86);
        foreach (Transform child in daySwitch.transform) child.gameObject.SetActive(false);
        var bg = daySwitch.GetComponent<Image>() ?? daySwitch.AddComponent<Image>();
        bg.color = new Color(.07f,.43f,.67f,1);
        day = daySwitch.AddComponent<Button>();
        day.targetGraphic = bg;
        timeOfDay = TextAt(day.transform, "", 0, 0, 210, 84, 40);
        day.onClick.AddListener(() => {
            night = !night;
            timeOfDay.text = night ? "夜晚" : "白天";
            effects.PlayOneShot(player.selectSound);
            UnityEngine.Debug.Log("PC_ACTIVITY night=" + night);
        });
        hint = TextAt(r, "左右键翻页    注视并点头或点击选择", 0, -207, 895, 80, 37);
        controls = new[] { previous, next, choose, leave, day };
    }
}
