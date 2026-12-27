using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Prop = WindowsReading.Prop;
using Focus = WindowsArrival.Focus;

public static class WindowsReadingBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";
    const string Motion = "Assets/Bundles/AnimationClip/";
    static T Load<T>(string path) where T : UnityEngine.Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException("Missing reading asset " + path);
    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    static Vector3 Vec(string value)
    {
        var v = value.Substring(value.IndexOf('=') + 1).Split(',');
        return new Vector3(F(v[0]), F(v[1]), F(v[2]));
    }

    static AudioSource Source(GameObject owner, float spatial, float volume)
    {
        var src = owner.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = spatial;
        src.volume = volume;
        src.rolloffMode = AudioRolloffMode.Linear;
        src.maxDistance = 12;
        return src;
    }

    public static WindowsReading Attach(LessonPlayer player, Font font)
    {
        var r = player.gameObject.AddComponent<WindowsReading>();
        r.enabled = false;
        r.player = player;
        r.ui = player.GetComponent<WindowsPrologue>();
        if (!r.ui || !player.GetComponent<WindowsArrival>())
            throw new BuildFailedException("Reading requires the assembled ADV subtitle and prop rigs");
        r.ui.subtitle.font = font;
        r.voice = Source(player.head.gameObject, .7f, 1);
        r.room = Source(player.gameObject, 0, .15f);
        r.room.loop = true;
        var nodes = player.gameObject.scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToList();
        Transform Node(string name) => nodes.FirstOrDefault(t => t.name == name)
            ?? throw new BuildFailedException("Missing original ADV target " + name);
        var body = player.body.GetComponentsInChildren<Transform>(true);
        r.skeleton = body.Where(t => t.name.StartsWith("cf_J_", StringComparison.Ordinal) &&
            !t.IsChildOf(player.head)).ToArray();

        // Arrival attached the map props to cf_J_Root. LessonBooks created
        // the two hand rigs. These same instances must carry the 012 curves.
        var props = new Dictionary<string, Prop>(StringComparer.Ordinal);
        var pending = new Dictionary<string, string>(StringComparer.Ordinal);
        var imported = new Dictionary<string, AnimationClip>(StringComparer.Ordinal);
        void Commit(bool second)
        {
            foreach (var pair in pending)
            {
                var p = props[pair.Key];
                if (!imported.TryGetValue(pair.Value, out var clip))
                {
                    clip = WindowsArrivalBuilder.ResolveProp(p.root, pair.Value);
                    imported.Add(pair.Value, clip);
                }
                if (second) p.reading = clip;
                else p.opening = clip;
            }
        }
        Focus[] Gaze(string name)
        {
            var file = Load<TextAsset>(Data + "list/vrkanojo/animationlookinfo/00/" + name + ".txt");
            var keys = new List<Focus>();
            foreach (var raw in file.text.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                var fields = raw.Trim().Split('\t');
                string target = fields[1];
                var tr = target == "-" || target == "camera" ? player.eye.transform
                    : props.TryGetValue(target, out var prop) ? prop.root.transform : Node(target);
                keys.Add(new Focus { time = F(fields[0]) / 30, target = tr,
                    mode = target == "-" ? 0 : int.Parse(fields[3], CultureInfo.InvariantCulture) });
            }
            return keys.ToArray();
        }
        var script = Load<ExcelData>(Data + "command/00/vk_adv_00_000_01.asset");
        var texts = LessonScriptBuilder.Translations();
        var lines = new List<LessonScript.Cue>();
        var effects = new List<WindowsReading.Effect>();
        var emitters = new Dictionary<string, AudioSource>();
        float time = 0;
        bool cameraFound = false, bodyFound = false;
        for (int i = 0; i < script.MaxCell; i++)
        {
            var row = script.list[i].list;
            string Arg(string key) => row.FirstOrDefault(v => v != null &&
                v.StartsWith(key + "=", StringComparison.Ordinal))?.Substring(key.Length + 1);
            string cmd = script[i, 0], value = script[i, 1];
            if (cmd == "@voice end") { r.duration = time; break; }
            switch (cmd)
            {
                case "@cam pos":
                    r.cameraPos = Vec(Arg("Pos"));
                    r.cameraEuler = Vec(Arg("Rot"));
                    cameraFound = true;
                    break;
                case "@set pos":
                    r.bodyPos = Vec(Arg("Pos"));
                    bodyFound = true;
                    break;
                case "@env":
                    r.room.clip = Load<AudioClip>(Data + "sound/data/env/" + row[2] + ".ogg");
                    break;
                case "@wait": time += F(value); break;
                case "@fade in":
                    r.fadeAt = time;
                    r.fadeTime = F(Arg("duration") ?? "0.5");
                    time += r.fadeTime;
                    break;
                case "@set anime":
                    r.opening = Load<AnimationClip>(Motion + value + "_0.anim");
                    r.firstFocus = Gaze(value);
                    break;
                case "@init item anime": pending.Clear(); break;
                case "@set item anime":
                    string item = row[2];
                    if (!props.ContainsKey(item))
                    {
                        var node = body.Single(t => t.name == item && t.parent.name == row[4]);
                        var p = new Prop { root = node.gameObject };
                        if (item.StartsWith("im_book_", StringComparison.Ordinal))
                        {
                            p.book = node.Find("book_top/book_top_00");
                            p.pages = node.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                            if (!p.book || p.pages.Length == 0) throw new BuildFailedException("Missing " + item + " pages");
                        }
                        props.Add(item, p);
                    }
                    // CommandSetItemAnime keys by target. The second im_book_map
                    // declaration supersedes the static one before @play.
                    pending[item] = value;
                    break;
                case "@play item anime":
                    string motion = Arg("anim");
                    Commit(!string.IsNullOrEmpty(motion));
                    if (string.IsNullOrEmpty(motion)) break;
                    r.motionAt = time;
                    r.crossTime = Arg("Cross") == "0" ? 0 : F(Arg("FadeFixTime") ?? "0.5");
                    r.reading = Load<AnimationClip>(Motion + motion + "_0.anim");
                    r.secondFocus = Gaze(motion);
                    break;
                case "@voice":
                    r.voiceAt = time;
                    r.voice.clip = Load<AudioClip>(Data + "sound/data/pcm/vk/00/000/01/" + value + ".ogg");
                    r.expression = WindowsArrivalBuilder.ResolveFace(player.face, Arg("FaceAnimeName"));
                    break;
                case "@voice add":
                    float start = time + F(value);
                    if (!texts.TryGetValue(row[2], out var caption))
                        throw new BuildFailedException("Missing reading translation " + row[2]);
                    lines.Add(new LessonScript.Cue { start = start, end = start + F(row[4]), text = caption });
                    break;
                case "@se":
                    string target = Arg("Target");
                    if (!emitters.TryGetValue(target, out var source))
                    {
                        var emitter = new GameObject("Reading " + target);
                        emitter.transform.position = Node(target).position;
                        source = Source(emitter, 1, .7f);
                        emitters.Add(target, source);
                    }
                    effects.Add(new WindowsReading.Effect {
                        at = time + F(Arg("delay") ?? "0"), source = source,
                        sound = Load<AudioClip>(Data + "sound/data/se/" + row[2] + ".ogg")
                    });
                    break;
            }
        }
        r.props = props.Values.ToArray();
        r.captions = lines.ToArray();
        r.effects = effects.OrderBy(e => e.at).ToArray();
        if (!cameraFound || !bodyFound || !r.opening || !r.reading || !r.voice.clip || !r.expression ||
            !r.room.clip || r.props.Count(p => p.opening) != 3 || r.props.Count(p => p.reading) != 5 ||
            r.motionAt <= 0 || r.duration <= r.voiceAt || lines.Count != 5 || effects.Count != 6)
            throw new BuildFailedException("Incomplete VK_Adv 008/012 sequence");
        UnityEngine.Debug.Log($"PC_READING_BUILT motion={r.motionAt:F2} voice={r.voiceAt:F2} " +
            $"captions={lines.Count} effects={effects.Count} props={r.props.Length} duration={r.duration:F2}");
        return r;
    }
}
