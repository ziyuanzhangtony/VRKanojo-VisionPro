using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Label = UnityEngine.UI.Text;

// The PC tutorial is one script with two interactive waits. ForceNext lets
// either action interrupt the captions before the final StopTimer line.
public sealed class WindowsTutorial : MonoBehaviour
{
    [Serializable]
    public class Step
    {
        public string op, argument, text;
        public Vector3 position, rotation, scale;
        public float seconds;
        public bool stop;
    }

    public Action finished;
    public Step[] steps;
    public Camera eye;
    public Transform panel, advice, timer, choice;
    public Label caption, question;
    public UIWidgets.Progressbar bar;
    public RawImage curtain;
    public AudioSource ambience, notification, effects;
    public AudioClip lookSound, decision;
    public LessonIcons icons;
    public Animator questionAnimation, clockRoot, clockFace;
    public BoxCollider hitBox;
    public Transform clock;
    public Vector3 distanceScale;
    public float dwell;
    public Shader iconShader;

    readonly LessonGesture gesture = new LessonGesture();
    readonly Dictionary<Material, Material> materials = new Dictionary<Material, Material>();
    Step prompt;
    bool focused, rehearsal, chooseNo, allowTest;
    float sinceFocus, nextSound;

    IEnumerator Start()
    {
        var check = Environment.GetEnvironmentVariable("VRK_PC_CHECK");
        rehearsal = WindowsShell.AutoInput || check == "tour" || check == "tour-no" || check == "tutorial";
        chooseNo = check == "tour-no";
        clockRoot.fireEvents = clockFace.fireEvents = false;
        questionAnimation.fireEvents = false;
        AdaptMeshes(clock, true);
        AdaptMeshes(advice, false);
        var anchor = new Vector3();
        bool placed = false;
        for (int i = 0; i < 5; ++i) yield return null;
        for (int pc = 0; pc < steps.Length; ++pc)
        {
            var step = steps[pc];
            switch (step.op)
            {
                case "@cam pos":
                    // Move the tracking origin. Never write the HMD pose.
                    if (placed) eye.transform.parent.position += step.position - anchor;
                    anchor = step.position;
                    placed = true;
                    panel.position = anchor;
                    break;
                case "@env":
                    ambience.Play();
                    break;
                case "@wait":
                    yield return new WaitForSeconds(step.seconds);
                    break;
                case "@fade in":
                case "@fade out":
                    yield return Fade(step.op == "@fade out", step.seconds);
                    break;
                case "@look select":
                    prompt = step;
                    clock.SetPositionAndRotation(step.position, Quaternion.Euler(step.rotation));
                    clock.localScale = step.scale;
                    clock.gameObject.SetActive(true);
                    clockRoot.Play("On", 0, 0);
                    nextSound = Time.time + 1.3f;
                    focused = false;
                    break;
                case "@select":
                    prompt = step;
                    gesture.Reset();
                    question.text = step.text;
                    choice.localPosition = step.position;
                    choice.localEulerAngles = step.rotation;
                    // SelectController replaces the Y coordinate with eye height.
                    var p = choice.position;
                    p.y = eye.transform.position.y;
                    choice.position = p;
                    choice.gameObject.SetActive(true);
                    questionAnimation.Play("On", 0, 0);
                    icons.Show();
                    break;
                case "@event":
                    allowTest = rehearsal && step.stop;
                    advice.localPosition = timer.localPosition = step.position;
                    advice.gameObject.SetActive(true);
                    timer.gameObject.SetActive(true);
                    caption.text = step.text;
                    UnityEngine.Debug.Log($"PC_TUTORIAL event={step.argument} stop={step.stop}");
                    bar.Value = 0;
                    float start = Time.time;
                    while (true)
                    {
                        string branch = PollPrompt();
                        if (branch != null)
                        {
                            UnityEngine.Debug.Log("PC_TUTORIAL branch=" + branch);
                            prompt = null;
                            pc = Tag(branch);
                            break;
                        }
                        float age = Time.time - start;
                        int value = age >= step.seconds ? 100 : (int)(100 * age / step.seconds);
                        if (value != bar.Value) bar.Value = value;
                        if (!step.stop && age >= step.seconds) break;
                        yield return null;
                    }
                    break;
                case "@jump":
                    pc = Tag(step.argument);
                    break;
                case "@main tutorial end":
                    UnityEngine.Debug.Log("PC_TUTORIAL finished");
                    ambience.Stop();
                    panel.gameObject.SetActive(false);
                    finished?.Invoke();
                    yield break;
            }
        }
    }

    int Tag(string tag) => Array.FindIndex(steps, step => step.op == "@tag" && step.argument == tag);

    string PollPrompt()
    {
        if (prompt == null) return null;
        if (prompt.op == "@select")
        {
            Vector3 angle = eye.transform.localEulerAngles;
            if (allowTest)
            {
                // Deterministic test samples still go through the head gesture detector.
                gesture.Reset();
                gesture.Push(Time.unscaledTime - .30f, 0, 0);
                gesture.Push(Time.unscaledTime - .10f, chooseNo ? 0 : 16, chooseNo ? 16 : 0);
                angle = Vector3.zero;
            }
            int answer = gesture.Push(Time.unscaledTime, angle.x, angle.y);
            if (Input.GetKeyDown(KeyCode.Y) || Input.GetMouseButtonDown(0)) answer = 1;
            if (Input.GetKeyDown(KeyCode.N) || Input.GetMouseButtonDown(1)) answer = -1;
            if (answer == 0) return null;
            effects.PlayOneShot(decision);
            icons.Choose(answer > 0);
            questionAnimation.Play("Off", 0, 0);
            return (answer > 0 ? "Yes_" : "No_") + prompt.argument;
        }

        if (Time.time >= nextSound)
        {
            notification.Stop();
            notification.Play();
            nextSound = Time.time + 1.3f;
        }
        Transform head = eye.transform;
        // Original DistansScale keeps the icon's angular size fixed.
        clock.localScale = distanceScale * Vector3.Distance(clock.position, head.position);
        clock.LookAt(head);
        Transform target = hitBox.transform;
        var direction = allowTest ? (target.TransformPoint(hitBox.center) - head.position).normalized : head.forward;
        Ray ray = new Ray(target.InverseTransformPoint(head.position),
                          target.InverseTransformVector(direction));
        bool over = new Bounds(hitBox.center, hitBox.size).IntersectRay(ray);
        if (over != focused)
        {
            focused = over;
            sinceFocus = Time.time;
            clockFace.Play(over ? "Count" : "Idle", 0, 0);
            clockRoot.Play(over ? "LookIdle" : "Idle", 0, 0);
        }
        if (!(focused && Time.time - sinceFocus >= dwell) && !Input.GetKeyDown(KeyCode.Space)) return null;
        notification.Stop();
        effects.PlayOneShot(lookSound);
        clock.gameObject.SetActive(false);
        return prompt.argument;
    }

    IEnumerator Fade(bool opaque, float duration)
    {
        curtain.gameObject.SetActive(true);
        float start = Time.time;
        for (float t = 0; t < duration; t = Time.time - start)
        {
            float a = t / duration;
            curtain.color = new Color(1, 1, 1, opaque ? a : 1 - a);
            yield return null;
        }
        curtain.color = opaque ? Color.white : Color.clear;
        curtain.gameObject.SetActive(opaque);
    }

    // The exported Standard (Specular setup) shader is a dummy Lambert shader.
    // Restore the original emissive ring, alpha-tested face and mascot palette.
    void AdaptMeshes(Transform root, bool luminous)
    {
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var slots = renderer.sharedMaterials;
            for (int i = 0; i < slots.Length; ++i)
            {
                var source = slots[i];
                if (!source) continue;
                if (!materials.TryGetValue(source, out var copy))
                {
                    var tint = source.HasProperty("_Color") ? source.color : Color.white;
                    copy = new Material(iconShader) { mainTexture = source.mainTexture, color = tint };
                    var emission = luminous && source.HasProperty("_EmissionColor")
                        ? source.GetColor("_EmissionColor") : tint * .65f;
                    var map = luminous && source.HasProperty("_EmissionMap")
                        ? source.GetTexture("_EmissionMap") : source.mainTexture;
                    if (map) copy.SetTexture("_EmissionMap", map);
                    copy.SetColor("_EmissionColor", emission);
                    if (source.renderQueue == 2450 || source.IsKeywordEnabled("_ALPHATEST_ON"))
                        copy.SetFloat("_Clip", source.HasProperty("_Cutoff") ? source.GetFloat("_Cutoff") : .5f);
                    materials.Add(source, copy);
                }
                slots[i] = copy;
            }
            renderer.sharedMaterials = slots;
        }
    }

    void OnDestroy()
    {
        foreach (var material in materials.Values) Destroy(material);
    }
}
