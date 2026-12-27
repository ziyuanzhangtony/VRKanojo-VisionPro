using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class CommandChangeClothMaterial : InteractiveCommand
	{
		public static string tag = "change cloth mate";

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
			if (_dic.ContainsKey("AssetPath") && _dic.ContainsKey("AssetFile") && Singleton<Dress>.Instance.clothIDInfo[0] == 1)
			{
				string assetBundleName = _dic["AssetPath"];
				string assetName = _dic["AssetFile"];
				Material material = CommonLib.LoadAsset<Material>(assetBundleName, assetName, false, string.Empty);
				if (null != material)
				{
					CharFemale female = Singleton<Character>.Instance.GetFemale(0);
					GameObject gameObject = null;
					switch (_dic["RefObjKey"])
					{
					case "S_CTOP_T_DEF":
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.S_CTOP_T_DEF);
						break;
					}
					if (null != gameObject)
					{
						Transform transform = null;
						transform = gameObject.transform.FindChild(_dic["Target"]);
						if (null != transform)
						{
							transform.GetComponent<SkinnedMeshRenderer>().material = material;
						}
					}
					AssetBundleManager.UnloadAssetBundle(assetBundleName);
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
			dictionary.Add("AssetPath", _list[i++]);
			dictionary.Add("AssetFile", _list[i++]);
			dictionary.Add("RefObjKey", _list[i++]);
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
