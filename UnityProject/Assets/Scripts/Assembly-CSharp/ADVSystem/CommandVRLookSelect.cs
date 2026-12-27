using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandVRLookSelect : Command
	{
		public static string tag = "look select";

		public string Tag
		{
			get
			{
				return tag;
			}
		}

		public bool IsBefore
		{
			get
			{
				return false;
			}
		}

		public static IEnumerator LimitJump(float limit_, string jump_)
		{
			float clickTime = 0f;
			while (clickTime < limit_)
			{
				clickTime += Time.deltaTime;
				yield return null;
			}
			Singleton<CommandController>.Instance.VRLookSelectController_.EventCancel();
			Singleton<CommandController>.Instance.JumpToTag(jump_);
		}

		public static IEnumerator LimitVoice(float limit_, string asset_, string voice_, string face_)
		{
			yield return new WaitForSeconds(limit_);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			female.chaBody.animFace.Play(face_);
			Singleton<Voice>.Instance.OnecePlay(0, asset_, voice_, 1f, 0f, true, female.chaBody.objHeadBone.transform);
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (_dic.ContainsKey("limit") && _dic.ContainsKey("limitJump"))
			{
				float limit_ = float.Parse(_dic["limit"]);
				string jump_ = _dic["limitJump"];
				CommandHelper.coroutineMethod = LimitJump(limit_, jump_);
				CommandHelper._stopCoroutine = CommandHelper.Instance.StartCoroutine(CommandHelper.coroutineMethod);
			}
			Singleton<CommandController>.Instance.VRLookSelectController_.StartSelect();
			string empty = string.Empty;
			Vector3 pos_ = Vector3.zero;
			Vector3 rot_ = Vector3.zero;
			Vector3 scale_ = Vector3.zero;
			if (_dic.ContainsKey("sno"))
			{
				empty = _dic["sno"];
				if (_dic.ContainsKey("Pos"))
				{
					string text = _dic["Pos"];
					string[] array = text.Split(',');
					pos_ = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				if (_dic.ContainsKey("Rot"))
				{
					string text2 = _dic["Rot"];
					string[] array2 = text2.Split(',');
					rot_ = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
				}
				if (_dic.ContainsKey("Scale"))
				{
					string text3 = _dic["Scale"];
					string[] array3 = text3.Split(',');
					scale_ = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), float.Parse(array3[2]));
				}
				Singleton<CommandController>.Instance.VRLookSelectController_.SetSelect(empty, pos_, rot_, scale_);
			}
			if (_dic.ContainsKey("jump2"))
			{
				empty = _dic["jump2"];
				if (_dic.ContainsKey("Pos2"))
				{
					string text4 = _dic["Pos2"];
					string[] array4 = text4.Split(',');
					pos_ = new Vector3(float.Parse(array4[0]), float.Parse(array4[1]), float.Parse(array4[2]));
				}
				if (_dic.ContainsKey("Rot2"))
				{
					string text5 = _dic["Rot2"];
					string[] array5 = text5.Split(',');
					rot_ = new Vector3(float.Parse(array5[0]), float.Parse(array5[1]), float.Parse(array5[2]));
				}
				if (_dic.ContainsKey("Scale2"))
				{
					string text6 = _dic["Scale2"];
					string[] array6 = text6.Split(',');
					scale_ = new Vector3(float.Parse(array6[0]), float.Parse(array6[1]), float.Parse(array6[2]));
				}
				Singleton<CommandController>.Instance.VRLookSelectController_.SetSelect(empty, pos_, rot_, scale_);
			}
			if (_dic.ContainsKey("jump3"))
			{
				empty = _dic["jump3"];
				if (_dic.ContainsKey("Pos3"))
				{
					string text7 = _dic["Pos3"];
					string[] array7 = text7.Split(',');
					pos_ = new Vector3(float.Parse(array7[0]), float.Parse(array7[1]), float.Parse(array7[2]));
				}
				if (_dic.ContainsKey("Rot3"))
				{
					string text8 = _dic["Rot3"];
					string[] array8 = text8.Split(',');
					rot_ = new Vector3(float.Parse(array8[0]), float.Parse(array8[1]), float.Parse(array8[2]));
				}
				if (_dic.ContainsKey("Scale3"))
				{
					string text9 = _dic["Scale3"];
					string[] array9 = text9.Split(',');
					scale_ = new Vector3(float.Parse(array9[0]), float.Parse(array9[1]), float.Parse(array9[2]));
				}
				Singleton<CommandController>.Instance.VRLookSelectController_.SetSelect(empty, pos_, rot_, scale_);
			}
			if (_dic.ContainsKey("delayLimit") && _dic.ContainsKey("delayVoiceAsset") && _dic.ContainsKey("delayVoice") && _dic.ContainsKey("FaceAnimeName"))
			{
				CommandHelper.coroutineMethod = LimitVoice(float.Parse(_dic["delayLimit"]), _dic["delayVoiceAsset"], _dic["delayVoice"], _dic["FaceAnimeName"]);
				CommandHelper._stopCoroutine = CommandHelper.Instance.StartCoroutine(CommandHelper.coroutineMethod);
			}
			if (_dic.ContainsKey("ForceNext"))
			{
				return true;
			}
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("sno", _list[num++]);
			for (num = 2; num < _list.Count; num++)
			{
				Match match = Regex.Match(_list[num], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
