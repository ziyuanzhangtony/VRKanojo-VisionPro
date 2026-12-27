using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharFemaleClothes : CharClothes
{
	private CharFemaleFile femaleFile;

	private CharFileInfoClothesFemale femaleClothesInfo;

	private CharFileInfoStatusFemale femaleStatusInfo;

	public bool NotBra;

	public bool NotShorts;

	public bool NotBot;

	public bool AlwaysNip;

	public bool SwimsuitNoSeparate;

	public bool SwimBody;

	public CharFemaleClothes(CharInfo info)
		: base(info)
	{
		femaleFile = chaFile as CharFemaleFile;
		femaleClothesInfo = clothesInfo as CharFileInfoClothesFemale;
		femaleStatusInfo = statusInfo as CharFileInfoStatusFemale;
	}

	public override bool AddStateKind(int clothKind, string stateType)
	{
		switch ((CharDefine.ClothesKindFemale)(int)Enum.ToObject(typeof(CharDefine.ClothesKindFemale), clothKind))
		{
		case CharDefine.ClothesKindFemale.bra:
			base.dictStateType.Remove(2);
			AddStateKindSub(2, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.shorts:
			base.dictStateType.Remove(3);
			AddStateKindSub(3, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.gloves:
			base.dictStateType.Remove(8);
			AddStateKindSub(8, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.panst:
			base.dictStateType.Remove(9);
			AddStateKindSub(9, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.socks:
			base.dictStateType.Remove(10);
			AddStateKindSub(10, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.shoes:
			base.dictStateType.Remove(11);
			AddStateKindSub(11, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.top:
		case CharDefine.ClothesKindFemale.bot:
		{
			base.dictStateType.Remove(0);
			base.dictStateType.Remove(1);
			CharFemaleBody charFemaleBody2 = chaInfo.chaBody as CharFemaleBody;
			ListTypeFbx listTypeFbx3 = charFemaleBody2.infoClothes[0];
			byte b3 = 2;
			if (listTypeFbx3 != null)
			{
				b3 = byte.Parse(listTypeFbx3.Etc[0]);
			}
			byte b4 = 2;
			ListTypeFbx listTypeFbx4 = charFemaleBody2.infoClothes[1];
			if (listTypeFbx4 != null)
			{
				b4 = byte.Parse(listTypeFbx4.Etc[0]);
			}
			if (b4 != 0)
			{
				GameObject referenceInfo3 = chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CTOP_B_DEF);
				if ((bool)referenceInfo3)
				{
					switch (b3)
					{
					case 0:
						b4 = 0;
						break;
					case 1:
						if (b4 == 2)
						{
							b4 = 1;
						}
						break;
					}
				}
			}
			if (b3 != 0)
			{
				GameObject referenceInfo4 = chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CBOT_T_DEF);
				if ((bool)referenceInfo4)
				{
					switch (b4)
					{
					case 0:
						b3 = 0;
						break;
					case 1:
						if (b3 == 2)
						{
							b3 = 1;
						}
						break;
					}
				}
			}
			AddStateKindSub(0, b3);
			AddStateKindSub(1, b4);
			break;
		}
		case CharDefine.ClothesKindFemale.swim:
			base.dictStateType.Remove(4);
			base.dictStateType.Remove(5);
			AddStateKindSub(4, byte.Parse(stateType));
			AddStateKindSub(5, byte.Parse(stateType));
			break;
		case CharDefine.ClothesKindFemale.swimTop:
		case CharDefine.ClothesKindFemale.swimBot:
		{
			base.dictStateType.Remove(6);
			base.dictStateType.Remove(7);
			CharFemaleBody charFemaleBody = chaInfo.chaBody as CharFemaleBody;
			ListTypeFbx listTypeFbx = charFemaleBody.infoClothes[5];
			byte b = 2;
			if (listTypeFbx != null)
			{
				b = byte.Parse(listTypeFbx.Etc[0]);
			}
			byte b2 = 2;
			ListTypeFbx listTypeFbx2 = charFemaleBody.infoClothes[6];
			if (listTypeFbx2 != null)
			{
				b2 = byte.Parse(listTypeFbx2.Etc[0]);
			}
			if (b2 != 0)
			{
				GameObject referenceInfo = chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_STOP_B_DEF);
				if ((bool)referenceInfo)
				{
					switch (b)
					{
					case 0:
						b2 = 0;
						break;
					case 1:
						if (b2 == 2)
						{
							b2 = 1;
						}
						break;
					}
				}
			}
			if (b != 0)
			{
				GameObject referenceInfo2 = chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SBOT_T_DEF);
				if ((bool)referenceInfo2)
				{
					switch (b2)
					{
					case 0:
						b = 0;
						break;
					case 1:
						if (b == 2)
						{
							b = 1;
						}
						break;
					}
				}
			}
			AddStateKindSub(6, b);
			AddStateKindSub(7, b2);
			break;
		}
		}
		return true;
	}

	private bool AddStateKindSub(int stateKind, byte type)
	{
		if (!MathfEx.RangeEqualOn(0, type, 1))
		{
			return false;
		}
		Dictionary<byte, string> dictionary = new Dictionary<byte, string>();
		if (type == 0)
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
		base.dictStateType[stateKind] = dictionary;
		return true;
	}

	public override void RemoveStateKind(int clothKind)
	{
		switch ((CharDefine.ClothesKindFemale)(int)Enum.ToObject(typeof(CharDefine.ClothesKindFemale), clothKind))
		{
		case CharDefine.ClothesKindFemale.bra:
			base.dictStateType.Remove(2);
			break;
		case CharDefine.ClothesKindFemale.shorts:
			base.dictStateType.Remove(3);
			break;
		case CharDefine.ClothesKindFemale.gloves:
			base.dictStateType.Remove(8);
			break;
		case CharDefine.ClothesKindFemale.panst:
			base.dictStateType.Remove(9);
			break;
		case CharDefine.ClothesKindFemale.socks:
			base.dictStateType.Remove(10);
			break;
		case CharDefine.ClothesKindFemale.shoes:
			base.dictStateType.Remove(11);
			break;
		case CharDefine.ClothesKindFemale.top:
		case CharDefine.ClothesKindFemale.bot:
			base.dictStateType.Remove(0);
			base.dictStateType.Remove(1);
			AddStateKind(0, string.Empty);
			break;
		case CharDefine.ClothesKindFemale.swim:
			base.dictStateType.Remove(4);
			base.dictStateType.Remove(5);
			break;
		case CharDefine.ClothesKindFemale.swimTop:
		case CharDefine.ClothesKindFemale.swimBot:
			base.dictStateType.Remove(6);
			base.dictStateType.Remove(7);
			AddStateKind(5, string.Empty);
			break;
		}
	}

	public override void SetClothesState(int clothesStateKind, byte state)
	{
		if (state == 3)
		{
			switch (SceneManager.GetActiveScene().name)
			{
			case "VK_Adv":
				femaleStatusInfo.clothesState_[clothesStateKind] = 0;
				break;
			case "VR_Houshi":
				femaleStatusInfo.clothesState_[clothesStateKind] = 2;
				break;
			case "VR_Sonyu":
				femaleStatusInfo.clothesState_[clothesStateKind] = 2;
				break;
			case "aibu":
				femaleStatusInfo.clothesState_[clothesStateKind] = 2;
				break;
			case "kiss":
				femaleStatusInfo.clothesState_[clothesStateKind] = 0;
				break;
			default:
				femaleStatusInfo.clothesState_[clothesStateKind] = 0;
				break;
			}
			if (Singleton<Map>.Instance.objMap != null && (Singleton<Map>.Instance.MapNo == 3 || Singleton<Map>.Instance.objMap.name.Equals("Map02")))
			{
				femaleStatusInfo.clothesState_[clothesStateKind] = 2;
			}
		}
		while (state <= 2)
		{
			if (!IsStateKind(clothesStateKind))
			{
				femaleStatusInfo.clothesState_[clothesStateKind] = state;
				break;
			}
			if (IsStateType(clothesStateKind, state))
			{
				femaleStatusInfo.clothesState_[clothesStateKind] = state;
				break;
			}
			state++;
		}
		switch (clothesStateKind)
		{
		case 4:
			if (SwimsuitNoSeparate)
			{
				if (femaleStatusInfo.clothesState_[clothesStateKind] == 2)
				{
					femaleStatusInfo.clothesState_[5] = 2;
				}
				else if (femaleStatusInfo.clothesState_[5] == 2)
				{
					femaleStatusInfo.clothesState_[5] = state;
				}
			}
			break;
		case 5:
			if (SwimsuitNoSeparate)
			{
				if (femaleStatusInfo.clothesState_[clothesStateKind] == 2)
				{
					femaleStatusInfo.clothesState_[4] = 2;
				}
				else if (femaleStatusInfo.clothesState_[4] == 2)
				{
					femaleStatusInfo.clothesState_[4] = state;
				}
			}
			break;
		}
	}

	public override void SetClothesStateAll(byte state)
	{
		int num = Enum.GetNames(typeof(CharDefine.ClothesStateKindFemale)).Length;
		for (int i = 0; i < num; i++)
		{
			SetClothesState(i, state);
		}
	}

	public override void UpdateClothesStateAll()
	{
		int num = Enum.GetNames(typeof(CharDefine.ClothesStateKindFemale)).Length;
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
