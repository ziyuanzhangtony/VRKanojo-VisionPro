using System.Collections.Generic;
using UnityEngine;

namespace ADVSystem
{
	public class CommandRandomSelect : Command
	{
		public static string tag = "random select";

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
			int max = _dic.Count - 1;
			string key = "key" + Random.Range(0, max);
			Singleton<CommandController>.Instance.JumpToTag(_dic[key]);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			for (int i = 1; i < _list.Count; i++)
			{
				dictionary.Add("key" + (i - 1), _list[num++]);
			}
			return dictionary;
		}
	}
}
