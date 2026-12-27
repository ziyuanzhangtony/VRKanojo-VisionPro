using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ADVSystem
{
	public class CommandEvent : Command
	{
		public static string tag = "event";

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

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (_dic.ContainsKey("Advice"))
			{
				CommandHelper.Instance.StartCoroutine(Singleton<CommandController>.Instance.VREventController_.Advice(_dic["Advice"], 0f));
			}
			if (_dic.ContainsKey("Timer"))
			{
				CommandHelper.Instance.StartCoroutine(Singleton<CommandController>.Instance.VREventController_.EventEndWait(float.Parse(_dic["Timer"])));
			}
			if (_dic.ContainsKey("NextTimer"))
			{
				CommandHelper.coroutineMethod = Singleton<CommandController>.Instance.VREventController_.NextWait(float.Parse(_dic["NextTimer"]));
				CommandHelper._stopCoroutine = CommandHelper.Instance.StartCoroutine(CommandHelper.coroutineMethod);
			}
			if (_dic.ContainsKey("StopTimer"))
			{
				CommandHelper.coroutineMethod = Singleton<CommandController>.Instance.VREventController_.StopWait(float.Parse(_dic["StopTimer"]));
				CommandHelper._stopCoroutine = CommandHelper.Instance.StartCoroutine(CommandHelper.coroutineMethod);
			}
			if (_dic.ContainsKey("TimerPos"))
			{
				string text = _dic["TimerPos"];
				string[] array = text.Split(',');
				if (null != Singleton<CommandController>.Instance.VREventController_.AdviceObj_)
				{
					Singleton<CommandController>.Instance.VREventController_.AdviceObj_.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				if (null != Singleton<CommandController>.Instance.VREventController_.TimerObj_)
				{
					Singleton<CommandController>.Instance.VREventController_.TimerObj_.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
			}
			if (_dic.ContainsKey("type"))
			{
				if (_dic["type"].Equals("スカート扇風機前"))
				{
					Singleton<CommandController>.Instance.VREventController_.EventType_ = 1;
				}
				if (_dic["type"].Equals("スカート扇風機後"))
				{
					Singleton<CommandController>.Instance.VREventController_.EventType_ = 2;
				}
			}
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("type", _list[i++]);
			dictionary.Add("Advice", _list[i++]);
			dictionary.Add("Advice2", _list[i++]);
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
