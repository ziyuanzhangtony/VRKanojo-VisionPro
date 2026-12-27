using System.Collections.Generic;

namespace ADVSystem
{
	public class CommandEndingText : Command
	{
		public static string tag = "ending text";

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
			if (_dic.ContainsKey("Text"))
			{
				Singleton<CommandController>.Instance.SetEndingText(_dic["Text"]);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("Text", _list[num++]);
			return dictionary;
		}
	}
}
