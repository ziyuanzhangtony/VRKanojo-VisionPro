using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class CommandSetItemAnime : InteractiveCommand
	{
		public static string tag = "set item anime";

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
			if (!_dic.ContainsKey("AnimeName"))
			{
				return true;
			}
			if (_dic["AnimeName"].Equals("init"))
			{
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimeNames_.Clear();
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_.Clear();
				return true;
			}
			if (_dic["AnimeName"].Equals("play"))
			{
				foreach (KeyValuePair<string, string> item in Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimeNames_)
				{
					Debug.Log(item.Key + ":" + item.Value);
					Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_[item.Key].Play(item.Value, 0);
				}
				return true;
			}
			if (!_dic.ContainsKey("Target"))
			{
				return true;
			}
			if (!Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_.ContainsKey(_dic["Target"]))
			{
				return true;
			}
			if (_dic.ContainsKey("settarget"))
			{
				switch (_dic["settarget"])
				{
				case "female":
					if (Singleton<InteractiveCommandController>.Instance.femaleTransList_.ContainsKey(_dic["setparent"]))
					{
						Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_[_dic["Target"]].parent = Singleton<InteractiveCommandController>.Instance.femaleTransList_[_dic["setparent"]];
					}
					break;
				case "map":
					if ((bool)Singleton<Map>.Instance)
					{
						Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_[_dic["Target"]].parent = Singleton<Map>.Instance.objMap.GetComponent<MapItemController>().mapItems_[int.Parse(_dic["setparent"])].transform;
					}
					break;
				}
			}
			if (_dic.ContainsKey("setpos"))
			{
				string text = _dic["setpos"];
				string[] array = text.Split(',');
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_[_dic["Target"]].localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
			if (_dic.ContainsKey("setrot"))
			{
				string text2 = _dic["setrot"];
				string[] array2 = text2.Split(',');
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_[_dic["Target"]].localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
			}
			if (_dic.ContainsKey("setscale"))
			{
				string text3 = _dic["setscale"];
				string[] array3 = text3.Split(',');
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_[_dic["Target"]].localScale = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), float.Parse(array3[2]));
			}
			if (_dic.ContainsKey("AnimeName"))
			{
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimeNames_[_dic["Target"]] = _dic["AnimeName"];
				Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_[_dic["Target"]] = Singleton<InteractiveCommandController>.Instance.ItemMainController_.items_[_dic["Target"]].gameObject.GetComponent<Animator>();
			}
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
