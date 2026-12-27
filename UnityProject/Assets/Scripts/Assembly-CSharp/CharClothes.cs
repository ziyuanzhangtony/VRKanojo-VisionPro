using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharClothes
{
	protected CharInfo chaInfo;

	protected CharFile chaFile;

	protected CharFileInfoClothes clothesInfo;

	protected CharFileInfoStatus statusInfo;

	public readonly string[] AccessoryTypeName = new string[13]
	{
		"なし", "頭", "耳", "眼鏡", "顔", "首", "肩", "胸", "腰", "背中",
		"腕", "手", "脚"
	};

	public Dictionary<int, Dictionary<byte, string>> dictStateType { get; private set; }

	public CharClothes(CharInfo info)
	{
		chaInfo = info;
		chaFile = chaInfo.chaFile;
		clothesInfo = chaInfo.clothesInfo;
		statusInfo = chaInfo.statusInfo;
		dictStateType = new Dictionary<int, Dictionary<byte, string>>();
		dictStateType.Clear();
	}

	public abstract bool AddStateKind(int clothKind, string stateType);

	public abstract void RemoveStateKind(int clothKind);

	public bool IsStateKind(int stateKind)
	{
		return dictStateType.ContainsKey(stateKind);
	}

	public Dictionary<byte, string> GetStateKind(int stateKind)
	{
		Dictionary<byte, string> value = null;
		dictStateType.TryGetValue(stateKind, out value);
		return value;
	}

	public bool IsStateType(int stateKind, byte stateType)
	{
		Dictionary<byte, string> value = null;
		dictStateType.TryGetValue(stateKind, out value);
		if (value == null)
		{
			return false;
		}
		return value.ContainsKey(stateType);
	}

	public bool IsAccessory(int slotNo)
	{
		if (!MathfEx.RangeEqualOn(0, slotNo, 11))
		{
			return false;
		}
		return !(null == chaInfo.chaBody.objAccessory[slotNo]);
	}

	public abstract void SetClothesState(int clothesStateKind, byte state);

	public void SetClothesStateNext(int clothesStateKind)
	{
		byte b = statusInfo.clothesState_[clothesStateKind];
		b = (byte)((b + 1) % 3);
		SetClothesState(clothesStateKind, b);
	}

	public abstract void SetClothesStateAll(byte state);

	public abstract void UpdateClothesStateAll();

	public void SetAccessoryStateAll(bool show)
	{
		for (int i = 0; i < statusInfo.showAccessory.Length; i++)
		{
			statusInfo.showAccessory[i] = show;
		}
	}

	public string GetAccessoryDefaultParentStr(int type, int id)
	{
		Debug.Log("___GetAccessoryDefaultParentStr___:" + type + ":" + id);
		int num = Enum.GetNames(typeof(CharaListInfo.TypeAccessoryFbx)).Length;
		if (!MathfEx.RangeEqualOn(0, type, num - 1))
		{
			return string.Empty;
		}
		ListTypeFbx value = null;
		Dictionary<int, ListTypeFbx> accessoryFbxList = chaInfo.ListInfo.GetAccessoryFbxList((CharaListInfo.TypeAccessoryFbx)type);
		if (!accessoryFbxList.TryGetValue(id, out value))
		{
			return string.Empty;
		}
		return value.Parent;
	}

	public string GetAccessoryDefaultParentStr(int slotNo)
	{
		GameObject gameObject = chaInfo.chaBody.objAccessory[slotNo];
		if (null == gameObject)
		{
			return string.Empty;
		}
		ListTypeFbxComponent component = gameObject.GetComponent<ListTypeFbxComponent>();
		return component.ltfData.Parent;
	}

	public bool ChangeAccessoryParent(int slotNo, string parentStr)
	{
		if (!MathfEx.RangeEqualOn(0, slotNo, 11))
		{
			return false;
		}
		GameObject gameObject = chaInfo.chaBody.objAccessory[slotNo];
		if (null == gameObject)
		{
			return false;
		}
		ListTypeFbxComponent component = gameObject.GetComponent<ListTypeFbxComponent>();
		ListTypeFbx ltfData = component.ltfData;
		if ("0" == ltfData.Parent)
		{
			return false;
		}
		try
		{
			CharReference.RefObjKey key = (CharReference.RefObjKey)(int)Enum.Parse(typeof(CharReference.RefObjKey), parentStr);
			GameObject referenceInfo = chaInfo.GetReferenceInfo(key);
			if (null == referenceInfo)
			{
				return false;
			}
			gameObject.transform.SetParent(referenceInfo.transform, false);
			clothesInfo.accessory[slotNo].parentKey = parentStr;
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}
}
