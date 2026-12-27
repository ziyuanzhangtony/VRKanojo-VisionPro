using System.Collections.Generic;
using Manager;

namespace ADVSystem
{
	public class CommandMainTutorialInit : Command
	{
		public static string tag = "main tutorial init";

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
			if (null != Singleton<Scene>.Instance.VRKanojoCommandControl_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = true;
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			return dictionary;
		}
	}
}
