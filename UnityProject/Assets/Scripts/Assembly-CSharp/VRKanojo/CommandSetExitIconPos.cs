using System.Collections.Generic;
using UnityEngine;

namespace VRKanojo
{
	public class CommandSetExitIconPos : InteractiveCommand
	{
		public static string tag = "exit icon pos";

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
			float x = float.Parse(_dic["posX"]);
			float y = float.Parse(_dic["posY"]);
			float z = float.Parse(_dic["posZ"]);
			Singleton<InteractiveCommandController>.Instance.ExitTimeIcon_.localPosition = new Vector3(x, y, z);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("posX", _list[num++]);
			dictionary.Add("posY", _list[num++]);
			dictionary.Add("posZ", _list[num++]);
			return dictionary;
		}
	}
}
