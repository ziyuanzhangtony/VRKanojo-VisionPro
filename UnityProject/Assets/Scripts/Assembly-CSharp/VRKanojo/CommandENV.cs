using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace VRKanojo
{
	public class CommandENV : InteractiveCommand
	{
		public static string tag = "env";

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
			float fadeOrdelayTime = ((!_dic.ContainsKey("fade")) ? 0f : float.Parse(_dic["fade"]));
			if (!Singleton<Manager.Sound>.Instance.IsPlay(Manager.Sound.Type.ENV, _dic["file"]))
			{
				int num = 2;
				if (_dic.ContainsKey("transNo"))
				{
					num = int.Parse(_dic["transNo"]);
				}
				if (_dic.ContainsKey("type"))
				{
					if (_dic["type"].Equals("3d"))
					{
						Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, _dic["assetbundle"], _dic["file"], fadeOrdelayTime, Singleton<InteractiveCommandController>.Instance.seTransTargets_[num], true, 0);
					}
					else
					{
						Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, _dic["assetbundle"], _dic["file"], fadeOrdelayTime, Singleton<InteractiveCommandController>.Instance.seTransTargets_[num]);
					}
				}
				else
				{
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, _dic["assetbundle"], _dic["file"], fadeOrdelayTime, Singleton<InteractiveCommandController>.Instance.seTransTargets_[num]);
				}
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("assetbundle", _list[i++]);
			dictionary.Add("file", _list[i++]);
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
