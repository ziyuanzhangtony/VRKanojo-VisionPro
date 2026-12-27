using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class WindowsPhotoRoomBuilder
{
    // PhotoRoom/InitPos/(CameraPos), identity rotation.
    public static Vector3 InitialPosition => new Vector3(.577f, 1.12f, -.067f);

    static T Asset<T>(string path) where T : Object
    {
        T value = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!value) throw new BuildFailedException("Missing PhotoRoom asset " + path);
        return value;
    }

    public static WindowsPhotoRoom Attach(Camera eye, Font font)
    {
        var roots = eye.gameObject.scene.GetRootGameObjects();
        var owner = roots.Single(o => o.name == "PhotoRoom");
        if (owner.transform.Find("InitPos/(CameraPos)").position != InitialPosition)
            throw new BuildFailedException("PhotoRoom camera position changed");
        var room = owner.AddComponent<WindowsPhotoRoom>();
        room.eye = eye;
        room.shader = Asset<Shader>("Assets/Shader/VisionRoom.shader");
        var pad = roots.Single(o => o.name == "Pad");
        room.pad = pad.GetComponentsInChildren<MeshRenderer>(true);
        var canvas = pad.transform.Find("PadRoot/PadControlCanvas");
        foreach (var c in pad.GetComponentsInChildren<Canvas>(true)) c.worldCamera = eye;
        room.previous = canvas.Find("GoToPrev").GetComponent<Button>();
        room.next = canvas.Find("GoToNext").GetComponent<Button>();
        room.previous.onClick = new Button.ButtonClickedEvent();
        room.next.onClick = new Button.ButtonClickedEvent();
        room.photos = new RawImage[8];
        // PhotoSP's original UnityEngine.UI DLL no longer exists. Each authored
        // InitPos is already the exact 1200 x 1920 RectTransform of PhotoSP.
        for (int i = 0; i < room.photos.Length; i++)
        {
            var slot = (RectTransform)canvas.Find($"InitPos ({i})");
            if (slot.sizeDelta != new Vector2(1200,1920))
                throw new BuildFailedException("Unexpected PhotoSP dimensions");
            slot.SetParent(canvas.Find("root"), true);
            var image = slot.gameObject.AddComponent<RawImage>();
            var button = slot.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            room.photos[i] = image;
            slot.gameObject.SetActive(false);
        }

        var source = Asset<GameObject>("Assets/GameObject/SelectPhotoTex.prefab");
        var print = Object.Instantiate(source, roots.Single(o => o.name == "SelectedPhoto").transform, false);
        print.transform.localPosition = new Vector3(0, .15f, .2f);
        foreach (var script in print.GetComponentsInChildren<MonoBehaviour>(true))
            if (script) Object.DestroyImmediate(script);
        foreach (var child in print.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);
        room.selected = print.GetComponent<MeshRenderer>();
        print.SetActive(false);

        // The original exit lived on the OVRInspector. Keep it beside the pad
        // controls using the original localized title command.
        var exit = new GameObject("ModeEndButton", typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = (RectTransform)exit.transform;
        rect.SetParent(canvas, false);
        rect.localPosition = new Vector3(-26, 0, -.3f);
        rect.localRotation = room.photos[0].transform.localRotation;
        rect.localScale = Vector3.one * .05f;
        rect.sizeDelta = new Vector2(340, 100);
        var background = exit.GetComponent<Image>();
        background.sprite = Asset<Sprite>("Assets/Sprite/tooltipblue.asset");
        background.color = new Color(0, .556f, .831f, 1);
        room.back = exit.GetComponent<Button>();
        room.back.targetGraphic = background;
        var text = new GameObject("Title", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(rect, false);
        text.rectTransform.sizeDelta = rect.sizeDelta;
        text.font = font;
        text.fontSize = 48;
        text.text = LessonScriptBuilder.Translations()["タイトルへ"];
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        room.ambience = owner.AddComponent<AudioSource>();
        room.ambience.playOnAwake = false;
        room.ambience.loop = true;
        room.ambience.clip = Asset<AudioClip>("Assets/Bundles/assetbundle/sound/data/env/env_release.ogg");
        return room;
    }
}
