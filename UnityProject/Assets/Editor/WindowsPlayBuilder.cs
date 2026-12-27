using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEngine;
using Object=UnityEngine.Object;

public static class WindowsPlayBuilder
{
    const string Data="Assets/Bundles/assetbundle/";
    const string Anim="animator/female/";
    static T Load<T>(string path) where T:Object => AssetDatabase.LoadAssetAtPath<T>(Data+path) ??
        throw new BuildFailedException("PC_PLAY missing "+path);
    static AnimatorController Graph(string path) => Load<AnimatorController>(path+".controller");
    static Motion State(AnimatorController graph,string name)
    {
        var s=graph.layers[0].stateMachine.states.Select(x=>x.state).FirstOrDefault(x=>x && x.name==name);
        if(!s || !s.motion) throw new BuildFailedException("Missing motion "+graph.name+"/"+name);
        return s.motion;
    }
    static AnimationClip Face(LessonPlayer p,string path,string name)
    {
        var m=State(Graph(path),name);
        return WindowsArrivalBuilder.ResolveFace(p.face,Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(m)));
    }

    public static WindowsPlay Attach(LessonPlayer p,int index,Font font)
    {
        var a=p.gameObject.AddComponent<WindowsPlay>();
        a.player=p;
        a.font=font;
        a.id=index;
        a.outfit=WindowsOutfitBuilder.Attach(p);
        a.partner=WindowsPartnerBuilder.Attach(p,index);
        a.feedback=WindowsFeedbackBuilder.Attach(p,index);
        if(index==15 || index==16) a.panel=WindowsCommandPanelBuilder.Attach(p,index,font);
        a.sound=p.gameObject.AddComponent<AudioSource>();
        a.sound.playOnAwake=false;
        a.env=index>=28 ? Load<AudioClip>("sound/data/env/env_bathroom.ogg") : p.ambient;
        var bones=p.body.GetComponentsInChildren<Transform>(true);
        a.left=bones.Single(t=>t.name=="cf_J_Hand_L");
        a.right=bones.Single(t=>t.name=="cf_J_Hand_R");
        a.nose=bones.Single(t=>t.name=="cf_J_Nose_t");
        if(index==17) a.mouth=bones.Single(t=>t.name=="cf_J_MouthBase_tr");
        var list=new List<WindowsPlay.Source>();
        void Add(AnimatorController graph,string initial,Vector3 cam,Quaternion rot,Vector3 body,float yaw,string[] reactions,AnimationClip face,AnimatorController male=null,int mode=0)
        {
            var m=State(graph,initial);
            while(m is BlendTree tree) m=tree.children[0].motion;
            if(!(m is AnimationClip clip) || !clip || clip.length<=0 || !AnimationUtility.GetCurveBindings(clip).Any(b=>b.path.Contains("cf_J_Head")))
                throw new BuildFailedException("PC_PLAY skeleton "+graph.name+" "+initial);
            foreach(var reaction in reactions) State(graph,reaction);
            var baseMotion=State(graph,initial);
            var poses=baseMotion is BlendTree bt ? bt.children.Select(c=>c.motion).OfType<AnimationClip>().ToArray():new[]{clip};
            AnimationClip First(string name)
            {
                Motion m1=State(graph,name);
                while(m1 is BlendTree tr) m1=tr.children[0].motion;
                return (AnimationClip)m1;
            }
            var feedback=reactions.Select(First).ToArray();
            list.Add(new WindowsPlay.Source{controller=graph,male=male,mode=mode,idle=initial,reference=clip,face=face,poses=poses,feedback=feedback,
                states=reactions,camera=cam,rotation=rot,body=body,yaw=yaw});
        }
        if(index==15 || index==16)
        {
            string group=index==15?"houshi":"sonyu";
            foreach(string dir in new[]{"00","01"})
            {
                string root="list/vrkanojo/h/"+dir+"/";
                var table=Load<TextAsset>(root+"AnimationInfo_"+group+".txt");
                foreach(var row in table.text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
                {
                    var c=row.TrimStart('\uFEFF').Split('\t');
                    if(int.Parse(c[0])!=list.Count) throw new BuildFailedException(table.name+" action order");
                    var v=Load<TextAsset>(root+c[12]+".txt").text.TrimStart('\uFEFF').Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)
                        .Select(x=>float.Parse(x,CultureInfo.InvariantCulture)).ToArray();
                    var cam=new Vector3(v[0],v[1],v[2]);
                    var rot=new Quaternion(v[3],v[4],v[5],v[6]);
                    var graph=Graph(Anim+"h/"+(dir=="01"?"01/":"")+group+"/"+c[6]);
                    // LoadCharaPosition selects the node named after the female controller.
                    var anchor=Load<GameObject>("h/obj/"+dir+"/position.prefab").transform.Find(c[6]);
                    if(!anchor) throw new BuildFailedException("No PC anchor for "+c[6]);
                    Add(graph,"Idle",cam,rot,anchor.position,anchor.eulerAngles.y,
                        new[]{ index==15 ? "Idle_WLoop" : "Insert", "WLoop", "SLoop","OLoop" },null,
                        Graph("animator/male/h/"+(dir=="01"?"01/":"")+group+"/"+c[2]),int.Parse(c[11]));
                    var entry=list[list.Count-1];
                    entry.standby=Load<TextAsset>(root+$"standby_{index-13:00}_{list.Count-1:00}.txt").text.TrimStart('\uFEFF')
                        .Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries);
                }
            }
            a.extraRoom=WindowsOverviewBuilder.Room("02");
            a.extraRoom.SetActive(false);

        }
        else if(index==17)
        {
            Add(Graph("kiss/AC_kiss"),"Wait",new Vector3(0,1.486f,-.75f),Quaternion.Euler(0,90,0),new Vector3(.45f,0,-.75f),-90,
                new[]{"Kiss Light In","Kiss Light Loop","Kiss Deep Loop","Kiss Deep End In","Kiss Deep End Loop"},Face(p,"kiss/Face_Kiss","face_wait"));
            a.responseFace=Face(p,"kiss/Face_Kiss","face_kiss_light");
        }
        else if(index==18 || index==19)
        {
            var third=index==19;
            Add(Graph(Anim+"h/aibu/vk_aibu_f_00_000_00_motion"),"Wait_00",
                third?new Vector3(.639f,1.2f,-1.413f):new Vector3(.6f,1.2f,-.9f),Quaternion.Euler(0,third?25.34f:90,0),
                new Vector3(1,0,-.9f),-90,Enumerable.Range(0,third?3:4).SelectMany(n=>new[]{"Wait","LoopA","LoopB","XtcA","XtcB","After"}.Select(k=>k+"_"+n.ToString("D2"))).ToArray(),Face(p,Anim+"face/00/vk_aibu_00_000_00_face","face_caress_wait_01"),
                third ? Graph("animator/male/h/aibu/vk_aibu_m_00_000_00_motion") : null);
        }
        else if(index==28)
        {
            var sheet=Load<ExcelData>("command/01/vk_adv_00_001_00.asset");
            if(!sheet.list.Any(l=>l.list.Count>1 && l.list[0]=="@set anime" && l.list[1]=="vk_01_001_00"))
                throw new BuildFailedException("PC bathroom opening");
            Add(Graph(Anim+"vk/01/vk_adv_00_001_00_motion"),"vk_01_001_00",new Vector3(.397f,1.61f,.267f),
                Quaternion.Euler(0,180,0),new Vector3(0,0,-.614f),0,new string[0],
                Face(p,Anim+"face/01/vk_adv_00_001_00_face","vk_face_01_000_00_00"));
            a.lines=sheet.list.Where(l=>l.list.Count>1 && l.list[0]=="@voice").Take(2)
                .Select(l=>Load<AudioClip>("sound/data/pcm/vk/00/001/00/"+l.list[1]+".ogg")).ToArray();
        }
        else
        {
            var graph=Graph(Anim+"vk/01/vk_interactive_00_001_00_motion");
            Add(graph,"vk_01_002_00",new Vector3(.418f,1.1f,.612f),Quaternion.Euler(0,180,0),new Vector3(.088f,.034f,.081f),0,
                new[]{"vk_01_002_01","vk_01_002_02"},Face(p,Anim+"face/01/vk_interactive_00_001_00_face","h_i_01_002_00_00"));
        }
        if(index==18 || index==19) a.responseFace=Face(p,Anim+"face/00/vk_aibu_00_000_00_face","face_caress_lo_02");
        if(index<=19)
        {
            a.defaultRoom=p.seat.root.gameObject;
            a.defaultNight=index==16 || index==18;
            a.alternateRoom=WindowsOverviewBuilder.Room(a.defaultNight ? "00":"01");
            a.alternateRoom.SetActive(false);
        }
        a.sources=list.ToArray();
        var src=a.sources[0];
        p.transform.SetPositionAndRotation(src.camera,src.rotation);
        p.body.transform.SetPositionAndRotation(src.body,Quaternion.Euler(0,src.yaw,0));
        src.reference.SampleAnimation(p.body,0);
        UnityEngine.Debug.Log($"PC_PLAY_BUILD {index} graph={src.controller.name} actions={list.Count} head={p.head.position:F3} nose={a.nose.position:F3} camera={src.camera:F3}");
        WindowsContactBuilder.Attach(a,index);
        return a;
    }
}
