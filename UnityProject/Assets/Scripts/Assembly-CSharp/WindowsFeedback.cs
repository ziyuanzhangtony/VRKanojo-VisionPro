using System;
using System.Collections.Generic;
using UnityEngine;
using Pick = UnityEngine.Random;

// Read-only projection of the PC voice sheets. WindowsPlay drives this
// once after sampling the body, without a second Animator on the head.
public sealed class WindowsFeedback : MonoBehaviour
{
    [Serializable] public struct Shape
    {
        public SkinnedMeshRenderer skin;
        public int index;
        public AnimationCurve curve;
    }
    [Serializable] public sealed class Track
    {
        public AnimationClip clip;
        public bool transforms;
        public Shape[] shapes;
        public void Apply(GameObject face,float time,float weight=1)
        {
            if (!clip || weight<=0) return;
            time=Mathf.Min(time,clip.length);
            if (transforms) clip.SampleAnimation(face,time);
            foreach (var s in shapes)
            {
                float target=s.curve.Evaluate(time);
                if (weight<1) target=Mathf.Lerp(s.skin.GetBlendShapeWeight(s.index),target,weight);
                s.skin.SetBlendShapeWeight(s.index,target);
            }
        }
    }
    [Serializable] public struct Expression
    {
        public float eye;
        public bool blink;
    }
    [Serializable] public sealed class Line
    {
        public AudioClip sound;
        public int face=-1;
        public bool protect, once;
        public Expression[] expressions;
        [NonSerialized] public bool used;
    }
    [Serializable] public struct Option
    {
        public int priority;
        public int[] conditions, indices;
    }
    [Serializable] public sealed class Rule
    {
        public string state;
        public int visit, trigger;
        public float min, max;
        public bool once, force;
        public Option[] options;
    }
    [Serializable] public sealed class Bank
    {
        public Line[] speech, ambient;
        public Rule[] voices, breaths;
        public int low=-1, high=-1, browW=-1, browS=-1;
    }

    public Bank[] banks;
    public Track[] tracks;
    public int id;
    public GameObject face;
    public Transform jaw;
    public FaceBlendShape eyes;
    public AudioSource source;
    public bool firstVisit;
    // Supplied by the owning state machine when available. A request
    // cannot be inferred from playback speed or from animation names.
    public int request=-1,oldFinish=-1,oldFinishBreath=-1;
    public bool achieved,evaluating;
    public bool speaking => current!=null && !background && source.isPlaying;
    public void RequestVoice() { requested=true; }
    public void AfterFinish() => played.Clear();

    readonly HashSet<string> played=new HashSet<string>();
    readonly List<int> options=new List<int>();
    Bank bank;
    Line current;
    string state,lastBreath;
    bool background,requested,introduced,fast,gauge;
    float previous,elapsed,interval,progress,faceStart,fromEye,toEye,opened,volume,angle;
    float[] buffer;
    int talk=-1;

    public void Begin(int choice)
    {
        source.Stop();
        current=null;
        state=lastBreath=null;
        talk=-1;
        played.Clear();
        requested=introduced=background=fast=false;
        previous=elapsed=interval=volume=angle=0;
        bank=choice>=0 && choice<banks.Length ? banks[choice] : null;
        if (bank==null)
        {
            UnityEngine.Debug.LogWarning($"PC_FEEDBACK missing index={id} choice={choice}");
            return;
        }
        foreach (var line in bank.speech) line.used=false;
        if (eyes && eyes.EyesCtrl!=null) fromEye=toEye=eyes.EyesCtrl.OpenMax;
        UnityEngine.Debug.Log($"PC_FEEDBACK index={id} choice={choice} first={firstVisit}");
    }

    bool Allows(int c,bool breath)
    {
        if (breath)
        {
            switch (c)
            {
                case 0:return true;
                case 1:return !fast;
                case 2:return fast;
                case 3:return !gauge;
                case 4:return gauge;
                case 5:return oldFinishBreath==1;
                case 6:return oldFinishBreath==2;
                case 7:return oldFinishBreath==0;
                case 8:return oldFinishBreath==3;
                case 9:return oldFinishBreath==4;
                case 10:return oldFinishBreath==-1;
                case 11:return achieved;
                case 12:return !achieved;
                case 13:return firstVisit;
                case 14:return !firstVisit;
                default:return false;
            }
        }
        switch(c)
        {
            case 0:return true;
            case 1:return !introduced;
            case 2:return introduced;
            case 3:return gauge;
            case 4:return !gauge;
            case 5:return progress<.7f;
            case 6:return progress>=.7f;
            case 7:return oldFinish==0;
            case 8:return oldFinish==3;
            case 9:return oldFinish==2;
            case 10:return oldFinish==1;
            case 11:return oldFinish==1 || oldFinish==3;
            case 12:return request==0;
            case 13:return request==1;
            case 14:return achieved;
            case 15:return !achieved;
            case 24:return evaluating;
            case 25:return !evaluating;
            // The remaining tests require counters not passed by Tick.
            default:return false;
        }
    }

    bool Allowed(Option option,bool breath)
    {
        foreach (int c in option.conditions) if (!Allows(c,breath)) return false;
        return true;
    }

    bool Select(Rule rule,bool breath)
    {
        var lines=breath ? bank.ambient : bank.speech;
        int offset=firstVisit ? lines.Length/2 : 0;
        int best=int.MaxValue;
        foreach (var option in rule.options)
            if (Allowed(option,breath)) best=Math.Min(best,option.priority);
        if (best==int.MaxValue) return false;
        options.Clear();
        for (int pass=0;pass<(breath?1:2) && options.Count==0;pass++)
        {
            foreach (var option in rule.options)
            {
                if (option.priority!=best || !Allowed(option,breath)) continue;
                foreach (int number in option.indices)
                {
                    var line=lines[number+offset];
                    if (!line.sound) continue;
                    if (pass==1 && !line.once) line.used=false;
                    if (breath || !line.used) options.Add(number);
                }
            }
        }
        if (options.Count==0) return false;
        int chosen=options[Pick.Range(0,options.Count)];
        var entry=lines[chosen+offset];
        if (breath && entry==current && source.isPlaying) return true;
        foreach (var option in rule.options)
        {
            if (Array.IndexOf(option.indices,chosen)<0 || !Allowed(option,breath)) continue;
            foreach (int condition in option.conditions)
            {
                if (!breath && condition==1) introduced=true;
                if (breath && ((condition>=5 && condition<=9) || condition==13)) oldFinishBreath=-1;
            }
        }

        current=entry;
        background=breath;
        source.Stop();
        source.clip=entry.sound;
        source.Play();
        if (breath) lastBreath=state;
        else
        {
            entry.used=true;
            if (rule.trigger==1 || rule.trigger==2) played.Add(state);
            if (jaw) jaw.localRotation=Quaternion.identity;
            angle=volume=0;
        }
        talk=entry.face;
        faceStart=Time.time;
        if (entry.expressions.Length>0 && eyes && eyes.EyesCtrl!=null)
        {
            var expression=entry.expressions[Pick.Range(0,entry.expressions.Length)];
            fromEye=eyes.EyesCtrl.OpenMax;
            toEye=expression.eye;
            opened=Time.time;
            eyes.BlinkCtrl?.SetFixedFlags(expression.blink ? (byte)0 : (byte)1);
        }
        UnityEngine.Debug.Log($"PC_FEEDBACK_EVENT index={id} state={state} clip={entry.sound.name} face={talk} ambient={breath}");
        return true;
    }

    bool Speech(float frame)
    {
        foreach (var rule in bank.voices)
        {
            if (rule.state!=state || rule.visit!=(firstVisit?1:0)) continue;
            switch (rule.trigger)
            {
                case 0: if (!requested) continue; break;
                case 1: if (played.Contains(state)) continue; break;
                case 2: if (played.Contains(state) || previous>rule.min || frame<=rule.min) continue; break;
                case 3:
                    if (interval<=0) interval=Pick.Range(rule.min,rule.max);
                    elapsed+=Time.deltaTime;
                    if (elapsed<interval) continue;
                    interval=Pick.Range(rule.min,rule.max);
                    elapsed=0;
                    break;
                default:continue;
            }
            if (Select(rule,false)) return true;
        }
        return false;
    }

    void Ambient(bool changed)
    {
        foreach (var rule in bank.breaths)
        {
            if (rule.state!=state) continue;
            if (rule.once && (lastBreath==state || played.Contains(state))) return;
            if (source.isPlaying && (background ? !changed : !rule.force)) return;
            Select(rule,true);
            return;
        }
    }

    public void Tick(string playing,float normalizedTime,float progress,float speed)
    {
        if (bank==null || string.IsNullOrEmpty(playing)) return;
        bool changed=state!=playing || fast!=(speed>=.5f);
        if (state!=playing)
        {
            previous=elapsed=interval=0;
            state=playing;
        }
        fast=speed>=.5f;
        this.progress=Mathf.Clamp01(progress);
        gauge=id==16 && ((state=="WLoop" && progress<.3f) ||
            (state=="SLoop" && progress>=.3f) || (progress>=.7f &&
                (state=="WLoop" || state=="OLoop")));
        float frame=Mathf.Repeat(normalizedTime,1);
        if (current==null || !current.protect || !source.isPlaying)
        {
            if (!Speech(frame)) Ambient(changed);
            requested=false;
        }
        previous=frame;
        if (eyes && eyes.EyesCtrl!=null)
        {
            eyes.EyesCtrl.FixedRate=-1;
            eyes.EyesCtrl.OpenMax=Mathf.Lerp(fromEye,toEye,(Time.time-opened)/.3f);
        }
        if (talk>=0) tracks[talk].Apply(face,Time.time-faceStart);
        if (background && source.isPlaying) FollowAudio();
        int brow=state=="WLoop" ? bank.browW : state=="SLoop" ? bank.browS : -1;
        if (brow>=0) tracks[brow].Apply(face,frame*tracks[brow].clip.length);
    }

    // AnimeLipSync samples 100 ms of the PCM buffer, maps 0 .. .1
    // through the scene's (2,0) Hermite tangents, then smooths the jaw.
    void FollowAudio()
    {
        var sound=source.clip;
        int n=Mathf.Max(1,(int)(sound.frequency*.1f))*sound.channels;
        if (buffer==null || buffer.Length!=n) buffer=new float[n];
        float mean=0;
        int offset=source.timeSamples;
        if (offset>0 && sound.loadType==AudioClipLoadType.DecompressOnLoad && sound.GetData(buffer,offset))
        {
            int count=Math.Min(n,(sound.samples-offset)*sound.channels);
            for (int i=0;i<count;i++) mean+=Mathf.Abs(buffer[i]);
            mean/=n;
        }
        float x=Mathf.Clamp01(mean/.1f);
        float open=x*(2-x);
        volume=Mathf.Lerp(volume,open,Time.deltaTime);
        angle=Mathf.Lerp(angle,open*10,Time.deltaTime);
        if (jaw) jaw.localEulerAngles=new Vector3(angle,0,0);
        if (bank.low>=0) tracks[bank.low].Apply(face,0,1);
        if (bank.high>=0) tracks[bank.high].Apply(face,0,volume*volume);
    }

    void OnDisable()
    {
        if (source) source.Stop();
        bank=null;
    }
}
