using System.Collections.Generic;
using Manager;

namespace VRKanojo
{
	public class CommandLoadMap : InteractiveCommand
	{
		public static string tag = "load map";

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
			int no = int.Parse(_dic["map"]);
			LoadMap(no);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("map", _list[num++]);
			return dictionary;
		}

		public static void LoadMap(int _no)
		{
			Singleton<Map>.Instance.LoadMap(_no, false);
		}
	}
}
