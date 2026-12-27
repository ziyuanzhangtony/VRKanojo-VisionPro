using System.Collections.Generic;
using Manager;

namespace ADVSystem
{
	public class CommandHAnimeSpeedChange : Command
	{
		public static string tag = "change h anime speed";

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
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (null == female)
			{
				Debug.Log("female");
			}
			CharMale male = Singleton<Character>.Instance.GetMale(0);
			if (null == male)
			{
				Debug.Log("male");
			}
			float speed = 1f;
			if (_dic.ContainsKey("Speed"))
			{
				speed = float.Parse(_dic["Speed"]);
			}
			female.animBody.speed = speed;
			male.animBody.speed = speed;
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("Speed", _list[num++]);
			return dictionary;
		}
	}
}
