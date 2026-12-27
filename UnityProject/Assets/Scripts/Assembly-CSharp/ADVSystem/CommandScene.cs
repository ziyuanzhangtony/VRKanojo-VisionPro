using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace ADVSystem
{
	public class CommandScene : Command
	{
		public static string tag = "scene";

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
			string levelName = _dic["name"];
			Singleton<Scene>.Instance.LoadReserv(levelName, 1, true, true, false, true, 0f, 1.5f);
			Singleton<CommandController>.Instance.Clear();
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("name", _list[i++]);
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
