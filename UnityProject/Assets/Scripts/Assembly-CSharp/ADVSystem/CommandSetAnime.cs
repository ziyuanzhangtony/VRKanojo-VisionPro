using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandSetAnime : Command
	{
		public static string tag = "set anime";

		private string AssetPath_ = string.Empty;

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

		public IEnumerator SetAnimWithDelay(Dictionary<string, string> _dic, float delayTime_)
		{
			if (Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield break;
			}
			yield return new WaitForSeconds(delayTime_);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (_dic.ContainsKey("AssetPath"))
			{
				AssetPath_ = _dic["AssetPath"];
			}
			else
			{
				AssetPath_ = "animationlookinfo/" + Singleton<ADV>.Instance.assetbundleBaseNo + ".unity3d";
			}
			if (_dic.ContainsKey("Controller"))
			{
				string Controller_ = _dic["Controller"];
				female.chaBody.LoadAnimation(AssetPath_, Controller_);
			}
			if (_dic.ContainsKey("Pos"))
			{
				string Pos_ = _dic["Pos"];
				string[] pos_ = Pos_.Split(',');
				female.animBody.transform.parent.transform.localPosition = new Vector3(float.Parse(pos_[0]), float.Parse(pos_[1]), float.Parse(pos_[2]));
			}
			if (_dic.ContainsKey("Rot"))
			{
				string Rot_ = _dic["Rot"];
				string[] rot_ = Rot_.Split(',');
				female.animBody.transform.parent.transform.localEulerAngles = new Vector3(float.Parse(rot_[0]), float.Parse(rot_[1]), float.Parse(rot_[2]));
			}
			if (_dic.ContainsKey("cPos"))
			{
				string cPos_ = _dic["cPos"];
				Debug.Log("_cam cpos_:" + _dic["cPos"]);
				string[] cpos_ = cPos_.Split(',');
				Singleton<Scene>.Instance.SetCameraRigPos(new Vector3(float.Parse(cpos_[0]), float.Parse(cpos_[1]), float.Parse(cpos_[2])));
			}
			if (_dic.ContainsKey("cRot"))
			{
				string cRot_ = _dic["cRot"];
				Debug.Log("_cam crot_:" + _dic["cRot"]);
				string[] crot_ = cRot_.Split(',');
				Singleton<Scene>.Instance.SetCameraRigRot(new Vector3(float.Parse(crot_[0]), float.Parse(crot_[1]), float.Parse(crot_[2])));
			}
			int cross_ = 1;
			if (_dic.ContainsKey("Cross"))
			{
				cross_ = int.Parse(_dic["Cross"]);
			}
			if (cross_ == 1)
			{
				float fadeFixTime = 0.5f;
				if (_dic.ContainsKey("FadeFixTime"))
				{
					fadeFixTime = float.Parse(_dic["FadeFixTime"]);
				}
				female.animBody.CrossFadeInFixedTime(_dic["AnimeName"], fadeFixTime, 0);
			}
			else
			{
				female.animBody.Play(_dic["AnimeName"]);
			}
			Singleton<CommandController>.Instance.LookTargetInfoLoad(AssetPath_, _dic["AnimeName"], true);
			Singleton<CommandController>.Instance.LookTargetAnimPlay(_dic["AnimeName"]);
			if (null != female.SkirtClothControl_)
			{
				female.SkirtClothControl_.Cloth_.ClearTransformMotion();
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (!_dic.ContainsKey("AnimeName"))
			{
				return true;
			}
			CommandHelper.Instance.StartCoroutine(SetAnimWithDelay(_dic, (!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"])));
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("AnimeName", _list[i++]);
			for (; i < _list.Count; i++)
			{
				Match match = Regex.Match(_list[i], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
