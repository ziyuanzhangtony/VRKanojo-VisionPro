using System.Collections.Generic;
using Manager;

namespace VRKanojo
{
	public class CommandSetFace : InteractiveCommand
	{
		public static string tag = "set face";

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
			if (_dic.ContainsKey("Face"))
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if (female == null)
				{
					return true;
				}
				female.SetFaceFromScenario(_dic["Face"]);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("Face", _list[num++]);
			return dictionary;
		}
	}
}
