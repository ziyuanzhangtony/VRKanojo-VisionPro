using System.Collections.Generic;
using UnityEngine;

public sealed class LessonIcons : MonoBehaviour
{
    [System.Serializable]
    public sealed class Icon
    {
        public GameObject model;
        public AnimationClip enter, loop, exit;

        public void Sample(float age, float exitAge)
        {
            if (exitAge >= exit.length)
            {
                model.SetActive(false);
                return;
            }
            // The original On/Off clips affect only the root scale. Start the
            // gesture at the controller's 75% transition and loop on the bones.
            float gesture = Mathf.Max(0, age - .75f * enter.length);
            loop.SampleAnimation(model, Mathf.Repeat(gesture, loop.length));
            if (exitAge < 0)
                enter.SampleAnimation(model, Mathf.Clamp(age, .001f, enter.length));
            else
                exit.SampleAnimation(model, exitAge);
        }
    }

    public Icon affirmative, negative;
    public Material lit;
    public Shader unlit;

    readonly Dictionary<Material, Material> copies = new Dictionary<Material, Material>();
    float shownAt, chosenAt;
    bool visible, chosen, choseYes;

    public void Show()
    {
        if (copies.Count == 0) AdaptMaterials();
        shownAt = Time.unscaledTime;
        chosen = false;
        visible = true;
        affirmative.model.SetActive(true);
        negative.model.SetActive(true);
        UpdatePose();
    }

    public void Choose(bool yes)
    {
        if (!visible || chosen) return;
        chosen = true;
        choseYes = yes;
        chosenAt = Time.unscaledTime;
        UpdatePose();
    }

    public void Hide()
    {
        visible = false;
        affirmative.model.SetActive(false);
        negative.model.SetActive(false);
    }

    void Update()
    {
        if (visible) UpdatePose();
    }

    void UpdatePose()
    {
        float age = Time.unscaledTime - shownAt;
        float sinceChoice = chosen ? Time.unscaledTime - chosenAt : -1f;
        // SelectController keeps the selected mascot for 1.5 s longer.
        affirmative.Sample(age, sinceChoice - (choseYes ? 1.5f : 0f));
        negative.Sample(age, sinceChoice - (choseYes ? 0f : 1.5f));
        visible = affirmative.model.activeSelf || negative.model.activeSelf;
    }

    // The exported reflective and unlit shaders are Lambert placeholders.
    // Keep the original UV palettes, restore the body tint and unlight the
    // lettering. Changes are confined to the two runtime instances.
    void AdaptMaterials()
    {
        foreach (var skin in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var slots = skin.sharedMaterials;
            for (int i = 0; i < slots.Length; i++)
            {
                var src = slots[i];
                if (!copies.TryGetValue(src, out var copy))
                {
                    bool lettering = src.name.EndsWith("_moji");
                    var tint = src.HasProperty("_Color") ? src.color : Color.white;
                    if (!lettering && lit && lit.shader.isSupported)
                    {
                        copy = new Material(lit) { color = tint };
                        copy.SetFloat("_Glossiness", .48f);
                    }
                    else
                    {
                        copy = new Material(unlit) { color = Color.black };
                        copy.SetTexture("_EmissionMap", src.mainTexture);
                        copy.SetColor("_EmissionColor", tint);
                    }
                    copy.mainTexture = src.mainTexture;
                    copy.name = src.name + " (Lesson)";
                    copies.Add(src, copy);
                }
                slots[i] = copy;
            }
            skin.sharedMaterials = slots;
        }
    }

    void OnDestroy()
    {
        foreach (var copy in copies.Values) Destroy(copy);
    }
}
