using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Cue = WindowsEnding.Cue;
using Op = WindowsEnding.Op;

public static class WindowsEndingBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";
    static float Number(string value) => float.Parse(value, CultureInfo.InvariantCulture);
    static Vector3 Vector(string value)
    {
        var numbers = value.Substring(value.IndexOf('=') + 1).Split(',');
        return new Vector3(Number(numbers[0]), Number(numbers[1]), Number(numbers[2]));
    }

    // Call after WindowsBuild removes the legacy controllers from the scene copy.
    public static WindowsEnding Attach(Camera eye, Font font)
    {
        var roots = eye.gameObject.scene.GetRootGameObjects();
        var canvas = roots.Single(r => r.name == "Ending Text Canvas").GetComponent<Canvas>();
        var art = roots.Single(r => r.name == "Ending Canvas");
        if (art.GetComponentsInChildren<Text>(true).Length != 0)
            throw new BuildFailedException("Unexpected text in Ending artwork canvas");
        Object.DestroyImmediate(art);
        canvas.worldCamera = eye;
        canvas.gameObject.SetActive(true);
        var mask = canvas.GetComponentInChildren<Mask>(true);
        if (!mask || !mask.GetComponent<Image>() || !mask.GetComponent<Image>().sprite)
            throw new BuildFailedException("Missing original Ending credits panel");
        var credits = canvas.gameObject.AddComponent<WindowsEnding>();
        var labels = mask.GetComponentsInChildren<Text>(true);
        credits.slots = Enumerable.Range(0, 8).Select(i => labels.Single(l => l.name == "Text" + i)).ToArray();
        var face = AssetDatabase.LoadAssetAtPath<Font>("Assets/Font/mplus-1c-heavy.ttf");
        foreach (var label in credits.slots)
        {
            label.font = face ? face : font;
            label.text = string.Empty;
        }

        var table = AssetDatabase.LoadAssetAtPath<ExcelData>(Data + "command/00/Ending_00.asset");
        if (!table) throw new BuildFailedException("Missing Ending_00");
        var cues = new List<Cue>();
        int cameras = 0, images = 0;
        for (int i = 0; i < table.MaxCell; ++i)
        {
            var tag = table[i, 0];
            var arg = table[i, 1];
            if (string.IsNullOrWhiteSpace(tag)) continue;
            switch (tag)
            {
                case "@tag": case "@ending init": break;
                case "@cam pos":
                    eye.transform.parent.SetPositionAndRotation(Vector(arg), Quaternion.Euler(Vector(table[i, 2])));
                    ++cameras;
                    break;
                // Image changes run concurrently in the original command controller.
                case "@ending image": ++images; break;
                case "@ending text": cues.Add(new Cue { op = Op.Text, text = arg }); break;
                case "@wait": cues.Add(new Cue { op = Op.Wait, seconds = Number(arg) }); break;
                case "@fade in": case "@fade out":
                    if (!string.IsNullOrEmpty(arg)) throw new BuildFailedException("Unexpected fade in Ending_00");
                    cues.Add(new Cue { op = tag == "@fade in" ? Op.FadeIn : Op.FadeOut, seconds = .5f });
                    break;
                case "@ending end": cues.Add(new Cue { op = Op.End }); break;
                default: throw new BuildFailedException("Unknown Ending_00 row " + i + ": " + tag);
            }
        }
        if (cameras != 1 || images != 7 || cues.Count(c => c.op == Op.Text) != 15 ||
            cues.Where(c => c.op == Op.Wait).Sum(c => c.seconds) != 73 || cues.Last().op != Op.End)
            throw new BuildFailedException("Unexpected PC 1.07 Ending_00 timeline");
        credits.cues = cues.ToArray();

        credits.bgm = canvas.gameObject.AddComponent<AudioSource>();
        credits.bgm.playOnAwake = false;
        credits.bgm.loop = true;
        credits.bgm.spatialBlend = 0;
        credits.bgm.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Data + "sound/data/bgm/01_title.ogg");
        if (!credits.bgm.clip) throw new BuildFailedException("Missing EndingScene 01_title music");

        var overlay = new GameObject("Ending fade", typeof(RectTransform), typeof(Canvas));
        var layer = overlay.GetComponent<Canvas>();
        layer.renderMode = RenderMode.WorldSpace;
        layer.worldCamera = eye;
        layer.sortingOrder = 32767;
        overlay.transform.SetParent(eye.transform, false);
        overlay.transform.localPosition = Vector3.forward * Mathf.Max(.08f, eye.nearClipPlane * 1.5f);
        credits.white = overlay.AddComponent<RawImage>();
        credits.white.raycastTarget = false;
        credits.white.rectTransform.sizeDelta = new Vector2(2, 2);
        Debug.Log("PC_ENDING original credits panel, 15 text cues, 73 s waits, artwork excluded");
        return credits;
    }
}
