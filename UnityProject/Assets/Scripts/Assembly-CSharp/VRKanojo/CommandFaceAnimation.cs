using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace VRKanojo
{
	public class CommandFaceAnimation : InteractiveCommand
	{
		public static string tag = "face animation load";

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
			if (_dic["asset"].Length == 0 || _dic["file"].Length == 0)
			{
				return true;
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			string assetBundleName = _dic["asset"];
			string assetName = _dic["file"];
			female.chaBody.LoadFaceAnimation(assetBundleName, assetName);
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("asset", _list[num++]);
			dictionary.Add("file", _list[num++]);
			for (num = 3; num < _list.Count; num++)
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
