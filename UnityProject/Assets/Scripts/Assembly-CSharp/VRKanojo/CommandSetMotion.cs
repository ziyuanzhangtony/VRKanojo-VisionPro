using System.Collections.Generic;

namespace VRKanojo
{
	public class CommandSetMotion : InteractiveCommand
	{
		public static string tag = "motion";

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
			Singleton<InteractiveCommandController>.Instance.reActionMotionDic_[Singleton<InteractiveCommandController>.Instance.reActionMotionDicCount] = _dic["motion"];
			Singleton<InteractiveCommandController>.Instance.reActionMotionDicCount++;
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("motion", _list[num++]);
			return dictionary;
		}
	}
}
