using UnityEngine;
using net.krej.AutoQualityChooser;
using net.krej.FPSCounter;
using net.krej.Singleton;

public class FramerateCounterDisplay : MonoBehaviour
{
	private const int FPS_BOX_WIDTH = 128;

	private const int FPS_BOX_HEIGHT = 32;

	private void OnGUI()
	{
		ShowFpsInCorner();
	}

	private void ShowFpsInCorner()
	{
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.box);
		gUIStyle.fontSize = 10;
		gUIStyle.alignment = TextAnchor.MiddleCenter;
		gUIStyle.richText = true;
		GUIStyle style = gUIStyle;
		string text = string.Format("<color=white><size=12><B>Auto Quality Chooser</B></size>\n{1}FPS ({0})</color>", QualityChanger.GetCurrentQualityName(), net.krej.Singleton.Singleton<FramerateCounter>.Instance.currentFrameRate.ToString("0"));
		GUI.Box(new Rect(0f, 0f, 128f, 32f), text, style);
	}
}
