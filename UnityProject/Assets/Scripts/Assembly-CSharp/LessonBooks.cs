using UnityEngine;

// Sample after the body with the same clip-local clock. The original animation
// passes the book between three attachment points by scaling book_top_00.
public sealed class LessonBooks : MonoBehaviour
{
    [System.Serializable]
    public sealed class Binding
    {
        public GameObject root;
        public Transform book;
        public SkinnedMeshRenderer[] renderers;
        public AnimationClip[] clips = new AnimationClip[5];
    }

    public Binding[] bindings;

    public void Sample(int number, float time)
    {
        int index = number - 14;
        Binding visible = null;
        float largestScale = .001f;
        foreach (Binding binding in bindings)
        {
            AnimationClip clip = index >= 0 && index < binding.clips.Length ? binding.clips[index] : null;
            if (binding.root.activeSelf != (clip != null))
                binding.root.SetActive(clip != null);
            if (!clip) continue;

            clip.SampleAnimation(binding.root, Mathf.Clamp(time, 0f, clip.length));
            // One frame of the original handoff can contain two full-size copies.
            float scale = binding.book.localScale.x;
            if (scale > largestScale)
            {
                visible = binding;
                largestScale = scale;
            }
        }
        foreach (Binding binding in bindings)
        {
            bool show = binding == visible;
            foreach (SkinnedMeshRenderer renderer in binding.renderers)
                if (renderer.enabled != show) renderer.enabled = show;
        }
    }
}
