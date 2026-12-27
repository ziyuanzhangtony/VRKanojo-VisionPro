using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;
using VRKanojo;

namespace ADVSystem
{
	public class CommandMassageStart : Command
	{
		public static string tag = "Massage start";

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

		public static IEnumerator SetMassageWithDelay(float startTime_)
		{
			if (!Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield return new WaitForSeconds(startTime_);
				string[] reActionVoiceList = new string[28]
				{
					"vm_00_001_00", "vm_00_001_01", "vm_00_001_02", "vm_00_002_00", "vm_00_003_00", "vm_00_003_01", "vm_00_003_02", "vm_00_004_00", "vm_00_004_01", "vm_00_004_02",
					"vm_00_005_00", "vm_00_005_01", "vm_00_006_00", "vm_00_006_01", "vm_00_006_02", "vm_00_006_03", "vm_00_006_04", "vm_00_007_00", "vm_00_007_01", "vm_00_007_02",
					"vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03", "vm_00_009_00", "vm_00_009_01", "vm_00_009_02", "vm_00_009_03"
				};
				int randNo = Random.Range(0, 4);
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				Singleton<Voice>.Instance.OnecePlay(0, "sound/data/pcm/vp/00.unity3d", reActionVoiceList[randNo], 1f, 0f, true, female.chaBody.objHeadBone.transform);
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (_dic["startType"].Equals("1"))
			{
				if ((bool)Singleton<Map>.Instance)
				{
					Singleton<Map>.Instance.objMap.SetActive(true);
				}
				if ((bool)female)
				{
					female.objRoot.SetActive(true);
					female.chaBody.animFace.GetComponent<FaceBlendShape>().enabled = true;
				}
				if (_dic.ContainsKey("Pos"))
				{
					CommandControlBody commandControlBody = null;
					if (_dic.ContainsKey("Parent"))
					{
						commandControlBody = female.animBody.GetComponent<CommandControlBody>();
					}
					string text = _dic["Pos"];
					string[] array = text.Split(',');
					string text2 = _dic["Rot"];
					string[] array2 = text2.Split(',');
					string text3 = _dic["Scale"];
					string[] array3 = text3.Split(',');
					Vector3 pos_ = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
					Vector3 rot_ = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
					Vector3 scale_ = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), float.Parse(array3[2]));
					Singleton<CommandController>.Instance.VRMassageController_.SetStart(pos_, rot_, scale_, commandControlBody.HandLR[0]);
				}
			}
			if (_dic["startType"].Equals("2"))
			{
			}
			if (_dic["startType"].Equals("3"))
			{
				CommandHelper.Instance.StartCoroutine(SetMassageWithDelay(2f));
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("startType", _list[i++]);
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
