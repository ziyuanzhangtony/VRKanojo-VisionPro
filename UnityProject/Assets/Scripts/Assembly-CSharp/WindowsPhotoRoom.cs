using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public sealed class WindowsPhotoRoom : MonoBehaviour
{
    public Camera eye;
    public Button previous, next, back;
    public RawImage[] photos;
    public MeshRenderer selected;
    public MeshRenderer[] pad;
    public Shader shader;
    public AudioSource ambience;
    public Action finished;

    readonly LessonGesture gesture = new LessonGesture();
    readonly List<string> files = new List<string>();
    readonly List<Material> materials = new List<Material>();
    Material printMaterial;
    int page;
    float start, ready;
    bool tour;
    Button focus;

    void Start()
    {
        string check = Environment.GetEnvironmentVariable("VRK_PC_CHECK");
        tour = WindowsShell.Tour || check == "tour" || check == "tour-no" || check == "photo";
        start = Time.unscaledTime;
        if (!tour) ReadAlbum();
        ambience.Play();
        foreach (var mesh in pad) RestoreMaterial(mesh);
        printMaterial = RestoreMaterial(selected);
        previous.onClick.AddListener(() => Show(page - 1));
        next.onClick.AddListener(() => Show(page + 1));
        back.onClick.AddListener(Leave);
        foreach (var image in photos)
            image.GetComponent<Button>().onClick.AddListener(() => Select(image));
        Show(0);
        UnityEngine.Debug.Log($"PC_PHOTO count={files.Count} tour={tour}");
    }

    Material RestoreMaterial(MeshRenderer mesh)
    {
        var original = mesh.sharedMaterial;
        var copy = new Material(shader) { mainTexture = original.mainTexture };
        copy.SetColor("_EmissionColor", Color.white * .65f);
        if (original.mainTexture) copy.SetTexture("_EmissionMap", original.mainTexture);
        mesh.sharedMaterial = copy;
        materials.Add(copy);
        return copy;
    }

    void ReadAlbum()
    {
#if UNITY_VISIONOS && !UNITY_EDITOR
        // Restrict the original PhotoPictures album to this app's container.
        if (string.IsNullOrEmpty(Application.persistentDataPath)) return;
        string path = Path.Combine(Application.persistentDataPath, "PhotoPictures");
        try
        {
            var dir = Directory.CreateDirectory(path);
            if ((dir.Attributes & FileAttributes.ReparsePoint) != 0) return;
            foreach (var ext in new[] { ".png", ".jpg" })
                foreach (var entry in dir.GetFiles())
                    if (entry.Extension.Equals(ext, StringComparison.OrdinalIgnoreCase)
                        && (entry.Attributes & FileAttributes.ReparsePoint) == 0)
                        files.Add(entry.FullName);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            UnityEngine.Debug.LogWarning("PC_PHOTO album unavailable");
        }
#endif
    }

    void Show(int target)
    {
        selected.gameObject.SetActive(false);
        page = Mathf.Clamp(target, 0, Mathf.Max(0, (files.Count - 1) / photos.Length));
        previous.interactable = page > 0;
        next.interactable = (page + 1) * photos.Length < files.Count;
        for (int i = 0; i < photos.Length; ++i)
        {
            RawImage slot = photos[i];
            if (slot.texture) Destroy(slot.texture);
            slot.texture = null;
            slot.gameObject.SetActive(false);
            int index = page * photos.Length + i;
            if (index >= files.Count) continue;
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if ((File.GetAttributes(files[index]) & FileAttributes.ReparsePoint) == 0 &&
                    texture.LoadImage(File.ReadAllBytes(files[index]), true))
                {
                    slot.texture = texture;
                    slot.gameObject.SetActive(true);
                }
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is UnityException)
            {
                UnityEngine.Debug.LogWarning("PC_PHOTO unreadable entry " + index);
            }
            if (!slot.texture) Destroy(texture);
        }
    }

    void Select(RawImage photo)
    {
        bool close = selected.gameObject.activeSelf && printMaterial.mainTexture == photo.texture;
        printMaterial.mainTexture = photo.texture;
        printMaterial.SetTexture("_EmissionMap", photo.texture);
        selected.gameObject.SetActive(!close);
    }

    void Leave()
    {
        enabled = false;
        finished?.Invoke();
    }

    static bool Hit(Button button, Ray ray)
    {
        if (!button.isActiveAndEnabled || !button.interactable) return false;
        var r = (RectTransform)button.transform;
        return new Plane(r.forward, r.position).Raycast(ray, out float distance) &&
            r.rect.Contains((Vector2)r.InverseTransformPoint(ray.GetPoint(distance)));
    }

    void Highlight(Button button, bool active)
    {
        if (!button) return;
        if (button == previous || button == next)
            button.transform.Find("Image Cover").GetComponent<Image>().enabled = active;
        else if (button == back)
            button.transform.localScale = Vector3.one * (active ? .053f : .05f);
        else
            button.GetComponent<RawImage>().color = active ? new Color(.78f, .93f, 1) : Color.white;
    }

    internal void SpatialMenu()
    {
        int pages = Mathf.Max(1, (files.Count + photos.Length - 1) / photos.Length);
        WindowsSpatialMenu.Begin(files.Count == 0 ? "相册 · 暂无照片" : $"相册 · {page+1} / {pages}", page + 1);
        WindowsSpatialMenu.Add("上一页", previous);
        WindowsSpatialMenu.Add("下一页", next);
        for (int i = 0; i < photos.Length; i++)
        {
            var slot = photos[i];
            if (!slot.gameObject.activeInHierarchy || !slot.texture) continue;
            bool enlarged = selected.gameObject.activeSelf && printMaterial.mainTexture == slot.texture;
            WindowsSpatialMenu.Add((enlarged ? "收起照片 " : "照片 ") + (page * photos.Length + i + 1), slot.GetComponent<Button>());
        }
        WindowsSpatialMenu.Add("返回标题", back);
    }

    void Update()
    {
        if (WindowsSpatialMenu.Active) return;
        float now = Time.unscaledTime;
        if (tour)
        {
            if (now - start >= 3) Leave();
            return;
        }
        bool click = Input.GetMouseButtonDown(0);
        Ray ray = click && Input.mousePosition.sqrMagnitude > 0
            ? eye.ScreenPointToRay(Input.mousePosition) : new Ray(eye.transform.position, eye.transform.forward);
        Button hit = Hit(back, ray) ? back : Hit(previous, ray) ? previous : Hit(next, ray) ? next : null;
        if (!hit)
            foreach (var photo in photos)
            {
                var button = photo.GetComponent<Button>();
                if (Hit(button, ray)) { hit = button; break; }
            }
        if (focus != hit)
        {
            Highlight(focus, false);
            focus = hit;
            Highlight(focus, true);
        }
        if (now < ready) return;
        var rotation = eye.transform.localEulerAngles;
        int result = gesture.Push(now, rotation.x, rotation.y);
        if (result < 0 || Input.GetKeyDown(KeyCode.Backspace))
        {
            if (selected.gameObject.activeSelf) selected.gameObject.SetActive(false);
            else Leave();
        }
        else if (hit && (click || result > 0 || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
            hit.onClick.Invoke();
        else return;
        gesture.Reset();
        ready = now + .5f;
    }

    void OnDestroy()
    {
        foreach (var copy in materials) Destroy(copy);
        if (photos != null)
            foreach (var slot in photos) if (slot && slot.texture) Destroy(slot.texture);
    }
}
