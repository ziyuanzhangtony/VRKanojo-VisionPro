using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using HUD=WindowsCommandPanel;

// LateUpdate runs after the tracked room transform, both animation graphs and the face.
// ARKit returns tracking-space points. Apply the camera parent, never the eye pose twice.
[DefaultExecutionOrder(220)]
public sealed class WindowsHandInput : MonoBehaviour
{
#if UNITY_VISIONOS && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void VRKHandsStart();
    [DllImport("__Internal")] static extern int VRKHandsRead([Out] float[] buffer);
    [DllImport("__Internal")] static extern void VRKHandsStop();
    [DllImport("__Internal")] static extern void VRKUISet(int scene,int page,int speed,int flags,int tracking);
    [DllImport("__Internal")] static extern int VRKUIState();
    [DllImport("__Internal")] static extern int VRKUIPop([Out] float[] buffer);
#else
    static void VRKHandsStart() {}
    static int VRKHandsRead(float[] buffer) => -3;
    static void VRKHandsStop() {}
    static void VRKUISet(int scene,int page,int speed,int flags,int tracking) {}
    static int VRKUIState() => 0;
    static int VRKUIPop(float[] buffer) => 0;
#endif
    public const int PreviousAction=6;
    const int PrevPage=7,NextPage=8;
    const float Press=.55f, Release=.35f;
    sealed class Hand
    {
        public bool active,armed,down,grab;
        public int style;
        public float lastVisible,armedSince,pressedAt,suppressUntil;
        public void Reset()
        {
            active=armed=down=grab=false;
            style=0;
            armedSince=pressedAt=0;
        }
    }
    const int Slider=9;
    readonly float[] spatial=new float[11];
    int native=-1, pointer=-1, target=-1, capturedHands;
    float lastSample, slider, initialY;
    bool dragging;
    readonly Hand[] hands={new Hand(),new Hand()};
    readonly float[] data=new float[36];
    WindowsPlay play;
    WindowsShell shell;
    WindowsContact contacts;
    Camera eye;
    Transform origin;
    RectTransform root;
    Text info,primary,rate;
    Image[] extras=new Image[9];
    string page;
    bool running,placed,paused;
    int savedStatus=-99,lastTracked=-99,lastRate=-1;
    float began,refreshAt;
    static readonly Color normal=new Color(.065f,.103f,.16f,.90f);
    static readonly Color hot=new Color(.09f,.46f,.52f,.98f);

    public void Begin(WindowsPlay target,WindowsShell scene)
    {
        play=target; shell=scene;
        eye=play.player.eye;
        origin=eye.transform.parent;
        contacts=GetComponent<WindowsContact>();
        if(contacts) contacts.Setup(play);
        page=shell.HandTest?(shell.HandPage+1)+" / 8   ":"";
        began=Time.unscaledTime;
        running=true;
        VRKHandsStart();
        UnityEngine.Debug.Log($"PC_HAND_BEGIN index={play.id} action={play.action} contacts={(contacts?1:0)} auto={play.autoPlay} simulator={shell.simulator}");
    }

    RectTransform Rect(Transform parent,string title,float x,float y,float w,float h)
    {
        var rect=(RectTransform)new GameObject(title,typeof(RectTransform)).transform;
        rect.SetParent(parent,false);
        rect.anchoredPosition=new Vector2(x,y);
        rect.sizeDelta=new Vector2(w,h);
        return rect;
    }
    Image Surface(RectTransform r,Color color)
    {
        var image=r.gameObject.AddComponent<Image>();
        image.raycastTarget=false;
        image.color=color;
        return image;
    }
    Text Label(RectTransform r,string value,int size)
    {
        var t=Rect(r,"Label",0,0,r.rect.width,r.rect.height).gameObject.AddComponent<Text>();
        t.raycastTarget=false;
        t.font=play.font; t.fontSize=size; t.alignment=TextAnchor.MiddleCenter;
        t.color=Color.white;
        t.text=value;
        return t;
    }
    Text Button(int code,string title,float x,float y,float w)
    {
        var b=Rect(root,"Hand control "+code,x,y,w,59);
        extras[code]=Surface(b,normal);
        return Label(b,title,25);
    }
    void Layout()
    {
        if(play.panel)
        {
            if(!play.panel.visible || play.panel.panel.localScale.x>.002f) return;
            root=play.panel.panel;
        }
        else
        {
            root=Rect(null,"Hand commands",0,0,300,360);
            var canvas=root.gameObject.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=eye; canvas.sortingOrder=90;
            root.SetPositionAndRotation(eye.transform.TransformPoint(new Vector3(.196f,-.068f,.5f)),eye.transform.rotation*Quaternion.Euler(0,14,0));
            root.localScale=Vector3.one*.00056f;
            Button(PreviousAction,"向左",-73,140,136);
            Button(HUD.Pose,"向右",73,140,136);
            primary=Button(HUD.Primary,"开始",0,70,282);
            Button(HUD.Secondary,"停止",0,0,282);
            if(play.id==19)
            {
                Button(HUD.Slower,"慢",-106,-70,70);
                Button(HUD.Faster,"快",106,-70,70);
                rate=Label(Rect(root,"Rate",0,-70,132,60),"",20);
            }
            Button(HUD.Exit,"结束",0,-140,282);
        }
        var status=Rect(root,"Tracking status",0,217,368,53);
        Surface(status,normal);
        info=Label(status,"手部追踪",20);
        if(shell.HandTest)
        {
            Button(PrevPage,"上一组",-75,-219,143);
            Button(NextPage,"下一组",75,-219,143);
        }
        placed=true;
    }

    Vector3 Joint(int i) => origin.TransformPoint(new Vector3(data[i],data[i+1],data[i+2]));
    // When the SwiftUI window is closed, hit-test the original HUD only
    // on the first sample of a system selection. No per-frame pointing.
    int Hit()
    {
        Vector3 dir=new Vector3(spatial[7],spatial[8],spatial[9]);
        if(dir.sqrMagnitude<.001f) return -1;
        var ray=new Ray(origin.TransformPoint(new Vector3(spatial[4],spatial[5],spatial[6])),
                        origin.TransformDirection(dir));
        if(!new Plane(root.forward,root.position).Raycast(ray,out float distance)) return -1;
        var hit=ray.GetPoint(distance);
        var local=root.InverseTransformPoint(hit);
        if(Mathf.Abs(local.x)>185 || Mathf.Abs(local.y)>257) return -1;
        for(int i=0;i<extras.Length;i++)
        {
            if(!extras[i]) continue;
            var r=extras[i].rectTransform;
            if(r.rect.Contains((Vector2)r.InverseTransformPoint(hit))) return i;
        }
        int code=play.panel?play.panel.Hit(ray):-2;
        if(code>=0) return code;
        Text label=play.panel?play.panel.speedText:rate;
        if(label && label.rectTransform.rect.Contains((Vector2)label.rectTransform.InverseTransformPoint(hit))) return Slider;
        return -2;
    }

    void Suppress(int mask,float now)
    {
        for(int i=0;i<2;i++) if((mask&(1<<i))!=0)
        {
            hands[i].suppressUntil=now+.09f;
            Lost(i);
        }
    }
    void CancelGesture()
    {
        pointer=target=-1;
        dragging=false;
        capturedHands=0;
        slider=0;
    }
    void Select(int code)
    {
        if(code<0 || code>=Slider) return;
        UnityEngine.Debug.Log($"PC_SPATIAL_INPUT native={native} code={code} index={play.id}");
        if(code==PrevPage || code==NextPage) shell.SelectHandPage(code==NextPage?1:-1);
        else play.HandCommand(code,code==HUD.Faster?.25f:code==HUD.Slower?-.25f:0);
    }
    void Drag(float value)
    {
        float delta=value-slider;
        if(Mathf.Abs(delta)<.005f) return;
        slider=value;
        play.HandCommand(delta>0?HUD.Faster:HUD.Slower,delta);
    }
    void SpatialEvent(float now)
    {
        int code=(int)spatial[0],phase=(int)spatial[1],mask=(int)spatial[2],id=(int)spatial[3];
        float value=spatial[10];
        if(code>=0)
        {
            if(native==0) return;
            Suppress(mask,now);
            if(code!=Slider) { Select(code); return; }
            lastSample=now;
            if(phase==1) { dragging=true; slider=0; }
            else if(dragging && (phase==2 || phase==3)) Drag(value);
            if(phase>=3) CancelGesture();
            return;
        }
        if(native!=0) return;
        if(phase==1)
        {
            if(pointer>=0) return;
            int hit=Hit();
            if(hit==-1) return;
            target=hit; pointer=id; capturedHands=mask;
            slider=0; initialY=value;
        }
        if(pointer!=id) return;
        lastSample=now;
        Suppress(capturedHands,now);
        if(phase==2 && target==Slider && value>-999)
        {
            if(initialY<-999) initialY=value;
            Drag((value-initialY)/.14f);
        }
        if(phase>=3)
        {
            int selected=target;
            CancelGesture();
            if(phase==3) Select(selected);
        }
    }

    void Lost(int side)
    {
        Hand h=hands[side];
        if(!h.active) return;
        if(h.grab) UnityEngine.Debug.Log($"PC_HAND_CANCEL hand={side}");
        if(contacts) contacts.Step(side,Vector3.zero,0,false,0);
        h.Reset();
    }
    void Poll(int side,int flags,float now)
    {
        Hand h=hands[side];
        if(now<h.suppressUntil || flags<0 || (flags & (1<<side))==0) { Lost(side); return; }
        bool visible=(flags & (4<<side))!=0;
        if(visible) h.lastVisible=now;
        // Occlusion must not start a press, continue scrolling or move a contact.
        if(!visible)
        {
            if(now-h.lastVisible>.10f) Lost(side);
            return;
        }
        h.active=true;
        int first=18*side;
        Vector3 index=Joint(first+6),thumb=Joint(first+3);
        float span=Mathf.Clamp(Vector3.Distance(Joint(first+9),Joint(first+15)),.048f,.085f);
        float flex=Mathf.InverseLerp(.76f*span,.16f*span,Vector3.Distance(index,thumb));
        Vector3 point=(thumb+index)*.5f;
        // Reacquisition always requires an open hand first. Press and release
        // match the hysteresis of VRKanojoTouch.Hand, independently on either side.
        if(!h.armed)
        {
            if(flex<Release)
            {
                if(h.armedSince<=0) h.armedSince=now;
                if(now-h.armedSince>.06f) h.armed=true;
            }
            else h.armedSince=0;
            return;
        }
        // Wait briefly for SwiftUI to identify the hand on a UI touch.
        if(!h.down)
        {
            if(flex<Press) { h.pressedAt=0; return; }
            if(h.pressedAt<=0) h.pressedAt=now;
            if(now-h.pressedAt<.045f) return;
            h.down=true;
            h.style=Vector3.Distance(thumb,Joint(first+12))<span*.56f?1:0;
        }
        bool previous=h.grab;
        h.grab=contacts && contacts.Step(side,point,flex,true,h.style);
        if(!previous && h.grab) UnityEngine.Debug.Log($"PC_HAND_DOWN hand={side} index={play.id}");
        if(flex<=Release)
        {
            if(previous) UnityEngine.Debug.Log($"PC_HAND_UP hand={side}");
            h.down=false;
            h.pressedAt=0;
        }
    }
    void LateUpdate()
    {
        if(!running || paused || !play.HandActive) return;
        float now=Time.unscaledTime;
        if(!placed && now-began>.24f) Layout();
        if(!placed) return;
        int flags=VRKHandsRead(data);
        int state=flags<0?flags:flags&3;
        if(state!=lastTracked && now>=refreshAt)
        {
            lastTracked=state;
            refreshAt=now+.35f;
            UnityEngine.Debug.Log($"PC_HAND_TRACK state={state} index={play.id}");
        }
        // Bits 0–2 are playback controls and bit 3 selects the menu.
        // Report actual ownership, including off-hand transfers, independently of tracking.
        int held=contacts ? contacts.HeldMask : 0;
        VRKUISet(play.id,shell.HandTest?shell.HandPage+1:0,play.SpatialSpeed,play.SpatialFlags | (held<<4),state);
        int ui=VRKUIState();
        int shown=(ui&4)!=0?1:0;
        if(shown!=native)
        {
            native=shown;
            CancelGesture();
            UnityEngine.Debug.Log($"PC_SPATIAL_PANEL native={native} index={play.id} cursor=0");
        }
        if(root.gameObject.activeSelf!=(shown==0)) root.gameObject.SetActive(shown==0);
        Suppress(ui&3,now);
        if(now-lastSample>2f) CancelGesture();
        for(int n=0;n<64 && VRKUIPop(spatial)!=0;n++)
        {
            SpatialEvent(now);
            if(!play.HandActive) return;
        }
        if(pointer>=0) Suppress(capturedHands,now);
        Poll(0,flags,now);
        if(!play.HandActive) return;
        Poll(1,flags,now);
        if(!play.HandActive) return;
        if(contacts) contacts.Apply();
        if(native==1) return;
        int over=target;
        if(play.panel) play.panel.Hover(over>=0 && over<=HUD.Exit?over:-1);
        for(int i=0;i<extras.Length;i++) if(extras[i]) extras[i].color=over==i?hot:normal;
        int label=state<0?state:state==0?0:contacts && contacts.HeldMask!=0?5:play.HandBusy?6:state;
        if(label!=savedStatus)
        {
            savedStatus=label;
            info.text=page+(label==-1?"请允许手部追踪":label==-2?"手部追踪权限已关闭":label<0?"手部追踪不可用":
                label==0?"看向按钮并捏合":label==5?"已抓取 · 松开结束":label==6?"请等待动作结束":
                label==1?"左手 · 看向按钮并捏合":label==2?"右手 · 看向按钮并捏合":"双手 · 看向按钮并捏合");
        }
        if(primary) primary.text=play.HandLoop?"停止":"开始";
        int percent=Mathf.RoundToInt(play.HandRate*100);
        if(rate && percent!=lastRate) { lastRate=percent;rate.text=percent+"%"; }
    }
    void Clear()
    {
        CancelGesture();
        VRKUISet(0,0,0,0,0);
        Lost(0); Lost(1);
        if(contacts) contacts.ResetContacts();
        if(play && play.panel && play.ready) play.panel.Hover(-1);
    }
    void OnApplicationPause(bool value)
    {
        paused=value;
        if(value) Clear();
    }
    void OnApplicationFocus(bool focused) { if(!focused) Clear(); }
    void OnDisable()
    {
        if(!running) return;
        running=false;
        VRKHandsStop();
        Clear();
    }
}
