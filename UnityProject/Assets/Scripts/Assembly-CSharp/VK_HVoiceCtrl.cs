using System;
using System.Collections.Generic;
using System.Linq;
using Manager;
using UnityEngine;
using VRKanojo;

public class VK_HVoiceCtrl : MonoBehaviour
{
	[Serializable]
	public class FaceInfo
	{
		[RangeIntLabel("目の開き", 0, 10)]
		public int openEye;

		[RangeIntLabel("口の開き", 0, 10)]
		public int openMouth;

		[Label("眼の形")]
		public int eye;

		[Label("口の形")]
		public int mouth;

		[Label("涙")]
		public int tear;

		[RangeIntLabel("頬赤", 0, 10)]
		public int cheek;

		[Label("ハイライト")]
		public bool highlight;

		[Label("瞬き")]
		public bool blink;

		[Label("目首挙動")]
		public int behaviorNeckEyeLine;

		[Label("首タゲ")]
		public int targetNeckLine;

		[Label("目タゲ")]
		public int targetEyeLine;
	}

	[Serializable]
	public class VoiceListInfo
	{
		[Label("配列番号")]
		public string nameArrayNo = string.Empty;

		[Label("ファイル名")]
		public string nameFile = string.Empty;

		[Label("アセットバンドルパス")]
		public string pathAsset = string.Empty;

		[Label("上書き禁止フラグ")]
		public bool notOverWrite;

		[Label("字幕")]
		public string text = string.Empty;

		[Label("アニメかモーフか")]
		public bool isFaceAction;

		[Label("顔アニメ")]
		public string ptnFace = string.Empty;

		[Label("喋った(セリフ時のみ)")]
		public bool isPlay;

		[Label("頻度")]
		public int playRate;

		public List<FaceInfo> lstFace = new List<FaceInfo>();
	}

	[Serializable]
	public class BreathList
	{
		public List<VoiceListInfo> lstVoiceList = new List<VoiceListInfo>();

		public int total;

		public int normal;
	}

	[Serializable]
	public class VoiceListNumber
	{
		[Label("項目数")]
		public int state;

		[Label("合計")]
		public int total;

		public void Add(VoiceListNumber _num)
		{
			if (_num != null)
			{
				state += _num.state;
				total += _num.total;
			}
		}
	}

	[Serializable]
	public class VoiceList
	{
		public Dictionary<int, List<VoiceListInfo>> diclstVoiceInfoList = new Dictionary<int, List<VoiceListInfo>>();

		public VoiceListNumber num = new VoiceListNumber();
	}

	[Serializable]
	public class BreathVoicePtnInfo
	{
		public List<int> lstConditions = new List<int>();

		public List<int> lstVoice = new List<int>();
	}

	[Serializable]
	public class BreathPtn
	{
		[Label("アニメーション名")]
		public string anim = string.Empty;

		[Label("脱力フラグ")]
		public byte faintness;

		[Label("ループ中1回")]
		public bool onlyOne;

		[Label("強制フラグ")]
		public bool force;

		[Label("表情変更時間最小")]
		public float timeChangeFaceMin = 5f;

		[Label("表情変更時間最題")]
		public float timeChangeFaceMax = 5f;

		[Label("複数フラグ")]
		public bool multipleFlag;

		public List<BreathVoicePtnInfo> lstInfo = new List<BreathVoicePtnInfo>();
	}

	[Serializable]
	public class VoicePtnInfo
	{
		public List<int> lstPlayConditions = new List<int>();

		public List<int> lstVoice = new List<int>();

		[Tooltip("数字が小さいほうが優先度が高い")]
		[Label("優先度")]
		public int priority;
	}

	[Serializable]
	public class VoicePtn
	{
		[Label("アニメーション名")]
		public string anim = string.Empty;

		[Label("再生方法")]
		public int flagPlay;

		[Label("フレームor時間最小")]
		public float timeMin = 0.5f;

		[Label("時間最大")]
		public float timeMax = 0.5f;

		public List<VoicePtnInfo> lstInfo = new List<VoicePtnInfo>();
	}

	[Serializable]
	public class StartVoicePtnInfo
	{
		public List<int> lstPlayConditions = new List<int>();

		public List<int> lstVoice = new List<int>();
	}

	[Serializable]
	public class StartVoicePtn
	{
		[Label("アニメーション名")]
		public string anim = string.Empty;

		[Label("再生方法")]
		public int flagPlay;

		public List<StartVoicePtnInfo> lstInfo = new List<StartVoicePtnInfo>();
	}

	[Serializable]
	public class ShortBreathPtn
	{
		[Label("通常")]
		public List<int> normal = new List<int>();

		[Label("痛い系")]
		public List<int> pain = new List<int>();

		[Label("嫌がり系")]
		public List<int> iyagari = new List<int>();
	}

	[Serializable]
	public class VoiceAnimationPlayInfo
	{
		[Label("アニメーション名")]
		public string animation = string.Empty;

		[Label("再生した")]
		public bool isPlay_;

		[Label("何回再生した")]
		public int numPlay;

		[Label("ループアニメーション")]
		public bool isLoop;
	}

	[Serializable]
	public class VoiceAnimationPlay
	{
		public List<VoiceAnimationPlayInfo> lstPlayInfo = new List<VoiceAnimationPlayInfo>();

		[Label("絶頂した回数")]
		public int orgasm;

		[Label("射精した回数")]
		public int finish;

		public void AfterFinish(int _finish, bool _isAddLoop, bool _isFaintness)
		{
			for (int i = 0; i < lstPlayInfo.Count; i++)
			{
				if (lstPlayInfo[i].isPlay_)
				{
					lstPlayInfo[i].isPlay_ = false;
					if ((_isAddLoop || (!_isAddLoop && !lstPlayInfo[i].isLoop)) && !_isFaintness)
					{
						lstPlayInfo[i].numPlay = (lstPlayInfo[i].numPlay + 1) % 2;
					}
				}
			}
			switch (_finish)
			{
			case 0:
				orgasm = Mathf.Clamp(orgasm + 1, 0, 10);
				break;
			case 1:
				finish = Mathf.Clamp(finish + 1, 0, 10);
				break;
			default:
				finish = Mathf.Clamp(finish + 1, 0, 10);
				break;
			}
		}

		public int GetAnimationPlayNum(AnimatorStateInfo _asi, CharFemale _female)
		{
			int result = 0;
			for (int i = 0; i < lstPlayInfo.Count; i++)
			{
				if (_female.nowMotionName.Equals(lstPlayInfo[i].animation))
				{
					result = lstPlayInfo[i].numPlay;
					break;
				}
			}
			return result;
		}

		public VoiceAnimationPlayInfo GetAnimation(AnimatorStateInfo _asi, CharFemale _female)
		{
			for (int i = 0; i < lstPlayInfo.Count; i++)
			{
				if (_female.nowMotionName.Equals(lstPlayInfo[i].animation))
				{
					return lstPlayInfo[i];
				}
			}
			return null;
		}

		public VoiceAnimationPlayInfo GetAnimation(string _anim)
		{
			for (int i = 0; i < lstPlayInfo.Count; i++)
			{
				if (!(lstPlayInfo[i].animation != _anim))
				{
					return lstPlayInfo[i];
				}
			}
			return null;
		}

		public bool AddForceLoop(string _anim)
		{
			for (int i = 0; i < lstPlayInfo.Count; i++)
			{
				if (!(lstPlayInfo[i].animation != _anim))
				{
					if (lstPlayInfo[i].isPlay_)
					{
						return false;
					}
					lstPlayInfo[i].isPlay_ = true;
					return true;
				}
			}
			return false;
		}
	}

	public enum VoiceKind
	{
		breath = 0,
		breathShort = 1,
		startvoice = 2,
		voice = 3
	}

	[Serializable]
	public class Voice
	{
		public VoiceKind state_;

		[Header("呼吸")]
		public VoiceListInfo breathInfo;

		[Label("呼吸リストの配列番号")]
		public int arrayBreath;

		[Label("呼吸アニメーションステート")]
		public string animBreath;

		[Label("速い？")]
		public bool speedStateFast;

		[Label("表情変化経過時間")]
		public float timeFaceDelta;

		[Label("表情変化時間")]
		public float timeFace;

		[Label("当たってる？")]
		public bool isGaugeHit;

		[Header("セリフ")]
		public VoiceListInfo voiceInfo;

		[Label("セリフリストの配列番号")]
		public int arrayVoice;

		[Label("セリフアニメーションステート")]
		public string animVoice;

		[Header("短い喘ぎ")]
		public VoiceListInfo shortInfo;

		[Label("短い喘ぎの配列番号")]
		public int arrayShort;

		[Label("開始セリフ")]
		[Header("共通")]
		public bool isFirst;

		[Label("上書き禁止")]
		public bool notOverWrite;

		public FaceInfo Face = new FaceInfo();
	}

	public BreathList breathList = new BreathList();

	private Dictionary<int, List<VoiceListInfo>> diclstShortBreathList = new Dictionary<int, List<VoiceListInfo>>();

	private VoiceList voiceList = new VoiceList();

	private VoiceList voiceStartList = new VoiceList();

	public List<BreathPtn> lstBreathPtn = new List<BreathPtn>();

	public Dictionary<int, List<VoicePtn>> diclstVoicePtn = new Dictionary<int, List<VoicePtn>>();

	private Dictionary<int, List<StartVoicePtn>> diclstStartVoicePtn = new Dictionary<int, List<StartVoicePtn>>();

	private ShortBreathPtn shortBreathPtn = new ShortBreathPtn();

	[SerializeField]
	private VK_H_Houshi_Sonyu houshiSonyu;

	public VK_HSceneFlagCtrl ctrlFlag;

	public Voice nowVoice = new Voice();

	[SerializeField]
	private VoiceAnimationPlay playAnimation = new VoiceAnimationPlay();

	[SerializeField]
	private int personality;

	[SerializeField]
	private float voicePitch = 1f;

	private float oldFrame;

	private float timeVoicePlay;

	private float timeVoicePlayDelta;

	private int nowAnimationStateHash;

	private GlobalMethod.FloatBlend blendEye = new GlobalMethod.FloatBlend();

	private bool faceAnimeWeightFade_;

	private float faceAnimeWeight_;

	[SerializeField]
	[Header("---LocalizeController--------------")]
	private LocalizeController LocalizeController_;

	public bool LoadVoicePlayAnimationList(string _pathAssetFolder, int _action)
	{
		List<string> list = GlobalMethod.LoadAllListTextFromList(_pathAssetFolder, "voice_animation_name");
		foreach (string item in list)
		{
			if (item == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(item, out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			for (int i = 0; i < length2; i += 2)
			{
				int num = int.Parse(data[0, i]);
				if (_action != num)
				{
					continue;
				}
				for (int j = 1; j < length; j++)
				{
					string text = data[j, i];
					string strAnim = data[j, i + 1];
					if (text.IsNullOrEmpty() || strAnim.IsNullOrEmpty())
					{
						break;
					}
					VoiceAnimationPlayInfo voiceAnimationPlayInfo = playAnimation.lstPlayInfo.Find((VoiceAnimationPlayInfo voiceAnimationPlayInfo2) => voiceAnimationPlayInfo2.animation == strAnim);
					if (voiceAnimationPlayInfo == null)
					{
						playAnimation.lstPlayInfo.Add(new VoiceAnimationPlayInfo
						{
							isLoop = (text == "1"),
							animation = strAnim
						});
					}
				}
			}
		}
		return true;
	}

	public void Init(int _action, int _mode)
	{
		LoadBreathList(_action, _mode);
		LoadVoiceList(_action, _mode);
	}

	private bool LoadBreathList(int _action, int _mode)
	{
		LoadBreathBase(GlobalMethod.LoadAllListTextFromList(ctrlFlag.strAssetListFolder, "breath_" + _action.ToString("00") + "_" + _mode.ToString("00")));
		LoadBreathPtn(GlobalMethod.LoadAllListTextFromList(ctrlFlag.strAssetListFolder, "breath_sheet_" + _action.ToString("00") + "_" + _mode.ToString("00")));
		return true;
	}

	private bool LoadBreathBase(List<string> _lststr)
	{
		for (int i = 0; i < _lststr.Count; i++)
		{
			string text = _lststr[i];
			if (text == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(text, out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			int num = int.Parse(data[0, 0]);
			int num2 = 1;
			int num3 = num2 + num * 2;
			breathList.total += num * 2;
			int normal = breathList.normal;
			breathList.normal += num;
			if (num2 >= length || num3 > length)
			{
				GlobalMethod.DebugLog("呼吸ベースリストの行数が足りません [start=" + num2 + "][end=" + num3 + "][行数=" + length + "]", 1);
				continue;
			}
			List<VoiceListInfo> list = new List<VoiceListInfo>();
			for (int j = num2; j < num3; j++)
			{
				VoiceListInfo voiceListInfo = new VoiceListInfo();
				voiceListInfo.nameArrayNo = (j - num2).ToString();
				voiceListInfo.pathAsset = data[j, 0];
				voiceListInfo.nameFile = data[j, 1];
				voiceListInfo.text = data[j, 2];
				voiceListInfo.notOverWrite = data[j, 3] == "1";
				voiceListInfo.isFaceAction = data[j, 4] == "1";
				voiceListInfo.ptnFace = data[j, 5];
				for (int k = 6; k < length2; k += 11)
				{
					int num4 = k;
					FaceInfo faceInfo = new FaceInfo();
					int num5 = -1;
					try
					{
						num5 = int.Parse(data[j, num4++]);
					}
					catch
					{
					}
					if (num5 >= 0)
					{
						faceInfo.openEye = num5;
						faceInfo.openMouth = int.Parse(data[j, num4++]);
						faceInfo.eye = int.Parse(data[j, num4++]);
						faceInfo.mouth = int.Parse(data[j, num4++]);
						faceInfo.tear = int.Parse(data[j, num4++]);
						faceInfo.cheek = int.Parse(data[j, num4++]);
						faceInfo.highlight = data[j, num4++] == "1";
						faceInfo.blink = data[j, num4++] == "1";
						faceInfo.behaviorNeckEyeLine = int.Parse(data[j, num4++]);
						faceInfo.targetNeckLine = int.Parse(data[j, num4++]);
						faceInfo.targetEyeLine = int.Parse(data[j, num4++]);
						voiceListInfo.lstFace.Add(faceInfo);
					}
				}
				voiceListInfo.nameArrayNo = (normal + int.Parse(voiceListInfo.nameArrayNo) % num).ToString();
				list.Add(voiceListInfo);
			}
			breathList.lstVoiceList.InsertRange(normal, list.GetRange(0, num));
			breathList.lstVoiceList.AddRange(list.GetRange(num, num));
		}
		return true;
	}

	private bool LoadBreathPtn(List<string> _lststr)
	{
		for (int i = 0; i < _lststr.Count; i++)
		{
			if (_lststr[i] == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(_lststr[i], out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			for (int j = 0; j < length; j++)
			{
				string anim = data[j, 0];
				BreathPtn breathPtn = lstBreathPtn.Find((BreathPtn f) => f.anim == anim);
				if (breathPtn == null)
				{
					lstBreathPtn.Add(new BreathPtn());
					breathPtn = lstBreathPtn[lstBreathPtn.Count - 1];
					breathPtn.anim = anim;
					breathPtn.faintness = (byte)int.Parse(data[j, 1]);
					breathPtn.onlyOne = data[j, 2] == "1";
					breathPtn.force = data[j, 3] == "1";
					breathPtn.timeChangeFaceMin = float.Parse(data[j, 4]);
					breathPtn.timeChangeFaceMax = float.Parse(data[j, 5]);
					breathPtn.multipleFlag = data[j, 6] == "1";
				}
				for (int num = 7; num < length2; num += 2)
				{
					string text = data[j, num];
					if (text == string.Empty)
					{
						break;
					}
					BreathVoicePtnInfo breathVoicePtnInfo = new BreathVoicePtnInfo();
					string[] array = text.Split(',');
					int result = 0;
					for (int num2 = 0; num2 < array.Length; num2++)
					{
						if (int.TryParse(array[num2], out result))
						{
							breathVoicePtnInfo.lstConditions.Add(result);
						}
					}
					array = data[j, num + 1].Split(',');
					for (int num3 = 0; num3 < array.Length; num3++)
					{
						if (int.TryParse(array[num3], out result))
						{
							breathVoicePtnInfo.lstVoice.Add(result);
						}
					}
					breathPtn.lstInfo.Add(breathVoicePtnInfo);
				}
			}
		}
		return true;
	}

	private bool LoadVoiceList(int _action, int _mode)
	{
		LoadVoice(GlobalMethod.LoadAllListTextFromList(ctrlFlag.strAssetListFolder, "voice_" + _action.ToString("00") + "_" + _mode.ToString("00")));
		LoadVoicePtn(GlobalMethod.LoadAllListTextFromList(ctrlFlag.strAssetListFolder, "voice_Sheet_" + _action.ToString("00") + "_" + _mode.ToString("00")));
		return true;
	}

	private bool LoadVoice(List<string> _lststr)
	{
		foreach (string item in _lststr)
		{
			if (item == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(item, out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			VoiceListNumber voiceListNumber = new VoiceListNumber();
			voiceListNumber.state = int.Parse(data[0, 0]);
			voiceListNumber.total = voiceListNumber.state * 2;
			voiceList.num.Add(voiceListNumber);
			int num = 1;
			int num2 = num + voiceListNumber.state;
			for (int i = 0; i < 2; i++)
			{
				if (num2 > length)
				{
					string[] array = new string[2] { "[通常]", "[初回]" };
					GlobalMethod.DebugLog("セリフベースリストの行数が足りません " + array[i] + "[end=" + num2 + "][行数=" + length + "]", 1);
				}
				else
				{
					LoadVoiceBase(num, num2, i, data, voiceList.diclstVoiceInfoList, length2);
					num += voiceListNumber.state;
					num2 += voiceListNumber.state;
				}
			}
		}
		return true;
	}

	private bool LoadVoiceBase(int _start, int _end, int _state, string[,] _str, Dictionary<int, List<VoiceListInfo>> _diclstVLI, int _nX)
	{
		List<VoiceListInfo> list = new List<VoiceListInfo>();
		int num = 0;
		if (_diclstVLI.ContainsKey(_state))
		{
			num = _diclstVLI[_state].Count;
		}
		for (int i = _start; i < _end; i++)
		{
			VoiceListInfo voiceListInfo = new VoiceListInfo();
			voiceListInfo.nameArrayNo = (num + (i - _start)).ToString();
			voiceListInfo.pathAsset = _str[i, 0];
			voiceListInfo.nameFile = _str[i, 1];
			voiceListInfo.text = _str[i, 2];
			voiceListInfo.notOverWrite = _str[i, 3] == "1";
			voiceListInfo.playRate = int.Parse(_str[i, 4]);
			voiceListInfo.isFaceAction = _str[i, 5] == "1";
			voiceListInfo.ptnFace = _str[i, 6];
			for (int j = 7; j < _nX; j += 11)
			{
				int num2 = j;
				FaceInfo faceInfo = new FaceInfo();
				int num3 = int.Parse(_str[i, num2++]);
				if (num3 < 0)
				{
					break;
				}
				faceInfo.openEye = num3;
				faceInfo.openMouth = int.Parse(_str[i, num2++]);
				faceInfo.eye = int.Parse(_str[i, num2++]);
				faceInfo.mouth = int.Parse(_str[i, num2++]);
				faceInfo.tear = int.Parse(_str[i, num2++]);
				faceInfo.cheek = int.Parse(_str[i, num2++]);
				faceInfo.highlight = _str[i, num2++] == "1";
				faceInfo.blink = _str[i, num2++] == "1";
				faceInfo.behaviorNeckEyeLine = int.Parse(_str[i, num2++]);
				faceInfo.targetNeckLine = int.Parse(_str[i, num2++]);
				faceInfo.targetEyeLine = int.Parse(_str[i, num2++]);
				voiceListInfo.lstFace.Add(faceInfo);
			}
			list.Add(voiceListInfo);
		}
		_diclstVLI.Add(_state, list);
		return true;
	}

	private bool LoadVoicePtn(List<string> _lststr)
	{
		foreach (string item in _lststr)
		{
			if (item == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(item, out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			List<VoicePtn> list = null;
			for (int i = 0; i < length; i++)
			{
				int intTryParse = GlobalMethod.GetIntTryParse(data[i, 0]);
				if (!diclstVoicePtn.ContainsKey(intTryParse))
				{
					diclstVoicePtn.Add(intTryParse, new List<VoicePtn>());
				}
				list = diclstVoicePtn[intTryParse];
				int play = GlobalMethod.GetIntTryParse(data[i, 1]);
				float timeMin = float.Parse(data[i, 2]);
				float timeMax = float.Parse(data[i, 3]);
				string anim = data[i, 4];
				VoicePtn voicePtn = list.Find((VoicePtn s) => s.anim == anim && s.flagPlay == play);
				if (voicePtn == null)
				{
					list.Add(new VoicePtn());
					voicePtn = list[list.Count - 1];
					voicePtn.anim = anim;
					voicePtn.flagPlay = play;
					voicePtn.timeMin = timeMin;
					voicePtn.timeMax = timeMax;
				}
				for (int num = 5; num < length2; num += 3)
				{
					string text = data[i, num];
					if (text == string.Empty)
					{
						break;
					}
					VoicePtnInfo voicePtnInfo = new VoicePtnInfo();
					voicePtnInfo.priority = int.Parse(text);
					string[] array = data[i, num + 1].Split(',');
					int result = 0;
					for (int num2 = 0; num2 < array.Length; num2++)
					{
						if (int.TryParse(array[num2], out result))
						{
							voicePtnInfo.lstPlayConditions.Add(result);
						}
					}
					array = data[i, num + 2].Split(',');
					for (int num3 = 0; num3 < array.Length; num3++)
					{
						if (int.TryParse(array[num3], out result))
						{
							voicePtnInfo.lstVoice.Add(result);
						}
					}
					voicePtn.lstInfo.Add(voicePtnInfo);
				}
			}
		}
		return true;
	}

	private bool LoadStartVoiceList(int _personality, int _state, string _pathAssetFolder)
	{
		LoadStartVoice(_personality, _state, _pathAssetFolder);
		LoadStartVoicePtn(_state, _pathAssetFolder);
		return true;
	}

	private bool LoadStartVoice(int _personality, int _state, string _pathAssetFolder)
	{
		List<string> list = GlobalMethod.LoadAllListTextFromList(_pathAssetFolder, "personality_start_voice_" + _personality.ToString("00"));
		foreach (string item in list)
		{
			if (item == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(item, out data);
			int length = data.GetLength(0);
			VoiceListNumber[] array = new VoiceListNumber[6];
			for (int i = 0; i < 6; i++)
			{
				array[i] = new VoiceListNumber();
			}
			for (int j = 0; j < 6; j++)
			{
			}
			int num = 0;
			for (int k = 0; k < _state; k++)
			{
				num += array[k].total;
			}
			num += 6;
			int num2 = num + array[_state].total;
			if (num >= length || num2 > length)
			{
				if (array[_state].total != 0)
				{
					GlobalMethod.DebugLog("スタートセリフベースリストの行数が足りません [start=" + num + "][end=" + num2 + "][行数=" + length + "]", 1);
				}
				return false;
			}
			voiceStartList.num.Add(array[_state]);
		}
		return true;
	}

	private bool LoadStartVoicePtn(int _state, string _pathAssetFolder)
	{
		List<string> list = GlobalMethod.LoadAllListTextFromList(_pathAssetFolder, "start_voice_ptn");
		foreach (string item in list)
		{
			if (item == string.Empty)
			{
				continue;
			}
			string[,] data;
			GlobalMethod.GetListString(item, out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			for (int i = 0; i < length; i++)
			{
				int intTryParse = GlobalMethod.GetIntTryParse(data[i, 0], -1);
				if (intTryParse != _state)
				{
					continue;
				}
				int intTryParse2 = GlobalMethod.GetIntTryParse(data[i, 1]);
				int play = GlobalMethod.GetIntTryParse(data[i, 2]);
				if (!diclstStartVoicePtn.ContainsKey(intTryParse2))
				{
					diclstStartVoicePtn.Add(intTryParse2, new List<StartVoicePtn>());
				}
				List<StartVoicePtn> list2 = diclstStartVoicePtn[intTryParse2];
				StartVoicePtn startVoicePtn = list2.Find((StartVoicePtn l) => l.flagPlay == play);
				if (startVoicePtn == null)
				{
					list2.Add(new StartVoicePtn());
					startVoicePtn = list2[list2.Count - 1];
					string[] array = new string[3] { "開始", "再始動", "脱力再始動" };
					startVoicePtn.anim = array[play];
					startVoicePtn.flagPlay = play;
				}
				for (int num = 3; num < length2; num += 2)
				{
					string text = data[i, num];
					if (text == string.Empty)
					{
						break;
					}
					StartVoicePtnInfo startVoicePtnInfo = new StartVoicePtnInfo();
					string[] array2 = text.Split(',');
					int result = 0;
					for (int num2 = 0; num2 < array2.Length; num2++)
					{
						if (int.TryParse(array2[num2], out result))
						{
							startVoicePtnInfo.lstPlayConditions.Add(result);
						}
					}
					array2 = data[i, num + 1].Split(',');
					for (int num3 = 0; num3 < array2.Length; num3++)
					{
						if (int.TryParse(array2[num3], out result))
						{
							startVoicePtnInfo.lstVoice.Add(result);
						}
					}
					startVoicePtn.lstInfo.Add(startVoicePtnInfo);
				}
			}
		}
		return true;
	}

	private bool LoadShortBreathList(int _personality, int _state, string _pathAssetFolder)
	{
		LoadShortBreath(_personality, _pathAssetFolder);
		LoadShortBreathPtn(_state, _pathAssetFolder);
		return true;
	}

	private bool LoadShortBreath(int _personality, string _pathAssetFolder)
	{
		TextAsset textAsset = GlobalMethod.LoadAllFolderInOneFile<TextAsset>(_pathAssetFolder, "personality_short_breath_" + _personality.ToString("00"));
		if (textAsset == null || textAsset.text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(textAsset.text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			int key = i / 10;
			if (!diclstShortBreathList.ContainsKey(key))
			{
				diclstShortBreathList.Add(key, new List<VoiceListInfo>());
			}
			VoiceListInfo voiceListInfo = new VoiceListInfo();
			voiceListInfo.nameArrayNo = (i % 10).ToString();
			voiceListInfo.pathAsset = data[i, 0];
			voiceListInfo.nameFile = data[i, 1];
			voiceListInfo.notOverWrite = data[i, 2] == "1";
			for (int j = 3; j < length2; j += 11)
			{
				int num = j;
				FaceInfo faceInfo = new FaceInfo();
				int num2 = int.Parse(data[i, num++]);
				if (num2 < 0)
				{
					break;
				}
				faceInfo.openEye = num2;
				faceInfo.openMouth = int.Parse(data[i, num++]);
				faceInfo.eye = int.Parse(data[i, num++]);
				faceInfo.mouth = int.Parse(data[i, num++]);
				faceInfo.tear = int.Parse(data[i, num++]);
				faceInfo.cheek = int.Parse(data[i, num++]);
				faceInfo.highlight = data[i, num++] == "1";
				faceInfo.blink = data[i, num++] == "1";
				faceInfo.behaviorNeckEyeLine = int.Parse(data[i, num++]);
				faceInfo.targetNeckLine = int.Parse(data[i, num++]);
				faceInfo.targetEyeLine = int.Parse(data[i, num++]);
				voiceListInfo.lstFace.Add(faceInfo);
			}
			if (voiceListInfo.lstFace.Count != 0)
			{
				diclstShortBreathList[key].Add(voiceListInfo);
			}
		}
		return true;
	}

	private bool LoadShortBreathPtn(int _state, string _pathAssetFolder)
	{
		TextAsset textAsset = GlobalMethod.LoadAllFolderInOneFile<TextAsset>(_pathAssetFolder, "short_breath_ptn");
		if (textAsset == null || textAsset.text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(textAsset.text, out data);
		int length = data.GetLength(0);
		if (length <= _state)
		{
			return false;
		}
		shortBreathPtn.normal.Add(GlobalMethod.GetIntTryParse(data[_state, 0]));
		shortBreathPtn.normal.Add(GlobalMethod.GetIntTryParse(data[_state, 1]));
		shortBreathPtn.normal.Add(GlobalMethod.GetIntTryParse(data[_state, 2]));
		shortBreathPtn.normal.Add(GlobalMethod.GetIntTryParse(data[_state, 3]));
		shortBreathPtn.iyagari.Add(GlobalMethod.GetIntTryParse(data[_state, 4]));
		shortBreathPtn.iyagari.Add(GlobalMethod.GetIntTryParse(data[_state, 5]));
		shortBreathPtn.iyagari.Add(GlobalMethod.GetIntTryParse(data[_state, 6]));
		shortBreathPtn.iyagari.Add(GlobalMethod.GetIntTryParse(data[_state, 7]));
		shortBreathPtn.pain.Add(GlobalMethod.GetIntTryParse(data[_state, 8]));
		shortBreathPtn.pain.Add(GlobalMethod.GetIntTryParse(data[_state, 9]));
		shortBreathPtn.pain.Add(GlobalMethod.GetIntTryParse(data[_state, 10]));
		shortBreathPtn.pain.Add(GlobalMethod.GetIntTryParse(data[_state, 11]));
		return true;
	}

	public bool SetVoiceList()
	{
		oldFrame = 0f;
		timeVoicePlay = 0f;
		timeVoicePlayDelta = 0f;
		nowAnimationStateHash = 0;
		nowVoice.animBreath = string.Empty;
		nowVoice.animVoice = string.Empty;
		return true;
	}

	public bool AfterFinish()
	{
		if (playAnimation == null)
		{
			return false;
		}
		if (ctrlFlag.voice.oldFinish == 0)
		{
			playAnimation.AfterFinish(0, true, false);
		}
		else if (ctrlFlag.voice.oldFinish == 1 || ctrlFlag.voice.oldFinish == 2)
		{
			playAnimation.AfterFinish(1, true, false);
		}
		else if (ctrlFlag.voice.oldFinish == 3)
		{
			playAnimation.AfterFinish(0, true, false);
			playAnimation.AfterFinish(1, true, false);
		}
		return true;
	}

	public VoiceAnimationPlayInfo GetAnimation(string _anim)
	{
		if (playAnimation == null)
		{
			return null;
		}
		return playAnimation.GetAnimation(_anim);
	}

	public bool Proc(AnimatorStateInfo _ai, CharFemale _female, bool _isFirst)
	{
		bool flag = false;
		if (!flag)
		{
			flag = VoiceProc(_ai, _female, _isFirst);
		}
		if (!flag)
		{
			BreathProc(_ai, _female, _isFirst);
		}
		OpenCtrl(_female);
		_female.UpdateHohoAkaRate();
		nowVoice.speedStateFast = ctrlFlag.nowSpeedStateFast;
		return true;
	}

	public bool OpenCtrl(CharFemale _female)
	{
		float _ans = 0f;
		if (blendEye.Proc(ref _ans))
		{
			_female.ChangeEyesOpen(_ans);
		}
		return true;
	}

	public bool FaceReset(CharFemale _female)
	{
		_female.ChangeEyesOpen(1f);
		_female.chaCustom.EnableShapeMouth();
		return true;
	}

	public bool BreathProc(AnimatorStateInfo _ai, CharFemale _female, bool _isFirst)
	{
		if (_female.chaBody.objBody == null)
		{
			return false;
		}
		VoiceAnimationPlayInfo animation = playAnimation.GetAnimation(_ai, _female);
		if (breathList.lstVoiceList.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < lstBreathPtn.Count; i++)
		{
			BreathPtn breathPtn = lstBreathPtn[i];
			if (!_female.nowMotionName.Equals(breathPtn.anim))
			{
				continue;
			}
			if (nowVoice.state_ != VoiceKind.breath)
			{
				if (((!breathPtn.force || nowVoice.notOverWrite) && Singleton<Manager.Voice>.Instance.IsVoiceCheck(personality)) || (breathPtn.onlyOne && (breathPtn.anim == nowVoice.animBreath || (animation != null && animation.isPlay_))))
				{
					break;
				}
			}
			else
			{
				nowVoice.timeFaceDelta += Time.deltaTime;
				if (nowVoice.timeFaceDelta >= nowVoice.timeFace && nowVoice.breathInfo != null)
				{
					SetBreathFace(breathPtn);
					SetFace(nowVoice.Face, _female, nowVoice.breathInfo.isFaceAction, nowVoice.breathInfo.ptnFace);
				}
				nowVoice.isGaugeHit = ctrlFlag.isGaugeHit;
				if ((((breathPtn.anim == nowVoice.animBreath && ctrlFlag.nowSpeedStateFast == nowVoice.speedStateFast) || nowVoice.notOverWrite) && Singleton<Manager.Voice>.Instance.IsVoiceCheck(personality)) || (breathPtn.onlyOne && (breathPtn.anim == nowVoice.animBreath || (animation != null && animation.isPlay_))))
				{
					break;
				}
			}
			List<int> list = new List<int>();
			for (int j = 0; j < breathPtn.lstInfo.Count; j++)
			{
				BreathVoicePtnInfo breathVoicePtnInfo = breathPtn.lstInfo[j];
				bool flag = true;
				for (int k = 0; k < breathVoicePtnInfo.lstConditions.Count; k++)
				{
					if (!BreathPtnConditions(breathVoicePtnInfo.lstConditions[k], _isFirst))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.AddRange(breathVoicePtnInfo.lstVoice.OrderBy((int inf) => Guid.NewGuid()).ToList());
				}
			}
			list = list.OrderBy((int inf) => Guid.NewGuid()).ToList();
			int num = list[0];
			num += (_isFirst ? breathList.normal : 0);
			if (nowVoice.breathInfo == breathList.lstVoiceList[num] && nowVoice.state_ == VoiceKind.breath && Singleton<Manager.Voice>.Instance.IsVoiceCheck(personality))
			{
				break;
			}
			SetVoice(_female, breathList.lstVoiceList, num, breathPtn.anim, true);
			SetBreathFace(breathPtn);
			num -= (_isFirst ? breathList.normal : 0);
			List<int> l = new List<int> { 5, 6, 7, 8, 9, 13 };
			for (int num2 = 0; num2 < breathPtn.lstInfo.Count; num2++)
			{
				BreathVoicePtnInfo breathVoicePtnInfo2 = breathPtn.lstInfo[num2];
				if (breathVoicePtnInfo2.lstVoice.Contains(num) && breathVoicePtnInfo2.lstConditions.Any((int a) => l.Contains(a)))
				{
					ctrlFlag.voice.oldFinishBreath = -1;
					break;
				}
			}
			break;
		}
		return true;
	}

	private bool BreathPtnConditions(int _conditions, bool _isFirst)
	{
		switch (_conditions)
		{
		case 0:
			return true;
		case 1:
			if (!ctrlFlag.nowSpeedStateFast)
			{
				return true;
			}
			break;
		case 2:
			if (ctrlFlag.nowSpeedStateFast)
			{
				return true;
			}
			break;
		case 3:
			if (!ctrlFlag.isGaugeHit)
			{
				return true;
			}
			break;
		case 4:
			if (ctrlFlag.isGaugeHit)
			{
				return true;
			}
			break;
		case 5:
			if (ctrlFlag.voice.oldFinishBreath == 1)
			{
				return true;
			}
			break;
		case 6:
			if (ctrlFlag.voice.oldFinishBreath == 2)
			{
				return true;
			}
			break;
		case 7:
			if (ctrlFlag.voice.oldFinishBreath == 0)
			{
				return true;
			}
			break;
		case 8:
			if (ctrlFlag.voice.oldFinishBreath == 3)
			{
				return true;
			}
			break;
		case 9:
			if (ctrlFlag.voice.oldFinishBreath == 4)
			{
				return true;
			}
			break;
		case 10:
			if (ctrlFlag.voice.oldFinishBreath == -1)
			{
				return true;
			}
			break;
		case 11:
			if (ctrlFlag.isAchieveRequest)
			{
				return true;
			}
			break;
		case 12:
			if (!ctrlFlag.isAchieveRequest)
			{
				return true;
			}
			break;
		case 13:
			if (_isFirst)
			{
				return true;
			}
			break;
		case 14:
			if (!_isFirst)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private bool SetBreathFace(BreathPtn _ptn)
	{
		nowVoice.timeFaceDelta = 0f;
		nowVoice.timeFace = UnityEngine.Random.Range(_ptn.timeChangeFaceMin, _ptn.timeChangeFaceMax);
		return true;
	}

	public bool VoiceProc(AnimatorStateInfo _ai, CharFemale _female, bool _isFirst)
	{
		if (Singleton<HSceneManager>.Instance.numEvent == 8 || _female.chaBody.objBody == null)
		{
			ctrlFlag.voice.playVoice = false;
			return false;
		}
		int num = VoiceProcDetail(_ai, _female, _isFirst);
		if (num != 2)
		{
			ctrlFlag.voice.playVoice = false;
			if (num == 1)
			{
				ctrlFlag.voice.playShort = false;
			}
		}
		return num == 1;
	}

	public int VoiceProcDetail(AnimatorStateInfo _ai, CharFemale _female, bool _isFirst)
	{
		int num = 0;
		int key = (_isFirst ? 1 : 0);
		if (nowAnimationStateHash != _ai.shortNameHash)
		{
			timeVoicePlayDelta = 0f;
			oldFrame = 0f;
		}
		nowAnimationStateHash = _ai.shortNameHash;
		if (!diclstVoicePtn.ContainsKey(key))
		{
			return 0;
		}
		List<VoicePtn> list = diclstVoicePtn[key];
		if (list == null)
		{
			return 0;
		}
		int no = personality;
		if (nowVoice.notOverWrite && Singleton<Manager.Voice>.Instance.IsVoiceCheck(no))
		{
			return 2;
		}
		if (!voiceList.diclstVoiceInfoList.ContainsKey(key))
		{
			return 0;
		}
		VoiceAnimationPlayInfo animation = playAnimation.GetAnimation(_ai, _female);
		List<VoiceListInfo> list2 = voiceList.diclstVoiceInfoList[key];
		for (int i = 0; i < list.Count; i++)
		{
			VoicePtn voicePtn = list[i];
			if (!_female.nowMotionName.Equals(voicePtn.anim))
			{
				continue;
			}
			List<VoicePtnInfo> _lstVPI = new List<VoicePtnInfo>();
			if (voicePtn.flagPlay == 0)
			{
				if (!ctrlFlag.voice.playVoice)
				{
					continue;
				}
				List<int> list3 = (from inf in GetPlayListNum(voicePtn.lstInfo, list2, ref _lstVPI, _female)
					orderby Guid.NewGuid()
					select inf).ToList();
				if (list3.Count == 0)
				{
					InitListPlayFlag(_lstVPI, list2);
					list3 = (from inf in GetPlayListNumByPriority(_lstVPI, list2)
						orderby Guid.NewGuid()
						select inf).ToList();
					if (list3.Count == 0)
					{
						num = 0;
						break;
					}
				}
				int num2 = list3[0];
				if (list2.Count > num2)
				{
					SetVoice(_female, list2, num2, voicePtn.anim, false);
					num = 1;
				}
				break;
			}
			if (voicePtn.flagPlay == 1)
			{
				if (animation == null || animation.isPlay_)
				{
					continue;
				}
				List<int> list4 = (from inf in GetPlayListNum(voicePtn.lstInfo, list2, ref _lstVPI, _female)
					orderby Guid.NewGuid()
					select inf).ToList();
				if (list4.Count == 0)
				{
					InitListPlayFlag(_lstVPI, list2);
					list4 = (from inf in GetPlayListNumByPriority(_lstVPI, list2)
						orderby Guid.NewGuid()
						select inf).ToList();
					if (list4.Count == 0)
					{
						num = 0;
						continue;
					}
				}
				int voice = list4[0];
				if (list2.Count > voice)
				{
					if (!nowVoice.isFirst && _lstVPI.Any((VoicePtnInfo l) => l.lstVoice.Contains(voice) && l.lstPlayConditions.Contains(1)))
					{
						nowVoice.isFirst = true;
					}
					SetVoice(_female, list2, voice, voicePtn.anim, false);
					animation.isPlay_ = true;
					num = 1;
					break;
				}
			}
			else if (voicePtn.flagPlay == 2)
			{
				if (animation == null || animation.isPlay_)
				{
					continue;
				}
				float num3 = _ai.normalizedTime % 1f;
				if (oldFrame <= voicePtn.timeMin && voicePtn.timeMin < num3)
				{
					num = 1;
				}
				oldFrame = num3;
				if (num != 1)
				{
					continue;
				}
				num = 0;
				List<int> list5 = (from inf in GetPlayListNum(voicePtn.lstInfo, list2, ref _lstVPI, _female)
					orderby Guid.NewGuid()
					select inf).ToList();
				if (list5.Count == 0)
				{
					InitListPlayFlag(_lstVPI, list2);
					list5 = (from inf in GetPlayListNumByPriority(_lstVPI, list2)
						orderby Guid.NewGuid()
						select inf).ToList();
					if (list5.Count == 0)
					{
						num = 0;
						continue;
					}
				}
				int num4 = list5[0];
				if (list2.Count > num4)
				{
					SetVoice(_female, list2, num4, voicePtn.anim, false);
					num = 1;
					break;
				}
			}
			else
			{
				if (voicePtn.flagPlay != 3)
				{
					continue;
				}
				if (timeVoicePlay == 0f)
				{
					timeVoicePlay = UnityEngine.Random.Range(voicePtn.timeMin, voicePtn.timeMax);
				}
				timeVoicePlayDelta += Time.deltaTime;
				if (timeVoicePlay <= timeVoicePlayDelta)
				{
					num = 1;
					timeVoicePlay = UnityEngine.Random.Range(voicePtn.timeMin, voicePtn.timeMax);
					timeVoicePlayDelta = 0f;
				}
				if (num != 1)
				{
					continue;
				}
				num = 0;
				List<int> list6 = (from inf in GetPlayListNum(voicePtn.lstInfo, list2, ref _lstVPI, _female)
					orderby Guid.NewGuid()
					select inf).ToList();
				if (list6.Count == 0)
				{
					InitListPlayFlag(_lstVPI, list2);
					list6 = (from inf in GetPlayListNumByPriority(_lstVPI, list2)
						orderby Guid.NewGuid()
						select inf).ToList();
					if (list6.Count == 0)
					{
						num = 0;
						continue;
					}
				}
				int num5 = list6[0];
				if (list2.Count > num5)
				{
					SetVoice(_female, list2, num5, voicePtn.anim, false);
					num = 1;
					break;
				}
			}
		}
		return num;
	}

	private List<int> GetPlayListNum(List<VoicePtnInfo> _lst, List<VoiceListInfo> _lstVoice, ref List<VoicePtnInfo> _lstVPI, CharFemale _female)
	{
		for (int i = 0; i < _lst.Count; i++)
		{
			if (VoicePtnConditions(_lst[i].lstPlayConditions, _female))
			{
				_lstVPI.Add(_lst[i]);
			}
		}
		return GetPlayListNumByPriority(_lstVPI, _lstVoice);
	}

	private List<int> GetPlayListNumByPriority(List<VoicePtnInfo> _lst, List<VoiceListInfo> _lstVoice)
	{
		List<int> list = new List<int>();
		if (0 < _lst.Count)
		{
			int min = _lst.Min((VoicePtnInfo v) => v.priority);
			IEnumerable<VoicePtnInfo> enumerable = _lst.Where((VoicePtnInfo v) => v.priority == min);
			foreach (VoicePtnInfo item in enumerable)
			{
				list.AddRange(GetPlayNum(item.lstVoice, _lstVoice));
			}
		}
		return list;
	}

	private bool VoicePtnConditions(List<int> _lstConditions, CharFemale _female)
	{
		for (int i = 0; i < _lstConditions.Count; i++)
		{
			switch (_lstConditions[i])
			{
			case 1:
				if (nowVoice.isFirst)
				{
					return false;
				}
				break;
			case 2:
				if (!nowVoice.isFirst)
				{
					return false;
				}
				break;
			case 3:
				if (!ctrlFlag.isGaugeHit)
				{
					return false;
				}
				break;
			case 4:
				if (ctrlFlag.isGaugeHit)
				{
					return false;
				}
				break;
			case 5:
				if (ctrlFlag.feel_f >= 0.7f)
				{
					return false;
				}
				break;
			case 6:
				if (ctrlFlag.feel_f < 0.7f)
				{
					return false;
				}
				break;
			case 7:
				if (ctrlFlag.voice.oldFinish != 0)
				{
					return false;
				}
				break;
			case 8:
				if (ctrlFlag.voice.oldFinish != 3)
				{
					return false;
				}
				break;
			case 9:
				if (ctrlFlag.voice.oldFinish != 2)
				{
					return false;
				}
				break;
			case 10:
				if (ctrlFlag.voice.oldFinish != 1)
				{
					return false;
				}
				break;
			case 11:
				if (ctrlFlag.voice.oldFinish != 1 && ctrlFlag.voice.oldFinish != 3)
				{
					return false;
				}
				break;
			case 12:
				if (ctrlFlag.request != 0)
				{
					return false;
				}
				break;
			case 13:
				if (ctrlFlag.request != 1)
				{
					return false;
				}
				break;
			case 14:
				if (!ctrlFlag.isAchieveRequest)
				{
					return false;
				}
				break;
			case 15:
				if (ctrlFlag.isAchieveRequest)
				{
					return false;
				}
				break;
			case 16:
				if (ctrlFlag.numInside + ctrlFlag.numOutSide + ctrlFlag.numDrink + ctrlFlag.numVomit == 0)
				{
					return false;
				}
				break;
			case 17:
				if (ctrlFlag.numInside + ctrlFlag.numOutSide + ctrlFlag.numDrink + ctrlFlag.numVomit < 3)
				{
					return false;
				}
				break;
			case 18:
				if (ctrlFlag.numInside < 3)
				{
					return false;
				}
				break;
			case 19:
				if (ctrlFlag.numDrink < 3)
				{
					return false;
				}
				break;
			case 20:
			{
				bool flag = true;
				for (CharDefine.SiruParts siruParts = CharDefine.SiruParts.SiruFace; siruParts < (CharDefine.SiruParts)11; siruParts++)
				{
					if (_female.GetSiruFlags(siruParts) == 0)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
				break;
			}
			case 21:
				if (ctrlFlag.numOrgasm == 0)
				{
					return false;
				}
				break;
			case 22:
				if (ctrlFlag.numOrgasm < 3)
				{
					return false;
				}
				break;
			case 23:
				if (ctrlFlag.numInside + ctrlFlag.numOutSide + ctrlFlag.numDrink + ctrlFlag.numVomit != 0)
				{
					return false;
				}
				if (ctrlFlag.numOrgasm != 0)
				{
					return false;
				}
				if (ctrlFlag.feel_f >= 0.7f)
				{
					return false;
				}
				if (ctrlFlag.isNotCtrl)
				{
					return false;
				}
				break;
			case 24:
				if (ctrlFlag.evaluate == -1)
				{
					return false;
				}
				break;
			case 25:
				if (ctrlFlag.evaluate != -1)
				{
					return false;
				}
				break;
			case 26:
				if (!ctrlFlag.isOrgasmBefore)
				{
					return false;
				}
				break;
			default:
				return false;
			case 0:
				break;
			}
		}
		return true;
	}

	private List<int> GetPlayNum(List<int> _lstPlay, List<VoiceListInfo> _lstVoice)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < _lstPlay.Count; i++)
		{
			if (_lstVoice.Count <= _lstPlay[i])
			{
				GlobalMethod.DebugLog("再生しようとしている番号がリストにない", 1);
			}
			else if (!_lstVoice[_lstPlay[i]].isPlay)
			{
				list.Add(_lstPlay[i]);
			}
		}
		return list;
	}

	private bool InitListPlayFlag(List<VoicePtnInfo> _lst, List<VoiceListInfo> _lstVoice)
	{
		for (int i = 0; i < _lst.Count; i++)
		{
			for (int j = 0; j < _lst[i].lstVoice.Count; j++)
			{
				int num = _lst[i].lstVoice[j];
				if (_lstVoice.Count <= num)
				{
					GlobalMethod.DebugLog("再生しようとしている番号がリストにない", 1);
				}
				else if (_lstVoice[num].playRate == 0)
				{
					_lstVoice[num].isPlay = false;
				}
			}
		}
		return true;
	}

	private bool SetFace(FaceInfo _face, CharFemale _female, bool _isFaceAction = false, string _srtFacePtn = "")
	{
		if (!_isFaceAction)
		{
			FBSCtrlEyes eyesCtrl = _female.chaBody.eyesCtrl;
			if (eyesCtrl != null)
			{
				blendEye.Start(eyesCtrl.OpenMax, (float)_face.openEye * 0.1f, 0.3f);
			}
			if (GlobalMethod.RangeOn(_face.mouth, 20, 21))
			{
				if (_face.mouth == 20)
				{
					houshiSonyu.CtrlLookAt.enabled = false;
					_female.ChangeMouthPtn(1);
				}
				else
				{
					houshiSonyu.CtrlLookAt.enabled = true;
					_female.ChangeMouthPtn(2);
				}
			}
			else
			{
				houshiSonyu.CtrlLookAt.enabled = false;
				_female.ChangeMouthPtn(0);
			}
			_female.tearsLv = (byte)_face.tear;
			_female.SetHohoAkaRate = (float)_face.cheek * 0.1f;
			_female.HideEyeHighlight(!_face.highlight);
			_female.ChangeBlinkFlag(_face.blink);
		}
		return true;
	}

	private bool SetVoice(CharFemale _female, List<VoiceListInfo> _lstVLI, int _voice, string _nameAnimationState, bool _breath)
	{
		string text = _lstVLI[_voice].nameFile + ((ctrlFlag.actionPosition != 0) ? string.Empty : string.Empty);
		_female.SetVoice(Singleton<Manager.Voice>.Instance.OnecePlayChara(personality, _lstVLI[_voice].pathAsset, text, voicePitch, 0f, false, _female.chaBody.objHeadBone.transform));
		if (!ctrlFlag.voice.lstUseAsset.Contains(_lstVLI[_voice].pathAsset))
		{
			ctrlFlag.voice.lstUseAsset.Add(_lstVLI[_voice].pathAsset);
		}
		float transitionDuration = 0.5f;
		if (_breath)
		{
			if (null != LocalizeController_)
			{
				LocalizeController_.SetActive_(false);
			}
			nowVoice.breathInfo = _lstVLI[_voice];
			nowVoice.state_ = VoiceKind.breath;
			nowVoice.animBreath = _nameAnimationState;
			nowVoice.arrayBreath = _voice;
			nowVoice.notOverWrite = nowVoice.breathInfo.notOverWrite;
			if (nowVoice.breathInfo.lstFace.Count > 0)
			{
				nowVoice.Face = nowVoice.breathInfo.lstFace[UnityEngine.Random.Range(0, nowVoice.breathInfo.lstFace.Count)];
			}
			_female.animFace.SetLayerWeight(0, faceAnimeWeight_);
			faceAnimeWeightFade_ = true;
		}
		else
		{
			if (null != LocalizeController_)
			{
				LocalizeController_.SetLocalizeText(text);
			}
			nowVoice.voiceInfo = _lstVLI[_voice];
			nowVoice.state_ = VoiceKind.voice;
			nowVoice.animVoice = _nameAnimationState;
			nowVoice.arrayVoice = _voice;
			nowVoice.notOverWrite = nowVoice.voiceInfo.notOverWrite;
			nowVoice.voiceInfo.isPlay = true;
			if (nowVoice.voiceInfo.lstFace.Count > 0)
			{
				nowVoice.Face = nowVoice.voiceInfo.lstFace[UnityEngine.Random.Range(0, nowVoice.voiceInfo.lstFace.Count)];
			}
			if (GlobalMethod.RangeOn(nowVoice.Face.mouth, 20, 21))
			{
				faceAnimeWeight_ = 0.3f;
			}
			else
			{
				faceAnimeWeight_ = 1f;
			}
			_female.animFace.SetLayerWeight(0, faceAnimeWeight_);
			_female.animFace.CrossFadeInFixedTime(text, transitionDuration, 0);
		}
		SetFace(nowVoice.Face, _female, _lstVLI[_voice].isFaceAction, _lstVLI[_voice].ptnFace);
		return true;
	}

	private void OnDestroy()
	{
		LocalizeController_.SetActive_(false);
	}

	private void Update()
	{
	}
}
