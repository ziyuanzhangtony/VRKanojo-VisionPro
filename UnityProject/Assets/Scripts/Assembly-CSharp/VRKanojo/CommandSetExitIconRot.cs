using System.Collections.Generic;
using UnityEngine;

namespace VRKanojo
{
	public class CommandSetExitIconRot : InteractiveCommand
	{
		public static string tag = "exit icon rot";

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
			float x = float.Parse(_dic["rotX"]);
			float y = float.Parse(_dic["rotY"]);
			float z = float.Parse(_dic["rotZ"]);
			float w = float.Parse(_dic["rotW"]);
			Singleton<InteractiveCommandController>.Instance.ExitTimeIcon_.localRotation = new Quaternion(x, y, z, w);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("rotX", _list[num++]);
			dictionary.Add("rotY", _list[num++]);
			dictionary.Add("rotZ", _list[num++]);
			dictionary.Add("rotW", _list[num++]);
			return dictionary;
		}
	}
}
