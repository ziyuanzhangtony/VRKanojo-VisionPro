using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;

public class CharaListInfo
{
	public enum TypeFemaleFbx
	{
		cf_f_head = 0,
		cf_f_hairB = 1,
		cf_f_hairF = 2,
		cf_f_hairS = 3,
		cf_f_hairO = 4,
		cf_f_top = 5,
		cf_f_bot = 6,
		cf_f_bra = 7,
		cf_f_shorts = 8,
		cf_f_swim = 9,
		cf_f_swimtop = 10,
		cf_f_swimbot = 11,
		cf_f_gloves = 12,
		cf_f_panst = 13,
		cf_f_socks = 14,
		cf_f_shoes = 15
	}

	public enum TypeMaleFbx
	{
		cm_f_head = 0,
		cm_f_hair = 1,
		cm_f_body = 2,
		cm_f_shoes = 3
	}

	public enum TypeAccessoryFbx
	{
		ca_f_head = 0,
		ca_f_ear = 1,
		ca_f_megane = 2,
		ca_f_face = 3,
		ca_f_neck = 4,
		ca_f_shoulder = 5,
		ca_f_breast = 6,
		ca_f_waist = 7,
		ca_f_back = 8,
		ca_f_arm = 9,
		ca_f_hand = 10,
		ca_f_leg = 11
	}

	private Dictionary<int, ListTypeFbx>[] dictFbxFemale = new Dictionary<int, ListTypeFbx>[Enum.GetNames(typeof(TypeFemaleFbx)).Length];

	private Dictionary<int, ListTypeFbx>[] dictFbxMale = new Dictionary<int, ListTypeFbx>[Enum.GetNames(typeof(TypeMaleFbx)).Length];

	private Dictionary<int, ListTypeFbx>[] dictFbxAccessory = new Dictionary<int, ListTypeFbx>[Enum.GetNames(typeof(TypeAccessoryFbx)).Length];

	private List<int> lstClothesIsInit = new List<int>();

	private List<int> lstClothesIsNew = new List<int>();

	public Dictionary<string, string> dictAccessoryParentInfo { get; private set; }

	public CharaListInfo()
	{
		dictAccessoryParentInfo = new Dictionary<string, string>();
	}

	public void EntryClothesIsInit()
	{
		if (Singleton<Game>.IsInstance())
		{
			for (int i = 0; i < lstClothesIsInit.Count; i++)
			{
				Singleton<Game>.Instance.AddCustomID(lstClothesIsInit[i], 2);
			}
			for (int j = 0; j < lstClothesIsNew.Count; j++)
			{
				Singleton<Game>.Instance.AddCustomID(lstClothesIsNew[j]);
			}
		}
		lstClothesIsInit.Clear();
		lstClothesIsInit.TrimExcess();
		lstClothesIsNew.Clear();
		lstClothesIsNew.TrimExcess();
	}

	public static byte CheckCustomID(int fullID)
	{
		if (Singleton<Game>.IsInstance())
		{
			return Singleton<Game>.Instance.CheckCustomID(fullID);
		}
		Debug.LogWarning("Manager.Game.Instanceがない");
		return 0;
	}

	public static byte CheckCustomID(int category, int id)
	{
		int id2 = category * 1000 + id;
		if (Singleton<Game>.IsInstance())
		{
			return Singleton<Game>.Instance.CheckCustomID(id2);
		}
		Debug.LogWarning("Manager.Game.Instanceがない");
		return 0;
	}

	public static void AddCustomID(int category, int id, byte flags)
	{
		int id2 = category * 1000 + id;
		if (Singleton<Game>.IsInstance())
		{
			Singleton<Game>.Instance.AddCustomID(id2, flags);
		}
	}

	public Dictionary<int, ListTypeFbx> GetFemaleFbxList(TypeFemaleFbx type, bool copy = true)
	{
		if (dictFbxFemale[(int)type] == null)
		{
			return null;
		}
		return (!copy) ? dictFbxFemale[(int)type] : new Dictionary<int, ListTypeFbx>(dictFbxFemale[(int)type]);
	}

	public Dictionary<int, ListTypeFbx> GetMaleFbxList(TypeMaleFbx type, bool copy = true)
	{
		if (dictFbxMale[(int)type] == null)
		{
			return null;
		}
		return (!copy) ? dictFbxMale[(int)type] : new Dictionary<int, ListTypeFbx>(dictFbxMale[(int)type]);
	}

	public Dictionary<int, ListTypeFbx> GetAccessoryFbxList(TypeAccessoryFbx type, bool copy = true)
	{
		if (dictFbxAccessory[(int)type] == null)
		{
			return null;
		}
		return (!copy) ? dictFbxAccessory[(int)type] : new Dictionary<int, ListTypeFbx>(dictFbxAccessory[(int)type]);
	}

	public bool LoadListInfoAll()
	{
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("list/characustom/");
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
				TypeFemaleFbx[] array = (TypeFemaleFbx[])Enum.GetValues(typeof(TypeFemaleFbx));
				TypeFemaleFbx[] array2 = array;
				foreach (TypeFemaleFbx typeFemaleFbx in array2)
				{
					if (dictFbxFemale[(int)typeFemaleFbx] == null)
					{
						dictFbxFemale[(int)typeFemaleFbx] = new Dictionary<int, ListTypeFbx>();
					}
					TextAsset[] array3 = allAssets;
					foreach (TextAsset textAsset in array3)
					{
						if (textAsset.name.Contains(typeFemaleFbx.ToString() + "_"))
						{
							LoadListInfo(dictFbxFemale[(int)typeFemaleFbx], textAsset);
						}
					}
				}
				TypeMaleFbx[] array4 = (TypeMaleFbx[])Enum.GetValues(typeof(TypeMaleFbx));
				TypeMaleFbx[] array5 = array4;
				foreach (TypeMaleFbx typeMaleFbx in array5)
				{
					if (dictFbxMale[(int)typeMaleFbx] == null)
					{
						dictFbxMale[(int)typeMaleFbx] = new Dictionary<int, ListTypeFbx>();
					}
					TextAsset[] array6 = allAssets;
					foreach (TextAsset textAsset2 in array6)
					{
						if (textAsset2.name.Contains(typeMaleFbx.ToString() + "_"))
						{
							LoadListInfo(dictFbxMale[(int)typeMaleFbx], textAsset2);
						}
					}
				}
				TypeAccessoryFbx[] array7 = (TypeAccessoryFbx[])Enum.GetValues(typeof(TypeAccessoryFbx));
				TypeAccessoryFbx[] array8 = array7;
				foreach (TypeAccessoryFbx typeAccessoryFbx in array8)
				{
					if (dictFbxAccessory[(int)typeAccessoryFbx] == null)
					{
						dictFbxAccessory[(int)typeAccessoryFbx] = new Dictionary<int, ListTypeFbx>();
					}
					TextAsset[] array9 = allAssets;
					foreach (TextAsset textAsset3 in array9)
					{
						if (textAsset3.name.Contains(typeAccessoryFbx.ToString() + "_"))
						{
							LoadListInfo(dictFbxAccessory[(int)typeAccessoryFbx], textAsset3);
						}
					}
				}
				AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
			}
		}
		dictAccessoryParentInfo["AP_Head"] = "頭";
		dictAccessoryParentInfo["AP_Megane"] = "眼鏡";
		dictAccessoryParentInfo["AP_Earring_L"] = "左耳";
		dictAccessoryParentInfo["AP_Earring_R"] = "右耳";
		dictAccessoryParentInfo["AP_Mouth"] = "口";
		dictAccessoryParentInfo["AP_Nose"] = "鼻";
		dictAccessoryParentInfo["AP_Neck"] = "首";
		dictAccessoryParentInfo["AP_Chest"] = "胸";
		dictAccessoryParentInfo["AP_Wrist_L"] = "左手首";
		dictAccessoryParentInfo["AP_Wrist_R"] = "右手首";
		dictAccessoryParentInfo["AP_Arm_L"] = "左腕";
		dictAccessoryParentInfo["AP_Arm_R"] = "右腕";
		dictAccessoryParentInfo["AP_Index_L"] = "左人差し指";
		dictAccessoryParentInfo["AP_Index_R"] = "右人差し指";
		dictAccessoryParentInfo["AP_Middle_L"] = "左中指";
		dictAccessoryParentInfo["AP_Middle_R"] = "右中指";
		dictAccessoryParentInfo["AP_Ring_L"] = "左薬指";
		dictAccessoryParentInfo["AP_Ring_R"] = "右薬指";
		dictAccessoryParentInfo["AP_Leg_L"] = "左足";
		dictAccessoryParentInfo["AP_Leg_R"] = "右足";
		dictAccessoryParentInfo["AP_Ankle_L"] = "左足首";
		dictAccessoryParentInfo["AP_Ankle_R"] = "右足首";
		dictAccessoryParentInfo["AP_Tikubi_L"] = "左乳首";
		dictAccessoryParentInfo["AP_Tikubi_R"] = "右乳首";
		dictAccessoryParentInfo["AP_Waist"] = "腰";
		dictAccessoryParentInfo["AP_Shoulder_L"] = "左肩";
		dictAccessoryParentInfo["AP_Shoulder_R"] = "右肩";
		dictAccessoryParentInfo["AP_Hand_L"] = "左手";
		dictAccessoryParentInfo["AP_Hand_R"] = "右手";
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

	private bool LoadListInfo<T>(Dictionary<int, T> dictData, string assetPath, string resourcePath) where T : ListInfoBase, new()
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		LoadListInfoString(dictionary, assetPath, resourcePath);
		return LoadListInfoSub(dictData, dictionary);
	}

	private bool LoadListInfo<T>(Dictionary<int, T> dictData, TextAsset ta) where T : ListInfoBase, new()
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		LoadListInfoString(dictionary, ta);
		return LoadListInfoSub(dictData, dictionary);
	}

	private bool LoadListInfoSub<T>(Dictionary<int, T> dictData, Dictionary<int, string[]> dictBuf) where T : ListInfoBase, new()
	{
		foreach (KeyValuePair<int, string[]> item3 in dictBuf)
		{
			T val = new T();
			val.Set(item3.Value);
			if (!("0" == val.Name))
			{
				dictData[val.Id] = val;
				if (val.IsGet == 1)
				{
					int item = val.Category * 1000 + val.Id;
					lstClothesIsInit.Add(item);
				}
				else if (val.IsGet == 2)
				{
					int item2 = val.Category * 1000 + val.Id;
					lstClothesIsNew.Add(item2);
				}
			}
		}
		return true;
	}
}
