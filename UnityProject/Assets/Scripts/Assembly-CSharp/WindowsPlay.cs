using System;
using UnityEngine;
using UnityEngine.UI;

// The actor keeps the supplied PC state machine. Only its inputs (XR gaze,
// proximity, simulator pointer and buttons) and bundle references are adapted.
[DefaultExecutionOrder(130)]
public sealed partial class WindowsPlay : MonoBehaviour
{
    [Serializable] public class Source
    {
        public RuntimeAnimatorController controller,male;
        public int mode;
        public AnimationClip reference,face;
        public AnimationClip[] poses,feedback;
        public string idle;
        public string[] states,standby;
        public Vector3 body,camera;
        public Quaternion rotation;
        public float yaw;
    }
    public Source[] sources;
    public WindowsFeedback feedback;
    public WindowsPartner partner;
    public WindowsCommandPanel panel;
    public WindowsOutfit outfit;
    string playing;
    float sampleTime,progress;
    int pairs;
    float pairTravel;
    Vector3 partnerHead,partnerL,partnerR;
    public LessonPlayer player;
    public Font font;
    public int id,action;
    public bool night,autoPlay,ready;
    public bool HandMode {get;private set;}
    public bool HandActive => HandMode && ready && !exiting && !settling;
    public bool HandBusy => (feedback && feedback.speaking && drive==0) || anim.IsInTransition(0) || Age-change<duration;
    public bool HandLoop => phase==1 || phase==2;
    public float HandRate => loopRate;
    public int SpatialSpeed => Mathf.RoundToInt((id==19?loopRate:speed)*100);
    public int SpatialFlags => (HandBusy?1:0) | ((panel?drive==4:HandLoop)?2:0) | ((panel && phase!=0)?4:0);
    // A physical press may only invoke the same command as its desktop counterpart.
    public void HandCommand(int code,float axisStep)
    {
        if(!HandActive) return;
        if(panel) { panel.HandPress(code,axisStep); return; }
        if(code==WindowsCommandPanel.Exit) { Exit(); return; }
        if(phase==3) return;
        switch(code)
        {
            case WindowsCommandPanel.Primary: Respond("hand"); break;
            case WindowsCommandPanel.Secondary: if(HandLoop) Respond("hand"); break;
            case WindowsCommandPanel.Pose: CycleAction(true); break;
            case WindowsHandInput.PreviousAction: CycleAction(false); break;
            case WindowsCommandPanel.Faster:
            case WindowsCommandPanel.Slower:
                if(id==19 && HandLoop) loopRate=Mathf.Clamp(loopRate+axisStep,.75f,5);
                break;
        }
    }
    public Action finished;
    public Transform left,right,nose,mouth;
    public GameObject defaultRoom,alternateRoom,extraRoom;
    public bool defaultNight,selectedLesson;
    public AudioSource sound;
    public AudioClip env;
    public AudioClip[] lines;
    public AnimationClip responseFace;
    readonly LessonGesture gesture=new LessonGesture();
    Source src;
    Animator anim;
    Transform[] bones;
    struct Bone { public Vector3 pos; public Quaternion rot; }
    Bone[] previous,transition;
    AnimationClip current;
    float duration;
    void Cache(Bone[] saved=null)
    {
        var previous=saved ?? this.previous;
        for(int i=0;i<bones.Length;i++)
        {
            previous[i].pos=bones[i].localPosition;
            previous[i].rot=bones[i].localRotation;
        }
    }
    void Blend(float f,Bone[] saved=null)
    {
        var previous=saved ?? this.previous;
        for(int i=0;i<bones.Length;i++)
        {
            var b=bones[i];
            b.SetLocalPositionAndRotation(Vector3.Lerp(previous[i].pos,b.localPosition,f),
                Quaternion.Slerp(previous[i].rot,b.localRotation,f));
        }
    }
    // Extracted Unity 5 avatars can report a valid state but fail to
    // rebind in Mecanim. Use the original named paths on the clothed rig.
    void Sample()
    {
        float t=Mathf.Max(0,Age-change);
        float raw=id==19 ? actionClock : t;
        bool once=id==28 || (H && drive==1) || (id==17 && (playing==src.states[0] || playing==src.states[3]));
        float u=once ? Mathf.Min(current.length,raw):Mathf.Repeat(raw,current.length);
        sampleTime=u/current.length;
        // Read the weights of the PC controller's
        // nested blend tree. The graph runs without a Windows Avatar.
        if(H)
        {
            clips.Clear();
            anim.GetCurrentAnimatorClipInfo(0,clips);
            float sum=0;
            float nt=anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
            foreach(var info in clips)
            {
                if(info.weight<.001f || !info.clip) continue;
                if(sum>0) Cache();
                float at=sampleTime=drive==1 || (drive==5 && !Waiting && playing!="Drop") ? Mathf.Clamp01(nt) : Mathf.Repeat(nt,1);
                info.clip.SampleAnimation(player.body,at*info.clip.length);
                sum+=info.weight;
                if(sum>info.weight) Blend(info.weight/sum);
            }
            if(sum>0) return;
        }
        current.SampleAnimation(player.body,u);
        if(H && drive==0 && src.poses.Length>1 && pose>.001f)
        {
            Cache();
            var next=src.poses[1];
            next.SampleAnimation(player.body,u/current.length*next.length);
            Blend(pose);
        }

    }
    Vector3 head0,hand0;
    float start,change,nextInput,travel,pose;
    int phase,step,events;
    bool close,exiting;
    Text status;
    int drive;
    float speed;
    readonly System.Collections.Generic.List<AnimatorClipInfo> clips=new System.Collections.Generic.List<AnimatorClipInfo>(12);
    bool H => id==15 || id==16;
    float Age => Time.unscaledTime-start;
    void Start()
    {
        start=Time.unscaledTime;
        player.books.Sample(0,0);
        player.look.target=player.eye.transform;
        player.look.ptnNo=1;
        var envSource=gameObject.AddComponent<AudioSource>();
        envSource.clip=env;
        envSource.volume=.16f;
        envSource.loop=true;
        envSource.Play();
        var body=player.body;
        bones=Array.FindAll(body.GetComponentsInChildren<Transform>(true),
            b=>b.name.StartsWith("cf_J_") && !b.IsChildOf(player.head));
        previous=new Bone[bones.Length];
        transition=new Bone[bones.Length];
        anim=new GameObject("PC state machine").AddComponent<Animator>();
        anim.enabled=true;
        anim.applyRootMotion=false;
        anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        int choice=action>=0 && action<sources.Length ? action:0;
        if(extraRoom && choice==sources.Length-1)
        {
            defaultRoom.SetActive(false);
            extraRoom.SetActive(true);
        }
        else if(selectedLesson && alternateRoom && defaultNight!=night)
        {
            defaultRoom.SetActive(false);
            alternateRoom.SetActive(true);
        }
        src=sources[choice];
        body.transform.SetPositionAndRotation(src.body,Quaternion.Euler(0,src.yaw,0));
        outfit.Begin(id>=28 || (extraRoom && extraRoom.activeSelf));
        if(partner) partner.Configure(src.male,body.transform);
        if(panel)
        {
            panel.firstVisit=selectedLesson && choice!=sources.Length-1 && PlayerPrefs.GetInt(VisitKey,0)==0;
            feedback.firstVisit=panel.firstVisit;
            feedback.Begin(choice);
        }
        playing=src.idle;
        anim.runtimeAnimatorController=src.controller;
        anim.Rebind();
        if(H) Parameters();
        anim.Play(src.idle,0,0);
        anim.Update(0);
        if(!anim.GetCurrentAnimatorStateInfo(0).IsName(src.idle))
        {
            UnityEngine.Debug.LogError("PC_PLAY failed to start "+src.controller.name+"/"+src.idle);
            return;
        }
        // TrueLesson sets its action before entering the instruction page.
        // Keep the optical pose intact when choosing a different VRcam record.
        current=src.reference;
        Sample();
        if(id==28 && lines.Length>0) sound.PlayOneShot(lines[0]);
        head0=player.head.position; hand0=left.position;
        ready=true;
        var shell=GetComponent<WindowsShell>();
        HandMode=shell.UseNativeMenus && (H || id==18 || id==19);
        if(panel) panel.command=Command;
        if(HandMode)
        {
            autoPlay=false;
            gameObject.AddComponent<WindowsHandInput>().Begin(this,shell);
        }
        else
        {
            if(!panel) AddHint();
            OpenPad();
        }
        UnityEngine.Debug.Log($"PC_PLAY index={id} graph={src.controller.name} action={choice} state={src.idle} head={head0:F3} nose={nose.position:F3} eye={player.eye.transform.position:F3}");
    }

    void AddHint()
    {
        var box=new GameObject("Simulator controls",typeof(RectTransform),typeof(Canvas),typeof(Image)).GetComponent<Image>();
        var cv=box.GetComponent<Canvas>();
        var r=box.rectTransform;
        r.SetParent(player.eye.transform,false);
        cv.renderMode=RenderMode.WorldSpace;
        cv.worldCamera=player.eye;
        r.localScale=Vector3.one*.00025f;
        r.sizeDelta=new Vector2(1300,94);
        r.localPosition=new Vector3(0,-.144f,.38f);
        box.color=new Color(.03f,.065f,.12f,.78f);
        status=new GameObject("Controls",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
        status.rectTransform.SetParent(r,false);
        status.rectTransform.sizeDelta=r.sizeDelta;
        status.alignment=TextAnchor.MiddleCenter;
        status.font=font;
        status.fontSize=46;
        Hint();
    }
    void Hint()
    {
        if(!status) return;
        string label=H ? (phase==0 ? "切换姿势" : "恢复姿势") : id==17 ? (phase==0 ? "靠近" : "退后") :
            id==28 ? "继续" : id==29 ? "互动" : "切换动作";
        if(H)
        {
            status.fontSize=40;
            status.text="空格  "+label+"    ·    ↑ ↓  "+(drive==0?"开始动作":"调节速度")+"    ·    N  "+(autoPlay?"下一场":"返回标题");
            return;
        }
        if(id==18 || id==19)
        {
            status.fontSize=36;
            status.text="空格  "+(phase==0 || phase==4?"开始":"停止")+"     ← →  切换动作     "+(id==19?"↑ ↓  速度     ":"")+"N  "+(autoPlay?"下一场":"返回标题");
            return;
        }
        status.text="点击 / 空格  "+label+"     ·     N  "+(autoPlay || id==28 ? "下一场" : "返回标题");
    }
    void State(string name,float blend=.25f)
    {
        Cache(transition);
        if(partner) partner.Capture();
        playing=name;
        actionClock=0;
        duration=blend;
        int at=Array.IndexOf(src.states,name);
        current=at<0?src.reference:src.feedback[at];
        if(H) { Parameters(); anim.Play(name,0,0); anim.Update(0); } else anim.CrossFadeInFixedTime(name,blend,0,0);
        change=Age;
    }
    void Respond(string via)
    {
        if(exiting || !ready) return;
        events++;
        nextInput=Age+.44f;
        gesture.Reset();
        sound.PlayOneShot(player.selectSound,.45f);
        string state=src.idle;
        if(id==17)
        {
            phase=1-phase;
            state=phase==1 ? src.states[1] : playing==src.states[2] ? src.states[3] : src.idle;
            State(state,.5f);
        }
        else if(id==18 || id==19)
        {
            if(phase==3) return;
            if(phase==0 || phase==4) phase=1;
            else if(autoPlay && phase==1) phase=2;
            else phase=0;
            state=ActionName();
            State(state);
        }
        else if(H)
        {
            phase=1-phase;
            state=playing+" pose="+phase;
        }
        else if(id==28)
        {
            if(phase>0) { Exit(); return; }
            phase++;
            if(lines.Length>1) sound.PlayOneShot(lines[1]);
            state="voice 2";
        }
        else
        {
            phase=(phase+1)%(id==17 ? 2:src.states.Length+1);
            state=phase==0 ? src.idle:src.states[phase-1];
            State(state,id==17?.5f:.25f);
        }
        Hint();
        UnityEngine.Debug.Log($"PC_INPUT index={id} from={via} action={state} event={events}");
    }
    // LoadSceneAsync may hold Unity's asset lock while FMOD decodes the next
    // bank. Stop reading the outgoing clip before requesting that scene.
    public void PrepareForTransition()
    {
        exiting=true;
        ready=false;
        if(panel) panel.command=null;
        if(feedback) feedback.enabled=false;
    }
    void Exit()
    {
        if(exiting) return;
        if(H && selectedLesson && !autoPlay && !panel.firstVisit && !settling)
        {
            Settle();
            return;
        }
        exiting=true;
        if(selectedLesson && !autoPlay && id<=19 && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VRK_PC_CHECK")))
        {
            PlayerPrefs.SetInt(VisitKey,1+PlayerPrefs.GetInt(VisitKey,0));
            PlayerPrefs.Save();
        }
        if(partner) PairReport();
        UnityEngine.Debug.Log($"PC_PLAY_END index={id} inputs={events} displacement={travel:F4} seconds={Age:F1}");
        finished?.Invoke();
    }
    void Drive(int to)
    {
        drive=Mathf.Clamp(to,0,src.states.Length);
        string next=drive==0 ? src.idle : src.states[drive-1];
        State(next);
        Hint();
        UnityEngine.Debug.Log($"PC_MOTION index={id} state={next} graph={src.controller.name}");
    }
    void Update()
    {
        if(!ready || exiting) return;
        float t=Age;
        if(settling)
        {
            if(t-settleStart>.5f && !feedback.speaking) Exit();
            return;
        }
        if(!HandMode) PollPad();
        if(exiting || settling) return;
        if(!HandMode && Input.GetKeyDown(KeyCode.C)) outfit.Toggle();
        if(H) MotionTick(t);
        if(exiting) return;
        if(id==17) KissTick(t);
        else if(id==18 || id==19) ActionTick();
        if(!HandMode && !panel && t>nextInput)
        {
            var e=player.eye.transform.localEulerAngles;
            int input=gesture.Push(t,e.x,e.y);
            if(Input.GetKeyDown(KeyCode.N)) { Exit(); return; }
            if(Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.JoystickButton0) || ((id==19 || id==18) && phase!=0 && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton1))))
                Respond("select");
            else if(!autoPlay && !WindowsShell.AutoInput && input!=0)
            {
                if(input>0) Respond("nod"); else Exit();
            }
        }
        if(id==28 && phase==0 && t>=3.1f) Respond("ADV");
        if(!HandMode && autoPlay)
        {
            if(id!=28 && step<2 && t>=2.2f+step*2.6f)
            {
                int sign=WindowsShell.Replay(gesture,t,step==1);
                if(sign!=0) { step++; if(H) Command(step==1?WindowsCommandPanel.Pose:WindowsCommandPanel.Primary); else Respond(sign>0?"nod":"shake"); }
            }
            if(H && step==2 && drive==0 && t>4.9f && !feedback.speaking) Command(WindowsCommandPanel.Primary);
            if(t>(id==28?10.9f:H?(drive==0?18:Mathf.Min(20,Mathf.Max(11,startedMotion+6.2f))):7.6f)) Exit();
        }
    }
    public bool goBath { get; private set; }
    bool settling;
    float settleStart;
    string VisitKey => "VRK.Lesson."+((id==15?20:id==16?30:id==17?0:10)+action);
    void Settle()
    {
        settling=true;
        settleStart=Age;
        panel.command=null;
        panel.panel.gameObject.SetActive(false);
        if(panel.gauge) panel.gauge.SetActive(false);
        foreach(var line in src.standby)
        {
            var row=line.Split('\t');
            if(row.Length<2 || row[0]!=playing || row[1]==playing) continue;
            if(row[1]=="Idle") Drive(0);
            else Branch(row[1]);
            break;
        }
        feedback.evaluating=true;
        feedback.RequestVoice();
        goBath=id==16 && externalCount>0 && !PlayerPrefs.HasKey("VRK.Played.VK_Adv:Bathroom");
        UnityEngine.Debug.Log($"PC_STANDBY index={id} state={playing} bonus={goBath}");
    }
    bool framed;
    void Frame()
    {
        framed=true;
        var cam=player.eye.transform;
        if(action!=0)
        {
            var local=cam.localPosition;
            var q=src.rotation*Quaternion.Euler(0,-cam.localEulerAngles.y,0);
            transform.SetPositionAndRotation(src.camera-q*local,q);
        }
        if(!GetComponent<WindowsShell>().simulator || !WindowsShell.AutoInput) return;
        var focus=id==19 && partner ? (player.head.position+partner.head.position)*.5f : player.head.position;
        var offset=focus-cam.position;
        float minDistance=id==19?1.08f:id==17?.56f:.64f;
        if(offset.magnitude<minDistance)
            transform.position-=cam.forward*(minDistance-offset.magnitude);
        var view=focus-Vector3.up*.055f-cam.position;
        if(view.sqrMagnitude>.01f)
            transform.rotation=Quaternion.LookRotation(view,Vector3.up)*Quaternion.Inverse(cam.localRotation);
        UnityEngine.Debug.Log($"PC_FRAME index={id} head={player.head.position:F3} camera={cam.position:F3} forward={cam.forward:F3}");
    }
    void LateUpdate()
    {
        if(!ready || exiting) return;
        Sample();
        float mix=duration<=0 ? 1 : Mathf.SmoothStep(0,1,(Age-change)/duration);
        if(mix<1) Blend(mix,transition);
        if(partner && partner.Sample(playing,sampleTime,pose,SpeedW,SpeedS,MotionValue))
        {
            if(mix<1) partner.BlendTransition(mix);
            if(pairs++==0)
            {
                partnerHead=partner.head.position;
                partnerL=partner.left.position;
                partnerR=partner.right.position;
            }
            pairTravel=Mathf.Max(pairTravel,Vector3.Distance(partnerHead,partner.head.position)+
                Vector3.Distance(partnerL,partner.left.position)+Vector3.Distance(partnerR,partner.right.position));
            if(pairs==2 || pairs%120==0) PairReport();
        }
        if(feedback) feedback.Tick(playing,sampleTime,progress,speed);
        if(!framed && Age>.13f) Frame();
        if(id==28 && framed && WindowsShell.AutoInput)
        {
            var cam=player.eye.transform;
            var aim=Quaternion.LookRotation(player.head.position-Vector3.up*.07f-cam.position);
            transform.rotation=Quaternion.Slerp(transform.rotation,aim*Quaternion.Inverse(cam.localRotation),1-Mathf.Exp(-Time.unscaledDeltaTime*5));
        }
        var clip=responseFace && phase!=0 ? responseFace : src.face;
        if(clip) clip.SampleAnimation(player.face,Mathf.Repeat(Mathf.Max(0,Age-change),Mathf.Max(.01f,clip.length)));
        travel=Mathf.Max(travel,Vector3.Distance(head0,player.head.position)+Vector3.Distance(hand0,left.position));
    }
}
