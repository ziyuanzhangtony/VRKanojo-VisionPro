using UnityEngine;
using UnityEngine.UI;

// PC RouteSelectScene and InteractiveRouteScene build one button for each
// record. Keep the two play histories separate across scene changes.
[DefaultExecutionOrder(-100)]
public sealed class WindowsRoute : MonoBehaviour
{
    public Button[] choices;
    public string[] routes;
    public string[] captions;


    const string Prefix = "VRK.Played.";

    // Call when the selected story actually starts, as in CommandVKInit.
    // Merely opening the menu or hovering a button never changes progress.
    public static void MarkPlayed(string route)
    {
        if (string.IsNullOrEmpty(route) ||
            !(route.StartsWith("VK_Adv:") || route.StartsWith("Interactive:"))) return;
        if (PlayerPrefs.GetInt(Prefix + route, 0) != 0) return;
        PlayerPrefs.SetInt(Prefix + route, 1);
        PlayerPrefs.Save();
    }

    void OnEnable()
    {
        if (choices == null) return;
        int available = 0;
        for (int i = 0; i < choices.Length; i++)
        {
            bool back = routes[i] == "Title";
            bool unlocked = back || PlayerPrefs.GetInt(Prefix + routes[i], 0) != 0;
            choices[i].interactable = true;
            choices[i].GetComponentInChildren<Text>(true).text = captions[i];
            if (!back && unlocked) available++;
        }
        UnityEngine.Debug.Log($"WINDOWS_ROUTE entries={choices.Length - 1} visible={choices.Length-1} played={available}");
    }
}
