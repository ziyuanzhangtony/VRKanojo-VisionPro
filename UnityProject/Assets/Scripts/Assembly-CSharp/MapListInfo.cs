using System;
using System.Collections.Generic;
using UnityEngine;

public class MapListInfo
{
	public enum TypeMapTrans
	{
		mapTransInfo00 = 0
	}

	public Dictionary<string, MapListTypeTrans>[] dictMapInfo = new Dictionary<string, MapListTypeTrans>[Enum.GetNames(typeof(TypeMapTrans)).Length];

	public MapListInfo()
	{
		LoadListInfoAll();
	}

	public Dictionary<string, MapListTypeTrans> GetMapTransList(TypeMapTrans type, bool copy = true)
	{
		if (dictMapInfo[(int)type] == null)
		{
			return null;
		}
		return (!copy) ? dictMapInfo[(int)type] : new Dictionary<string, MapListTypeTrans>(dictMapInfo[(int)type]);
	}

	public bool LoadListInfoAll()
	{
		Debug.LogWarning("LoadListInfoAll");
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("list/vk/");
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset(assetBundleNameListFromPath[i], typeof(TextAsset));
			if (assetBundleLoadAssetOperation == null)
			{
				string message = "読み込みエラー\r\nassetBundleName：" + assetBundleNameListFromPath[i];
				Debug.LogWarning(message);
			}
			else
			{
				if (assetBundleLoadAssetOperation.IsEmpty())
				{
					continue;
				}
				TextAsset[] allAssets = assetBundleLoadAssetOperation.GetAllAssets<TextAsset>();
				if (allAssets == null || allAssets.Length == 0)
				{
					string message2 = "リストがない\r\nassetBundleName：" + assetBundleNameListFromPath[i];
					Debug.LogWarning(message2);
					continue;
				}
				TypeMapTrans[] array = (TypeMapTrans[])Enum.GetValues(typeof(TypeMapTrans));
				TypeMapTrans[] array2 = array;
				foreach (TypeMapTrans typeMapTrans in array2)
				{
					if (dictMapInfo[(int)typeMapTrans] == null)
					{
						dictMapInfo[(int)typeMapTrans] = new Dictionary<string, MapListTypeTrans>();
					}
					TextAsset[] array3 = allAssets;
					foreach (TextAsset textAsset in array3)
					{
						if (textAsset.name.Contains(typeMapTrans.ToString() + "_"))
						{
							LoadListInfo(dictMapInfo[(int)typeMapTrans], textAsset);
						}
					}
				}
				Debug.LogWarning("AssetBundleManager.UnloadAssetBundle:" + assetBundleNameListFromPath[i]);
				AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
			}
		}
		Resources.UnloadUnusedAssets();
		GC.Collect();
		return true;
	}

	private bool LoadListInfoString(Dictionary<int, string[]> dictData, string assetBundleName, string assetName)
	{
		TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(assetBundleName, assetName, false, string.Empty);
		if (null == textAsset)
		{
			Debug.LogError("あってはならない");
			return false;
		}
		LoadListInfoString(dictData, textAsset);
		Debug.Log("AssetBundleManager.UnloadAssetBundle:" + assetBundleName);
		AssetBundleManager.UnloadAssetBundle(assetBundleName);
		return true;
	}

	private bool LoadListInfoString(Dictionary<int, string[]> dictData, TextAsset ta)
	{
		string[,] data;
		YS_Assist.GetListString(ta.text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		if (length != 0 && length2 != 0)
		{
			for (int i = 0; i < length; i++)
			{
				string[] array = new string[length2];
				for (int j = 0; j < length2; j++)
				{
					array[j] = data[i, j];
				}
				int key = i;
				dictData[key] = array;
			}
		}
		return true;
	}

	private bool LoadListInfo<T>(Dictionary<string, T> dictData, string assetPath, string resourcePath) where T : MapListInfoBase, new()
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		LoadListInfoString(dictionary, assetPath, resourcePath);
		return LoadListInfoSub(dictData, dictionary);
	}

	private bool LoadListInfo<T>(Dictionary<string, T> dictData, TextAsset ta) where T : MapListInfoBase, new()
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		LoadListInfoString(dictionary, ta);
		return LoadListInfoSub(dictData, dictionary);
	}

	private bool LoadListInfoSub<T>(Dictionary<string, T> dictData, Dictionary<int, string[]> dictBuf) where T : MapListInfoBase, new()
	{
		foreach (KeyValuePair<int, string[]> item in dictBuf)
		{
			T val = new T();
			val.Set(item.Value);
			if (!("0" == val.TransName))
			{
				dictData[val.TransName] = val;
			}
		}
		return true;
	}
}
