using System.Collections.Generic;

namespace VRKanojo
{
	public class Command_TimeSceneChange : InteractiveCommand
	{
		public static string tag = "time scene change";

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
			string sceneName = _dic["name"];
			Singleton<InteractiveCommandController>.Instance.Interactive_reaction.Add_AutoTimeEvent(sceneName, _dic["time"], _dic["interactiveAssetbundle"], _dic["interactiveFile"], _dic["interactiveFileNo"]);
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("time", _list[num++]);
			dictionary.Add("name", _list[num++]);
			dictionary.Add("interactiveAssetbundle", _list[num++]);
			dictionary.Add("interactiveFile", _list[num++]);
			dictionary.Add("interactiveFileNo", _list[num++]);
			return dictionary;
		}
	}
}
