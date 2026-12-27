using System;
using System.Collections.Generic;

public class CharMaleClothes : CharClothes
{
	private CharMaleFile maleFile;

	private CharFileInfoClothesMale maleClothesInfo;

	private CharFileInfoStatusMale maleStatusInfo;

	public CharMaleClothes(CharInfo info)
		: base(info)
	{
		maleFile = chaFile as CharMaleFile;
		maleClothesInfo = clothesInfo as CharFileInfoClothesMale;
		maleStatusInfo = statusInfo as CharFileInfoStatusMale;
	}

	public override bool AddStateKind(int clothKind, string stateType)
	{
		base.dictStateType.Remove(clothKind);
		byte b = byte.Parse(stateType);
		if (!MathfEx.RangeEqualOn(0, b, 1))
		{
			return false;
		}
		Dictionary<byte, string> dictionary = new Dictionary<byte, string>();
		if (b == 0)
		{
			dictionary[0] = "着衣";
			dictionary[1] = "半脱";
			dictionary[2] = "脱衣";
		}
		else
		{
			dictionary[0] = "着衣";
			dictionary[2] = "脱衣";
		}
		base.dictStateType[clothKind] = dictionary;
		return true;
	}

	public override void RemoveStateKind(int clothKind)
	{
		base.dictStateType.Remove(clothKind);
	}

	public override void SetClothesState(int clothesStateKind, byte state)
	{
		while (state <= 2)
		{
			if (IsStateType(clothesStateKind, state))
			{
				maleStatusInfo.clothesState_[clothesStateKind] = state;
				break;
			}
			state++;
		}
	}

	public override void SetClothesStateAll(byte state)
	{
		int num = Enum.GetNames(typeof(CharDefine.ClothesStateKindMale)).Length;
		for (int i = 0; i < num; i++)
		{
			SetClothesState(i, state);
		}
	}

	public override void UpdateClothesStateAll()
	{
		int num = Enum.GetNames(typeof(CharDefine.ClothesStateKindMale)).Length;
		for (int i = 0; i < num; i++)
		{
			SetClothesState(i, statusInfo.clothesState_[i]);
		}
	}

	public bool ChangeClothesColor(int clothKind)
	{
		return true;
	}
}
