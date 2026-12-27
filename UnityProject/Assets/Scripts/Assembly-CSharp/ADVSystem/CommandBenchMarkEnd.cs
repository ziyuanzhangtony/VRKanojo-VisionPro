using System.Collections.Generic;
using Manager;
using UnityEngine.SceneManagement;

namespace ADVSystem
{
	public class CommandBenchMarkEnd : Command
	{
		public static string tag = "benchmark end";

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
			if ((bool)female)
			{
				Singleton<Character>.Instance.DeleteFemale(female);
			}
			SceneManager.LoadSceneAsync("Title");
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			return dictionary;
		}
	}
}
