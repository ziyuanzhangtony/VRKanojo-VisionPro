using System.Collections.Generic;
using Manager;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace ADVSystem
{
	public class CommandVKEnd : Command
	{
		public static string tag = "vk end";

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
			if ((bool)Singleton<Map>.Instance)
			{
				Singleton<Map>.Instance.objMap.SetActive(false);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if ((bool)female)
			{
				female.objRoot.SetActive(false);
			}
			GlobalVRKanojo.FromMainScenario_ = true;
			if (!Singleton<Game>.Instance.isEnding)
			{
				Singleton<Game>.Instance.isEnding = true;
				OVRInspector.instance.ConfigScene_.HeaderInit();
				SceneManager.LoadScene("kiss");
			}
			else
			{
				SceneManager.LoadScene("kiss");
			}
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
