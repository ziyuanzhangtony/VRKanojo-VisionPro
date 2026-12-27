using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class CommandSetPos : InteractiveCommand
	{
		public static string tag = "set pos";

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
				if (_dic.ContainsKey("Pos"))
				{
					string text = _dic["Pos"];
					string[] array = text.Split(',');
					female.animBody.transform.parent.transform.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				if (_dic.ContainsKey("Rot"))
				{
					string text2 = _dic["Rot"];
					string[] array2 = text2.Split(',');
					female.animBody.transform.parent.transform.localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
				}
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			for (num = 1; num < _list.Count; num++)
			{
				Match match = Regex.Match(_list[num], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
