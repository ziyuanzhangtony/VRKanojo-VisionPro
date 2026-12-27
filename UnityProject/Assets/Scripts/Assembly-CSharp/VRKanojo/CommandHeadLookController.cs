using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace VRKanojo
{
	public class CommandHeadLookController : InteractiveCommand
	{
		public static string tag = "set head look param";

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
			CharMale male = Singleton<Character>.Instance.GetMale(0);
			if (null == male)
			{
				Debug.Log("male");
			}
			HeadLookController component = female.animBody.GetComponent<HeadLookController>();
			if ((bool)component)
			{
				if (_dic.ContainsKey("Enable"))
				{
					female.animBody.GetComponent<HeadLookController>().enabled = (_dic["Enable"].Equals("1") ? true : false);
				}
				if (_dic.ContainsKey("OverWrite"))
				{
					female.animBody.GetComponent<HeadLookController>().overrideAnimation = (_dic["OverWrite"].Equals("1") ? true : false);
				}
				if (_dic.ContainsKey("HeadLook0"))
				{
					string text = _dic["HeadLook0"];
					string[] array = text.Split(',');
					component.segments[0].thresholdAngleDifference = float.Parse(array[0]);
					component.segments[0].bendingMultiplier = float.Parse(array[1]);
					component.segments[0].maxAngleDifference = float.Parse(array[2]);
					component.segments[0].maxBendingAngle = float.Parse(array[3]);
					component.segments[0].responsiveness = float.Parse(array[4]);
				}
				if (_dic.ContainsKey("HeadLook1") && 1 < component.segments.Length)
				{
					string text2 = _dic["HeadLook1"];
					string[] array2 = text2.Split(',');
					component.segments[1].thresholdAngleDifference = float.Parse(array2[0]);
					component.segments[1].bendingMultiplier = float.Parse(array2[1]);
					component.segments[1].maxAngleDifference = float.Parse(array2[2]);
					component.segments[1].maxBendingAngle = float.Parse(array2[3]);
					component.segments[1].responsiveness = float.Parse(array2[4]);
				}
				if (_dic.ContainsKey("effect"))
				{
					component.effect = float.Parse(_dic["effect"]);
				}
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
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
