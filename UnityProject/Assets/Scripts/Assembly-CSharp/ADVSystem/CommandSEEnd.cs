using System.Collections.Generic;
using Manager;

namespace ADVSystem
{
	public class CommandSEEnd : Command
	{
		public static string tag = "se end";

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
			if (!_dic.ContainsKey("file"))
			{
				return true;
			}
			if (Singleton<CommandController>.Instance.seTransDic_.ContainsKey(_dic["file"]))
			{
				Singleton<Manager.Sound>.Instance.Pause(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]]);
			}
			else
			{
				Debug.LogWarning("___Non SE End:" + _dic["file"]);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("file", _list[num++]);
			return dictionary;
		}
	}
}
