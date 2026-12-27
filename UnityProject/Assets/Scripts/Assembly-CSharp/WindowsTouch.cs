using UnityEngine;

public sealed partial class WindowsPlay
{
    int technique;
    float actionClock,loopRate=1;
    bool invited;
    string ActionName()
    {
        string key=phase==1?"LoopA":phase==2?"LoopB":phase==3?(alternate?"XtcB":"XtcA"):phase==4?"After":"Wait";
        return key+"_"+technique.ToString("D2");
    }
    void SetAction()
    {
        State(ActionName());
        Hint();
        UnityEngine.Debug.Log($"PC_ACTION index={id} motion={playing} rate={loopRate:F2}");
    }
    void CycleAction(bool next)
    {
        if(phase==3) return;
        int count=id==19?3:4;
        if(phase==0 || phase==4) technique=(technique+count+(next?1:-1))%count;
        else phase=3-phase;
        SetAction();
    }
    void ActionTick()
    {
        if(!HandMode && !autoPlay && phase!=3)
        {
            bool next=Input.GetKeyDown(KeyCode.RightArrow) || Input.GetMouseButtonDown(2) || Input.GetKeyDown(KeyCode.JoystickButton3);
            bool prev=Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.JoystickButton2);
            if(next || prev) CycleAction(next);
        }
        if(id!=19) return;
        bool loop=phase==1 || phase==2;
        float dt=Time.deltaTime;
        if(loop)
        {
            var wheel=HandMode ? 0 : Input.GetAxis("Mouse ScrollWheel")*.8f;
            if(!HandMode && Input.GetKeyDown(KeyCode.UpArrow)) wheel+=.25f;
            if(!HandMode && Input.GetKeyDown(KeyCode.DownArrow)) wheel-=.25f;
            loopRate=Mathf.Clamp(loopRate+wheel,.75f,5);
            progress+=dt*Mathf.Lerp(.025f,.10f,Mathf.InverseLerp(.75f,5,loopRate));
            if(progress>=1)
            {
                alternate=phase==2;
                phase=3;
                SetAction();
            }
        }
        else if(phase==3 && actionClock>=current.length)
        {
            phase=4;
            progress=0;
            SetAction();
        }
        else progress=Mathf.MoveTowards(progress,0,dt*.05f);
        actionClock+=dt*(phase==3?.7f:loop?loopRate:1);
    }
    void KissTick(float t)
    {
        if(!invited && t>.6f && phase==0) { invited=true; State(src.states[0],.5f); }
        var origin=player.eye.transform.TransformPoint(new Vector3(0,-.06f,.02f));
        float distance=Vector3.Distance(mouth.position,origin);
        if(distance<.10f && !close && phase==0) { close=true; Respond("proximity"); }
        if(distance>.15f && close && phase!=0) { close=false; Respond("separate"); }
        if(phase==1 && t-change>1 && playing==src.states[1]) State(src.states[2],.5f);
        if(phase==0 && t-change>=current.length && playing==src.states[3]) State(src.states[4],.5f);
    }
}
