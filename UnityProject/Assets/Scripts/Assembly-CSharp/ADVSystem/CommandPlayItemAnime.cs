using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace ADVSystem
{
	public class CommandPlayItemAnime : Command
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
			foreach (KeyValuePair<string, string> item in Singleton<CommandController>.Instance.ItemMainController_.itemAnimeNames_)
			{
				Singleton<CommandController>.Instance.ItemMainController_.itemAnimes_[item.Key].Play(item.Value, 0);
			}
			if (_dic.ContainsKey("anim"))
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				int num = 1;
				if (_dic.ContainsKey("Cross"))
				{
					num = int.Parse(_dic["Cross"]);
				}
				if (num == 1)
				{
					float transitionDuration = 0.5f;
					if (_dic.ContainsKey("FadeFixTime"))
					{
						transitionDuration = float.Parse(_dic["FadeFixTime"]);
					}
					female.animBody.CrossFadeInFixedTime(_dic["anim"], transitionDuration, 0);
				}
				else
				{
					female.animBody.Play(_dic["anim"]);
				}
				string assetbundleFolder = "animationlookinfo/" + Singleton<ADV>.Instance.assetbundleBaseNo + ".unity3d";
				Singleton<CommandController>.Instance.LookTargetInfoLoad(assetbundleFolder, _dic["anim"], true);
				Singleton<CommandController>.Instance.LookTargetAnimPlay(_dic["anim"]);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("Play", _list[i++]);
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
