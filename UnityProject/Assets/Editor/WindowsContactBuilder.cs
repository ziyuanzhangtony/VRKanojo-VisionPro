using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Xml;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using Pose=WindowsContact.Pose;
using Zone=WindowsContact.Zone;
using Profile=WindowsContact.Profile;

// Run after the actor is built but while the source scene volumes still exist.
public static class WindowsContactBuilder
{
    static readonly string[] axes={"No","Up","Down","Left","Right","Forward","Back"};
    static readonly string[] layers={"BustL","BustR","HipL","HipR","Asoko"};

    // The exported PC pose clips contain the entire skeleton including the head.
    // Sample only the original contact layer's tracks on a temporary hierarchy
    // with their source paths. Never sample a contact clip onto the live actor.
    static Dictionary<string,Pose> Read(AnimationClip clip)
    {
        var result=new Dictionary<string,Pose>();
        var temp=new GameObject("PC contact sample");
        var nodes=new Dictionary<string,Transform>();
        try
        {
            foreach(var binding in AnimationUtility.GetCurveBindings(clip))
            {
                if(binding.type!=typeof(Transform)) continue;
                string path=binding.path;
                string name=path.Substring(path.LastIndexOf('/')+1);
                if(nodes.ContainsKey(name) || !(name.StartsWith("cf_J_Mune0",StringComparison.Ordinal)
                    || name=="cf_J_Siri_L" || name=="cf_J_Siri_R" || name=="cf_J_Kokan")) continue;
                var current=temp.transform;
                foreach(var part in path.Split('/'))
                {
                    var child=current.Find(part);
                    if(!child)
                    {
                        child=new GameObject(part).transform;
                        child.SetParent(current,false);
                    }
                    current=child;
                }
                nodes.Add(name,current);
            }
            clip.SampleAnimation(temp,0);
            foreach(var pair in nodes) result.Add(pair.Key,new Pose(pair.Value));
        }
        finally { UnityEngine.Object.DestroyImmediate(temp); }
        return result;
    }

    // The PC third-person scene uses the same female controller as aibu,
    // but contains only the command UI. Borrow the local sphere geometry
    // at export time. All transforms must come from the destination actor.
    static Zone[] ReadZones(Scene scene, int count)
    {
        var volumes=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SphereCollider>(true)).ToArray();
        var result=new Zone[count];
        for(int i=0;i<count;i++)
        {
            var name="BodyCaressGrabbable_"+layers[i];
            var sphere=volumes.SingleOrDefault(s=>s.name==name);
            if(!sphere || sphere.radius<=0) throw new BuildFailedException("Missing PC sphere "+scene.name+"/"+name);
            var local=sphere.transform;
            var scale=local.localScale;
            result[i]=new Zone {
                radius=sphere.radius*Mathf.Max(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z)),
                offset=local.localPosition+local.localRotation*Vector3.Scale(sphere.center,scale)
            };
        }
        return result;
    }

    static Zone[] AibuZones()
    {
        const string source="Assets/WindowsScenes/aibu.unity";
        var scene=SceneManager.GetSceneByPath(source);
        if(scene.IsValid() && scene.isLoaded) return ReadZones(scene,layers.Length);
        scene=EditorSceneManager.OpenScene(source,OpenSceneMode.Additive);
        try { return ReadZones(scene,layers.Length); }
        finally { EditorSceneManager.CloseScene(scene,true); }
    }

    public static WindowsContact Attach(WindowsPlay play,int id)
    {
        bool aibu=id==18 || id==19;
        if(id!=15 && id!=16 && !aibu) return null;
        var contact=play.gameObject.AddComponent<WindowsContact>();
        var nodes=play.player.body.GetComponentsInChildren<Transform>(true);
        Transform Bone(string name) => nodes.FirstOrDefault(t=>t.name==name)
            ?? throw new BuildFailedException("Missing PC contact transform "+name);
        var rig=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/prefabs/VRKanojo_CameraRig.prefab");
        // Use the PC palm grab radius around the tracked contact point.
        contact.handRadius=.024f;
        if(rig)
        {
            var source=rig.GetComponentInChildren<VRKanojoTouch.Hand>(true);
            if(source)
            {
                var prop=new SerializedObject(source).FindProperty("m_grabVolumes");
                if(prop!=null && prop.arraySize>0 && prop.GetArrayElementAtIndex(0).objectReferenceValue is CapsuleCollider cc)
                    contact.handRadius=cc.radius;
            }
        }
        var zones=contact.zones=id==19 ? AibuZones() : ReadZones(play.gameObject.scene,aibu?layers.Length:4);
        int count=zones.Length;
        for(int i=0;i<count;i++)
        {
            string suffix=i%2==0?"_L":"_R";
            Transform joint=i<2 ? nodes.FirstOrDefault(t=>t.name=="cf_J_Mune00"+suffix) : null;
            // The original Mune00_L/R are identity children of Mune00_t_L/R.
            var parent=i<2 ? (joint?joint:Bone("cf_J_Mune00_t"+suffix)) : i<4?Bone("cf_J_Siri_s"+suffix):Bone("cf_J_Kokan");
            zones[i].parent=parent;
            zones[i].basis=i<2?parent:Bone("cf_J_Kosi02");
            zones[i].bones=i<2 ? new[]{Bone("cf_J_Mune01"+suffix),Bone("cf_J_Mune02"+suffix),Bone("cf_J_Mune03"+suffix)} :
                new[]{i<4?Bone("cf_J_Siri"+suffix):parent};
        }

        var asset=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/TextAsset/TouchBodyData_"+(aibu?"Aibu":"HoushSounyu")+".txt");
        var xml=new XmlDocument{XmlResolver=null};
        xml.LoadXml(asset.text.TrimStart('\uFEFF'));
        var records=new List<Profile>();
        var cache=new Dictionary<AnimationClip,Dictionary<string,Pose>>();
        for(int action=0;action<play.sources.Length;action++)
        {
            var graph=(AnimatorController)play.sources[action].controller;
            foreach(XmlElement row in xml.SelectNodes("/Caress/Data"))
            {
                string layer=row.GetAttribute("BodyLayerName");
                int index=Array.IndexOf(layers,layer);
                if(index<0 || index>=count) throw new BuildFailedException("Unknown PC layer "+layer);
                var machine=graph.layers.Single(l=>l.name==layer).stateMachine;
                string side=row.GetAttribute("BodySide");
                for(int h=0;h<2;h++)
                {
                    string state=row.GetAttribute("AnimeName");
                    if(side=="L" || side=="R") state+=side+(h==0?"_HandL":"_HandR");
                    var tree=(BlendTree)machine.states.Single(s=>s.state.name==state).state.motion;
                    var bones=zones[index].bones;
                    var profile=new Profile{action=action,zone=index,side=h,state=state,
                        rate=float.Parse(row.GetAttribute("MoveRate"),CultureInfo.InvariantCulture),
                        technique=int.Parse(row.GetAttribute("Technique")),samples=new Pose[7*bones.Length]};
                    var children=tree.children;
                    for(int k=0;k<7;k++)
                    {
                        string key=row.GetAttribute("MovePrefix")+"_"+axes[k];
                        var clip=(AnimationClip)children.Single(c=>c.directBlendParameter==key).motion;
                        if(!cache.TryGetValue(clip,out var data)) cache.Add(clip,data=Read(clip));
                        for(int b=0;b<bones.Length;b++)
                        {
                            if(!data.TryGetValue(bones[b].name,out var value))
                                throw new BuildFailedException("PC contact track missing "+clip.name+"/"+bones[b].name);
                            profile.samples[7*b+k]=value;
                        }
                    }
                    records.Add(profile);
                }
            }
        }
        if(aibu)
        {
            if(play.sources.Length!=1 || records.Count!=20 ||
                records.Select(p=>(p.zone,p.side,p.technique)).Distinct().Count()!=20)
                throw new BuildFailedException("Incomplete two-hand aibu profiles in "+id);
            for(int i=0;i<count;i++)
                for(int h=0;h<2;h++)
                    if(!records.Any(p=>p.zone==i && p.side==h && p.technique==0))
                        throw new BuildFailedException($"Missing default contact in {id} zone={i} hand={h}");
        }
        contact.profiles=records.ToArray();
        UnityEngine.Debug.Log($"PC_CONTACT_BUILD scene={id} zones={count} profiles={records.Count} clips={cache.Count} radius={contact.handRadius}");
        return contact;
    }
}
