using System.Linq;
using UnityEngine;

public static class GUIDrawer
{
	public static void Draw(float x, float y, string str, float baseW = 7f, float baseH = 15f, bool isLeftUp = true)
	{
		Draw(ref x, ref y, str, baseW, baseH);
	}

	public static void Draw(ref float x, ref float y, string str, float baseW = 7f, float baseH = 15f, bool isLeftUp = true)
	{
		if (!(str == string.Empty))
		{
			string[] array = str.Replace("\r\n", "\n").Split('\n');
			float num = (float)array.Max((string max) => max.Length) * baseW;
			float num2 = (float)array.Length * baseH;
			GUI.Box(new Rect(x, y, num + 10f, num2 + 5f), string.Empty);
			GUI.Label(new Rect(x + 5f, y, Screen.width, Screen.height), str);
			x += num;
			if (isLeftUp)
			{
				y += num2 + baseH;
			}
			else
			{
				y -= num2 + baseH;
			}
		}
	}

	public static float GetWidth(string str, float baseW = 7f)
	{
		return (!(str == string.Empty)) ? ((float)str.Replace("\r\n", "\n").Split('\n').Max((string max) => max.Length) * baseW) : 0f;
	}

	public static float GetHeight(string str, float baseH = 15f)
	{
		return (!(str == string.Empty)) ? ((float)str.Replace("\r\n", "\n").Split('\n').Length * baseH + baseH) : 0f;
	}
}
