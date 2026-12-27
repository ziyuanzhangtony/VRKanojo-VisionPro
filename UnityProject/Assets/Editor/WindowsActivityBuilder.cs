using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class WindowsActivityBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";
    static T Asset<T>(string path) where T : Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException("Missing activity asset " + path);

    public static WindowsActivity Attach(LessonPlayer player, Font font)
    {
        var scene = player.gameObject.scene;
        if (scene.name != "CharaViewer" && scene.name != "TrueLesson")
            throw new BuildFailedException("Unexpected activity scene " + scene.name);
        player.enabled = false;
        var serialized = new SerializedObject(player);
        var other = serialized.FindProperty("hClips");
        if (other != null) { other.arraySize = 0; serialized.ApplyModifiedPropertiesWithoutUndo(); }
        var a = player.gameObject.AddComponent<WindowsActivity>();
        a.player = player;
        a.font = font;
        a.viewer = scene.name == "CharaViewer";
        a.room = Audio(player.gameObject, .15f);
        a.room.clip = player.ambient;
        a.room.loop = true;
        a.effects = Audio(player.gameObject, .6f);
        var roots = scene.GetRootGameObjects();
        var body = player.body;
        body.SetActive(true);
        player.icons.Hide();
        player.books.Sample(0, 0);
        player.scripts = Array.Empty<LessonScript>();
        var init = roots.Single(o => o.name == (a.viewer ? "CharaViewerScene" : "TrueLessonScene")).transform.Find("InitPos");
        var pos = init.Cast<Transform>().Single(t => t.name.Trim(' ', '\'') == "(FemalePos)");
        var camera = init.Find("(CameraPos)");
        player.transform.SetPositionAndRotation(camera.position, camera.rotation);
        player.panel.SetPositionAndRotation(camera.position, camera.rotation);
        body.transform.SetPositionAndRotation(pos.position, a.viewer ? Quaternion.Euler(0, 180, 0) : pos.rotation);
        {
            // LessonBuilder has already sampled a seated clip. Restore the
            // original bind transforms before playing the sparse edit_F poses.
            var prefab = Asset<GameObject>(Data + "prefabs/chara/female/cf_base/p_cf_body_00.prefab");
            foreach (var src in prefab.GetComponentsInChildren<Transform>(true))
            {
                if (src == prefab.transform) continue;
                string path = AnimationUtility.CalculateTransformPath(src, prefab.transform);
                var bone = body.transform.Find(path);
                if (!bone) continue;
                bone.SetLocalPositionAndRotation(src.localPosition, src.localRotation);
                bone.localScale = src.localScale;
            }
            WindowsRig.Apply(body);
        }
        if (a.viewer)
        {
            // The extracted bundle has named skeleton paths. The duplicate
            // edit_F in the scene dump contains unresolved path_0x hashes.
            var ctrl = Asset<UnityEditor.Animations.AnimatorController>(
                Data + "prefabs/custom/female/animator_f/edit_F.controller");
            var states = ctrl.layers[0].stateMachine.states;
            var poses = new[] { "tachi_pose_00", "tachi_pose_03", "tachi_pose_06" }
                .Select(id => states.Single(s => s.state.name == id).state).ToArray();
            a.poses = poses.Select(s => (AnimationClip)s.motion).ToArray();
            a.speed = poses.Select(s => s.speed).ToArray();
            if (a.poses.Any(c => !c || c.length <= 0 || !AnimationUtility.GetCurveBindings(c)
                .Any(b => b.path.EndsWith("/cf_J_Head", StringComparison.Ordinal))))
                throw new BuildFailedException("Missing bound edit_F standing poses");
        }
        else
        {
            // The PC menu has a single waiting loop. Page changes replace
            // the entry on the tablet, not the actor's animation.
            a.poses = new[] { Asset<AnimationClip>("Assets/Bundles/AnimationClip/vl_00_000_00.anim") };
            a.speed = new[] { 1f };
            var texts = LessonScriptBuilder.Translations();
            a.titles = new string[9];
            a.categories = new int[9];
            a.actions = new int[9];
            a.lockSprite = Asset<Sprite>("Assets/Bundles/Sprite/lock.asset");
            for (int i = 0; i < 9; i++)
            {
                string folder = i < 7 ? "00" : "01";
                var file = Asset<TextAsset>(Data + $"list/vrkanojo/lesson/{folder}/lesson_{i:D3}.txt");
                var row = file.text.TrimStart('\uFEFF').Split('\t');
                a.titles[i] = texts[row[0]];
                a.categories[i] = int.Parse(row[1]);
                a.actions[i] = int.Parse(row[2]);
                if (a.categories[i] < 0 || a.categories[i] > 3)
                    throw new BuildFailedException("Unknown PC category " + file.name);
            }
            var tablet = roots.Single(o => o.name == "VRLookIcon").transform.Find("HandPad");
            PrepareTablet(a, tablet);
        }
        a.skeleton = body.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("cf_J_", StringComparison.Ordinal) && !t.IsChildOf(player.head)).ToArray();
        return a;
    }

    static AudioSource Audio(GameObject owner, float volume)
    {
        var source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = volume;
        return source;
    }

    static void PrepareTablet(WindowsActivity a, Transform source)
    {
        var pad = Object.Instantiate(source, a.player.panel, true);
        pad.name = source.name;
        pad.gameObject.SetActive(false);
        foreach (var b in pad.GetComponentsInChildren<MonoBehaviour>(true).Reverse())
            if (b && b.GetType().Assembly != typeof(Graphic).Assembly) Object.DestroyImmediate(b);
        foreach (var child in pad.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);
        foreach (var collider in pad.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
        foreach (var rb in pad.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
        pad.Find("pad_image").gameObject.SetActive(false);
        pad.Find("pad_glass").gameObject.SetActive(false);
        var screen = pad.Find("PadCanvas");
        a.canvas = screen.GetComponent<Canvas>();
        a.canvas.enabled = true;
        a.canvas.worldCamera = a.player.eye;
        var page = screen.Find("Buttons/Page");
        a.counter = page.Find("countText").GetComponent<Text>();
        a.counter.transform.SetParent(screen, false);
        a.counter.gameObject.SetActive(true);
        a.daySwitch = screen.Find("Item/Switch DayNight").gameObject;
        a.daySwitch.transform.SetParent(screen, false);
        a.daySwitch.SetActive(true);
        a.previous = page.Find("Button Prev/GoToPrev").GetComponent<Button>();
        a.next = page.Find("Button Next/GoToNext").GetComponent<Button>();
        foreach (var button in new[] { a.previous, a.next })
        {
            button.onClick = new Button.ButtonClickedEvent();
            button.transform.SetParent(screen, false);
            button.gameObject.SetActive(true);
        }
        screen.Find("Buttons").gameObject.SetActive(false);
        screen.Find("Item").gameObject.SetActive(false);
        pad.gameObject.SetActive(true);
    }
}
