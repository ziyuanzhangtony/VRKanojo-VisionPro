using System.Collections.Generic;
using Manager;

namespace VRKanojo
{
	public class CommandInteractice : InteractiveCommand
	{
		public static string tag = "interactice";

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
			if (!_dic.ContainsKey("flag"))
			{
				return true;
			}
			if (_dic["flag"].Equals("not"))
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				female.chaBody.TouchHitCollision_.setActive(false);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("flag", _list[num++]);
			return dictionary;
		}
	}
}
