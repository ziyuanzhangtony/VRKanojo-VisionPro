using System.Collections.Generic;
using System.Text.RegularExpressions;
using IllusionUtility.GetUtility;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandSetMap : Command
	{
		public static string tag = "set map";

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
			if (!_dic.ContainsKey("MapName"))
			{
				return true;
			}
			if (null == Singleton<Map>.Instance)
			{
				return true;
			}
			GameObject gameObject = Singleton<Map>.Instance.objMap.transform.FindLoop(_dic["MapName"]);
			if (null == gameObject)
			{
				return true;
			}
			if (_dic.ContainsKey("Pos"))
			{
				string text = _dic["Pos"];
				string[] array = text.Split(',');
				gameObject.transform.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				string text2 = _dic["Rot"];
				string[] array2 = text2.Split(',');
				gameObject.transform.localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("MapName", _list[i++]);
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
