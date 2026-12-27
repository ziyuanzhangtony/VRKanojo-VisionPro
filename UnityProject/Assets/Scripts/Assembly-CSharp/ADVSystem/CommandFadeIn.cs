using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandFadeIn : Command
	{
		public static string tag = "fade in";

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
			if (Singleton<Scene>.Instance.VRCameraFade_.M_FadeAlpha == 0f)
			{
				return true;
			}
			float duration = ((!_dic.ContainsKey("duration")) ? 0.5f : float.Parse(_dic["duration"]));
			Singleton<Scene>.Instance.StartFade(1, Color.white, duration);
			if (_dic.ContainsKey("Bgm"))
			{
				Debug.Log("bgm:" + _dic["Bgm"]);
				Singleton<Manager.Sound>.Instance.StopBGM(float.Parse(_dic["Bgm"]));
			}
			Singleton<CommandController>.Instance.SetFadeWait();
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			for (num = 1; num < _list.Count; num++)
			{
				Match match = Regex.Match(_list[num], "(\\S+)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
