using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Label = UnityEngine.UI.Text;

// Only the glasses drawer is interactive. The lesson outfit stays intact.
public static class WindowsDressBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";
    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new BuildFailedException("PC_DRESS missing " + path);
        return asset;
    }

    public static WindowsDress Attach(LessonPlayer player, Font font)
    {
        var roots = player.gameObject.scene.GetRootGameObjects();
        var source = roots.Single(x => x.name == "Tans_Set");
        var map = player.seat.root;
        var fixedChest = map.Find("props/tansuset/f_chest_00");
        if (!fixedChest) throw new BuildFailedException("PC_DRESS missing fixed Map00 chest");
        fixedChest.gameObject.SetActive(false);
        player.enabled = false;
        player.panel.gameObject.SetActive(false);
        foreach (var book in player.books.bindings) book.root.SetActive(false);
        player.body.SetActive(true);
        var room = player.gameObject.AddComponent<WindowsDress>();
        room.player = player;
        // DressRoom.Start's optional female anchor. Use a standing edit_F motion
        // so the frames and the drawer can both be seen from one viewpoint.
        room.pose = Load<AnimationClip>("Assets/Bundles/AnimationClip/tachi_pose_00.anim");
        player.body.transform.SetPositionAndRotation(new Vector3(-2.404f,.006f,-1.114f), Quaternion.Euler(0,142,0));
        room.pose.SampleAnimation(player.body,0);
        var camera = roots.Single(x => x.name == "DressRoom").transform.Find("InitPos/(CameraPos)");
        if (!camera) throw new BuildFailedException("PC_DRESS missing camera anchor");
        var eyePosition = camera.position + new Vector3(.73f,.27f,-.42f);
        player.transform.SetPositionAndRotation(eyePosition, Quaternion.Euler(7,-61,0));

        // Keep the authored seven-bone skinned dresser and strip legacy UI,
        // controllers, mannequin and unrelated inventory from this scene copy.
        source.SetActive(false);
        var cabinet = Object.Instantiate(source);
        cabinet.name = "Tans_Set (glasses)";
        var keep = new HashSet<string> { "P_tansu", "P_tansu_hikidai", "tans_J_core",
            "t_L", "t_R", "t_00", "t_01", "t_02", "t_03",
            "tans_J_L", "tans_J_R", "tans_J_00", "tans_J_01", "tans_J_02", "tans_J_03" };
        foreach (var node in cabinet.GetComponentsInChildren<Transform>(true).Reverse())
            if (node != cabinet.transform && !keep.Contains(node.name)) Object.DestroyImmediate(node.gameObject);
        foreach (var script in cabinet.GetComponentsInChildren<MonoBehaviour>(true))
            if (script) Object.DestroyImmediate(script);
        room.drawer = cabinet.transform.Find("tans_J_core/t_L");
        var tray = room.drawer.Find("tans_J_L");
        var drawers = cabinet.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if (!drawers || !drawers.sharedMesh || !drawers.bones.Contains(tray) || drawers.bones.Any(t => !t))
            throw new BuildFailedException("PC_DRESS incomplete drawer skin");
        drawers.updateWhenOffscreen = true;
        var socket = player.head.GetComponentsInChildren<Transform>(true).Single(t => t.name == "N_Megane");
        var list = Load<TextAsset>(Data + "list/characustom/00/ca_f_megane_00.txt");
        var rows = list.text.Split('\n').Select(s => s.Trim().Split('\t')).Where(r => r.Length >= 29).ToArray();
        if (rows.Length != 4) throw new BuildFailedException("PC_DRESS unexpected glasses table");
        room.frames = new GameObject[4];
        room.samples = new GameObject[4];
        room.boxes = new BoxCollider[4];
        for (int i = 0; i < rows.Length; ++i)
        {
            var row = rows[i];
            if (row[0] != (352000+i).ToString() || row[7] != "AP_Megane" || row[27] != tray.name)
                throw new BuildFailedException("PC_DRESS wrong accessory socket " + row[0]);
            var file = row[5] + ".prefab";
            var pair = Object.Instantiate(Load<GameObject>(Data+"prefabs/chara/accessory/ca_megane_00/"+file),socket,false);
            pair.SetActive(false);
            foreach (var script in pair.GetComponentsInChildren<MonoBehaviour>(true))
                if (script) Object.DestroyImmediate(script);
            foreach (var collider in pair.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
            foreach (var rb in pair.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
            var sample = Object.Instantiate(Load<GameObject>(Data+"prefabs/dressbox/00/"+file),tray,false);
            var box = sample.GetComponentsInChildren<BoxCollider>(true).Single(x => x.name == row[0]);
            box.enabled = false; // Test the original local bounds without simulating the old hand rig.
            box.transform.Find("check").gameObject.SetActive(false);
            if (!pair.GetComponentInChildren<MeshRenderer>(true) || !box.GetComponent<MeshRenderer>())
                throw new BuildFailedException("PC_DRESS missing glasses geometry " + row[0]);
            room.frames[i] = pair;
            room.samples[i] = sample;
            room.boxes[i] = box;
        }
        cabinet.SetActive(true);
        room.audioOut = player.gameObject.AddComponent<AudioSource>();
        room.audioOut.playOnAwake = false;
        room.audioOut.spatialBlend = 0;
        BuildControls(room,font);
        Debug.Log($"PC_DRESS ready drawer={room.drawer.position:F3} head={player.head.position:F3} frames=4 pose={room.pose.name}");
        return room;
    }

    static void BuildControls(WindowsDress room, Font font)
    {
        var root = new GameObject("眼镜抽屉", typeof(RectTransform),typeof(Canvas));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = room.player.eye;
        var panel = (RectTransform)root.transform;
        panel.sizeDelta = new Vector2(1040,162);
        panel.localScale = Vector3.one * .00068f;
        // Keep the open drawer handle above the controls in the starting view.
        panel.SetPositionAndRotation(room.transform.TransformPoint(new Vector3(0,-.375f,.79f)),
            room.transform.rotation * Quaternion.Euler(25,0,0));
        var bg = root.AddComponent<Image>();
        bg.color = new Color(.035f,.075f,.12f,.94f);
        bg.raycastTarget = false;

        Label Caption(Transform parent, string title, float x, float y, float width, int size)
        {
            var t = new GameObject(title, typeof(RectTransform), typeof(Label)).GetComponent<Label>();
            t.rectTransform.SetParent(parent,false);
            t.rectTransform.anchoredPosition = new Vector2(x,y);
            t.rectTransform.sizeDelta = new Vector2(width,60);
            t.font = font;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.raycastTarget = false;
            t.text = title;
            return t;
        }
        room.status = Caption(panel,"眼镜抽屉", -274,43,450,30);
        room.status.alignment = TextAnchor.MiddleLeft;
        var hint = Caption(panel,"左右键选择　空格确认　也可直接点选",218,43,548,25);
        hint.alignment = TextAnchor.MiddleRight;
        hint.color = new Color(.78f,.86f,.94f);
        string[] names = {"打开抽屉","红框","黑框","金属框","低位金属框","放回","完成"};
        int[] widths = {166,103,103,130,198,110,118};
        float left = -500;
        room.buttons = new Image[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            var button = new GameObject(names[i],typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            button.rectTransform.SetParent(panel,false);
            button.rectTransform.sizeDelta = new Vector2(widths[i],73);
            button.rectTransform.anchoredPosition = new Vector2(left + widths[i]*.5f,-27);
            button.raycastTarget = false;
            left += widths[i]+12;
            var label = Caption(button.transform,names[i],0,0,widths[i],30);
            if (i == 0) room.drawerText = label;
            room.buttons[i] = button;
        }
    }
}
