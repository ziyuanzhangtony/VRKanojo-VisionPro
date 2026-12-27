using System;
using UnityEngine;

// Held objects use the PC contact volume and directional blend parameters.
// Apply only the target layer after the regular paired motion has been sampled.
[DefaultExecutionOrder(-110)]
public sealed class WindowsContact : MonoBehaviour
{
    [Serializable] public struct Pose
    {
        public Vector3 position, scale;
        public Quaternion rotation;
        public Pose(Transform t)
        {
            position=t.localPosition;
            rotation=t.localRotation;
            scale=t.localScale;
        }
        public void Set(Transform t)
        {
            t.SetLocalPositionAndRotation(position,rotation);
            t.localScale=scale;
        }
    }
    [Serializable] public sealed class Zone
    {
        public Transform parent,basis;
        public Transform[] bones;
        public Vector3 offset;
        public float radius;
        public Vector3 Center => parent.TransformPoint(offset);
        public float Radius
        {
            get
            {
                Vector3 s=parent.lossyScale;
                return radius*Mathf.Max(Mathf.Abs(s.x),Mathf.Max(Mathf.Abs(s.y),Mathf.Abs(s.z)));
            }
        }
    }
    [Serializable] public sealed class Profile
    {
        public int action,zone,side,technique;
        public string state;
        public float rate;
        public Pose[] samples;
    }
    sealed class Grab
    {
        public Profile profile;
        public float flex;
        public Vector3 previous,move;
        public bool moved;
    }
    public Zone[] zones;
    public Profile[] profiles;
    public float handRadius;
    readonly Grab[] grips={new Grab(),new Grab()};
    public int HeldMask => (grips[0].profile!=null ? 1:0) | (grips[1].profile!=null ? 2:0);
    WindowsPlay host;
    Pose[][] saved;
    bool[] applied;

    public void Setup(WindowsPlay play)
    {
        ResetContacts();
        host=play;
        saved=new Pose[zones.Length][];
        applied=new bool[zones.Length];
        for(int i=0;i<zones.Length;i++) saved[i]=new Pose[zones[i].bones.Length];
        UnityEngine.Debug.Log($"PC_CONTACT_READY index={play.id} zones={zones.Length} profiles={profiles.Length}");
    }

    int Candidate(Vector3 point)
    {
        if(!host || !host.ready) return -1;
        int closest=-1;
        float best=float.MaxValue;
        for(int i=0;i<zones.Length;i++)
        {
            if(host.id==15 && host.action==2 && i<2) continue;
            var z=zones[i];
            float r=z.Radius;
            Vector3 d=point-z.Center;
            if(d.sqrMagnitude>(r+handRadius)*(r+handRadius)) continue;
            float sq=(d-Vector3.Min(Vector3.Max(d,-Vector3.one*r),Vector3.one*r)).sqrMagnitude;
            if(sq<best) { closest=i; best=sq; }
        }
        return closest;
    }
    public bool Near(int side,Vector3 point) => grips[side].profile!=null || Candidate(point)>=0;
    Profile Select(int index,int side,int technique)
    {
        Profile fallback=null;
        foreach(var p in profiles)
        {
            if(p.action!=host.action || p.zone!=index || p.side!=side) continue;
            if(p.technique==technique) return p;
            if(p.technique==0) fallback=p;
        }
        return fallback;
    }
    void Release(int side,string cause)
    {
        Grab g=grips[side];
        if(g.profile==null) return;
        UnityEngine.Debug.Log($"PC_CONTACT_END side={side} zone={g.profile.zone} cause={cause} moved={g.moved}");
        g.profile=null;
    }
    public bool Step(int side,Vector3 trackingPoint,float flex,bool tracked,int technique)
    {
        Grab g=grips[side];
        float previous=g.flex;
        g.flex=tracked?flex:0;
        if(!tracked || !host || !host.ready) { Release(side,"lost"); return false; }
        if(flex<=.35f) { Release(side,"open"); return false; }
        if(g.profile==null && previous<.55f && flex>=.55f)
        {
            int index=Candidate(trackingPoint);
            if(index<0) return false;
            Profile p=Select(index,side,technique);
            if(p==null) return false;
            if(grips[1-side].profile?.zone==index) Release(1-side,"transfer");
            g.profile=p;
            g.previous=trackingPoint;
            g.move=Vector3.zero;
            g.moved=false;
            UnityEngine.Debug.Log($"PC_CONTACT_BEGIN side={side} zone={index} state={p.state}");
        }
        if(g.profile==null) return false;
        Zone z=zones[g.profile.zone];
        Vector3 delta=trackingPoint-g.previous;
        g.previous=trackingPoint;
        // Do not extrapolate through a tracking discontinuity.
        if(delta.sqrMagnitude>.15f*.15f) { Release(side,"jump"); return false; }
        g.move+=(Quaternion.Inverse(z.basis.rotation)*delta)*g.profile.rate;
        g.move/=Mathf.Max(1f,Sum(g.move));
        if(!g.moved && Sum(g.move)>.05f)
        {
            g.moved=true;
            UnityEngine.Debug.Log($"PC_CONTACT_MOVE side={side} zone={g.profile.zone}");
        }
        return true;
    }
    static float Sum(Vector3 v) => Mathf.Abs(v.x)+Mathf.Abs(v.y)+Mathf.Abs(v.z);
    void Update() => Restore();
    void Restore()
    {
        if(applied==null) return;
        for(int i=0;i<applied.Length;i++) if(applied[i])
        {
            applied[i]=false;
            var bones=zones[i].bones;
            for(int b=0;b<bones.Length;b++) if(bones[b]) saved[i][b].Set(bones[b]);
        }
    }
    public void ResetContacts()
    {
        Restore();
        for(int i=0;i<2;i++) { Release(i,"reset"); grips[i].flex=0; }
    }
    void OnDisable() => ResetContacts();
    void OnApplicationFocus(bool focus) { if(!focus) ResetContacts(); }

    public void Apply()
    {
        foreach(var g in grips)
        {
            Profile p=g.profile;
            if(p==null) continue;
            int i=p.zone;
            Zone z=zones[i];
            applied[i]=true;
            for(int b=0;b<z.bones.Length;b++)
            {
                var bone=z.bones[b];
                Pose original=saved[i][b]=new Pose(bone);
                int k=b*7;
                Pose neutral=p.samples[k];
                Vector3 v=g.move;
                Pose mixed=neutral;
                float sum=Mathf.Clamp01(1-Sum(v));
                for(int a=0;a<3;a++)
                {
                    float scalar=a==0?v.y:a==1?v.x:v.z;
                    float weight=Mathf.Abs(scalar);
                    if(weight<.00001f) continue;
                    sum+=weight;
                    Pose target=p.samples[k+1+2*a+(scalar<0?1:0)];
                    float t=weight/sum;
                    mixed.position=Vector3.Lerp(mixed.position,target.position,t);
                    mixed.rotation=Quaternion.Slerp(mixed.rotation,target.rotation,t);
                    mixed.scale=Vector3.Lerp(mixed.scale,target.scale,t);
                }
                bone.SetLocalPositionAndRotation(original.position+(mixed.position-neutral.position),
                    original.rotation*Quaternion.Inverse(neutral.rotation)*mixed.rotation);
                bone.localScale=original.scale+(mixed.scale-neutral.scale);
            }
        }
    }
}
