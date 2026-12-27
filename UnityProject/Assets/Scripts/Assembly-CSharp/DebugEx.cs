using System.Linq;
using System.Text;
using UnityEngine;

public static class DebugEx
{
	public static void ArrayPrint<T>(T[] print, string head, Object context = null)
	{
	}

	public static string ConvertString<T>(T[] print, string head)
	{
		StringBuilder stringBuilder = new StringBuilder(head);
		foreach (var item in print.Select((T p) => p.ToString()).Select((string s, int i) => new { s, i }))
		{
			stringBuilder.AppendFormat("{0}{1}", item.s, (item.i >= print.Length - 1) ? string.Empty : ",");
		}
		return stringBuilder.ToString();
	}

	public static void PathCheck()
	{
		Debug.Log("temporaryCachePath:" + Application.temporaryCachePath);
		Debug.Log("streamingAssetsPath:" + Application.streamingAssetsPath);
		Debug.Log("dataPath:" + Application.dataPath);
		Debug.Log("persistentDataPath:" + Application.persistentDataPath);
	}
}
