using System.Collections.Generic;

namespace VRKanojo
{
	public class CommandSet_TouchGamePt : InteractiveCommand
	{
		public static string tag = "touch point";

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
			Singleton<InteractiveCommandController>.Instance.touchGamePt_[_dic["Col"]] = float.Parse(_dic["Pt"]);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("Col", _list[num++]);
			dictionary.Add("Pt", _list[num++]);
			return dictionary;
		}
	}
}
