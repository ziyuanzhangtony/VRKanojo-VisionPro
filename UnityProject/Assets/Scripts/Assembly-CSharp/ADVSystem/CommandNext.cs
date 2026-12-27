using System.Collections.Generic;
using Manager;

namespace ADVSystem
{
	public class CommandNext : Command
	{
		public static string tag = "next";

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
			string file = _dic["file"] + "_" + _dic["fileNo"];
			Singleton<ADV>.Instance.file = _dic["file"];
			Singleton<ADV>.Instance.fileNo = _dic["fileNo"];
			Singleton<CommandController>.Instance.LoadScenario(_dic["asset"], file);
			Singleton<CommandController>.Instance.SetNextLine();
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("asset", _list[num++]);
			dictionary.Add("file", _list[num++]);
			dictionary.Add("fileNo", _list[num++]);
			return dictionary;
		}
	}
}
