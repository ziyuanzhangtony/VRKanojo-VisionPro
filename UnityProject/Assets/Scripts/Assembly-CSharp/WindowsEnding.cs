using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Standalone text-only test of Ending_00. The host owns the destination.
public sealed class WindowsEnding : MonoBehaviour
{
    public enum Op { Text, Wait, FadeIn, FadeOut, End }
    [Serializable] public struct Cue
    {
        public Op op;
        public string text;
        public float seconds;
    }
    public Cue[] cues;
    public Text[] slots;
    public AudioSource bgm;
    public RawImage white;
    public Action finished;
    bool started;
    float musicTime;
    int index;

    public void Begin()
    {
        if (started) return;
        started = true;
        white.color = Color.white;
        foreach (var slot in slots) slot.text = string.Empty;
        bgm.volume = 0;
        bgm.Play();
        Debug.Log("PC_ENDING credits test, text only");
        StartCoroutine(Play());
    }

    void Update()
    {
        if (!started) return;
        musicTime += Time.deltaTime;
        bgm.volume = Mathf.Clamp01(musicTime / .5f);
        // EndingScene.Update: use the imported starting positions on first use.
        foreach (var slot in slots)
        {
            if (string.IsNullOrEmpty(slot.text)) continue;
            var p = slot.rectTransform.localPosition;
            p.y += Time.deltaTime * 80;
            if (p.y > 42)
            {
                p.y = -1000;
                slot.text = string.Empty;
            }
            slot.rectTransform.localPosition = p;
        }
    }

    IEnumerator Play()
    {
        for (int i = 0; i < 5; ++i) yield return null;
        foreach (var cue in cues)
        {
            switch (cue.op)
            {
                case Op.Text:
                    slots[index].text = cue.text;
                    index = (index + 1) % slots.Length;
                    break;
                case Op.Wait:
                    for (float t = 0; t < cue.seconds; t += Time.deltaTime) yield return null;
                    break;
                case Op.FadeIn:
                case Op.FadeOut:
                    float target = cue.op == Op.FadeIn ? 0 : 1;
                    while (white.color.a != target)
                    {
                        float a = Mathf.MoveTowards(white.color.a, target, Time.deltaTime / cue.seconds);
                        white.color = new Color(1, 1, 1, a);
                        yield return null;
                    }
                    break;
                case Op.End:
                    bgm.Stop();
                    Debug.Log("PC_ENDING credits finished");
                    finished?.Invoke();
                    yield break;
            }
        }
    }
}
