using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ADVSystem
{
	public class CommandSelect : Command
	{
		public static string tag = "select";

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
			Singleton<CommandController>.Instance.SelectController_.SetSelect(_dic);
			if (_dic.ContainsKey("ForceNext"))
			{
				return true;
			}
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("sno", _list[i++]);
			dictionary.Add("SelectText", _list[i++]);
			dictionary.Add("SelectText2", _list[i++]);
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
