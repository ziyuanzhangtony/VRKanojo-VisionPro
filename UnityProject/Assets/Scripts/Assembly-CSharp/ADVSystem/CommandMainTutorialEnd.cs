using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ADVSystem
{
	public class CommandMainTutorialEnd : Command
	{
		public static string tag = "main tutorial end";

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
			Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.Event_AdviceObj_.localScale = Vector3.zero;
			SceneManager.LoadScene("Title");
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			return dictionary;
		}
	}
}
