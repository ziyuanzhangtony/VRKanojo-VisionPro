using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class WindowsSpatialMenu
{
#if UNITY_VISIONOS && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void VRKMenuSet(int scene, int page, [MarshalAs(UnmanagedType.LPUTF8Str)] string manifest);
    [DllImport("__Internal")] static extern void VRKUISet(int scene, int page, int speed, int flags, int tracking);
    [DllImport("__Internal")] static extern int VRKUIPop([Out] float[] buffer);
#else
    static void VRKMenuSet(int scene, int page, string manifest) {}
    static void VRKUISet(int scene, int page, int speed, int flags, int tracking) {}
    static int VRKUIPop(float[] buffer) => 0;
#endif
    static readonly float[] input = new float[11];
    static readonly List<Action> handlers = new List<Action>();
    static readonly StringBuilder rows = new StringBuilder();
    static WindowsShell owner;
    static string last;
    static int page;

    public static bool Active => owner != null;
    public static void Clear()
    {
        if (last != null) VRKUISet(0, 0, 0, 0, 0);
        owner = null;
        last = null;
        handlers.Clear();
    }

    static string Clean(string s) => (s ?? "").Replace('\t', ' ').Replace('\n', ' ').Replace('\r', ' ');
    internal static void Begin(string title, int state)
    {
        page = state;
        handlers.Clear();
        rows.Clear().Append(Clean(title));
    }
    internal static void Add(string label, Action handler, bool enabled = true)
    {
        if (handlers.Count >= 200) return;
        rows.Append('\n').Append(100 + handlers.Count).Append(enabled ? "\t1\t" : "\t0\t").Append(Clean(label));
        handlers.Add(enabled ? handler : null);
    }
    internal static void Add(string label, Button button)
    {
        if (!button || !button.isActiveAndEnabled) return;
        Add(label, () => {
            if (button && button.isActiveAndEnabled && button.IsInteractable()) button.onClick.Invoke();
        }, button.IsInteractable());
    }

    static string Title(string route)
    {
        switch (route)
        {
            case "VK_Adv:100": return "开始游戏";
            case "Route": return "剧情选择";
            case "InteractiveRoute": return "互动选择";
            case "TrueLesson": return "自由课程";
            case "DressRoom": return "换装室";
            case "Config": return "设置";
            case "Exit": return "退出";
            case "MainTutorial": return "操作教学";
            case "PhotoRoom": return "相册";
            case "VK_Adv_Bathroom": return "浴室";
            case "Title": return "返回标题";
            default: return route;
        }
    }

    static void Publish(WindowsShell shell, int scene)
    {
        int previous = page;
        if (shell.activity) shell.activity.SpatialMenu();
        else if (shell.photo) shell.photo.SpatialMenu();
        else if (shell.dress) shell.dress.SpatialMenu();
        else
        {
            Begin(scene == 7 ? "VR Kanojo" : scene == 13 ? "剧情选择" : "互动选择", 0);
            var sound = shell.GetComponent<AudioSource>();
            for (int i = 0; i < shell.buttons.Length; ++i)
            {
                Button b = shell.buttons[i];
                string route = shell.routes[i];
                if (!b || !b.isActiveAndEnabled || string.IsNullOrEmpty(route)) continue;
                string label = shell.route ? shell.route.captions[i] : Title(route);
                Add(label, () => {
                    if (!b || !b.isActiveAndEnabled || !b.IsInteractable()) return;
                    if (sound && shell.click) sound.PlayOneShot(shell.click);
                    b.onClick.Invoke();
                }, route != "Config" && b.IsInteractable());
            }
        }
        string data = rows.ToString();
        if (previous == page && last == data) return;
        last = data;
        VRKMenuSet(scene, page, data);
        UnityEngine.Debug.Log($"PC_SPATIAL_MENU scene={scene} page={page} items={handlers.Count}");
    }

    public static bool Tick(WindowsShell shell)
    {
        int scene = shell.gameObject.scene.buildIndex;
        if (!shell.UseNativeMenus || !(scene == 7 || scene == 11 || scene == 12 ||
            scene == 13 || scene == 14 || scene == 26 || scene == 27))
        {
            if (owner == shell) Clear();
            return false;
        }
        if (owner != shell)
        {
            Clear();
            owner = shell;
            Publish(shell, scene);
        }
        if (VRKUIPop(input) != 0)
        {
            int index = (int)input[0] - 100;
            if (input[1] == 0 && index >= 0 && index < handlers.Count && handlers[index] != null)
            {
                UnityEngine.Debug.Log($"PC_SPATIAL_MENU_INPUT scene={scene} code={index + 100}");
                handlers[index]();
                if (owner == shell) Publish(shell, scene);
            }
        }
        return true;
    }
}
