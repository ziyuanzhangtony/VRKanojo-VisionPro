using System;
using System.Collections.Generic;
using UnityEngine;

public class CharReference : MonoBehaviour
{
	public enum RefObjKey
	{
		HeadParent = 0,
		HairParent = 1,
		AP_Head = 2,
		AP_Megane = 3,
		AP_Earring_L = 4,
		AP_Earring_R = 5,
		AP_Mouth = 6,
		AP_Nose = 7,
		AP_Neck = 8,
		AP_Chest = 9,
		AP_Wrist_L = 10,
		AP_Wrist_R = 11,
		AP_Arm_L = 12,
		AP_Arm_R = 13,
		AP_Index_L = 14,
		AP_Index_R = 15,
		AP_Middle_L = 16,
		AP_Middle_R = 17,
		AP_Ring_L = 18,
		AP_Ring_R = 19,
		AP_Leg_L = 20,
		AP_Leg_R = 21,
		AP_Ankle_L = 22,
		AP_Ankle_R = 23,
		AP_Tikubi_L = 24,
		AP_Tikubi_R = 25,
		AP_Waist = 26,
		AP_Shoulder_L = 27,
		AP_Shoulder_R = 28,
		AP_Hand_L = 29,
		AP_Hand_R = 30,
		H_Kokan = 31,
		H_DanDir = 32,
		S_TongueF = 33,
		S_TongueB = 34,
		S_TongueB_Gomu = 35,
		S_Body = 36,
		S_Son = 37,
		S_Son_Gomu = 38,
		S_UHair = 39,
		S_Hand = 40,
		S_Hand_Gomu = 41,
		S_MNPB = 42,
		S_NIP = 43,
		S_CTOP_T_DEF = 44,
		S_CTOP_T_NUGE = 45,
		S_CTOP_B_DEF = 46,
		S_CTOP_B_NUGE = 47,
		S_CBOT_T_DEF = 48,
		S_CBOT_T_NUGE = 49,
		S_CBOT_B_DEF = 50,
		S_CBOT_B_NUGE = 51,
		S_SWIM_T_DEF = 52,
		S_SWIM_T_NUGE = 53,
		S_SWIM_B_DEF = 54,
		S_SWIM_B_NUGE = 55,
		S_STOP_T_DEF = 56,
		S_STOP_T_NUGE = 57,
		S_STOP_B_DEF = 58,
		S_STOP_B_NUGE = 59,
		S_SBOT_T_DEF = 60,
		S_SBOT_T_NUGE = 61,
		S_SBOT_B_DEF = 62,
		S_SBOT_B_NUGE = 63,
		S_SWIM_T_OPT = 64,
		S_SWIM_B_OPT = 65,
		S_BRA_DEF = 66,
		S_BRA_NUGE = 67,
		S_SHORTS_DEF = 68,
		S_SHORTS_NUGE = 69,
		S_PANST_DEF = 70,
		S_PANST_NUGE = 71,
		S_TEARS_01 = 72,
		S_TEARS_02 = 73,
		S_TEARS_03 = 74,
		L_TOP_T_DEF_F01 = 75,
		L_TOP_T_DEF_F02 = 76,
		L_TOP_T_DEF_B01 = 77,
		L_TOP_T_DEF_B02 = 78,
		L_TOP_T_NUGE_F01 = 79,
		L_TOP_T_NUGE_F02 = 80,
		L_TOP_T_NUGE_B01 = 81,
		L_TOP_T_NUGE_B02 = 82,
		L_TOP_B_DEF_F01 = 83,
		L_TOP_B_DEF_F02 = 84,
		L_TOP_B_DEF_B01 = 85,
		L_TOP_B_DEF_B02 = 86,
		L_TOP_B_NUGE_F01 = 87,
		L_TOP_B_NUGE_F02 = 88,
		L_TOP_B_NUGE_B01 = 89,
		L_TOP_B_NUGE_B02 = 90,
		L_BOT_B_DEF_F01 = 91,
		L_BOT_B_DEF_F02 = 92,
		L_BOT_B_DEF_B01 = 93,
		L_BOT_B_DEF_B02 = 94,
		L_BOT_B_NUGE_F01 = 95,
		L_BOT_B_NUGE_F02 = 96,
		L_BOT_B_NUGE_B01 = 97,
		L_BOT_B_NUGE_B02 = 98,
		L_BOT_T_DEF_F01 = 99,
		L_BOT_T_DEF_F02 = 100,
		L_BOT_T_DEF_B01 = 101,
		L_BOT_T_DEF_B02 = 102,
		L_BOT_T_NUGE_F01 = 103,
		L_BOT_T_NUGE_F02 = 104,
		L_BOT_T_NUGE_B01 = 105,
		L_BOT_T_NUGE_B02 = 106,
		L_SWIM_T_DEF_F01 = 107,
		L_SWIM_T_DEF_F02 = 108,
		L_SWIM_T_DEF_B01 = 109,
		L_SWIM_T_DEF_B02 = 110,
		L_SWIM_T_NUGE_F01 = 111,
		L_SWIM_T_NUGE_F02 = 112,
		L_SWIM_T_NUGE_B01 = 113,
		L_SWIM_T_NUGE_B02 = 114,
		L_SWIM_B_DEF_F01 = 115,
		L_SWIM_B_DEF_F02 = 116,
		L_SWIM_B_DEF_B01 = 117,
		L_SWIM_B_DEF_B02 = 118,
		L_SWIM_B_NUGE_F01 = 119,
		L_SWIM_B_NUGE_F02 = 120,
		L_SWIM_B_NUGE_B01 = 121,
		L_SWIM_B_NUGE_B02 = 122,
		L_BRA_DEF_F01 = 123,
		L_BRA_DEF_F02 = 124,
		L_BRA_DEF_B01 = 125,
		L_BRA_DEF_B02 = 126,
		L_BRA_NUGE_F01 = 127,
		L_BRA_NUGE_F02 = 128,
		L_BRA_NUGE_B01 = 129,
		L_BRA_NUGE_B02 = 130,
		L_SHORTS_DEF_F01 = 131,
		L_SHORTS_DEF_F02 = 132,
		L_SHORTS_DEF_B01 = 133,
		L_SHORTS_DEF_B02 = 134,
		L_SHORTS_NUGE_F01 = 135,
		L_SHORTS_NUGE_F02 = 136,
		L_SHORTS_NUGE_B01 = 137,
		L_SHORTS_NUGE_B02 = 138,
		F_ADJUSTWIDTHSCALE = 139,
		A_ROOTBONE = 140
	}

	public enum TagObjKey
	{
		ObjHairB = 0,
		ObjHairF = 1,
		ObjHairS = 2,
		ObjHairO = 3,
		ObjHairAcsB = 4,
		ObjHairAcsF = 5,
		ObjHairAcsS = 6,
		ObjHairAcsO = 7,
		ObjSkinFace = 8,
		ObjEyebrow = 9,
		ObjEyeL = 10,
		ObjEyeR = 11,
		ObjEyeHi = 12,
		ObjEyelashes = 13,
		ObjBeard = 14,
		ObjEyeW = 15,
		ObjNail = 16,
		ObjNip = 17,
		ObjUnderHair = 18,
		ObjSkinBody = 19,
		ObjSkinBodyNip = 20,
		ObjCTop = 21,
		ObjCBot = 22,
		ObjBra = 23,
		ObjShorts = 24,
		ObjGloves = 25,
		ObjPanst = 26,
		ObjSocks = 27,
		ObjShoes = 28,
		ObjSwim = 29,
		ObjSTop = 30,
		ObjSBot = 31,
		ObjASlot01 = 32,
		ObjASlot02 = 33,
		ObjASlot03 = 34,
		ObjASlot04 = 35,
		ObjASlot05 = 36,
		ObjASlot06 = 37,
		ObjASlot07 = 38,
		ObjASlot08 = 39,
		ObjASlot09 = 40,
		ObjASlot10 = 41,
		ObjASlot11 = 42,
		ObjASlot12 = 43
	}

	public const ulong FbxTypeBone = 1uL;

	public const ulong FbxTypeBody = 2uL;

	public const ulong FbxTypeHead = 3uL;

	public const ulong FbxTypeHairB = 4uL;

	public const ulong FbxTypeHairF = 5uL;

	public const ulong FbxTypeHairS = 6uL;

	public const ulong FbxTypeHairO = 7uL;

	public const ulong FbxTypeBase = 8uL;

	public const ulong FbxTypeCTop = 9uL;

	public const ulong FbxTypeCBot = 10uL;

	public const ulong FbxTypeSwim = 11uL;

	public const ulong FbxTypeSTop = 12uL;

	public const ulong FbxTypeSBot = 13uL;

	public const ulong FbxTypeBra = 14uL;

	public const ulong FbxTypeShorts = 15uL;

	public const ulong FbxTypePanst = 16uL;

	public const ulong FbxTypeGloves = 17uL;

	public const ulong FbxTypeSocks = 18uL;

	public const ulong FbxTypeShoes = 19uL;

	public const ulong FbxTypeAcs01 = 20uL;

	public const ulong FbxTypeAcs02 = 21uL;

	public const ulong FbxTypeAcs03 = 22uL;

	public const ulong FbxTypeAcs04 = 23uL;

	public const ulong FbxTypeAcs05 = 24uL;

	public const ulong FbxTypeAcs06 = 25uL;

	public const ulong FbxTypeAcs07 = 26uL;

	public const ulong FbxTypeAcs08 = 27uL;

	public const ulong FbxTypeAcs09 = 28uL;

	public const ulong FbxTypeAcs10 = 29uL;

	public const ulong FbxTypeBeard = 30uL;

	public const ulong FbxTypeSiruTop = 31uL;

	public const ulong FbxTypeSiruBot = 32uL;

	public const ulong FbxTypeSiruBra = 33uL;

	public const ulong FbxTypeSiruShorts = 34uL;

	public const ulong FbxTypeSiruSwim = 35uL;

	public const ulong FbxTypeSiruHairB = 36uL;

	public const ulong FbxTypeSiruHairF = 37uL;

	public const ulong FbxTypeAcs11 = 38uL;

	public const ulong FbxTypeAcs12 = 39uL;

	public const ulong FbxTypeBaseGomu = 40uL;

	private Dictionary<RefObjKey, GameObject> dictRefObj = new Dictionary<RefObjKey, GameObject>();

	private Dictionary<TagObjKey, List<GameObject>> dictTagObj = new Dictionary<TagObjKey, List<GameObject>>();

	public void Log_ReferenceObjectNull()
	{
		if (dictRefObj == null)
		{
			return;
		}
		foreach (KeyValuePair<RefObjKey, GameObject> item in dictRefObj)
		{
			if (null == item.Value)
			{
				string message = "There is no " + item.Key.ToString() + ".";
				Debug.LogWarning(message);
			}
		}
	}

	public void Log_TagObjectNull()
	{
		if (dictTagObj == null)
		{
			return;
		}
		foreach (KeyValuePair<TagObjKey, List<GameObject>> item in dictTagObj)
		{
			if (item.Value == null)
			{
				string message = "タグ情報のList自体がない：" + item.Key;
				Debug.LogWarning(message);
			}
			else if (item.Value.Count == 0)
			{
				string message2 = "There is no " + item.Key.ToString() + ".";
				Debug.LogWarning(message2);
			}
		}
	}

	private void Awake()
	{
		foreach (int value in Enum.GetValues(typeof(TagObjKey)))
		{
			dictTagObj[(TagObjKey)value] = new List<GameObject>();
		}
	}

	public void CreateReferenceInfo(ulong flags, GameObject objRef)
	{
		CharInfo charInfo = this as CharInfo;
		ReleaseRefObject(flags);
		if (null == objRef)
		{
			return;
		}
		FindAssist findAssist = new FindAssist();
		findAssist.Initialize(objRef.transform);
		if ((long)flags >= 1L && (long)flags <= 16L)
		{
			switch ((uint)(flags - 1u))
			{
			case 2u:
				dictRefObj[RefObjKey.AP_Head] = findAssist.GetObjectFromName("N_Head");
				dictRefObj[RefObjKey.AP_Megane] = findAssist.GetObjectFromName("N_Megane");
				dictRefObj[RefObjKey.AP_Earring_L] = findAssist.GetObjectFromName("N_Earring_L");
				dictRefObj[RefObjKey.AP_Earring_R] = findAssist.GetObjectFromName("N_Earring_R");
				dictRefObj[RefObjKey.AP_Mouth] = findAssist.GetObjectFromName("N_Mouth");
				dictRefObj[RefObjKey.AP_Nose] = findAssist.GetObjectFromName("N_Nose");
				dictRefObj[RefObjKey.F_ADJUSTWIDTHSCALE] = findAssist.GetObjectFromName("cf_J_MouthMove");
				if (charInfo.Sex == 0)
				{
					dictRefObj[RefObjKey.HairParent] = findAssist.GetObjectFromName("cm_J_FaceUp_ty");
					dictRefObj[RefObjKey.S_TongueF] = findAssist.GetObjectFromName("cm_O_sita");
					return;
				}
				dictRefObj[RefObjKey.HairParent] = findAssist.GetObjectFromName("cf_J_FaceUp_ty");
				dictRefObj[RefObjKey.S_TongueF] = findAssist.GetObjectFromName("P_bero");
				dictRefObj[RefObjKey.S_TEARS_01] = findAssist.GetObjectFromName("cf_O_namida01");
				dictRefObj[RefObjKey.S_TEARS_02] = findAssist.GetObjectFromName("cf_O_namida02");
				dictRefObj[RefObjKey.S_TEARS_03] = findAssist.GetObjectFromName("cf_O_namida03");
				return;
			case 0u:
				dictRefObj[RefObjKey.AP_Neck] = findAssist.GetObjectFromName("N_Neck");
				dictRefObj[RefObjKey.AP_Chest] = findAssist.GetObjectFromName("N_Chest");
				dictRefObj[RefObjKey.AP_Wrist_L] = findAssist.GetObjectFromName("N_Wrist_L");
				dictRefObj[RefObjKey.AP_Wrist_R] = findAssist.GetObjectFromName("N_Wrist_R");
				dictRefObj[RefObjKey.AP_Arm_L] = findAssist.GetObjectFromName("N_Arm_L");
				dictRefObj[RefObjKey.AP_Arm_R] = findAssist.GetObjectFromName("N_Arm_R");
				dictRefObj[RefObjKey.AP_Index_L] = findAssist.GetObjectFromName("N_Index_L");
				dictRefObj[RefObjKey.AP_Index_R] = findAssist.GetObjectFromName("N_Index_R");
				dictRefObj[RefObjKey.AP_Middle_L] = findAssist.GetObjectFromName("N_Middle_L");
				dictRefObj[RefObjKey.AP_Middle_R] = findAssist.GetObjectFromName("N_Middle_R");
				dictRefObj[RefObjKey.AP_Ring_L] = findAssist.GetObjectFromName("N_Ring_L");
				dictRefObj[RefObjKey.AP_Ring_R] = findAssist.GetObjectFromName("N_Ring_R");
				dictRefObj[RefObjKey.AP_Leg_L] = findAssist.GetObjectFromName("N_Leg_L");
				dictRefObj[RefObjKey.AP_Leg_R] = findAssist.GetObjectFromName("N_Leg_R");
				dictRefObj[RefObjKey.AP_Ankle_L] = findAssist.GetObjectFromName("N_Ankle_L");
				dictRefObj[RefObjKey.AP_Ankle_R] = findAssist.GetObjectFromName("N_Ankle_R");
				dictRefObj[RefObjKey.AP_Tikubi_L] = findAssist.GetObjectFromName("N_Tikubi_L");
				dictRefObj[RefObjKey.AP_Tikubi_R] = findAssist.GetObjectFromName("N_Tikubi_R");
				dictRefObj[RefObjKey.AP_Waist] = findAssist.GetObjectFromName("N_Waist");
				dictRefObj[RefObjKey.AP_Shoulder_L] = findAssist.GetObjectFromName("N_Shoulder_L");
				dictRefObj[RefObjKey.AP_Shoulder_R] = findAssist.GetObjectFromName("N_Shoulder_R");
				dictRefObj[RefObjKey.AP_Hand_L] = findAssist.GetObjectFromName("N_Hand_L");
				dictRefObj[RefObjKey.AP_Hand_R] = findAssist.GetObjectFromName("N_Hand_R");
				if (charInfo.Sex == 0)
				{
					dictRefObj[RefObjKey.A_ROOTBONE] = findAssist.GetObjectFromName("cm_J_Hips");
					dictRefObj[RefObjKey.HeadParent] = findAssist.GetObjectFromName("cm_J_Head_s");
					dictRefObj[RefObjKey.H_Kokan] = findAssist.GetObjectFromName("cm_J_dan101_00");
					dictRefObj[RefObjKey.H_DanDir] = findAssist.GetObjectFromName("cm_J_dan109_00");
				}
				else
				{
					dictRefObj[RefObjKey.A_ROOTBONE] = findAssist.GetObjectFromName("cf_J_Hips");
					dictRefObj[RefObjKey.HeadParent] = findAssist.GetObjectFromName("cf_J_Head_s");
					dictRefObj[RefObjKey.H_Kokan] = findAssist.GetObjectFromName("cf_J_Kokan_dam");
				}
				return;
			case 7u:
				if (charInfo.Sex == 0)
				{
					dictRefObj[RefObjKey.S_TongueB] = findAssist.GetObjectFromName("N_tang");
					dictRefObj[RefObjKey.S_Son] = findAssist.GetObjectFromName("N_dan");
					dictRefObj[RefObjKey.S_Hand] = findAssist.GetObjectFromName("N_hand");
				}
				else
				{
					dictRefObj[RefObjKey.S_TongueB] = findAssist.GetObjectFromName("N_tang");
					dictRefObj[RefObjKey.S_MNPB] = findAssist.GetObjectFromName("N_mnpb");
					dictRefObj[RefObjKey.S_NIP] = findAssist.GetObjectFromName("N_tikubi");
				}
				return;
			case 1u:
				dictRefObj[RefObjKey.S_UHair] = findAssist.GetObjectFromName("O_mnpk");
				return;
			case 8u:
				dictRefObj[RefObjKey.S_CTOP_T_DEF] = findAssist.GetObjectFromName("N_top_a");
				dictRefObj[RefObjKey.S_CTOP_T_NUGE] = findAssist.GetObjectFromName("N_top_b");
				dictRefObj[RefObjKey.S_CTOP_B_DEF] = findAssist.GetObjectFromName("N_bot_d");
				dictRefObj[RefObjKey.S_CTOP_B_NUGE] = findAssist.GetObjectFromName("N_bot_n");
				return;
			case 9u:
				dictRefObj[RefObjKey.S_CBOT_T_DEF] = findAssist.GetObjectFromName("N_top_a");
				dictRefObj[RefObjKey.S_CBOT_T_NUGE] = findAssist.GetObjectFromName("N_top_b");
				dictRefObj[RefObjKey.S_CBOT_B_DEF] = findAssist.GetObjectFromName("N_bot_d");
				dictRefObj[RefObjKey.S_CBOT_B_NUGE] = findAssist.GetObjectFromName("N_bot_n");
				return;
			case 10u:
				dictRefObj[RefObjKey.S_SWIM_T_DEF] = findAssist.GetObjectFromName("N_top_a");
				dictRefObj[RefObjKey.S_SWIM_T_NUGE] = findAssist.GetObjectFromName("N_top_b");
				dictRefObj[RefObjKey.S_SWIM_B_DEF] = findAssist.GetObjectFromName("N_bot_a");
				dictRefObj[RefObjKey.S_SWIM_B_NUGE] = findAssist.GetObjectFromName("N_bot_b");
				dictRefObj[RefObjKey.S_SWIM_T_OPT] = findAssist.GetObjectFromName("N_top_op1");
				dictRefObj[RefObjKey.S_SWIM_B_OPT] = findAssist.GetObjectFromName("N_bot_op1");
				return;
			case 11u:
				dictRefObj[RefObjKey.S_STOP_T_DEF] = findAssist.GetObjectFromName("N_top_a");
				dictRefObj[RefObjKey.S_STOP_T_NUGE] = findAssist.GetObjectFromName("N_top_b");
				dictRefObj[RefObjKey.S_STOP_B_DEF] = findAssist.GetObjectFromName("N_bot_a");
				dictRefObj[RefObjKey.S_STOP_B_NUGE] = findAssist.GetObjectFromName("N_bot_b");
				return;
			case 12u:
				dictRefObj[RefObjKey.S_SBOT_T_DEF] = findAssist.GetObjectFromName("N_top_a");
				dictRefObj[RefObjKey.S_SBOT_T_NUGE] = findAssist.GetObjectFromName("N_top_b");
				dictRefObj[RefObjKey.S_SBOT_B_DEF] = findAssist.GetObjectFromName("N_bot_a");
				dictRefObj[RefObjKey.S_SBOT_B_NUGE] = findAssist.GetObjectFromName("N_bot_b");
				return;
			case 13u:
				dictRefObj[RefObjKey.S_BRA_DEF] = findAssist.GetObjectFromName("cf_O_bra_d");
				dictRefObj[RefObjKey.S_BRA_NUGE] = findAssist.GetObjectFromName("cf_O_bra_n");
				return;
			case 14u:
				dictRefObj[RefObjKey.S_SHORTS_DEF] = findAssist.GetObjectFromName("cf_O_shorts_d");
				dictRefObj[RefObjKey.S_SHORTS_NUGE] = findAssist.GetObjectFromName("cf_O_shorts_n");
				return;
			case 15u:
				dictRefObj[RefObjKey.S_PANST_DEF] = findAssist.GetObjectFromName("N_panst_d");
				dictRefObj[RefObjKey.S_PANST_NUGE] = findAssist.GetObjectFromName("N_panst_n");
				return;
			}
		}
		if ((long)flags < 31L || (long)flags > 40L)
		{
			return;
		}
		switch ((uint)(flags - 31u))
		{
		case 9u:
			if (charInfo.Sex == 0)
			{
				dictRefObj[RefObjKey.S_TongueB_Gomu] = findAssist.GetObjectFromName("N_tang_gomu");
				dictRefObj[RefObjKey.S_Son_Gomu] = findAssist.GetObjectFromName("N_dan_gomu");
				dictRefObj[RefObjKey.S_Hand_Gomu] = findAssist.GetObjectFromName("N_hand_gomu");
			}
			break;
		case 0u:
			dictRefObj[RefObjKey.L_TOP_T_DEF_F01] = findAssist.GetObjectFromName("N_a_f01");
			dictRefObj[RefObjKey.L_TOP_T_DEF_F02] = findAssist.GetObjectFromName("N_a_f02");
			dictRefObj[RefObjKey.L_TOP_T_DEF_B01] = findAssist.GetObjectFromName("N_a_b01");
			dictRefObj[RefObjKey.L_TOP_T_DEF_B02] = findAssist.GetObjectFromName("N_a_b02");
			dictRefObj[RefObjKey.L_TOP_T_NUGE_F01] = findAssist.GetObjectFromName("N_b_f01");
			dictRefObj[RefObjKey.L_TOP_T_NUGE_F02] = findAssist.GetObjectFromName("N_b_f02");
			dictRefObj[RefObjKey.L_TOP_T_NUGE_B01] = findAssist.GetObjectFromName("N_b_b01");
			dictRefObj[RefObjKey.L_TOP_T_NUGE_B02] = findAssist.GetObjectFromName("N_b_b02");
			dictRefObj[RefObjKey.L_TOP_B_DEF_F01] = findAssist.GetObjectFromName("N_d_f01");
			dictRefObj[RefObjKey.L_TOP_B_DEF_F02] = findAssist.GetObjectFromName("N_d_f02");
			dictRefObj[RefObjKey.L_TOP_B_DEF_B01] = findAssist.GetObjectFromName("N_d_b01");
			dictRefObj[RefObjKey.L_TOP_B_DEF_B02] = findAssist.GetObjectFromName("N_d_b02");
			dictRefObj[RefObjKey.L_TOP_B_NUGE_F01] = findAssist.GetObjectFromName("N_n_f01");
			dictRefObj[RefObjKey.L_TOP_B_NUGE_F02] = findAssist.GetObjectFromName("N_n_f02");
			dictRefObj[RefObjKey.L_TOP_B_NUGE_B01] = findAssist.GetObjectFromName("N_n_b01");
			dictRefObj[RefObjKey.L_TOP_B_NUGE_B02] = findAssist.GetObjectFromName("N_n_b02");
			break;
		case 1u:
			dictRefObj[RefObjKey.L_BOT_B_DEF_F01] = findAssist.GetObjectFromName("N_d_f01");
			dictRefObj[RefObjKey.L_BOT_B_DEF_F02] = findAssist.GetObjectFromName("N_d_f02");
			dictRefObj[RefObjKey.L_BOT_B_DEF_B01] = findAssist.GetObjectFromName("N_d_b01");
			dictRefObj[RefObjKey.L_BOT_B_DEF_B02] = findAssist.GetObjectFromName("N_d_b02");
			dictRefObj[RefObjKey.L_BOT_B_NUGE_F01] = findAssist.GetObjectFromName("N_n_f01");
			dictRefObj[RefObjKey.L_BOT_B_NUGE_F02] = findAssist.GetObjectFromName("N_n_f02");
			dictRefObj[RefObjKey.L_BOT_B_NUGE_B01] = findAssist.GetObjectFromName("N_n_b01");
			dictRefObj[RefObjKey.L_BOT_B_NUGE_B02] = findAssist.GetObjectFromName("N_n_b02");
			dictRefObj[RefObjKey.L_BOT_T_DEF_F01] = findAssist.GetObjectFromName("N_a_f01");
			dictRefObj[RefObjKey.L_BOT_T_DEF_F02] = findAssist.GetObjectFromName("N_a_f02");
			dictRefObj[RefObjKey.L_BOT_T_DEF_B01] = findAssist.GetObjectFromName("N_a_b01");
			dictRefObj[RefObjKey.L_BOT_T_DEF_B02] = findAssist.GetObjectFromName("N_a_b02");
			dictRefObj[RefObjKey.L_BOT_T_NUGE_F01] = findAssist.GetObjectFromName("N_b_f01");
			dictRefObj[RefObjKey.L_BOT_T_NUGE_F02] = findAssist.GetObjectFromName("N_b_f02");
			dictRefObj[RefObjKey.L_BOT_T_NUGE_B01] = findAssist.GetObjectFromName("N_b_b01");
			dictRefObj[RefObjKey.L_BOT_T_NUGE_B02] = findAssist.GetObjectFromName("N_b_b02");
			break;
		case 2u:
			dictRefObj[RefObjKey.L_BRA_DEF_F01] = findAssist.GetObjectFromName("N_a_f01");
			dictRefObj[RefObjKey.L_BRA_DEF_F02] = findAssist.GetObjectFromName("N_a_f02");
			dictRefObj[RefObjKey.L_BRA_DEF_B01] = findAssist.GetObjectFromName("N_a_b01");
			dictRefObj[RefObjKey.L_BRA_DEF_B02] = findAssist.GetObjectFromName("N_a_b02");
			dictRefObj[RefObjKey.L_BRA_NUGE_F01] = findAssist.GetObjectFromName("N_b_f01");
			dictRefObj[RefObjKey.L_BRA_NUGE_F02] = findAssist.GetObjectFromName("N_b_f02");
			dictRefObj[RefObjKey.L_BRA_NUGE_B01] = findAssist.GetObjectFromName("N_b_b01");
			dictRefObj[RefObjKey.L_BRA_NUGE_B02] = findAssist.GetObjectFromName("N_b_b02");
			break;
		case 3u:
			dictRefObj[RefObjKey.L_SHORTS_DEF_F01] = findAssist.GetObjectFromName("N_d_f01");
			dictRefObj[RefObjKey.L_SHORTS_DEF_F02] = findAssist.GetObjectFromName("N_d_f02");
			dictRefObj[RefObjKey.L_SHORTS_DEF_B01] = findAssist.GetObjectFromName("N_d_b01");
			dictRefObj[RefObjKey.L_SHORTS_DEF_B02] = findAssist.GetObjectFromName("N_d_b02");
			dictRefObj[RefObjKey.L_SHORTS_NUGE_F01] = findAssist.GetObjectFromName("N_n_f01");
			dictRefObj[RefObjKey.L_SHORTS_NUGE_F02] = findAssist.GetObjectFromName("N_n_f02");
			dictRefObj[RefObjKey.L_SHORTS_NUGE_B01] = findAssist.GetObjectFromName("N_n_b01");
			dictRefObj[RefObjKey.L_SHORTS_NUGE_B02] = findAssist.GetObjectFromName("N_n_b02");
			break;
		case 4u:
			dictRefObj[RefObjKey.L_SWIM_T_DEF_F01] = findAssist.GetObjectFromName("N_a_f01");
			dictRefObj[RefObjKey.L_SWIM_T_DEF_F02] = findAssist.GetObjectFromName("N_a_f02");
			dictRefObj[RefObjKey.L_SWIM_T_DEF_B01] = findAssist.GetObjectFromName("N_a_b01");
			dictRefObj[RefObjKey.L_SWIM_T_DEF_B02] = findAssist.GetObjectFromName("N_a_b02");
			dictRefObj[RefObjKey.L_SWIM_T_NUGE_F01] = findAssist.GetObjectFromName("N_b_f01");
			dictRefObj[RefObjKey.L_SWIM_T_NUGE_F02] = findAssist.GetObjectFromName("N_b_f02");
			dictRefObj[RefObjKey.L_SWIM_T_NUGE_B01] = findAssist.GetObjectFromName("N_b_b01");
			dictRefObj[RefObjKey.L_SWIM_T_NUGE_B02] = findAssist.GetObjectFromName("N_b_b02");
			dictRefObj[RefObjKey.L_SWIM_B_DEF_F01] = findAssist.GetObjectFromName("N_d_f01");
			dictRefObj[RefObjKey.L_SWIM_B_DEF_F02] = findAssist.GetObjectFromName("N_d_f02");
			dictRefObj[RefObjKey.L_SWIM_B_DEF_B01] = findAssist.GetObjectFromName("N_d_b01");
			dictRefObj[RefObjKey.L_SWIM_B_DEF_B02] = findAssist.GetObjectFromName("N_d_b02");
			dictRefObj[RefObjKey.L_SWIM_B_NUGE_F01] = findAssist.GetObjectFromName("N_n_f01");
			dictRefObj[RefObjKey.L_SWIM_B_NUGE_F02] = findAssist.GetObjectFromName("N_n_f02");
			dictRefObj[RefObjKey.L_SWIM_B_NUGE_B01] = findAssist.GetObjectFromName("N_n_b01");
			dictRefObj[RefObjKey.L_SWIM_B_NUGE_B02] = findAssist.GetObjectFromName("N_n_b02");
			break;
		case 5u:
		case 6u:
		case 7u:
		case 8u:
			break;
		}
	}

	public void ReleaseRefObject(ulong flags)
	{
		if ((long)flags >= 1L && (long)flags <= 16L)
		{
			switch ((uint)(flags - 1u))
			{
			case 0u:
				dictRefObj.Remove(RefObjKey.HeadParent);
				dictRefObj.Remove(RefObjKey.H_Kokan);
				dictRefObj.Remove(RefObjKey.H_DanDir);
				dictRefObj.Remove(RefObjKey.AP_Neck);
				dictRefObj.Remove(RefObjKey.AP_Chest);
				dictRefObj.Remove(RefObjKey.AP_Wrist_L);
				dictRefObj.Remove(RefObjKey.AP_Wrist_R);
				dictRefObj.Remove(RefObjKey.AP_Arm_L);
				dictRefObj.Remove(RefObjKey.AP_Arm_R);
				dictRefObj.Remove(RefObjKey.AP_Index_L);
				dictRefObj.Remove(RefObjKey.AP_Index_R);
				dictRefObj.Remove(RefObjKey.AP_Middle_L);
				dictRefObj.Remove(RefObjKey.AP_Middle_R);
				dictRefObj.Remove(RefObjKey.AP_Ring_L);
				dictRefObj.Remove(RefObjKey.AP_Ring_R);
				dictRefObj.Remove(RefObjKey.AP_Leg_L);
				dictRefObj.Remove(RefObjKey.AP_Leg_R);
				dictRefObj.Remove(RefObjKey.AP_Ankle_L);
				dictRefObj.Remove(RefObjKey.AP_Ankle_R);
				dictRefObj.Remove(RefObjKey.AP_Tikubi_L);
				dictRefObj.Remove(RefObjKey.AP_Tikubi_R);
				dictRefObj.Remove(RefObjKey.AP_Waist);
				dictRefObj.Remove(RefObjKey.AP_Shoulder_L);
				dictRefObj.Remove(RefObjKey.AP_Shoulder_R);
				dictRefObj.Remove(RefObjKey.AP_Hand_L);
				dictRefObj.Remove(RefObjKey.AP_Hand_R);
				return;
			case 2u:
				dictRefObj.Remove(RefObjKey.HairParent);
				dictRefObj.Remove(RefObjKey.S_TongueF);
				dictRefObj.Remove(RefObjKey.S_TEARS_01);
				dictRefObj.Remove(RefObjKey.S_TEARS_02);
				dictRefObj.Remove(RefObjKey.S_TEARS_03);
				dictRefObj.Remove(RefObjKey.AP_Head);
				dictRefObj.Remove(RefObjKey.AP_Megane);
				dictRefObj.Remove(RefObjKey.AP_Earring_L);
				dictRefObj.Remove(RefObjKey.AP_Earring_R);
				dictRefObj.Remove(RefObjKey.AP_Mouth);
				dictRefObj.Remove(RefObjKey.AP_Nose);
				dictRefObj.Remove(RefObjKey.F_ADJUSTWIDTHSCALE);
				return;
			case 7u:
				dictRefObj.Remove(RefObjKey.S_TongueB);
				dictRefObj.Remove(RefObjKey.S_Son);
				dictRefObj.Remove(RefObjKey.S_Hand);
				dictRefObj.Remove(RefObjKey.S_MNPB);
				dictRefObj.Remove(RefObjKey.S_NIP);
				return;
			case 1u:
				dictRefObj.Remove(RefObjKey.S_UHair);
				return;
			case 8u:
				dictRefObj.Remove(RefObjKey.S_CTOP_T_DEF);
				dictRefObj.Remove(RefObjKey.S_CTOP_T_NUGE);
				dictRefObj.Remove(RefObjKey.S_CTOP_B_DEF);
				dictRefObj.Remove(RefObjKey.S_CTOP_B_NUGE);
				return;
			case 9u:
				dictRefObj.Remove(RefObjKey.S_CBOT_T_DEF);
				dictRefObj.Remove(RefObjKey.S_CBOT_T_NUGE);
				dictRefObj.Remove(RefObjKey.S_CBOT_B_DEF);
				dictRefObj.Remove(RefObjKey.S_CBOT_B_NUGE);
				return;
			case 10u:
				dictRefObj.Remove(RefObjKey.S_SWIM_T_DEF);
				dictRefObj.Remove(RefObjKey.S_SWIM_T_NUGE);
				dictRefObj.Remove(RefObjKey.S_SWIM_B_DEF);
				dictRefObj.Remove(RefObjKey.S_SWIM_B_NUGE);
				dictRefObj.Remove(RefObjKey.S_SWIM_T_OPT);
				dictRefObj.Remove(RefObjKey.S_SWIM_B_OPT);
				return;
			case 11u:
				dictRefObj.Remove(RefObjKey.S_STOP_T_DEF);
				dictRefObj.Remove(RefObjKey.S_STOP_T_NUGE);
				dictRefObj.Remove(RefObjKey.S_STOP_B_DEF);
				dictRefObj.Remove(RefObjKey.S_STOP_B_NUGE);
				return;
			case 12u:
				dictRefObj.Remove(RefObjKey.S_SBOT_T_DEF);
				dictRefObj.Remove(RefObjKey.S_SBOT_T_NUGE);
				dictRefObj.Remove(RefObjKey.S_SBOT_B_DEF);
				dictRefObj.Remove(RefObjKey.S_SBOT_B_NUGE);
				return;
			case 13u:
				dictRefObj.Remove(RefObjKey.S_BRA_DEF);
				dictRefObj.Remove(RefObjKey.S_BRA_NUGE);
				return;
			case 14u:
				dictRefObj.Remove(RefObjKey.S_SHORTS_DEF);
				dictRefObj.Remove(RefObjKey.S_SHORTS_NUGE);
				return;
			case 15u:
				dictRefObj.Remove(RefObjKey.S_PANST_DEF);
				dictRefObj.Remove(RefObjKey.S_PANST_NUGE);
				return;
			}
		}
		if ((long)flags >= 31L && (long)flags <= 40L)
		{
			switch ((uint)(flags - 31u))
			{
			case 9u:
				dictRefObj.Remove(RefObjKey.S_TongueB_Gomu);
				dictRefObj.Remove(RefObjKey.S_Son_Gomu);
				dictRefObj.Remove(RefObjKey.S_Hand_Gomu);
				break;
			case 0u:
				dictRefObj.Remove(RefObjKey.L_TOP_T_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_TOP_T_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_TOP_T_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_TOP_T_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_TOP_T_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_TOP_T_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_TOP_T_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_TOP_T_NUGE_B02);
				dictRefObj.Remove(RefObjKey.L_TOP_B_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_TOP_B_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_TOP_B_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_TOP_B_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_TOP_B_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_TOP_B_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_TOP_B_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_TOP_B_NUGE_B02);
				break;
			case 1u:
				dictRefObj.Remove(RefObjKey.L_BOT_T_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_BOT_T_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_BOT_T_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_BOT_T_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_BOT_T_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_BOT_T_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_BOT_T_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_BOT_T_NUGE_B02);
				dictRefObj.Remove(RefObjKey.L_BOT_B_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_BOT_B_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_BOT_B_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_BOT_B_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_BOT_B_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_BOT_B_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_BOT_B_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_BOT_B_NUGE_B02);
				break;
			case 2u:
				dictRefObj.Remove(RefObjKey.L_BRA_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_BRA_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_BRA_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_BRA_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_BRA_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_BRA_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_BRA_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_BRA_NUGE_B02);
				break;
			case 3u:
				dictRefObj.Remove(RefObjKey.L_SHORTS_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_SHORTS_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_SHORTS_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_SHORTS_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_SHORTS_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_SHORTS_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_SHORTS_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_SHORTS_NUGE_B02);
				break;
			case 4u:
				dictRefObj.Remove(RefObjKey.L_SWIM_T_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_SWIM_T_NUGE_B02);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_DEF_F01);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_DEF_F02);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_DEF_B01);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_DEF_B02);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_NUGE_F01);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_NUGE_F02);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_NUGE_B01);
				dictRefObj.Remove(RefObjKey.L_SWIM_B_NUGE_B02);
				break;
			case 5u:
			case 6u:
			case 7u:
			case 8u:
				break;
			}
		}
	}

	public void ReleaseRefAll()
	{
		dictRefObj.Clear();
	}

	public GameObject GetReferenceInfo(RefObjKey key)
	{
		GameObject value = null;
		dictRefObj.TryGetValue(key, out value);
		return value;
	}

	private void AddListToTag(TagObjKey key, List<GameObject> add)
	{
		if (add != null)
		{
			List<GameObject> value = null;
			if (dictTagObj.TryGetValue(key, out value))
			{
				value.AddRange(add);
			}
			else
			{
				dictTagObj[key] = add;
			}
		}
	}

	public void CreateTagInfo(ulong flags, GameObject objTag)
	{
		CharInfo charInfo = this as CharInfo;
		if (null == objTag)
		{
			return;
		}
		FindAssist findAssist = new FindAssist();
		findAssist.Initialize(objTag.transform);
		if ((long)flags < 3L || (long)flags > 39L)
		{
			return;
		}
		switch ((uint)(flags - 3u))
		{
		case 5u:
			if (charInfo.Sex != 0)
			{
				AddListToTag(TagObjKey.ObjNip, findAssist.GetObjectFromTag("ObjNip"));
				AddListToTag(TagObjKey.ObjNail, findAssist.GetObjectFromTag("ObjNail"));
				AddListToTag(TagObjKey.ObjUnderHair, findAssist.GetObjectFromTag("ObjUnderHair"));
			}
			break;
		case 1u:
			AddListToTag(TagObjKey.ObjHairB, findAssist.GetObjectFromTag("ObjHair"));
			AddListToTag(TagObjKey.ObjHairAcsB, findAssist.GetObjectFromTag("ObjHairAcs"));
			break;
		case 2u:
			AddListToTag(TagObjKey.ObjHairF, findAssist.GetObjectFromTag("ObjHair"));
			AddListToTag(TagObjKey.ObjHairAcsF, findAssist.GetObjectFromTag("ObjHairAcs"));
			break;
		case 3u:
			AddListToTag(TagObjKey.ObjHairS, findAssist.GetObjectFromTag("ObjHair"));
			AddListToTag(TagObjKey.ObjHairAcsS, findAssist.GetObjectFromTag("ObjHairAcs"));
			break;
		case 4u:
			AddListToTag(TagObjKey.ObjHairO, findAssist.GetObjectFromTag("ObjHair"));
			AddListToTag(TagObjKey.ObjHairAcsO, findAssist.GetObjectFromTag("ObjHairAcs"));
			break;
		case 0u:
			AddListToTag(TagObjKey.ObjSkinFace, findAssist.GetObjectFromTag("ObjSkinFace"));
			AddListToTag(TagObjKey.ObjEyebrow, findAssist.GetObjectFromTag("ObjEyebrow"));
			AddListToTag(TagObjKey.ObjEyeL, findAssist.GetObjectFromTag("ObjEyeL"));
			AddListToTag(TagObjKey.ObjEyeR, findAssist.GetObjectFromTag("ObjEyeR"));
			AddListToTag(TagObjKey.ObjEyeW, findAssist.GetObjectFromTag("ObjEyeW"));
			if (charInfo.Sex != 0)
			{
				AddListToTag(TagObjKey.ObjEyeHi, findAssist.GetObjectFromTag("ObjEyeHi"));
				AddListToTag(TagObjKey.ObjEyelashes, findAssist.GetObjectFromTag("ObjEyelashes"));
			}
			break;
		case 6u:
			AddListToTag(TagObjKey.ObjSkinBody, findAssist.GetObjectFromTag("ObjSkinBody"));
			AddListToTag(TagObjKey.ObjSkinBodyNip, findAssist.GetObjectFromTag("ObjSkinBodyNip"));
			AddListToTag(TagObjKey.ObjCTop, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 16u:
			AddListToTag(TagObjKey.ObjShoes, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 17u:
			AddListToTag(TagObjKey.ObjASlot01, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 18u:
			AddListToTag(TagObjKey.ObjASlot02, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 19u:
			AddListToTag(TagObjKey.ObjASlot03, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 20u:
			AddListToTag(TagObjKey.ObjASlot04, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 21u:
			AddListToTag(TagObjKey.ObjASlot05, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 22u:
			AddListToTag(TagObjKey.ObjASlot06, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 23u:
			AddListToTag(TagObjKey.ObjASlot07, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 24u:
			AddListToTag(TagObjKey.ObjASlot08, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 25u:
			AddListToTag(TagObjKey.ObjASlot09, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 26u:
			AddListToTag(TagObjKey.ObjASlot10, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 35u:
			AddListToTag(TagObjKey.ObjASlot11, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 36u:
			AddListToTag(TagObjKey.ObjASlot12, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 27u:
			AddListToTag(TagObjKey.ObjBeard, findAssist.GetObjectFromTag("ObjBeard"));
			break;
		case 7u:
			AddListToTag(TagObjKey.ObjCBot, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 8u:
			AddListToTag(TagObjKey.ObjSwim, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 9u:
			AddListToTag(TagObjKey.ObjSTop, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 10u:
			AddListToTag(TagObjKey.ObjSBot, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 11u:
			AddListToTag(TagObjKey.ObjBra, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 12u:
			AddListToTag(TagObjKey.ObjShorts, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 14u:
			AddListToTag(TagObjKey.ObjGloves, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 13u:
			AddListToTag(TagObjKey.ObjPanst, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 15u:
			AddListToTag(TagObjKey.ObjSocks, findAssist.GetObjectFromTag("ObjColor"));
			break;
		case 28u:
		case 29u:
		case 30u:
		case 31u:
		case 32u:
		case 33u:
		case 34u:
			break;
		}
	}

	public void ReleaseTagObject(ulong flags)
	{
		if ((long)flags >= 3L && (long)flags <= 39L)
		{
			switch ((uint)(flags - 3u))
			{
			case 1u:
				dictTagObj[TagObjKey.ObjHairB].Clear();
				dictTagObj[TagObjKey.ObjHairAcsB].Clear();
				break;
			case 2u:
				dictTagObj[TagObjKey.ObjHairF].Clear();
				dictTagObj[TagObjKey.ObjHairAcsF].Clear();
				break;
			case 3u:
				dictTagObj[TagObjKey.ObjHairS].Clear();
				dictTagObj[TagObjKey.ObjHairAcsS].Clear();
				break;
			case 4u:
				dictTagObj[TagObjKey.ObjHairO].Clear();
				dictTagObj[TagObjKey.ObjHairAcsO].Clear();
				break;
			case 5u:
				dictTagObj[TagObjKey.ObjNip].Clear();
				dictTagObj[TagObjKey.ObjNail].Clear();
				dictTagObj[TagObjKey.ObjUnderHair].Clear();
				break;
			case 0u:
				dictTagObj[TagObjKey.ObjSkinFace].Clear();
				dictTagObj[TagObjKey.ObjEyebrow].Clear();
				dictTagObj[TagObjKey.ObjEyeL].Clear();
				dictTagObj[TagObjKey.ObjEyeR].Clear();
				dictTagObj[TagObjKey.ObjEyeHi].Clear();
				dictTagObj[TagObjKey.ObjEyelashes].Clear();
				dictTagObj[TagObjKey.ObjEyeW].Clear();
				break;
			case 6u:
				dictTagObj[TagObjKey.ObjSkinBody].Clear();
				dictTagObj[TagObjKey.ObjCTop].Clear();
				break;
			case 7u:
				dictTagObj[TagObjKey.ObjCBot].Clear();
				break;
			case 8u:
				dictTagObj[TagObjKey.ObjSwim].Clear();
				break;
			case 9u:
				dictTagObj[TagObjKey.ObjSTop].Clear();
				break;
			case 10u:
				dictTagObj[TagObjKey.ObjSBot].Clear();
				break;
			case 11u:
				dictTagObj[TagObjKey.ObjBra].Clear();
				break;
			case 12u:
				dictTagObj[TagObjKey.ObjShorts].Clear();
				break;
			case 14u:
				dictTagObj[TagObjKey.ObjGloves].Clear();
				break;
			case 13u:
				dictTagObj[TagObjKey.ObjPanst].Clear();
				break;
			case 15u:
				dictTagObj[TagObjKey.ObjSocks].Clear();
				break;
			case 16u:
				dictTagObj[TagObjKey.ObjShoes].Clear();
				break;
			case 27u:
				dictTagObj[TagObjKey.ObjBeard].Clear();
				break;
			case 17u:
				dictTagObj[TagObjKey.ObjASlot01].Clear();
				break;
			case 18u:
				dictTagObj[TagObjKey.ObjASlot02].Clear();
				break;
			case 19u:
				dictTagObj[TagObjKey.ObjASlot03].Clear();
				break;
			case 20u:
				dictTagObj[TagObjKey.ObjASlot04].Clear();
				break;
			case 21u:
				dictTagObj[TagObjKey.ObjASlot05].Clear();
				break;
			case 22u:
				dictTagObj[TagObjKey.ObjASlot06].Clear();
				break;
			case 23u:
				dictTagObj[TagObjKey.ObjASlot07].Clear();
				break;
			case 24u:
				dictTagObj[TagObjKey.ObjASlot08].Clear();
				break;
			case 25u:
				dictTagObj[TagObjKey.ObjASlot09].Clear();
				break;
			case 26u:
				dictTagObj[TagObjKey.ObjASlot10].Clear();
				break;
			case 35u:
				dictTagObj[TagObjKey.ObjASlot11].Clear();
				break;
			case 36u:
				dictTagObj[TagObjKey.ObjASlot12].Clear();
				break;
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
				break;
			}
		}
	}

	public void ReleaseTagAll()
	{
		foreach (int value in Enum.GetValues(typeof(TagObjKey)))
		{
			dictTagObj[(TagObjKey)value].Clear();
		}
	}

	public List<GameObject> GetTagInfo(TagObjKey key)
	{
		List<GameObject> value = null;
		if (dictTagObj.TryGetValue(key, out value))
		{
			return new List<GameObject>(value);
		}
		return null;
	}
}
