using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object=UnityEngine.Object;

public static class WindowsOutfitBuilder
{
    const string Data="Assets/Bundles/assetbundle/";
    const string Chara=Data+"prefabs/chara/";
    static T Load<T>(string p) where T:Object=>AssetDatabase.LoadAssetAtPath<T>(p) ?? throw new BuildFailedException("Missing PC outfit asset "+p);
    static int[] Slots(XmlDocument xml,string key,int fallback)
    {
        string text=xml.SelectSingleNode("/Config/Etc/"+key)?.InnerText;
        var result=string.IsNullOrWhiteSpace(text)?Enumerable.Repeat(fallback,12).ToArray():text.Split(',').Select(int.Parse).ToArray();
        if(result.Length!=12 || result.Any(s=>s<0||s>fallback)) throw new BuildFailedException("Invalid PC setting "+key);
        return result;
    }
    public static void CheckRules()
    {
        if(WindowsOutfit.InitialMode(true,null)!=1 || WindowsOutfit.InitialMode(true,"")!=1 ||
           WindowsOutfit.InitialMode(false,null)!=0 || WindowsOutfit.InitialMode(false,"auto")!=1 ||
           WindowsOutfit.InitialMode(true,"saved")!=0)
            throw new BuildFailedException("PC outfit launch policy");
        int cases=0;
        foreach(string scene in new[]{"VR_Houshi","VR_Sonyu","kiss","aibu","aibu 3rd","TrueLesson","BathRoom","VK_Adv_Bathroom"})
        {
            bool hide=scene=="VR_Houshi" || scene=="VR_Sonyu" || scene=="aibu";
            foreach(bool bath in new[]{false,true})
            for(int state=0;state<=3;state++)
            {
                int expected=state<3 ? state : bath || hide ? 2 : 0;
                if(WindowsOutfit.Resolve(state,scene,bath)!=expected) throw new BuildFailedException("PC clothes "+scene);
                cases++;
            }
            for(int state=0;state<=2;state++)
            {
                bool expected=state==0 || (state==2 && !hide);
                if(WindowsOutfit.Accessory(state,scene)!=expected) throw new BuildFailedException("PC accessories "+scene);
                cases++;
            }
        }
        UnityEngine.Debug.Log("PC_OUTFIT_RULES passed="+cases);
    }

    public static WindowsOutfit Attach(LessonPlayer p)
    {
        string user=Path.GetFullPath(Path.Combine(Application.dataPath,"../../game/UserData"));
        var cfg=new XmlDocument{XmlResolver=null};
        var xml=Path.Combine(user,"Config/Config.xml");
        if(File.Exists(xml)) cfg.Load(xml);
        var ids=new Dictionary<int,int>{{0,1},{1,1},{2,1},{3,1},{9,6}};
        var acc=new Dictionary<int,int>{{4,0},{10,0}};
        string save=Path.Combine(user,"dress/dress.dat");
        if(File.Exists(save))
        using(var f=new BinaryReader(File.OpenRead(save)))
        {
            if(f.ReadInt32()!=100) throw new BuildFailedException("Unsupported Windows dress version");
            foreach(var table in new[]{ids,acc})
            {
                int count=f.ReadInt32();
                if(count<0||count>32) throw new BuildFailedException("Invalid PC dress table");
                for(int i=0;i<count;i++) { int key=f.ReadInt32(); table[key]=f.ReadInt32(); }
            }
        }
        var root=p.body.transform;
        var o=p.body.AddComponent<WindowsOutfit>();
        o.automaticByDefault=string.Equals(Environment.GetEnvironmentVariable("VRK_SDK")?.Trim(),"device",StringComparison.OrdinalIgnoreCase);
        o.configured=Slots(cfg,"FemaleClothesState",3);
        o.accessories=Slots(cfg,"FemaleAccessoryState",2);
        bool withOverlay=WindowsOutfit.UsesOverlay(p.gameObject.scene.name);
        if(withOverlay)
        {
            o.overlay=Shader.Find("Unlit/Texture");
            if(!o.overlay) throw new BuildFailedException("No original mask texture pass");
            o.tiles=Enumerable.Range(0,4).Select(i=>(Texture)Load<Texture2D>(Chara+$"etc/cf_t_mnpb_00_{i:D2}.bmp")).ToArray();
        }
        else o.tiles=Array.Empty<Texture>();
        var skins=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        o.full=skins.Single(s=>s.name=="cf_O_body_01").gameObject;
        o.detail=skins.Single(s=>s.name=="cf_O_body_00").gameObject;
        var all=root.GetComponentsInChildren<Transform>(true);
        var hips=all.Single(t=>t.name=="cf_J_Hips");
        var bones=new Dictionary<uint,Transform>();
        foreach(var b in all)
            bones[unchecked((uint)Animator.StringToHash(AnimationUtility.CalculateTransformPath(b,root)))]=b;
        foreach(var s in skins)
        {
            if(s.name.IndexOf("pajama",StringComparison.OrdinalIgnoreCase)>=0 || s.name=="cf_O_socks03")
            { s.enabled=false; s.gameObject.SetActive(false); }
            if(s.gameObject==o.full || s.gameObject==o.detail)
            {
                s.enabled=true;
                s.rootBone=hips;
                s.updateWhenOffscreen=true;
                s.gameObject.SetActive(false);
            }
        }
        var dst=o.full.transform.parent;
        GameObject Group(string name)
        {
            var group=new GameObject(name);
            group.transform.SetParent(dst,false);
            group.SetActive(false);
            return group;
        }
        o.top=Group("N_top_a");o.topAlt=Group("N_top_b");
        o.bottom=Group("N_bot_d");o.bottomAlt=Group("N_bot_n");
        o.upper=Group("bra_d");o.upperAlt=Group("bra_n");
        o.lower=Group("shorts_d");o.lowerAlt=Group("shorts_n");
        o.socks=Group("N_socks");
        if(withOverlay) o.cover=Group("N_mnpb");
        int countBones=0;
        // Some extracted prefabs have duplicate transform IDs. Reference the
        // original mesh and material GUIDs and resolve ordered bone path hashes.
        void Import(string path,Func<string,GameObject> group)
        {
            var src=File.ReadAllText(path);
            var names=new Dictionary<string,string>();
            foreach(Match m in Regex.Matches(src,@"--- !u!1 &(\d+)\r?\nGameObject:(?:(?!---)[\s\S])*?m_Name: ([^\r\n]+)"))
                names[m.Groups[1].Value]=m.Groups[2].Value;
            foreach(string part in src.Split(new[]{"SkinnedMeshRenderer:"},StringSplitOptions.None).Skip(1))
            {
                var body=part.Split(new[]{"---"},StringSplitOptions.None)[0];
                var id=Regex.Match(body,@"m_GameObject: .fileID: (\d+)").Groups[1].Value;
                string name=names[id];
                var parent=group(name);
                if(!parent) continue;
                string guid=Regex.Match(body,@"m_Mesh: .*?guid: (\w+)").Groups[1].Value;
                string file=AssetDatabase.GUIDToAssetPath(guid);
                var mesh=Load<Mesh>(file);
                string hash=File.ReadLines(file).Single(l=>l.StartsWith("  m_BoneNameHashes:")).Split(':')[1].Trim();
                var joints=new Transform[mesh.bindposes.Length];
                if(joints.Length==0 || hash.Length!=joints.Length*8) throw new BuildFailedException("Bone count "+file);
                for(int b=0;b<joints.Length;b++)
                {
                    uint n=0;
                    for(int j=0;j<4;j++) n|=(uint)Convert.ToByte(hash.Substring(8*b+j*2,2),16)<<(j*8);
                    if(!bones.TryGetValue(n,out joints[b])) throw new BuildFailedException($"PC outfit missing bone {n:x} of {name}");
                }
                countBones+=joints.Length;
                var r=new GameObject(name).AddComponent<SkinnedMeshRenderer>();
                r.transform.SetParent(parent.transform,false);
                r.gameObject.layer=o.full.layer;
                r.sharedMesh=mesh;
                r.bones=joints;
                r.rootBone=hips;
                r.updateWhenOffscreen=true;
                if(parent==o.cover)
                {
                    r.sharedMaterial=Load<Material>(Data+"materials/chara_00/body/cf_M_mnpb.mat");
                    o.mask=r;
                }
                else
                {
                    var ms=Regex.Matches(body,@"fileID: 2100000, guid: (\w+)").Cast<Match>()
                        .Select(m=>Load<Material>(AssetDatabase.GUIDToAssetPath(m.Groups[1].Value))).ToArray();
                    if(ms.Length!=mesh.subMeshCount) throw new BuildFailedException("PC clothing materials "+name);
                    r.sharedMaterials=ms;
                }
            }
        }
        string Lookup(string kind,int baseId,int slot)
        {
            string f=Data+"list/characustom/00/cf_f_"+kind+"_00.txt";
            var row=File.ReadAllLines(f).Select(l=>l.Split('\t')).Single(c=>c[0]==(baseId+ids[slot]).ToString());
            string prefab=row[5]+".prefab";
            return Directory.GetFiles(Chara+"female/"+Path.GetFileNameWithoutExtension(row[3]),prefab,SearchOption.AllDirectories).Single();
        }
        Import(Lookup("top",205000,0),n=>n.EndsWith("_a")?o.top:o.topAlt);
        Import(Lookup("bot",206000,1),n=>n.Contains("_d_")?o.bottom:o.bottomAlt);
        Import(Lookup("bra",207000,2),n=>n.EndsWith("_d")?o.upper:o.upperAlt);
        Import(Lookup("shorts",208000,3),n=>n.EndsWith("_d")?o.lower:o.lowerAlt);
        Import(Lookup("socks",214000,9),n=>o.socks);
        if(withOverlay) Import(Chara+"female/cf_base/p_cf_body_mnpb.prefab",n=>n=="cf_O_mnpb"?o.cover:null);
        if((withOverlay && !o.mask) || o.top.transform.childCount<2 || o.bottom.transform.childCount<1) throw new BuildFailedException("Incomplete Windows dress");
        // Keep the original PC material on each mesh. Collect even the hidden
        // variants at export so changing outfit never changes the light model.
        var skin=p.body.GetComponent<LessonSkin>();
        if(!skin || !skin.skinShader) throw new BuildFailedException("Missing face/body lighting");
        var parts=new List<SkinnedMeshRenderer>();
        foreach(var group in new[]{o.full,o.detail,o.top,o.topAlt})
        {
            int before=parts.Count;
            foreach(var r in group.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var slots=r.sharedMaterials.Where(m=>m && LessonSkin.IsBodySlot(m.name)).ToArray();
                if(slots.Length==0) continue;
                foreach(var m in slots) LessonBuilder.ValidateSkin(r,m.name);
                parts.Add(r);
            }
            if(parts.Count==before) throw new BuildFailedException("No PC skin in "+group.name);
        }
        skin.outfitParts=parts.ToArray();
        UnityEngine.Debug.Log($"PC_SKIN_BUILD scene={p.gameObject.scene.name} parts={parts.Count} shader={skin.skinShader.name}");
        GameObject Accessory(string kind,string joint,float x)
        {
            var piece=Object.Instantiate(Load<GameObject>(Chara+$"accessory/ca_{kind}_00/p_cf_acc_{kind}_01_00.prefab"),all.Single(t=>t.name==joint),false);
            piece.transform.SetLocalPositionAndRotation(new Vector3(x,0,0),Quaternion.identity);
            foreach(var s in piece.GetComponentsInChildren<MonoBehaviour>(true).Reverse()) if(s) Object.DestroyImmediate(s);
            foreach(var a in piece.GetComponentsInChildren<Animator>(true)) a.enabled=false;
            foreach(var t in piece.GetComponentsInChildren<Transform>(true)) GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            piece.SetActive(false);
            return piece;
        }
        o.ribbon=Accessory("neck","cf_J_Spine03_s",0);
        o.watch=Accessory("hand","cf_J_Hand_Wrist_s_L",-.04495126f);
        if(!acc.TryGetValue(4,out int neck) || neck!=0) o.accessories[4]=1;
        if(!acc.TryGetValue(10,out int wrist) || wrist!=0) o.accessories[10]=1;
        UnityEngine.Debug.Log($"PC_OUTFIT_BUILD {p.gameObject.scene.name} saved={string.Join(",",o.configured)} bindings={countBones} originalMask={o.tiles.Length} autoDefault={o.automaticByDefault}");
        return o;
    }
}
