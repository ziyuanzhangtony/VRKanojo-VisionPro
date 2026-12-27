using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandBGMPlay : Command
	{
		public static string tag = "bgm play";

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

		public static IEnumerator SetBGMFromDelay(Dictionary<string, string> _dic, float startTime_)
		{
			if (!Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield return new WaitForSeconds(startTime_);
				float fadeTime = ((!_dic.ContainsKey("fade")) ? 0f : float.Parse(_dic["fade"]));
				if (_dic.ContainsKey("volume"))
				{
					Singleton<Manager.Sound>.Instance.PlayBGMWithVolume(fadeTime, float.Parse(_dic["volume"]));
				}
				else
				{
					Singleton<Manager.Sound>.Instance.PlayBGM(fadeTime);
				}
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			float startTime_ = ((!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"]));
			CommandHelper.Instance.StartCoroutine(SetBGMFromDelay(_dic, startTime_));
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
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
