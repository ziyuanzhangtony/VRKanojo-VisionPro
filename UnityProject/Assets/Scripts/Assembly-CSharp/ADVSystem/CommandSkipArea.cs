using System.Collections.Generic;

namespace ADVSystem
{
	public class CommandSkipArea : Command
	{
		public static string tag = "SkipArea";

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
			if (!_dic.ContainsKey("type") || !_dic.ContainsKey("area"))
			{
				return true;
			}
			if (_dic["type"].Equals("start"))
			{
				Singleton<CommandController>.Instance.skipFlag = true;
				Singleton<CommandController>.Instance.skipAreaName = _dic["area"];
			}
			if (_dic["type"].Equals("end"))
			{
				Singleton<CommandController>.Instance.skipFlag = false;
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("type", _list[num++].Replace("@", string.Empty));
			dictionary.Add("area", _list[num++].Replace("@", string.Empty));
			return dictionary;
		}
	}
}
