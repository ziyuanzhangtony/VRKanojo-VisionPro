using System;
using UnityEngine;

[Serializable]
public sealed class LessonScript
{
    [Serializable]
    public struct Cue
    {
        public float start, end;
        public string text;
    }

    [Serializable]
    public struct Gaze
    {
        public float time;
        public string target;
        public int mode;
    }
    public Gaze[] gaze;
    public AnimationClip motion;
    public AudioClip voice;
    public float duration, voiceAt;
    public float chairAt = float.MaxValue, selectAt = float.MaxValue;
    public string question = "";
    public Cue[] cues = Array.Empty<Cue>();

    public string Caption(float stateTime)
    {
        foreach (var cue in cues)
            if (stateTime >= cue.start && stateTime < cue.end) return cue.text;
        return "";
    }
}
