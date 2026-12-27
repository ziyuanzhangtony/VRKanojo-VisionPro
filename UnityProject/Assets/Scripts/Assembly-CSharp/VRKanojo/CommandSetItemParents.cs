using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace VRKanojo
{
	public class CommandSetItemParents : InteractiveCommand
	{
		public static string tag = "set parent item";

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
			if (Singleton<InteractiveCommandController>.Instance.InteractiveItemController_ == null)
			{
				Singleton<InteractiveCommandController>.Instance.InteractiveItemController_ = new InteractiveItemController();
			}
			string text = _dic["setpos"];
			string[] array = text.Split(',');
			Vector3 pos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			string text2 = _dic["setrot"];
			string[] array2 = text2.Split(',');
			Vector3 rot = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
			string text3 = _dic["setscale"];
			string[] array3 = text3.Split(',');
			Vector3 scale = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), float.Parse(array3[2]));
			Singleton<InteractiveCommandController>.Instance.InteractiveItemController_.ParentControl_Add(_dic["AnimeName"], _dic["Target"], _dic["settarget"], _dic["setparent"], pos, rot, scale);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("AnimeName", _list[i++]);
			dictionary.Add("Target", _list[i++]);
			dictionary.Add("settarget", _list[i++]);
			dictionary.Add("setparent", _list[i++]);
			for (; i < _list.Count; i++)
			{
				Match match = Regex.Match(_list[i], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
