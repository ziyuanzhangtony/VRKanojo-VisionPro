using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using I2.Loc;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Label = UnityEngine.UI.Text;

public static class WindowsPrologueBuilder
{
    const string Base = "Assets/Bundles/assetbundle/";
    const string Script = "vk_adv_00_000_100";

    static T Load<T>(string path) where T : UnityEngine.Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new BuildFailedException("Missing PC prologue asset: " + path);
        return asset;
    }

    public static WindowsPrologue Attach(LessonPlayer player, Font font)
    {
        player.enabled = false;
        player.body.SetActive(false);
        player.icons.Hide();
        var p = player.gameObject.AddComponent<WindowsPrologue>();
        p.enabled = false;
        p.lesson = player;
        p.dialogue = player.gameObject.AddComponent<AudioSource>();
        p.ambience = player.gameObject.AddComponent<AudioSource>();
        p.dialogue.playOnAwake = p.ambience.playOnAwake = false;
        p.ambience.loop = true;
        p.ambience.volume = .8f;
        Compile(p);
        BuildOverlay(p, font);
        UnityEngine.Debug.Log($"PC_PROLOGUE_BUILD script={Script} voices={p.speech.Length} " +
            $"captions={p.captions.Length} duration={p.fadeOutAt + p.fadeOutTime:F2} next={p.nextFile}");
        return p;
    }

    static Dictionary<string, string> Translations()
    {
        string csv = Load<TextAsset>("Assets/Resources/Localization.txt").text;
        var rows = LocalizationReader.ReadCSV(csv.Replace("\r\n", "\n").Replace('\r', '\n'));
        int column = Array.IndexOf(rows[0], "Chinese (Simplified)");
        if (column < 0) throw new BuildFailedException("Missing Chinese (Simplified) translation column");
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in rows)
            if (row.Length > column && row[column].Length > 0) result[row[0]] = row[column];
        return result;
    }

    static float Seconds(string value) => float.Parse(value, CultureInfo.InvariantCulture);

    static float FadeTime(List<string> row)
    {
        var duration = row.FirstOrDefault(s => s != null && s.StartsWith("duration=", StringComparison.Ordinal));
        return duration == null ? .5f : Seconds(duration.Substring("duration=".Length));
    }

    // Only compile the title's off-screen narration. The caller owns @next.
    // Map, camera and initial pose have already been set up by LessonBuilder.
    static void Compile(WindowsPrologue p)
    {
        var commands = Load<ExcelData>(Base + "command/00/" + Script + ".asset");
        var translations = Translations();
        var lines = new List<WindowsPrologue.Speech>();
        var captions = new List<LessonScript.Cue>();
        var boundaries = new List<float>();
        float time = 0;
        string skipTag = null;
        bool inSkipArea = false, reachedTag = false;
        foreach (var command in commands.list)
        {
            var row = command.list;
            if (row.Count == 0 || string.IsNullOrEmpty(row[0])) continue;
            switch (row[0])
            {
                case "@wait":
                    time += Seconds(row[1]);
                    if (inSkipArea) boundaries.Add(time);
                    break;
                case "@env":
                    p.ambienceAt = time;
                    p.ambience.clip = Load<AudioClip>(Base + "sound/data/env/" + row[2] + ".ogg");
                    break;
                case "@fade in":
                    p.fadeInAt = time;
                    p.fadeInTime = FadeTime(row);
                    time += p.fadeInTime;
                    break;
                case "@SkipArea":
                    inSkipArea = row[1] == "start";
                    if (inSkipArea) { p.skipFrom = time; skipTag = row[2]; }
                    break;
                case "@tag":
                    if (inSkipArea && row[1] == skipTag) reachedTag = true;
                    break;
                case "@voice":
                    lines.Add(new WindowsPrologue.Speech {
                        at = time,
                        clip = Load<AudioClip>(Base + "sound/data/pcm/vk/00/000/100/" + row[1] + ".ogg")
                    });
                    break;
                case "@voice add":
                    // The Windows CSV omits the musical note on the tea line.
                    if (!translations.TryGetValue(row[2], out string text) &&
                        !translations.TryGetValue(row[2].TrimEnd('♪'), out text))
                        throw new BuildFailedException("Missing prologue translation: " + row[2]);
                    float start = time + Seconds(row[1]);
                    captions.Add(new LessonScript.Cue { start = start, end = start + Seconds(row[4]), text = text });
                    break;
                case "@fade out":
                    p.fadeOutAt = time;
                    p.fadeOutTime = FadeTime(row);
                    break;
                case "@next":
                    p.nextFile = row[2] + "_" + row[3];
                    break;
            }
        }
        if (!p.ambience.clip || inSkipArea || !reachedTag || boundaries.Count == 0 ||
            !Mathf.Approximately(boundaries.Last(), p.fadeOutAt) || p.nextFile != "vk_adv_00_000_00" ||
            lines.Count != 7 || captions.Count != 10 || p.fadeInTime <= 0 || p.fadeOutTime <= 0)
            throw new BuildFailedException("Unexpected PC prologue structure in " + Script);
        p.speech = lines.ToArray();
        p.captions = captions.ToArray();
        p.waitEnds = boundaries.ToArray();
    }

    static void BuildOverlay(WindowsPrologue p, Font font)
    {
        var rig = Load<GameObject>("Assets/Resources/prefabs/VRKanojo_CameraRig.prefab");
        var original = rig.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == "Text Text");
        var fader = original.parent.parent;
        var root = new GameObject("ADV Fader", typeof(RectTransform), typeof(Canvas));
        root.SetActive(false);
        root.transform.SetParent(p.lesson.eye.transform, false);
        root.transform.SetLocalPositionAndRotation(fader.localPosition, fader.localRotation);
        p.overlay = root.GetComponent<Canvas>();
        p.overlay.renderMode = RenderMode.WorldSpace;
        p.overlay.worldCamera = p.lesson.eye;
        p.overlay.sortingOrder = 32767;
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(2f, 2f);

        var text = new GameObject("Text Text", typeof(RectTransform), typeof(Label));
        text.transform.SetParent(root.transform, false);
        p.subtitle = text.GetComponent<Label>();
        p.subtitle.rectTransform.sizeDelta = original.sizeDelta;
        text.transform.localScale = original.localScale;
        text.transform.localPosition = original.localPosition;
        p.subtitle.raycastTarget = p.subtitle.supportRichText = false;
        p.subtitle.font = font;
        p.subtitle.fontSize = 50;
        p.subtitle.alignment = TextAnchor.UpperLeft;
        p.subtitle.color = Color.white;
        p.subtitle.text = string.Empty;
        // Keep the PC rig's smoothing, per-letter alpha curve and shadows.
        EditorUtility.CopySerialized(original.GetComponent<FollowUI>(), text.AddComponent<FollowUI>());
        p.lettering = text.AddComponent<TypefaceAnimator>();
        EditorUtility.CopySerialized(original.GetComponent<TypefaceAnimator>(), p.lettering);
        p.lettering.onStart = new UnityEngine.Events.UnityEvent();
        p.lettering.onComplete = new UnityEngine.Events.UnityEvent();
        text.AddComponent<Outline>().effectDistance = new Vector2(2, -2);
        text.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);

        var cover = new GameObject("FadePanel", typeof(RectTransform), typeof(RawImage));
        cover.transform.SetParent(root.transform, false);
        p.curtain = cover.GetComponent<RawImage>();
        p.curtain.rectTransform.sizeDelta = new Vector2(2, 2);
        p.curtain.raycastTarget = false;
    }
}
