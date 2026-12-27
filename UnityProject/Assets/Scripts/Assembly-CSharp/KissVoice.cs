using System.Collections.Generic;
using UnityEngine;

public class KissVoice
{
	public enum TYPE
	{
		BREATH = 0,
		BREATHE_HARD = 1,
		KISS_LIGHT = 2,
		KISS_LOOP = 3,
		START = 4,
		LEAVING = 5,
		GAZE_FACE = 6,
		GAZE_BUST = 7,
		GAZE_ASOKO = 8,
		LOOKING_AROUND = 9,
		REFUSE_TOUCH = 10,
		KISS_OUT = 11,
		END = 12,
		NUM = 13
	}

	public enum TERMS
	{
		NONE = 0,
		FIRST = 1,
		NON_FIRST = 2,
		LOW = 4,
		MIDDLE = 8,
		HIGH = 16,
		DO_NOTING = 32,
		KISS_LITTLE = 64,
		KISS_SOMEWHAT = 128,
		KISS_MANY = 256,
		NUM = 9
	}

	private const int logMax = 3;

	private static readonly string[] TypeNames = new string[13]
	{
		"呼吸", "乱れ呼吸", "短いキス", "キスループ", "開始", "放置", "顔凝視", "胸凝視", "股凝視", "キョロキョロ",
		"おさわり拒否", "キス離れ", "終了"
	};

	private static readonly string[] TermsNames = new string[9] { "初回", "汎用", "弱", "中", "強", "何もしなかった", "キスちょっと", "キス普通", "キスたくさん" };

	private List<KissVoiceData> datas = new List<KissVoiceData>();

	private KissVoiceLogManager logMgr;

	public KissVoice(TextAsset text)
	{
		Load(text);
		logMgr = new KissVoiceLogManager(3);
	}

	public void Load(TextAsset text)
	{
		ListDataLoader listDataLoader = new ListDataLoader();
		listDataLoader.Load_Text(text);
		for (int i = 0; i < listDataLoader.Y_Num; i++)
		{
			datas.Add(new KissVoiceData(i, listDataLoader.Get(0, i), listDataLoader.Get(1, i), listDataLoader.Get(2, i), listDataLoader.Get(3, i), listDataLoader.Get(4, i), listDataLoader.Get(5, i)));
		}
	}

	public static TYPE CheckTYPE(string str)
	{
		for (int i = 0; i < TypeNames.Length; i++)
		{
			if (str == TypeNames[i])
			{
				return (TYPE)i;
			}
		}
		Debug.LogError("不明な値：" + str);
		return TYPE.NUM;
	}

	public static int CheckTERMS(string str)
	{
		int num = 0;
		for (int i = 0; i < TermsNames.Length; i++)
		{
			if (str == TermsNames[i])
			{
				num |= 1 << (i & 0x1F);
			}
		}
		return num;
	}

	public KissVoiceData SerchVoice(TYPE type, int term)
	{
		List<KissVoiceData> list = new List<KissVoiceData>();
		foreach (KissVoiceData data in datas)
		{
			if (type == data.type && (term & data.terms) == data.terms)
			{
				list.Add(data);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError("条件に合う音声がない");
			return null;
		}
		logMgr.CheckList(type, list);
		int index = Random.Range(0, list.Count);
		KissVoiceData kissVoiceData = list[index];
		logMgr.AddLog(kissVoiceData);
		return kissVoiceData;
	}
}
