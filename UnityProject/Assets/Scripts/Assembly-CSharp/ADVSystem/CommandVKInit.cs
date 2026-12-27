using System.Collections.Generic;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandVKInit : Command
	{
		public static string tag = "vk init";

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
			Singleton<Game>.Instance.storyPlayDict_[Singleton<ADV>.Instance.file + "_" + Singleton<ADV>.Instance.fileNo] = 1;
			if ((bool)Singleton<Map>.Instance)
			{
				Singleton<Map>.Instance.objMap.SetActive(true);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if ((bool)female)
			{
				female.objRoot.SetActive(true);
				string assetBundleName = "animator/female/vk/" + Singleton<ADV>.Instance.assetbundleBaseNo + ".unity3d";
				string assetName = Singleton<ADV>.Instance.file + "_" + Singleton<ADV>.Instance.fileNo + "_motion";
				female.chaBody.LoadAnimation(assetBundleName, assetName);
				string assetBundleName2 = "animator/female/face/" + Singleton<ADV>.Instance.assetbundleBaseNo + ".unity3d";
				string assetName2 = Singleton<ADV>.Instance.file + "_" + Singleton<ADV>.Instance.fileNo + "_face";
				female.chaBody.LoadFaceAnimation(assetBundleName2, assetName2);
				female.SetHeadLookController();
				female.SetClothSimulator();
			}
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D);
			}
			if (0 < Singleton<CommandController>.Instance.seAssetDic_.Count)
			{
				foreach (string key in Singleton<CommandController>.Instance.seAssetDic_.Keys)
				{
					string assetBundleName3 = Singleton<CommandController>.Instance.seAssetDic_[key];
					if (Singleton<CommandController>.Instance.sePositionsDic_.ContainsKey("00_00"))
					{
						Singleton<CommandController>.Instance.seTransDic_[key] = Singleton<Manager.Sound>.Instance.PreLoad(Manager.Sound.Type.GameSE3D, assetBundleName3, key, Singleton<CommandController>.Instance.sePositionsDic_["00_00"]);
					}
					else
					{
						Singleton<CommandController>.Instance.seTransDic_[key] = Singleton<Manager.Sound>.Instance.PreLoad(Manager.Sound.Type.GameSE3D, assetBundleName3, key);
					}
				}
			}
			if (_dic.ContainsKey("Parents"))
			{
				Singleton<CommandController>.Instance.ItemParentsController_.parents_.Clear();
				string text = _dic["Parents"];
				string[] array = text.Split(',');
				Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
				Transform[] componentsInChildren = female.animBody.GetComponentsInChildren<Transform>();
				Transform[] array2 = componentsInChildren;
				foreach (Transform transform in array2)
				{
					if (!dictionary.ContainsKey(transform.name))
					{
						dictionary.Add(transform.name, transform);
					}
				}
				Dictionary<string, Transform> dictionary2 = new Dictionary<string, Transform>();
				Transform[] componentsInChildren2 = Singleton<Map>.Instance.objMap.GetComponentsInChildren<Transform>();
				Transform[] array3 = componentsInChildren2;
				foreach (Transform transform2 in array3)
				{
					if (!dictionary2.ContainsKey(transform2.name))
					{
						dictionary2.Add(transform2.name, transform2);
					}
				}
				for (int k = 0; k < array.Length; k++)
				{
					if (dictionary.ContainsKey(array[k]))
					{
						Singleton<CommandController>.Instance.ItemParentsController_.parents_.Add(array[k], dictionary[array[k]]);
					}
					else if (dictionary2.ContainsKey(array[k]))
					{
						Singleton<CommandController>.Instance.ItemParentsController_.parents_.Add(array[k], dictionary2[array[k]]);
					}
				}
				dictionary.Clear();
				dictionary2.Clear();
			}
			string assetbundleFolder = "animator/female/look/" + Singleton<ADV>.Instance.assetbundleBaseNo + ".unity3d";
			Singleton<CommandController>.Instance.LookTargetControlLoad(assetbundleFolder, Singleton<ADV>.Instance.file + "_" + Singleton<ADV>.Instance.fileNo + "_look");
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("Parents", _list[num++]);
			return dictionary;
		}
	}
}
