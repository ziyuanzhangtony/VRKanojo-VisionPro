using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ADVSystem
{
	public class CommandRandomGenericVoice : Command
	{
		public static string tag = "random generic voice";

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
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("state", _list[num++]);
			for (num = 1; num < _list.Count; num++)
			{
				Match match = Regex.Match(_list[num], "(key\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
