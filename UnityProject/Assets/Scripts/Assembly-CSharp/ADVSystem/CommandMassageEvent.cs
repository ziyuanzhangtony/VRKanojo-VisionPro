using System.Collections.Generic;

namespace ADVSystem
{
	public class CommandMassageEvent : Command
	{
		public static string tag = "Massage Event";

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
			Singleton<CommandController>.Instance.VRMassageController_.SetEventCase(int.Parse(_dic["EventCase"]));
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("EventCase", _list[num++]);
			return dictionary;
		}
	}
}
