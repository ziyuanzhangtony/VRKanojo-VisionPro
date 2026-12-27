using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace ADVSystem
{
	public class CommandBGMLoad : Command
	{
		public static string tag = "bgm load";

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
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.BGM, _dic["assetbundle"], _dic["file"], 0f);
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
