using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandSetFacialExpression : Command
	{
		public static string tag = "set facial expression";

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

		public static IEnumerator SetfacialFromStartTime(Dictionary<string, string> _dic, float delayTime_)
		{
			yield return new WaitForSeconds(delayTime_);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (female == null)
			{
				yield break;
			}
			if (_dic.ContainsKey("目"))
			{
				female.ChangeEyesPtn(int.Parse(_dic["目"]));
			}
			if (_dic.ContainsKey("口"))
			{
				female.ChangeMouthPtn(int.Parse(_dic["口"]));
			}
			if (_dic.ContainsKey("頬染め"))
			{
				female.hohoAkaRate = float.Parse(_dic["頬染め"]);
			}
			if (_dic.ContainsKey("目開き"))
			{
				female.ChangeEyesOpen(float.Parse(_dic["目開き"]));
			}
			if (_dic.ContainsKey("口開き"))
			{
				female.ChangeMouthOpen(float.Parse(_dic["口開き"]));
			}
			if (_dic.ContainsKey("視線"))
			{
				female.ChangeLookEyesPtn(int.Parse(_dic["視線"]));
			}
			if (_dic.ContainsKey("視線対象"))
			{
				CameraAssist ca = Singleton<CommandController>.Instance.CameraAssist;
				int idx = int.Parse(_dic["視線対象"]);
				if (MathfEx.RangeEqualOn(1, idx, ca.Num) && (bool)ca.transTarget[idx - 1])
				{
					female.ChangeLookEyesTarget(1, ca.transTarget[idx - 1]);
				}
				else
				{
					female.ChangeLookEyesTarget(0);
				}
			}
			if (_dic.ContainsKey("首"))
			{
				int ptn = int.Parse(_dic["首"]);
				if (_dic.ContainsKey("首切り替え速度"))
				{
					female.chaBody.neckLookCtrl.neckLookScript.changeTypeLeapTime = float.Parse(_dic["首切り替え速度"]);
				}
				if (_dic.ContainsKey("首速度"))
				{
					female.chaBody.neckLookCtrl.neckLookScript.neckTypeStates[ptn].leapSpeed = float.Parse(_dic["首速度"]);
				}
				female.ChangeLookNeckPtn(Mathf.Clamp(ptn, 0, 3));
			}
			if (_dic.ContainsKey("首対象"))
			{
				CameraAssist ca2 = Singleton<CommandController>.Instance.CameraAssist;
				int idx2 = int.Parse(_dic["首対象"]);
				if (MathfEx.RangeEqualOn(0, idx2, ca2.Num - 1) && (bool)ca2.transTarget[idx2])
				{
					female.ChangeLookNeckTarget(1, ca2.transTarget[idx2]);
				}
				else
				{
					female.ChangeLookNeckTarget(0);
				}
			}
			if (_dic.ContainsKey("涙"))
			{
				female.tearsLv = (byte)int.Parse(_dic["涙"]);
			}
			if (_dic.ContainsKey("ハイライト"))
			{
				female.HideEyeHighlight(!bool.Parse(_dic["ハイライト"]));
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			CommandHelper.Instance.StartCoroutine(SetfacialFromStartTime(_dic, (!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"])));
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			for (num = 1; num < _list.Count; num++)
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
