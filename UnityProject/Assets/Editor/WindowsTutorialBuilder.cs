using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Label = UnityEngine.UI.Text;
using Step = WindowsTutorial.Step;

public static class WindowsTutorialBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";
    const string Script = Data + "command/00/MainTutorial_00.asset";
    const string Sound = Data + "sound/data/";
    static T Asset<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new BuildFailedException("Missing MainTutorial asset " + path);
        return asset;
    }

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    static string Field(List<string> row, string name)
    {
        string value = row.FirstOrDefault(x => x != null && x.StartsWith(name + "=", StringComparison.Ordinal));
        return value?.Substring(name.Length + 1);
    }
    static Vector3 Vector(List<string> row, string key)
    {
        var v = Field(row, key)?.Split(',');
        if (v == null || v.Length != 3) throw new BuildFailedException("Missing " + key + " in " + row[0]);
        return new Vector3(Number(v[0]), Number(v[1]), Number(v[2]));
    }

    public static Vector3 InitialPosition => Vector(Asset<ExcelData>(Script).list
        .Select(line => line.list).First(row => row.Count > 0 && row[0] == "@cam pos"), "Pos");

    public static WindowsTutorial Attach(Camera eye, Font font)
    {
        var roots = eye.gameObject.scene.GetRootGameObjects();
        var owner = roots.Single(g => g.name == "MainTutorialScene");
        var t = owner.AddComponent<WindowsTutorial>();
        t.eye = eye;
        t.notification = owner.GetComponent<AudioSource>();
        if (!t.notification || !t.notification.clip || t.notification.clip.name != "MenuSelect")
            throw new BuildFailedException("MainTutorialScene needs its original MenuSelect AudioSource");
        t.ambience = owner.AddComponent<AudioSource>();
        t.ambience.playOnAwake = false;
        t.ambience.loop = true;
        t.ambience.volume = .8f;
        t.effects = owner.AddComponent<AudioSource>();
        t.effects.playOnAwake = false;
        t.lookSound = Asset<AudioClip>(Sound + "systemse/MenuLoad.ogg");
        t.decision = Asset<AudioClip>(Sound + "systemse/sse_00_02.ogg");
        t.iconShader = Asset<Shader>("Assets/Shader/VisionRoom.shader");
        Compile(t);
        BuildPanel(t, font);
        BuildClock(t, roots.Single(g => g.name == "VRLookIcon").transform);
        UnityEngine.Debug.Log($"PC_TUTORIAL_BUILD commands={t.steps.Length} dwell={t.dwell:F3} initial={InitialPosition:F3}");
        return t;
    }

    static void Compile(WindowsTutorial t)
    {
        var translations = LessonScriptBuilder.Translations();
        var steps = new List<Step>();
        var tags = new HashSet<string>();
        var destinations = new List<string>();
        foreach (var line in Asset<ExcelData>(Script).list)
        {
            var row = line.list;
            if (row.Count == 0 || string.IsNullOrEmpty(row[0])) continue;
            var step = new Step { op = row[0], argument = row.Count > 1 ? row[1] : "" };
            switch (step.op)
            {
                case "@main tutorial init":
                case "@main tutorial end": break;
                case "@tag": tags.Add(step.argument); break;
                case "@jump": destinations.Add(step.argument); break;
                case "@wait": step.seconds = Number(row[1]); break;
                case "@env": t.ambience.clip = Asset<AudioClip>(Sound + "env/" + row[2] + ".ogg"); break;
                case "@fade in":
                case "@fade out": step.seconds = Number(Field(row, "duration") ?? "0.5"); break;
                case "@cam pos":
                    step.position = Vector(row, "Pos");
                    if (Vector(row, "Rot") != Vector3.zero)
                        throw new BuildFailedException("Unexpected MainTutorial rig rotation");
                    break;
                case "@event":
                    step.text = translations[row[2]];
                    step.position = Vector(row, "TimerPos");
                    string stop = Field(row, "StopTimer");
                    step.stop = stop != null;
                    step.seconds = Number(stop ?? Field(row, "NextTimer"));
                    break;
                case "@look select":
                case "@select":
                    if (Field(row, "ForceNext") != "true") throw new BuildFailedException("Unexpected tutorial wait");
                    step.position = Vector(row, "Pos");
                    step.rotation = Vector(row, "Rot");
                    if (step.op == "@look select")
                    {
                        step.scale = Vector(row, "Scale");
                        destinations.Add(step.argument);
                    }
                    else
                    {
                        step.text = translations[row[2]];
                        destinations.Add("Yes_" + step.argument);
                        destinations.Add("No_" + step.argument);
                    }
                    break;
                default: throw new BuildFailedException("Unhandled MainTutorial command " + step.op);
            }
            steps.Add(step);
        }
        if (!t.ambience.clip || steps.Count(s => s.op == "@event") != 17 ||
            steps.Count(s => s.stop) != 2 || steps.Last().op != "@main tutorial end" ||
            !destinations.All(tags.Contains))
            throw new BuildFailedException("MainTutorial_00 branches or event count changed");
        t.steps = steps.ToArray();
    }

    static Transform Copy(Transform source, Transform parent, Font font)
    {
        var root = Object.Instantiate(source, parent, false);
        root.name = source.name;
        foreach (var b in root.GetComponentsInChildren<MonoBehaviour>(true).Reverse())
            if (b && b.GetType().Assembly != typeof(Graphic).Assembly && !(b is UIWidgets.Progressbar))
                Object.DestroyImmediate(b);
        foreach (var child in root.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);
        foreach (var graphic in root.GetComponentsInChildren<Graphic>(true))
        {
            graphic.material = null;
            graphic.raycastTarget = false;
            if (graphic is Label label) label.font = font;
        }
        foreach (var animator in root.GetComponentsInChildren<Animator>(true)) animator.fireEvents = false;
        return root;
    }

    static Canvas CanvasAt(Transform parent, Camera eye, string name)
    {
        var canvas = new GameObject(name, typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
        canvas.transform.SetParent(parent, false);
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = eye;
        return canvas;
    }

    static void BuildPanel(WindowsTutorial t, Font font)
    {
        var rig = Asset<GameObject>("Assets/Resources/prefabs/VRKanojo_CameraRig.prefab");
        var src = (RectTransform)rig.transform.Find("VRKanojo_Canvas");
        t.panel = new GameObject("MainTutorial CameraRig").transform;
        t.panel.position = InitialPosition;
        var canvas = CanvasAt(t.panel, t.eye, src.name);
        var root = (RectTransform)canvas.transform;
        root.sizeDelta = src.sizeDelta;
        root.SetLocalPositionAndRotation(src.localPosition, src.localRotation);
        root.localScale = src.localScale;
        t.advice = Copy(src.Find("Advice Root"), root, font);
        t.timer = Copy(src.Find("Timer Root"), root, font);
        t.advice.localScale = t.timer.localScale = Vector3.one * 50;
        foreach (var c in t.advice.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (var rb in t.advice.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
        t.caption = t.advice.Find("Image/AdvicetText").GetComponent<Label>();
        t.bar = t.timer.GetComponentInChildren<UIWidgets.Progressbar>(true);
        t.advice.gameObject.SetActive(false);
        t.timer.gameObject.SetActive(false);

        t.choice = new GameObject("YesNo Root").transform;
        t.choice.SetParent(root, false);
        var models = new GameObject("Root").transform;
        models.SetParent(t.choice, false);
        var original = src.Find("YesNo Root/Root");
        models.localScale = original.localScale;
        var image = Copy(original.Find("Image"), models, font);
        t.question = image.Find("SelectText").GetComponent<Label>();
        t.questionAnimation = image.GetComponent<Animator>();
        t.icons = LessonIconsBuilder.Attach(models);
        foreach (var icon in new[] { t.icons.affirmative, t.icons.negative })
        {
            var model = icon.model.transform;
            model.parent.localPosition = Vector3.zero;
            model.parent.localScale = Vector3.one;
            model.localPosition = original.Find(model.name).localPosition;
        }
        t.choice.gameObject.SetActive(false);
        if (!t.bar || !t.bar.FullBar || !t.bar.BarMask || !t.questionAnimation ||
            !image.GetComponent<Image>().sprite || !t.advice.Find("Image").GetComponent<Image>().sprite)
            throw new BuildFailedException("Incomplete original MainTutorial UI");

        var fader = CanvasAt(t.eye.transform, t.eye, "ADV Fader");
        fader.sortingOrder = 32767;
        fader.transform.localPosition = Vector3.forward * Mathf.Max(t.eye.nearClipPlane * 1.5f, .08f);
        t.curtain = new GameObject("FadePanel", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        t.curtain.transform.SetParent(fader.transform, false);
        t.curtain.rectTransform.sizeDelta = new Vector2(2, 2);
        t.curtain.raycastTarget = false;
    }

    static void BuildClock(WindowsTutorial t, Transform parent)
    {
        var source = Asset<GameObject>(Data + "adv/00/eventicon/TimeIconRoot.prefab");
        t.distanceScale = new SerializedObject(source.GetComponent<DistansScale>()).FindProperty("baseScale").vector3Value;
        t.clock = Copy(source.transform, parent, null);
        t.clockRoot = t.clock.Find("TimeIconMain").GetComponent<Animator>();
        t.clockFace = t.clockRoot.transform.Find("TimeIcon").GetComponent<Animator>();
        t.hitBox = t.clockFace.GetComponent<BoxCollider>();
        // Match the actual Count state speed and the original EndCount event.
        var controller = (UnityEditor.Animations.AnimatorController)t.clockFace.runtimeAnimatorController;
        var count = controller.layers[0].stateMachine.states.Single(s => s.state.name == "Count").state;
        var clip = (AnimationClip)count.motion;
        t.dwell = AnimationUtility.GetAnimationEvents(clip).Single(e => e.functionName == "EndCount").time / count.speed;
        if (t.dwell <= 0 || !t.hitBox || !t.clockRoot.runtimeAnimatorController)
            throw new BuildFailedException("Missing MainTutorial gaze animation");
        t.clock.gameObject.SetActive(false);
    }
}
