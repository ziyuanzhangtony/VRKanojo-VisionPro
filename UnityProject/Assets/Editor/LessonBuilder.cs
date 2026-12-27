using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

public static class LessonBuilder
{
    const string Bundles = "Assets/Bundles/";
    const string Data = Bundles + "assetbundle/";
    const string Female = Data + "prefabs/chara/female/cf_base/";
    const string Sound = Data + "sound/data/";


    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new BuildFailedException("Missing " + path);
        return asset;
    }

    public static void Attach(VisionRoomOrigin origin, GameObject map, bool savedDress=false)
    {
        var commands = Load<ExcelData>(Data + "command/00/vk_adv_00_000_01.asset");
        if (!commands.list.Any(c => c.list[0] == "@select" && c.list[1] == "2" && c.list[2] == "「正解ですよね？」"))
            throw new BuildFailedException("Missing question 2 in original ADV");
        origin.lesson = true;
        origin.transform.SetPositionAndRotation(new Vector3(.569f, 1.22f, -1.3f), Quaternion.identity);
        origin.panel = new GameObject("ADV UI origin").transform;
        origin.panel.position = origin.transform.position;
        var player = origin.gameObject.AddComponent<LessonPlayer>();
        player.eye = origin.eye;
        player.panel = origin.panel;
        player.bubble = Load<Texture2D>("Assets/Texture2D/tooltipblue.png");
        player.font = Load<Font>("Assets/Font/WindowsSC.ttf");
        var pivot = new GameObject("YesNo Root").transform;
        pivot.SetParent(player.panel, false);
        pivot.localPosition = new Vector3(-.25f, 0, .756f);
        player.icons = LessonIconsBuilder.Attach(pivot);

        var body = Object.Instantiate(Load<GameObject>(Female + "p_cf_body_00.prefab"));
        body.name = "Study";
        body.transform.SetPositionAndRotation(new Vector3(0, .018f, 0), Quaternion.identity);
        if(savedDress)
        {
            foreach(var part in body.GetComponentsInChildren<SkinnedMeshRenderer>(true)) part.enabled=false;
        }
        else Dress(body);
        // CharReference.HeadParent and CharFemaleBody preserve the authored
        // -2 mm attachment offset. Zeroing it leaves a seam under the chin.
        var socket = body.GetComponentsInChildren<Transform>(true).Single(t => t.name == "cf_J_Head_s");
        var head = Object.Instantiate(Load<GameObject>(Female + "p_cf_head_bone.prefab"), socket, false);
        head.name = "p_cf_head_bone";
        if (Mathf.Abs(head.transform.localPosition.y + .002f) > .00001f)
            throw new BuildFailedException("Original head offset did not survive import");
        foreach (var animator in body.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
        FixPonytail(head);
        WindowsRig.Apply(body);
        var skin = body.AddComponent<LessonSkin>();
        skin.skinShader = Load<Shader>("Assets/Shader/VisionLessonSkin.shader");
        var renderers = body.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        skin.face = renderers.Single(r => r.name == "P_face");
        if(!savedDress) skin.neckAndHands = renderers.Single(r => r.name == "cf_O_body_pajama_d");
        ValidateSkin(skin.face, "sakura_m_face");
        if(!savedDress) ValidateSkin(skin.neckAndHands, "sakura_m_body_bace");
        var appearance = head.AddComponent<LessonAppearance>();
        appearance.overlay = Load<Shader>("Assets/Shader/VisionLessonOverlay.shader");
        appearance.strands = Load<Shader>("Assets/Shader/VisionLessonHair.shader");
        player.face = head.GetComponentsInChildren<Transform>(true).Single(t => t.name == "face_mof").gameObject;
        player.expressions = LessonFaceBuilder.Resolve(player.face);
        player.look = head.GetComponentInChildren<EyeLookController>(true);
        player.look.target = origin.eye.transform;
        player.look.ptnNo = 1;
        player.seat = map.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "f_chair_01") ?? map.transform;
        foreach (var renderer in renderers) renderer.updateWhenOffscreen = true;
        player.head = socket;
        player.body = body;
        player.books = LessonBookBuilder.Attach(body);
        player.scripts = LessonScriptBuilder.Read(commands);
        player.selectSound = Load<AudioClip>(Sound + "systemse/sse_00_02.ogg");
        player.chair = Load<AudioClip>(Sound + "se/se00_002_02.ogg");
        player.ambient = Load<AudioClip>(Sound + "env/env_release.ogg");
        var hNames = new[] { "SLoop1_00", "SLoop1Fast_00", "SLoop1Fast_01", "OrgasmF_IN_00", "Orgasm_OUT_00", "SLoop2_00" };
        var hList = new List<AnimationClip>();
        foreach (var hName in hNames)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Bundles + "AnimationClip/" + hName + ".anim");
            if (clip) hList.Add(clip);
        }
        player.hClips = hList.ToArray();
        UnityEngine.Debug.Log("LESSON_H_CLIPS=" + player.hClips.Length);
        player.scripts[0].motion.SampleAnimation(body, 0);
        player.books.Sample(14, 0);
        UnityEngine.Debug.Log($"LESSON_BUILT head={socket.position:F3} voice={player.scripts[0].voice.length} body={player.scripts[0].motion.length} font={player.font.name}");
    }

    internal static void ValidateSkin(SkinnedMeshRenderer renderer, string name)
    {
        var src = renderer.sharedMaterials.Single(m => m && m.name == name);
        foreach (var key in new[] { "_MainTex", "_BumpMap", "_SpecTex", "_SssBrdfTex" })
            if (!src.HasProperty(key) || !src.GetTexture(key))
                throw new BuildFailedException($"Missing skin texture {name} {key}");
    }

    static void FixPonytail(GameObject head)
    {
        var all = head.GetComponentsInChildren<Transform>(true);
        Transform Bone(string name) => all.Single(t => t.name == name);
        // Two cards reference cf_J_look_R and the second joint lists it as
        // parent in the old export. Restore the hair chain on this copy only.
        var joint = Bone("A00_J_ponite_I_01");
        var next = Bone("A00_J_ponite_I_02");
        if (next.parent != joint) next.SetParent(joint, false);
        void Repair(string name, int index)
        {
            var skin = Bone(name).GetComponent<SkinnedMeshRenderer>();
            var bones = skin.bones;
            if (bones[index] != joint && bones[index].name != "cf_J_look_R")
                throw new BuildFailedException("Unexpected ponytail binding on " + name);
            bones[index] = joint;
            skin.bones = bones;
        }
        Repair("P_ponite_07", 2);
        Repair("P_ponite_010", 1);
        UnityEngine.Debug.Log($"LESSON_HAIR chain={next.parent.name} anchor={joint.position:F3}");
    }

    static void Dress(GameObject body)
    {
        var nodes = new Dictionary<uint, Transform>();
        foreach (var t in body.GetComponentsInChildren<Transform>(true))
        {
            string path = AnimationUtility.CalculateTransformPath(t, body.transform);
            nodes[unchecked((uint)Animator.StringToHash(path))] = t;
        }
        var original = body.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var skin = original.Single(r => r.name == "cf_O_body_01");
        // The extracted clothing prefab has duplicate file IDs. Use the original
        // ordered Unity bone hashes and the live skeleton instead of those IDs.
        void Piece(string name, string material)
        {
            string path = Bundles + "Mesh/" + name + ".asset";
            var mesh = Load<Mesh>(path);
            string line = File.ReadLines(path).Single(s => s.StartsWith("  m_BoneNameHashes:"));
            string hex = line.Split(':')[1].Trim();
            var bones = new Transform[mesh.bindposes.Length];
            if (bones.Length == 0 || hex.Length != 8 * bones.Length)
                throw new BuildFailedException("Invalid bone table " + path);
            for (int i = 0; i < bones.Length; i++)
            {
                uint hash = 0;
                for (int j = 0; j < 4; j++)
                    hash |= (uint)Convert.ToByte(hex.Substring(i * 8 + j * 2, 2), 16) << (j * 8);
                if (!nodes.TryGetValue(hash, out bones[i]))
                    throw new BuildFailedException($"Unresolved {name} bone {i} {hash:x8}");
            }
            var part = new GameObject(name).AddComponent<SkinnedMeshRenderer>();
            part.transform.SetParent(skin.transform.parent, false);
            part.gameObject.layer = skin.gameObject.layer;
            part.sharedMesh = mesh;
            part.bones = bones;
            part.rootBone = skin.rootBone;
            part.sharedMaterial = material == null ? skin.sharedMaterial : Load<Material>(Bundles + "Material/" + material + ".mat");
            part.updateWhenOffscreen = true;
            if (!part.sharedMaterial || !part.rootBone) throw new BuildFailedException("Incomplete " + name);
        }
        Piece("cf_O_body_pajama_d", null);
        foreach (string suffix in new[] { "00", "00_U", "botan", "eri" })
            Piece("cf_o_top_pajama_d_" + suffix, "cf_m_top_05_00");
        Piece("cf_o_top_pajama_d_eri1", "cf_m_bot_05_00_0");
        Piece("cf_o_bot_pajama_d_01", "cf_m_bot_05_00");
        Piece("cf_O_socks03", "cf_M_socks_low_00");
        foreach (var r in original) r.enabled = false;
        UnityEngine.Debug.Log("LESSON_OUTFIT parts=8 all bone hashes matched");
    }
}
