using System;
using System.Collections.Generic;
using System.Globalization;
using I2.Loc;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class LessonScriptBuilder
{
    const string Clips = "Assets/Bundles/AnimationClip/";
    const string Voices = "Assets/Bundles/assetbundle/sound/data/pcm/vk/00/000/01/";

    static T Load<T>(string path) where T : UnityEngine.Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new BuildFailedException("Missing lesson asset " + path);
        return asset;
    }

    public static Dictionary<string, string> Translations()
    {
        // I2's CSV reader keeps embedded line breaks and quoted commas intact.
        string csv = Load<TextAsset>("Assets/Resources/Localization.txt").text;
        var rows = LocalizationReader.ReadCSV(csv.Replace("\r\n", "\n").Replace('\r', '\n'));
        int column = Array.IndexOf(rows[0], "Chinese (Simplified)");
        if (column < 0) throw new BuildFailedException("Missing Simplified Chinese column in Localization.txt");
        var result = new Dictionary<string, string>();
        foreach (var row in rows)
            if (row.Length > column && row[column].Length > 0) result[row[0]] = row[column];
        return result;
    }

    public static LessonScript[] Read(ExcelData commands)
    {
        var strings = Translations();
        string Translate(string key) => strings.TryGetValue(key, out var text)
            ? text : throw new BuildFailedException("Missing lesson translation for " + key);
        var scripts = new LessonScript[5];
        for (int index = 0; index < scripts.Length; index++)
        {
            int number = index + 14;
            string name = $"vk_00_{number:D3}_";
            int start = commands.list.FindIndex(row => row.list.Count > 2 &&
                row.list[0] == "@play item anime" && row.list[2].StartsWith("anim=" + name, StringComparison.Ordinal));
            string motion;
            if (start >= 0)
                motion = commands[start, 2].Substring("anim=".Length);
            else
            {
                // A closing loop can be declared solely by the animation header.
                int header = commands.list.FindIndex(row => row.list.Count > 1 &&
                    row.list[0] == "///@set anime" && row.list[1].StartsWith(name, StringComparison.Ordinal));
                if (number != 18 || header < 0) throw new BuildFailedException("Missing animation " + name);
                start = header;
                motion = commands[header, 1];
            }

            var script = scripts[index] = new LessonScript
            {
                motion = Load<AnimationClip>(Clips + motion + "_0.anim")
            };
            var gaze = new List<LessonScript.Gaze>();
            var track = Load<TextAsset>("Assets/Bundles/assetbundle/list/vrkanojo/animationlookinfo/00/" + motion + ".txt");
            foreach (string row in track.text.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(row)) continue;
                var fields = row.Trim().Split('\t');
                gaze.Add(new LessonScript.Gaze { time = Seconds(fields[0]) / 30, target = fields[1], mode = int.Parse(fields[3]) });
            }
            script.gaze = gaze.ToArray();
            var cues = new List<LessonScript.Cue>();
            float time = 0f;
            for (int i = start + 1; i < commands.MaxCell; i++)
            {
                string command = commands[i, 0];
                if (command == "@voice end" || command == "@scene change" || command == "@tag" ||
                    command == "@play item anime" || command == "@jump") break;
                switch (command)
                {
                    case "@wait":
                        time += Seconds(commands[i, 1]);
                        break;
                    case "@voice":
                        script.voice = Load<AudioClip>(Voices + commands[i, 1] + ".ogg");
                        script.voiceAt = time;
                        break;
                    case "@voice add":
                        float at = script.voiceAt + Seconds(commands[i, 1]);
                        cues.Add(new LessonScript.Cue {
                            start = at, end = at + Seconds(commands[i, 4]), text = Translate(commands[i, 2])
                        });
                        break;
                    case "@se" when commands[i, 2] == "se00_002_02":
                        string delay = commands[i, 3];
                        script.chairAt = time + (delay.StartsWith("delay=") ? Seconds(delay.Substring(6)) : 0f);
                        break;
                    case "@select" when commands[i, 1] == "2":
                        script.selectAt = time;
                        script.question = Translate(commands[i, 2]);
                        // The answer loop keeps the preceding spoken question in view.
                        var previous = scripts[index - 1].cues;
                        cues.Add(new LessonScript.Cue {
                            start = time, end = float.MaxValue, text = previous[previous.Length - 1].text
                        });
                        break;
                }
            }
            if (!script.voice || time <= 0f || (number == 15 && script.selectAt == float.MaxValue))
                throw new BuildFailedException("Incomplete lesson commands for " + motion);
            script.duration = time;
            script.cues = cues.ToArray();
        }
        return scripts;
    }

    static float Seconds(string value) => float.Parse(value, CultureInfo.InvariantCulture);
}
