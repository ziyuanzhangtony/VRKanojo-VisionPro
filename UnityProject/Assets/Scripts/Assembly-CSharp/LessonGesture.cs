using System.Collections.Generic;
using UnityEngine;

// Same windows and thresholds as ADVSystem.SelectController. Work relative to
// the current pose to avoid discontinuities when a rotation crosses zero.
public sealed class LessonGesture
{
    readonly Queue<Vector3> samples = new Queue<Vector3>(64);
    public void Reset() => samples.Clear();

    public int Push(float time, float pitch, float yaw)
    {
        while (samples.Count > 0 && time - samples.Peek().z > .4f) samples.Dequeue();
        samples.Enqueue(new Vector3(pitch, yaw, time));
        int count = 0;
        float basePitch = 0, baseYaw = 0, down = 0, left = 0, right = 0;
        foreach (var s in samples)
        {
            float age = time - s.z;
            float x = Mathf.DeltaAngle(pitch, s.x);
            float y = Mathf.DeltaAngle(yaw, s.y);
            if (age >= .2f)
            {
                basePitch += x;
                baseYaw += y;
                count++;
            }
            else if (age >= .01f)
            {
                down = Mathf.Max(down, x);
                left = Mathf.Min(left, y);
                right = Mathf.Max(right, y);
            }
        }
        if (count == 0) return 0;
        basePitch /= count;
        baseYaw /= count;
        if (down - basePitch > 10 && Mathf.Abs(basePitch) < 5) return 1;
        if (Mathf.Max(right - baseYaw, baseYaw - left) > 10 && Mathf.Abs(baseYaw) < 5) return -1;
        return 0;
    }
}
