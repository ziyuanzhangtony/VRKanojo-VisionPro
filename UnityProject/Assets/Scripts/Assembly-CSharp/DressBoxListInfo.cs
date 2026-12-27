using System;
using System.Collections.Generic;
using UnityEngine;

public class DressBoxListInfo
{
	public enum TypeDressBoxFbx
	{
		dressbox = 0
	}

	public enum TypeClothDressBox
	{
		p_cf_body_top = 0,
		p_cf_shorts = 1,
		p_cf_socks = 2,
		p_cf_panst = 3,
		p_cf_acc_megane = 4
	}

	private Dictionary<int, ListTypeDressBoxFbx>[] dictFbxDressBox = new Dictionary<int, ListTypeDressBoxFbx>[Enum.GetNames(typeof(TypeDressBoxFbx)).Length];

	public Dictionary<int, ListTypeDressBoxFbx> GetDressBoxFbxList(TypeDressBoxFbx type, bool copy = true)
	{
		if (dictFbxDressBox[(int)type] == null)
		{
			return null;
		}
		return (!copy) ? dictFbxDressBox[(int)type] : new Dictionary<int, ListTypeDressBoxFbx>(dictFbxDressBox[(int)type]);
	}

	public bool LoadDressBoxListInfo()
	{
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("list/dressbox/");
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
				TypeDressBoxFbx[] array = (TypeDressBoxFbx[])Enum.GetValues(typeof(TypeDressBoxFbx));
				TypeDressBoxFbx[] array2 = array;
				foreach (TypeDressBoxFbx typeDressBoxFbx in array2)
				{
					if (dictFbxDressBox[(int)typeDressBoxFbx] == null)
					{
						dictFbxDressBox[(int)typeDressBoxFbx] = new Dictionary<int, ListTypeDressBoxFbx>();
					}
					TextAsset[] array3 = allAssets;
					foreach (TextAsset textAsset in array3)
					{
						if (textAsset.name.Contains(typeDressBoxFbx.ToString() + "_"))
						{
							LoadListInfo(dictFbxDressBox[(int)typeDressBoxFbx], textAsset);
						}
					}
				}
				AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
			}
		}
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
				int key = int.Parse(array[0]);
				dictData[key] = array;
			}
		}
		return true;
	}

	private bool LoadListInfo<T>(Dictionary<int, T> dictData, string assetPath, string resourcePath) where T : ListInfoDressBoxBase, new()
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		LoadListInfoString(dictionary, assetPath, resourcePath);
		return LoadListInfoSub(dictData, dictionary);
	}

	private bool LoadListInfo<T>(Dictionary<int, T> dictData, TextAsset ta) where T : ListInfoDressBoxBase, new()
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		LoadListInfoString(dictionary, ta);
		return LoadListInfoSub(dictData, dictionary);
	}

	private bool LoadListInfoSub<T>(Dictionary<int, T> dictData, Dictionary<int, string[]> dictBuf) where T : ListInfoDressBoxBase, new()
	{
		foreach (KeyValuePair<int, string[]> item in dictBuf)
		{
			T val = new T();
			val.Set(item.Value);
			if (!("0" == val.Name))
			{
				dictData[val.No_] = val;
			}
		}
		return true;
	}
}
