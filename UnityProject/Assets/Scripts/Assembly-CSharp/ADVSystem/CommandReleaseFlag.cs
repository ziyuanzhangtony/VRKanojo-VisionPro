using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace ADVSystem
{
	public class CommandReleaseFlag : Command
	{
		public static string tag = "release flag";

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
			SceneManager.LoadScene("Title");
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
