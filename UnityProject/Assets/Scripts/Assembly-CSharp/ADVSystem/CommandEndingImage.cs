using System.Collections.Generic;

namespace ADVSystem
{
	public class CommandEndingImage : Command
	{
		public static string tag = "ending image";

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
			if (_dic.ContainsKey("No"))
			{
				Singleton<CommandController>.Instance.SetEndingImage(int.Parse(_dic["No"]));
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("No", _list[num++]);
			return dictionary;
		}
	}
}
