using System.Collections.Generic;
using UnityEngine;

public class CaressVoice
{
	public enum TYPE
	{
		BREATH = 0,
		BREATHE_HARD = 1,
		FEEL_VOICE = 2,
		FEEL_LOOP = 3,
		XTC = 4,
		START = 5,
		LEAVING = 6,
		GAZE_FACE = 7,
		GAZE_BUST = 8,
		GAZE_ASOKO = 9,
		LOOKING_AROUND = 10,
		FEEL_SERIF = 11,
		XTC_AFTER = 12,
		END = 13,
		NUM = 14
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
		NO_XTC_F = 64,
		CANCEL_XTC_F = 128,
		XTC_SOMEWHAT_F = 256,
		XTC_MANY_F = 512,
		NUM = 10
	}

	private const int LogMax = 3;

	private static readonly string[] TypeNames = new string[14]
	{
		"呼吸", "乱れ呼吸", "喘ぎ声", "喘ぎループ", "絶頂", "開始", "放置", "顔凝視", "胸凝視", "股凝視",
		"キョロキョロ", "喘ぎ台詞", "絶頂後", "終了"
	};

	private static readonly string[] TermsNames = new string[10] { "初回", "汎用", "弱", "中", "強", "何もしなかった", "女絶頂してない", "女絶頂しそうで中断", "女絶頂普通", "女絶頂たくさん" };

	private List<CaressVoiceData> datas = new List<CaressVoiceData>();

	private CaressVoiceLogManager logMgr;

	public CaressVoice(TextAsset text)
	{
		Load(text);
		logMgr = new CaressVoiceLogManager(3);
	}

	public void Load(TextAsset text)
	{
		ListDataLoader listDataLoader = new ListDataLoader();
		listDataLoader.Load_Text(text);
		for (int i = 0; i < listDataLoader.Y_Num; i++)
		{
			datas.Add(new CaressVoiceData(i, listDataLoader.Get(0, i), listDataLoader.Get(1, i), listDataLoader.Get(2, i), listDataLoader.Get(3, i), listDataLoader.Get(4, i), listDataLoader.Get(5, i)));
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

	public CaressVoiceData SerchVoice(TYPE type, int term)
	{
		List<CaressVoiceData> list = new List<CaressVoiceData>();
		foreach (CaressVoiceData data in datas)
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
		CaressVoiceData caressVoiceData = list[index];
		logMgr.AddLog(caressVoiceData);
		return caressVoiceData;
	}
}
