using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ADVSystem
{
	public class CommandShadowSet : Command
	{
		public static string tag = "shadow set";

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
			if (_dic.ContainsKey("Distance"))
			{
				QualitySettings.shadowDistance = float.Parse(_dic["Distance"]);
			}
			if (_dic.ContainsKey("Cascades"))
			{
				QualitySettings.shadowCascade2Split = float.Parse(_dic["Cascades"]);
			}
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
