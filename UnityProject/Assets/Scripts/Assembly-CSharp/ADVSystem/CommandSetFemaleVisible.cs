using System.Collections.Generic;
using Manager;

namespace ADVSystem
{
	public class CommandSetFemaleVisible : Command
	{
		public static string tag = "set female visible";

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
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			female.visibleAll = bool.Parse(_dic["visible"]);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary["visible"] = _list[num++];
			return dictionary;
		}
	}
}
