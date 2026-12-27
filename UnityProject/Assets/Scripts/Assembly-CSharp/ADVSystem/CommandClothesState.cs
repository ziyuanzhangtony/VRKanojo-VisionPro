using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using VRKanojo;

namespace ADVSystem
{
	public class CommandClothesState : Command
	{
		public static string tag = "cloth state";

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
			if (_dic.ContainsKey("state"))
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if (GlobalVRKanojo.isEnableSexMode)
				{
					switch (_dic["state"])
					{
					case "0":
						female.femaleClothes.SetClothesState(0, 2);
						female.femaleClothes.SetClothesState(1, 2);
						female.femaleClothes.SetAccessoryStateAll(false);
						break;
					case "1":
						female.femaleClothes.SetClothesState(0, 2);
						female.femaleClothes.SetClothesState(1, 2);
						female.femaleClothes.SetClothesState(2, 2);
						female.femaleClothes.SetAccessoryStateAll(false);
						break;
					case "2":
						female.femaleClothes.SetClothesStateAll(0);
						female.femaleClothes.SetAccessoryStateAll(true);
						break;
					case "3":
						Manager.Config.EtcData.ALLClothChange(female);
						break;
					}
				}
				else
				{
					female.femaleClothes.SetClothesStateAll(0);
					female.femaleClothes.SetAccessoryStateAll(true);
				}
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			string value = _list[i++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("state", _list[i++]);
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
