using System.Collections.Generic;

namespace VRKanojo
{
	public class CommandSetVoice : InteractiveCommand
	{
		public static string tag = "voice";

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
			Singleton<InteractiveCommandController>.Instance.reActionVoiceDic_[Singleton<InteractiveCommandController>.Instance.reActionVoiceDicCount] = _dic["voice"];
			Singleton<InteractiveCommandController>.Instance.reActionVoiceDicCount++;
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("voice", _list[num++]);
			return dictionary;
		}
	}
}
