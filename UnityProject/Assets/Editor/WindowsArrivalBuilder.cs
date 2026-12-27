using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;
using Op = WindowsArrival.Op;
using Step = WindowsArrival.Step;

public static class WindowsArrivalBuilder
{
    const string Clips = "Assets/Bundles/AnimationClip/";
    const string Output = "Assets/WindowsArrivalClips";
    const string Data = "Assets/Bundles/assetbundle/";
    const string Sound = Data + "sound/data/";
    static T Load<T>(string path) where T : Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException("Missing arrival asset " + path);

    static float Seconds(string value) => float.Parse(value, CultureInfo.InvariantCulture);
    static Vector3 Vec(string value)
    {
        var v = value.Substring(value.IndexOf('=') + 1).Split(',');
        return new Vector3(Seconds(v[0]), Seconds(v[1]), Seconds(v[2]));
    }

    public static WindowsArrival Attach(LessonPlayer player, Font font)
    {
        if (!AssetDatabase.IsValidFolder(Output)) AssetDatabase.CreateFolder("Assets","WindowsArrivalClips");
        var arrival = player.gameObject.AddComponent<WindowsArrival>();
        arrival.player = player;
        arrival.eyelids = player.body.GetComponentsInChildren<FaceBlendShape>(true).Single();
        if (!player.look || !player.look.eyeLookScript || player.look.eyeLookScript.eyeTypeStates.Length < 3)
            throw new BuildFailedException("Missing original eye controls");
        arrival.font = font;
        var scene = player.gameObject.scene;
        var nodes = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Transform>(true)).ToList();
        Transform Node(string name) => nodes.FirstOrDefault(t => t.name == name)
            ?? throw new BuildFailedException("VK_Adv does not contain " + name);
        var bones = player.body.GetComponentsInChildren<Transform>(true);
        var hip = bones.First(t => t.name == "cf_J_Root");
        var hand = bones.First(t => t.name == "cf_J_Hand_s_R");

        // The inactive Items hierarchy is the original Windows VK_Adv scene.
        // Work on instances so the source transforms and their clips remain untouched.
        var items = new Dictionary<string, GameObject>();
        foreach (var name in new[]{"im_book_map","im_tray_hand","im_tray_map","im_glassF_map","im_door"})
        {
            var parent = name == "im_door" ? null : name == "im_tray_hand" ? hand : hip;
            var root = Object.Instantiate(Node(name).gameObject, parent, false);
            root.name = name;
            root.SetActive(false);
            if (parent)
            {
                root.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                root.transform.localScale = Vector3.one;
            }
            foreach (var animator in root.GetComponentsInChildren<Animator>(true))
            {
                animator.runtimeAnimatorController = null;
                animator.enabled = false;
            }
            if (!root.GetComponent<Animator>()) root.AddComponent<Animator>().enabled = false;
            foreach (var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                renderer.gameObject.layer = player.body.layer;
                renderer.updateWhenOffscreen = true;
            }
            items.Add(name, root);
        }
        arrival.door = items["im_door"];
        arrival.closed = ResolveProp(arrival.door, "im_door_00_001_00_start");
        SetupMarker(arrival);

        var commands = Load<ExcelData>(Data + "command/00/vk_adv_00_000_00.asset");
        var localized = LessonScriptBuilder.Translations();
        string Translate(string key) => localized.TryGetValue(key, out var value) ? value
            : throw new BuildFailedException("Missing ADV translation " + key);
        var tags = new Dictionary<string,int>();
        var jumps = new List<Action>();
        var program = new List<Step>();
        var props = new Dictionary<string,AnimationClip>();
        var faces = new Dictionary<string,AnimationClip>();
        int screens = 0, lines = 0;
        for (int i=0; i<commands.MaxCell; i++)
        {
            var fields = commands.list[i].list;
            string Arg(string key) => fields.FirstOrDefault(f => f != null && f.StartsWith(key+"=", StringComparison.Ordinal))
                ?.Substring(key.Length+1);
            string command = commands[i,0], value = commands[i,1];
            if (command=="@look select" && value=="lookSelect003_00")
            {
                program.Add(new Step { op=Op.Finish });
                break;
            }
            var s = new Step();
            switch (command)
            {
                case "@tag":
                    tags[value] = program.Count;
                    continue;
                case "@cam pos":
                    s.op = Op.Camera; s.position = Vec(value);
                    if (Arg("Rot") != null && Vec(Arg("Rot")) != Vector3.zero)
                        throw new BuildFailedException("Unexpected camera rotation in arrival");
                    break;
                case "@env": s.op = Op.Environment; break;
                case "@wait":
                    s.op = Op.Wait; s.duration = Seconds(value);
                    break;
                case "@fade in":
                case "@fade out":
                    s.op = Op.Fade; s.loop = command=="@fade in";
                    s.duration = Seconds(Arg("duration") ?? "0.5");
                    break;
                case "@se":
                    s.op = Op.Sound;
                    s.audio = Load<AudioClip>(Sound + "se/" + commands[i,2] + ".ogg");
                    s.position = Node(Arg("Target")).position;
                    break;
                case "@voice":
                    s.op = Op.Voice;
                    s.audio = Load<AudioClip>(Sound + "pcm/vk/00/000/00/" + value + ".ogg");
                    s.loop = Arg("loop")=="true";
                    var face = Arg("FaceAnimeName");
                    if (!faces.ContainsKey(face)) faces.Add(face, ResolveFace(player.face, face));
                    s.clip = faces[face];
                    break;
                case "@voice end": s.op = Op.Stop; break;
                case "@voice add":
                    s.op = Op.Caption;
                    s.delay = Seconds(value);
                    s.duration = Seconds(commands[i,4]);
                    s.text = Translate(commands[i,2]);
                    lines++;
                    break;
                case "@init item anime": s.op = Op.ClearProps; break;
                case "@set item anime":
                    s.op = Op.Prop;
                    s.item = items[commands[i,2]];
                    if (!props.ContainsKey(value)) props.Add(value, ResolveProp(s.item, value));
                    s.clip = props[value];
                    break;
                case "@play item anime":
                case "@set anime":
                    var motion = command=="@set anime" ? value : Arg("anim");
                    if (string.IsNullOrEmpty(motion)) continue;
                    s.op = Op.Motion;
                    s.clip = Load<AnimationClip>(Clips + motion + "_0.anim");
                    s.loop = Arg("Loop")=="true";
                    var gaze = new List<WindowsArrival.Focus>();
                    var track = Load<TextAsset>(Data+"list/vrkanojo/animationlookinfo/00/" + motion + ".txt");
                    foreach (var row in track.text.Split('\n'))
                    {
                        if (string.IsNullOrWhiteSpace(row)) continue;
                        var cols = row.Trim().Split('\t');
                        Transform target = items.TryGetValue(cols[1],out var item) ? item.transform
                            : nodes.FirstOrDefault(t => t.name == cols[1] && t.gameObject.activeInHierarchy);
                        int cmd = int.Parse(cols[3], CultureInfo.InvariantCulture);
                        if ((cmd < 0 || cmd > 2) && cmd != 20 && cmd != 21)
                            throw new BuildFailedException("Unknown eye command " + cmd + " in " + motion);
                        gaze.Add(new WindowsArrival.Focus { time=Seconds(cols[0])/30f,
                            mode=cols[1]=="-" ? 0 : cmd>=20 ? 1 : cmd, eyelidCommand=cmd>=20 ? cmd : 0,
                            target=target ? target : player.eye.transform });
                    }
                    s.gaze = gaze.ToArray();
                    break;
                case "@look select":
                    s.op = Op.Look;
                    s.position = Vec(Arg("Pos"));
                    s.text = value;
                    s.duration = Seconds(Arg("limit") ?? "0");
                    string timeout = Arg("limitJump");
                    jumps.Add(() => { s.yes = tags[value]; s.no = timeout != null ? tags[timeout] : s.yes; });
                    screens++;
                    break;
                case "@select":
                    s.op = Op.Ask;
                    s.text = Translate(commands[i,2]);
                    jumps.Add(() => { s.yes = tags["Yes_"+value]; s.no = tags["No_"+value]; });
                    break;
                case "@jump":
                    s.op = Op.Jump;
                    jumps.Add(() => s.yes = tags[value]);
                    break;
                default: continue;
            }
            program.Add(s);
        }
        if (program.Last().op != Op.Finish || screens != 6 || lines != 22)
            throw new BuildFailedException($"Incomplete PC arrival sheet, gaze={screens} lines={lines}");
        foreach (var resolve in jumps) resolve();
        arrival.steps = program.ToArray();
        UnityEngine.Debug.Log($"PC_ARRIVAL_BUILT instructions={program.Count} faces={faces.Count} props={props.Count} captions={lines}");
        return arrival;
    }

    static void SetupMarker(WindowsArrival a)
    {
        var prefab = Load<GameObject>(Data + "adv/00/eventicon/TimeIconRoot.prefab");
        a.marker = Object.Instantiate(prefab);
        a.marker.name = "ADV look target";
        a.marker.SetActive(false);
        a.badge = a.marker.transform.Find("TimeIconMain").gameObject;
        a.timer = a.badge.transform.Find("TimeIcon").gameObject;
        a.hitBox = a.timer.GetComponent<BoxCollider>();
        if (!a.hitBox) throw new BuildFailedException("TimeIcon collider missing");
        a.hitBox.enabled = false;
        foreach (var behaviour in a.marker.GetComponentsInChildren<MonoBehaviour>(true))
            if (behaviour) Object.DestroyImmediate(behaviour);
        foreach (var t in a.marker.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            t.gameObject.layer = 0;
        }
        foreach (var animator in a.marker.GetComponentsInChildren<Animator>(true))
        {
            animator.runtimeAnimatorController = null;
            animator.enabled = false;
        }
        a.count = Load<AnimationClip>(Clips + "Count.anim");
        a.idle = Load<AnimationClip>(Clips + "Idle.anim");
        a.appear = Load<AnimationClip>(Clips + "TimeIconOn.anim");
        a.pulse = Load<AnimationClip>(Clips + "TimeIconRootIdle.anim");
        a.focus = Load<AnimationClip>(Clips + "TimeIconRootLookIdle.anim");
        a.select = Load<AudioClip>(Sound + "systemse/MenuLoad.ogg");
        a.tick = Load<AudioClip>("Assets/AudioClip/MenuSelect.ogg");
    }

    internal static AnimationClip ResolveProp(GameObject root, string name)
    {
        var paths = root.GetComponentsInChildren<Transform>(true)
            .Select(t => AnimationUtility.CalculateTransformPath(t, root.transform))
            .ToDictionary(p => unchecked((uint)Animator.StringToHash(p)));
        string yaml = File.ReadAllText(Clips + name + ".anim");
        string resolved = Regex.Replace(yaml, @"path_0x([0-9a-fA-F]{1,8})_\w+", m =>
        {
            uint hash = uint.Parse(m.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (!paths.TryGetValue(hash, out string p))
                throw new BuildFailedException("Unresolved prop path " + name + " " + m.Value);
            return p;
        });
        return Import(name, resolved);
    }

    internal static AnimationClip ResolveFace(GameObject root, string name)
    {
        var shapes = new Dictionary<string,Dictionary<uint,string>>();
        foreach (var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var mesh = renderer.sharedMesh;
            if (!mesh || mesh.blendShapeCount == 0) continue;
            var entries = new Dictionary<uint,string>();
            for (int i=0; i<mesh.blendShapeCount; i++)
            {
                string key = mesh.GetBlendShapeName(i);
                entries[unchecked((uint)Animator.StringToHash(key))] = key;
            }
            shapes[AnimationUtility.CalculateTransformPath(renderer.transform, root.transform)] = entries;
        }
        var yaml = File.ReadAllText(Clips + name + ".anim");
        var resolved = Regex.Replace(yaml,
            @"blendShape\.path_0x([0-9a-fA-F]{1,8})_\w+(?=\r?\n    path: ([^\r\n]+))", m =>
        {
            uint hash = uint.Parse(m.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (!shapes.TryGetValue(m.Groups[2].Value,out var dict) || !dict.TryGetValue(hash,out var key))
                throw new BuildFailedException("Unresolved expression " + name + " " + m.Value);
            return "blendShape." + key;
        });
        return Import(name, resolved);
    }

    static AnimationClip Import(string name, string yaml)
    {
        if (yaml.Contains("path_0x")) throw new BuildFailedException("Unresolved curves " + name);
        string file = Output + "/" + name + ".anim";
        if (!File.Exists(file) || File.ReadAllText(file) != yaml)
        {
            File.WriteAllText(file,yaml,new UTF8Encoding(false));
            AssetDatabase.ImportAsset(file, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }
        return Load<AnimationClip>(file);
    }
}
