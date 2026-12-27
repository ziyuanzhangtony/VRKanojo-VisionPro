using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ADVSystem
{
	public class CommandSetMapItemAnime : Command
	{
		public static string tag = "set map item anime";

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
			if (!_dic.ContainsKey("Target"))
			{
				return true;
			}
			if (!Singleton<CommandController>.Instance.MapItemController_.items_.ContainsKey(_dic["Target"]))
			{
				return true;
			}
			if (_dic.ContainsKey("Pos"))
			{
				string text = _dic["Pos"];
				string[] array = text.Split(',');
				Singleton<CommandController>.Instance.MapItemController_.items_[_dic["Target"]].localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
			if (_dic.ContainsKey("Rot"))
			{
				string text2 = _dic["Rot"];
				string[] array2 = text2.Split(',');
				Singleton<CommandController>.Instance.MapItemController_.items_[_dic["Target"]].localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
			}
			if (!_dic["AnimeName"].Equals("none"))
			{
				if (_dic.ContainsKey("AssetPath") && _dic.ContainsKey("Controller"))
				{
					string assetBundleName = _dic["AssetPath"];
					string assetName = _dic["Controller"];
					RuntimeAnimatorController runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(assetBundleName, assetName, false, string.Empty);
					if (null != runtimeAnimatorController)
					{
						Singleton<CommandController>.Instance.MapItemController_.items_[_dic["Target"]].gameObject.GetComponent<Animator>().runtimeAnimatorController = runtimeAnimatorController;
						AssetBundleManager.UnloadAssetBundle(assetBundleName);
					}
				}
				Singleton<CommandController>.Instance.MapItemController_.items_[_dic["Target"]].gameObject.GetComponent<Animator>().Play(_dic["AnimeName"]);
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
