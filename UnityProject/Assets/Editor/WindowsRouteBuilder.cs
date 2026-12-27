using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using I2.Loc;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Runs on a restored copy of Route or InteractiveRoute. The two original
// canvases, inactive highlight sprites and return button remain in place.
public static class WindowsRouteBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";

    static T Read<T>(string path) where T : Object
    {
        T item = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!item) throw new BuildFailedException("Missing route asset " + path);
        return item;
    }

    static Dictionary<string, string> Texts()
    {
        string csv = Read<TextAsset>("Assets/Resources/Localization.txt").text;
        var rows = LocalizationReader.ReadCSV(csv.Replace("\r\n", "\n").Replace('\r', '\n'));
        int column = Array.IndexOf(rows[0], "Chinese (Simplified)");
        if (column < 0) throw new BuildFailedException("Route language is unavailable");
        var result = new Dictionary<string, string>();
        foreach (var row in rows)
            if (row.Length > column && row[column].Length > 0) result[row[0]] = row[column];
        return result;
    }

    public static WindowsRoute Attach(Camera eye, Font font)
    {
        var scene = eye.gameObject.scene;
        var roots = scene.GetRootGameObjects();
        bool interactive = scene.name.Contains("InteractiveRoute") ||
            roots.Any(r => r.name == "InteractiveRouteScene");
        var canvases = roots.SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).ToArray();
        var foreground = canvases.Single(c => c.name == "Route Canvas");
        var background = canvases.Single(c => c.name == "Background Canvas");
        foreground.worldCamera = background.worldCamera = eye;
        var strings = Texts();
        var heading = background.GetComponentInChildren<Text>(true);
        heading.font = font;
        heading.text = strings[interactive ? "おさわりセレクト" : "シーンセレクト"];
        var back = foreground.GetComponentsInChildren<Button>(true)
            .Single(b => b.name == "Button GoToTitle");
        back.onClick = new Button.ButtonClickedEvent();
        back.interactable = true;
        var backLabel = back.GetComponentInChildren<Text>(true);
        backLabel.font = font;
        backLabel.text = strings["タイトルへ"];

        string list = interactive ? "vk_interactivelist_00_000" : "vk_storylist_00_000";
        string table = Read<TextAsset>(Data + "list/vrkanojo/vk/00/" + list + ".txt").text;
        var lines = table.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var menu = foreground.gameObject.AddComponent<WindowsRoute>();
        menu.choices = new Button[lines.Length + 1];
        menu.routes = new string[menu.choices.Length];
        menu.captions = new string[menu.choices.Length];

        menu.choices[0] = back;
        menu.routes[0] = "Title";
        menu.captions[0] = backLabel.text;

        // RouteButton and the existing back button use the same 420x80
        // graphic, highlight, anchors and color transition. Read geometry
        // from the exported prefab, keeping its legacy scripts out of play.
        string prefab = interactive ? "InteractiveRouteButton" : "RouteButton";
        var template = Read<GameObject>("Assets/GameObject/" + prefab + ".prefab");
        var textRect = (RectTransform)template.transform.Find("Text");
        var invariant = CultureInfo.InvariantCulture;
        var keys = new HashSet<string>();
        for (int i = 1; i <= lines.Length; i++)
        {
            string[] cells = lines[i - 1].Split('\t');
            if (cells.Length != 7 || !keys.Add(cells[0]) ||
                cells[2] != (interactive ? "vk_interactive_00_000" : "vk_adv_00_000"))
                throw new BuildFailedException($"Unexpected row {i} in {list}");
            var node = Object.Instantiate(back, foreground.transform, false);
            node.name = cells[0];
            node.interactable = true;
            var rect = (RectTransform)node.transform;
            rect.localScale = new Vector3(1, 3, 1);
            rect.anchoredPosition3D = new Vector3(float.Parse(cells[5], invariant),
                                                float.Parse(cells[6], invariant), 0);
            var text = node.GetComponentInChildren<Text>(true);
            var label = text.rectTransform;
            label.anchorMin = textRect.anchorMin;
            label.anchorMax = textRect.anchorMax;
            label.pivot = textRect.pivot;
            label.sizeDelta = textRect.sizeDelta;
            label.anchoredPosition3D = textRect.anchoredPosition3D;
            label.localScale = textRect.localScale;
            text.lineSpacing = .8f;
            text.text = strings[cells[4]];
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 30;
            text.resizeTextMaxSize = 50;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            menu.choices[i] = node;
            menu.routes[i] = (interactive ? "Interactive:" : "VK_Adv:") + cells[3];
            menu.captions[i] = strings[cells[4]];
        }

        var room = foreground.gameObject.AddComponent<AudioSource>();
        room.clip = Read<AudioClip>(Data + "sound/data/env/env_release.ogg");
        room.spatialBlend = 0;
        room.volume = .5f;
        room.loop = room.playOnAwake = true;
        UnityEngine.Debug.Log($"WINDOWS_ROUTE_BUILT list={list} entries={lines.Length}");
        return menu;
    }
}
