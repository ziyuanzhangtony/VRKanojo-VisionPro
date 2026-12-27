using System.Collections.Generic;

namespace VRKanojo
{
	public class CommandPlayItemAnime : InteractiveCommand
	{
		public static string tag = "play item anime";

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
			foreach (KeyValuePair<string, string> item in Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimeNames_)
			{
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_[item.Key].Play(item.Value, 0);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			return dictionary;
		}
	}
}
