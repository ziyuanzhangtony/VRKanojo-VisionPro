using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;
using Part = WindowsChapter.Part;
using Entry = WindowsChapter.Entry;
using Item = WindowsChapter.Item;

public static class WindowsChapterBuilder
{
    const string Data = "Assets/Bundles/assetbundle/";
    const string Clips = "Assets/Bundles/AnimationClip/";
    // Constrain the reader to the reviewed opening motions. An updated or
    // mismatched sheet must fail the build, never play a different branch.
    static readonly Dictionary<string,string> Intro = new Dictionary<string,string> {
        {"01_01","008 011"}, {"01_02","008 013"}, {"02","018 021"},
        {"03","022 025"}, {"04","026 029"}, {"05","036 037"},
        {"05_01","036 038"}, {"06","043 046"}, {"06_01","043 041"},
        {"06_02","043 042"}, {"07","056 059"}
    };
    static readonly Dictionary<string,string> Idle = new Dictionary<string,string> {
        {"00","008"}, {"02","022"}, {"03","026"}, {"04","036"},
        {"05","043"}, {"06","056"}
    };
    static T Read<T>(string path) where T : Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException("Chapter missing " + path);
    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    static Vector3 V(string str)
    {
        string[] v = str.Split(',');
        return new Vector3(F(v[0]), F(v[1]), F(v[2]));
    }

    public static WindowsChapter Attach(LessonPlayer player, Font font, bool interactive)
    {
        var chapter = player.gameObject.AddComponent<WindowsChapter>();
        chapter.enabled = false;
        chapter.player = player;
        chapter.interactive = interactive;
        chapter.overlay = player.GetComponent<WindowsPrologue>();
        if (!interactive && !chapter.overlay)
            throw new BuildFailedException("Attach WindowsChapter after WindowsPrologue");
        if (chapter.overlay) chapter.overlay.subtitle.font = font;
        chapter.voice = player.head.gameObject.AddComponent<AudioSource>();
        chapter.voice.playOnAwake = false;
        chapter.voice.spatialBlend = .7f;
        chapter.room = player.gameObject.AddComponent<AudioSource>();
        chapter.room.playOnAwake = false;
        chapter.room.clip = player.ambient;
        chapter.room.loop = true;
        chapter.room.volume = .15f;

        var text = LessonScriptBuilder.Translations();
        var bones = player.body.GetComponentsInChildren<Transform>(true);
        var sources = player.gameObject.scene.GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        var objects = new Dictionary<string,GameObject>();
        var curves = new Dictionary<string,AnimationClip>();
        AnimationClip Face(string name)
        {
            if (!curves.TryGetValue(name, out var clip))
                curves.Add(name, clip = WindowsArrivalBuilder.ResolveFace(player.face, name));
            return clip;
        }
        // Reuse the already imported map/book rigs. Copy additional props
        // from the current scene in an inactive state, never touch originals.
        Item Bind(string name, string bone, string motion)
        {
            if (!objects.TryGetValue(name, out var root))
            {
                var parent = bones.FirstOrDefault(t => t.name == bone);
                if (!parent) throw new BuildFailedException("Chapter missing bone " + bone);
                var linked = parent.Find(name);
                if (linked) root = linked.gameObject;
                else
                {
                    var source = sources.FirstOrDefault(t => t.name == name && !t.IsChildOf(player.body.transform));
                    if (!source) throw new BuildFailedException("Chapter missing prop " + name);
                    root = Object.Instantiate(source.gameObject, parent, false);
                    root.SetActive(false);
                    root.name = name;
                    root.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    root.transform.localScale = Vector3.one;
                    foreach (var a in root.GetComponentsInChildren<Animator>(true))
                    {
                        a.runtimeAnimatorController = null;
                        a.enabled = false;
                    }
                    if (!root.GetComponent<Animator>()) root.AddComponent<Animator>().enabled = false;
                    foreach (var r in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    {
                        r.updateWhenOffscreen = true;
                        r.gameObject.layer = player.body.layer;
                    }
                }
                objects.Add(name, root);
            }
            if (!curves.TryGetValue(motion, out var clip))
                curves.Add(motion, clip = WindowsArrivalBuilder.ResolveProp(root, motion));
            var item = new Item { root = root, clip = clip };
            if (name.StartsWith("im_book_", StringComparison.Ordinal))
            {
                item.book = root.transform.Find("book_top/book_top_00");
                item.pages = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            }
            return item;
        }

        var result = new List<Entry>();
        foreach (var pair in interactive ? Idle : Intro)
        {
            string id = pair.Key;
            var expected = pair.Value.Split(' ');
            string prefix = interactive ? "vk_interactive_00_000_" : "vk_adv_00_000_";
            var script = Read<ExcelData>(Data + "command/00/" + prefix + id + ".asset");
            var entry = new Entry { id = id, rotation = Quaternion.identity, bodyPos = player.body.transform.position };
            bool cameraFound = false, bodyFound = interactive;
            var parts = new List<Part>();
            var pending = new Dictionary<string,Item>();
            var lines = new List<LessonScript.Cue>();
            float time = 0;
            Part current = null;
            for (int i = 0; i < script.MaxCell; ++i)
            {
                var row = script.list[i].list;
                if (row.Count == 0) continue;
                string cmd = row[0], value = script[i,1];
                string Arg(string key) => row.FirstOrDefault(v => v != null &&
                    v.StartsWith(key + "=", StringComparison.Ordinal))?.Substring(key.Length + 1);
                // A scene preview contains no reaction tables, clothing changes
                // or automatic continuation into a different script.
                if (interactive && cmd == "@exit icon pos") break;
                if (current != null && current.voice && cmd != "@voice add") break;
                string bodyMotion = cmd == "@set anime" ? value :
                    cmd == "@play item anime" ? Arg("anim") : null;
                if (!string.IsNullOrEmpty(bodyMotion))
                {
                    if (parts.Count >= expected.Length || bodyMotion != "vk_00_" + expected[parts.Count] + "_00")
                        throw new BuildFailedException("Unexpected chapter motion " + id + " " + bodyMotion);
                    if (current != null) current.duration = time;
                    time = 0;
                    current = new Part {
                        motion = Read<AnimationClip>(Clips + bodyMotion + "_0.anim"),
                        lines = Array.Empty<LessonScript.Cue>(), items = Array.Empty<Item>()
                    };
                    if (parts.Count == 0 && expected[0] != "018")
                        current.expression = Face("vk_face_00_" + expected[0] + "_00");
                    parts.Add(current);
                }
                switch (cmd)
                {
                    case "@cam pos":
                        entry.cameraPos = interactive ? new Vector3(F(row[1]), F(row[2]), F(row[3])) : V(Arg("Pos"));
                        if (!interactive) entry.rotation = Quaternion.Euler(V(Arg("Rot")));
                        cameraFound = true;
                        break;
                    case "@cam rot":
                        entry.rotation = new Quaternion(F(row[1]), F(row[2]), F(row[3]), F(row[4]));
                        break;
                    case "@set pos": entry.bodyPos = V(Arg("Pos")); bodyFound = true; break;
                    case "@wait": time += F(value); break;
                    case "@fade in": time += F(Arg("duration") ?? "0.5"); break;
                    case "@init item anime": pending.Clear(); break;
                    case "@set item anime":
                        if (row[4] != "null") pending[row[2]] = Bind(row[2], row[4], value);
                        break;
                    case "@play item anime":
                        if (pending.Count > 0) current.items = pending.Values.ToArray();
                        break;
                    case "@voice":
                        if (interactive || parts.Count != 2 || Arg("loop") == "true") break;
                        current.voiceAt = time;
                        current.voice = Read<AudioClip>(Data + "sound/data/pcm/vk/00/000/" + id + "/" + value + ".ogg");
                        current.expression = Face(Arg("FaceAnimeName"));
                        break;
                    case "@voice add":
                        if (!current.voice || ((id == "06" || id == "06_02") && lines.Count > 0)) break;
                        float start = time + F(value);
                        lines.Add(new LessonScript.Cue { start = start, end = start + F(row[4]), text = text[row[2]] });
                        break;
                }
            }
            if (!cameraFound || !bodyFound || parts.Count != expected.Length ||
                parts.Any(p => p.motion.length <= 0 || p.items.Length == 0) || (!interactive && !current.voice))
                throw new BuildFailedException("Incomplete opening " + prefix + id);
            current.lines = lines.ToArray();
            current.duration = Mathf.Max(current.motion.length, current.voice ? current.voiceAt + current.voice.length : 0);
            if (lines.Count != 0)
            {
                float last = lines[lines.Count - 1].end;
                current.duration = id == "06" || id == "06_02" ? last : Mathf.Max(last, current.duration);
            }
            entry.parts = parts.ToArray();
            result.Add(entry);
            UnityEngine.Debug.Log($"PC_CHAPTER_BUILT script={prefix}{id} parts={parts.Count} captions={lines.Count} props={current.items.Length}");
        }
        chapter.entries = result.ToArray();
        return chapter;
    }
}
