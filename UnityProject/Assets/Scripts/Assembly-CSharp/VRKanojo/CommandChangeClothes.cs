using System.Collections.Generic;
using Manager;

namespace VRKanojo
{
	public class CommandChangeClothes : InteractiveCommand
	{
		public static string tag = "change clothes";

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
			Debug.Log("change clothes:" + int.Parse(_dic["clothes"]));
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			female.Reload();
			female.chaBody.ForceUpdate();
			female.chaBody.resetDynamicBone = true;
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("clothes", _list[num++]);
			return dictionary;
		}
	}
}
