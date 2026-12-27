using System.Collections.Generic;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class CommandVKInit : InteractiveCommand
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
			if ((bool)Singleton<Map>.Instance)
			{
				Singleton<Map>.Instance.objMap.SetActive(true);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			Singleton<InteractiveCommandController>.Instance.LeftHandPf = GameObject.Find("LeftHandPf");
			Singleton<InteractiveCommandController>.Instance.RightHandPf = GameObject.Find("RightHandPf");
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D);
			}
			if (_dic.ContainsKey("Parents"))
			{
				Singleton<InteractiveCommandController>.Instance.ItemParentsController_.parents_.Clear();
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
						Singleton<InteractiveCommandController>.Instance.ItemParentsController_.parents_.Add(array[k], dictionary[array[k]]);
					}
					else if (dictionary2.ContainsKey(array[k]))
					{
						Singleton<InteractiveCommandController>.Instance.ItemParentsController_.parents_.Add(array[k], dictionary2[array[k]]);
					}
					else
					{
						Debug.Log("Don't Find Parent!:" + array[k]);
					}
				}
				dictionary.Clear();
				dictionary2.Clear();
			}
			if (Singleton<InteractiveCommandController>.Instance.lookingCheck != null)
			{
				Singleton<InteractiveCommandController>.Instance.lookingCheck.Setup(female);
			}
			if (Singleton<InteractiveCommandController>.Instance.InteractiveDistans_ != null)
			{
				Singleton<InteractiveCommandController>.Instance.InteractiveDistans_.Setup(female);
			}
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
