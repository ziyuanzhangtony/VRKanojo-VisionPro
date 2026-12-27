using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using SceneAssist;
using UnityEngine;

namespace ADVSystem
{
	public class CommandVoiceAdd : Command
	{
		public static string tag = "voice add";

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

		public static IEnumerator SetTextFromStartTime(Dictionary<string, string> _dic, float startTime_, float endTime_)
		{
			if (Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield break;
			}
			yield return new WaitForSeconds(startTime_);
			if ((bool)Singleton<CommandController>.Instance)
			{
				Singleton<CommandController>.Instance.TextController_.SetText(_dic["text"]);
			}
			if (_dic.ContainsKey("TextPos"))
			{
				string textPos_ = _dic["TextPos"];
				string[] textpos_ = textPos_.Split(',');
				if ((bool)Singleton<CommandController>.Instance)
				{
					Singleton<CommandController>.Instance.TextController_.SetRectPos(new Vector3(float.Parse(textpos_[0]), float.Parse(textpos_[1]), float.Parse(textpos_[2])));
				}
			}
			yield return new WaitForSeconds(endTime_);
			if ((bool)Singleton<CommandController>.Instance)
			{
				Singleton<CommandController>.Instance.TextController_.SetText(string.Empty);
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (_dic["start time"].Length == 0 || _dic["text"].Length == 0)
			{
				return true;
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			ItemHolder itemHolder = ((!(female != null)) ? null : female.GetComponent<ItemHolder>());
			if ((bool)female)
			{
				if (_dic.ContainsKey("Pos"))
				{
					string text = _dic["Pos"];
					string[] array = text.Split(',');
					female.animBody.transform.parent.transform.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				if (_dic.ContainsKey("Rot"))
				{
					string text2 = _dic["Rot"];
					string[] array2 = text2.Split(',');
					female.animBody.transform.parent.transform.localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
				}
			}
			if (_dic.ContainsKey("AnimeName"))
			{
				if ((bool)itemHolder && !itemHolder.NowState.IsName(_dic["AnimeName"]))
				{
					int num = 1;
					if (_dic.ContainsKey("Cross"))
					{
						num = int.Parse(_dic["Cross"]);
					}
					itemHolder.PlayAnime(_dic["AnimeName"], 0, num == 1);
				}
				else if ((bool)itemHolder)
				{
					itemHolder.PlayAnime(_dic["AnimeName"], 0, false);
				}
			}
			CommandHelper.coroutineMethod = SetTextFromStartTime(_dic, float.Parse(_dic["start time"]), float.Parse(_dic["end time"]));
			CommandHelper._stopCoroutine = CommandHelper.Instance.StartCoroutine(CommandHelper.coroutineMethod);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("start time", _list[num++]);
			dictionary.Add("text", _list[num++]);
			dictionary.Add("textEnglish", _list[num++]);
			dictionary.Add("end time", _list[num++]);
			for (num = 4; num < _list.Count; num++)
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
