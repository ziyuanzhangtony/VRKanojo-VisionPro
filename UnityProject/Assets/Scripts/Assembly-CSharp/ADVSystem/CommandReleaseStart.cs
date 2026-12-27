using System.Collections.Generic;
using Manager;
using UnityEngine.UI;

namespace ADVSystem
{
	public class CommandReleaseStart : Command
	{
		public static string tag = "release start";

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
			if (_dic["startType"].Equals("0") && (bool)Singleton<CommandController>.Instance.TitleCanvas_)
			{
				if (_dic.ContainsKey("JPText"))
				{
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText").GetComponentInChildren<Text>().text = _dic["JPText"];
				}
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("ILLUSIONLogo").gameObject.SetActive(false);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText").gameObject.SetActive(true);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKanojoLogo").gameObject.SetActive(false);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.SetActive(false);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("EndText").gameObject.SetActive(false);
			}
			if (_dic["startType"].Equals("1"))
			{
				if ((bool)Singleton<Map>.Instance)
				{
					Singleton<Map>.Instance.objMap.SetActive(true);
				}
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if ((bool)female)
				{
					female.objRoot.SetActive(true);
				}
				if ((bool)Singleton<CommandController>.Instance.VREventController_.TextCanvas_)
				{
					Singleton<CommandController>.Instance.VREventController_.TextCanvas_.enabled = true;
				}
				if ((bool)Singleton<CommandController>.Instance.TitleCanvas_)
				{
					Singleton<CommandController>.Instance.TitleCanvas_.enabled = false;
				}
				if ((bool)Singleton<CommandController>.Instance.TitleCanvas_)
				{
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("ILLUSIONLogo").gameObject.SetActive(false);
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText").gameObject.SetActive(false);
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKanojoLogo").gameObject.SetActive(true);
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.SetActive(false);
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("EndText").gameObject.SetActive(false);
				}
				if ((bool)Singleton<CommandController>.Instance.PlaygroundManager_)
				{
					Singleton<CommandController>.Instance.PlaygroundManager_.SetActive(false);
				}
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("startType", _list[num++]);
			dictionary.Add("JPText", _list[num++]);
			dictionary.Add("ENText", _list[num++]);
			return dictionary;
		}
	}
}
