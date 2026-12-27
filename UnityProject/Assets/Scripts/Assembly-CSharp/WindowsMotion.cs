using UnityEngine;
using HUD=WindowsCommandPanel;

public sealed partial class WindowsPlay
{
    float SpeedW => (drive==2 || drive==4 ? speed : 0)*2-1;
    float SpeedS => (drive==3 ? speed : 0)*2-1;
    float MotionValue => motion*2-1;
    float motion,nextMotion,startedMotion,nextHandLog;
    bool alternate,forced,inside,achieved,second;
    int demoWheel,externalCount;
    bool Waiting => playing.EndsWith("_A",System.StringComparison.Ordinal);
    void PairReport()
    {
        UnityEngine.Debug.Log($"PC_PAIR index={id} action={action} state={playing} partner={partner.currentState} nt={sampleTime:F3} frames={pairs} male={pairTravel:F4} female={travel:F4}");
    }
    void Parameters()
    {
        anim.SetFloat("pose",pose);
        anim.SetFloat("speed_W",SpeedW);
        anim.SetFloat("speed_S",SpeedS);
        anim.SetFloat("motion",MotionValue);
    }
    void Branch(string name)
    {
        var hash=Animator.StringToHash("Base Layer."+name);
        if(!anim.HasState(0,hash) || !partner.machine.HasState(0,hash))
        {
            UnityEngine.Debug.LogError("PC_MOTION missing paired branch "+name);
            return;
        }
        if(name.StartsWith("Orgasm") && !name.EndsWith("_A"))
        {
            feedback.oldFinish=feedback.oldFinishBreath=name=="OrgasmF_IN"?0:name=="OrgasmS_IN"?3:name.EndsWith("_OUT")?2:1;
            feedback.achieved=achieved;
            feedback.RequestVoice();
        }
        if(name=="Pull") feedback.oldFinishBreath=4;
        drive=5;
        speed=0;
        State(name);
        UnityEngine.Debug.Log($"PC_MOTION index={id} state={name} graph={src.controller.name}");
    }
    void Command(int command)
    {
        if(exiting || !ready) return;
        if(command==HUD.Exit) { Exit(); return; }
        if(anim.IsInTransition(0) || Age-change<duration) return;
        if(command==HUD.Pose) { Respond("pose"); return; }
        if(command==HUD.Faster || command==HUD.Slower)
        {
            float delta=panel.wheelDelta;
            if(delta==0) delta=command==HUD.Faster?.25f:-.25f;
            if(playing=="Orgasm_IN_A")
            {
                if(delta<0) Branch("Pull"); else StartLoop(false);
            }
            else if(drive>=2 && drive<=4) Adjust(delta);
            else return;
        }
        else if(command==HUD.Primary && (drive==0 || (Waiting && playing!="Orgasm_IN_A")))
        {
            if(feedback.speaking) return;
            StartLoop(id==16 && (src.mode==0 || src.mode==3));
        }
        else if(drive==4)
        {
            if(id==15)
            {
                if(command==HUD.Secondary) Branch("Orgasm_OUT");
                else if(src.mode!=0 && !panel.firstVisit)
                {
                    second=achieved ? UnityEngine.Random.Range(0,2)!=0 : feedback.request==1;
                    achieved=true;
                    Branch("Orgasm_IN");
                }
                else return;
            }
            else if(command==HUD.Primary)
            {
                inside=true;
                Branch(progress>=.70f ? "OrgasmS_IN" : "OrgasmM_IN");
                progress=0;
                forced=false;
            }
            else if(!panel.firstVisit) { externalCount++; Branch("OrgasmM_OUT"); forced=false; }
            else return;
        }
        else return;
        if(HandMode && (command==HUD.Faster || command==HUD.Slower) && Time.unscaledTime<nextHandLog) return;
        if(HandMode) nextHandLog=Time.unscaledTime+.25f;
        events++;
        UnityEngine.Debug.Log($"PC_INPUT index={id} command={command} state={playing} speed={speed:F2} event={events}");
    }
    void StartLoop(bool intro)
    {
        startedMotion=Age;
        speed=motion=0;
        alternate=false;
        nextMotion=Age+UnityEngine.Random.Range(3f,5f);
        Drive(intro?1:2);
    }
    void Adjust(float delta)
    {
        if(drive==4 && id==15 && !HandMode) speed=delta;
        else speed+=delta;
        if(speed>1 && drive<4) { speed=0; Drive(drive+1); }
        if(speed<0 && drive>2) { speed=1; Drive(drive-1); }
        speed=Mathf.Clamp01(speed);
    }
    void MotionTick(float t)
    {
        pose=Mathf.MoveTowards(pose,phase,Time.deltaTime*1.8f);
        if(!anim.IsInTransition(0) && t-change>=duration)
        {
            float nt=anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
            if(drive==1 && nt>=1) Drive(2);
            else if(drive==5 && nt>=1 && !Waiting)
            {
                switch(playing)
                {
                    case "Orgasm_OUT": if(panel.firstVisit) Exit(); else Branch("Orgasm_OUT_A"); break;
                    case "Orgasm_IN": Branch(second?"Vomit_IN":"Drink"); break;
                    case "Drink": Branch("Drink_A"); break;
                    case "Vomit_IN": Branch("Vomit_OUT"); break;
                    case "Vomit_OUT": Branch("Vomit_A"); break;
                    case "OrgasmM_OUT": inside=false; Branch("OrgasmM_OUT_A"); break;
                    case "Pull": Branch(inside?"Drop":"OrgasmM_OUT_A"); break;
                    case "Drop": if(nt>=4) { inside=false; Branch("OrgasmM_OUT_A"); } break;
                    default: if(panel.firstVisit) Exit(); else Branch("Orgasm_IN_A"); break;
                }
            }
            else if(drive>=2 && drive<=4)
            {
                if(drive<4 && t>=nextMotion)
                {
                    alternate=!alternate;
                    nextMotion=t+UnityEngine.Random.Range(3f,5f);
                }
                motion=Mathf.MoveTowards(motion,alternate?1:0,Time.deltaTime);
                if(id==16 && !panel.firstVisit)
                {
                    if(drive==(progress<.3f?2:progress<.7f?3:4)) progress=Mathf.Clamp01(progress+Time.deltaTime*.01f);
                    if(!forced && progress>=.7f && drive<4) { speed=0; Drive(4); forced=true; }
                    if(drive==4 && progress>=1) { progress=0; forced=false; Branch("OrgasmF_IN"); }
                }
                if(autoPlay && demoWheel<6 && t>=startedMotion+1.7f+.42f*demoWheel)
                {
                    Command(HUD.Faster);
                    demoWheel++;
                }
            }
        }
        Parameters();
        panel.Refresh(playing,progress,speed,phase!=0);
    }
}
