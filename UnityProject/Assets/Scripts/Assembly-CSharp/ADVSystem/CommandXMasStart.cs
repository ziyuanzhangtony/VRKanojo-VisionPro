using System.Collections;
using System.Collections.Generic;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandXMasStart : Command
	{
		public static string tag = "xmas start";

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

		public static IEnumerator SetBenchVoiceWithDelay(float startTime_)
		{
			if (!Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield return new WaitForSeconds(startTime_);
				string[] reActionVoiceList = new string[4] { "vs_01_001_001_00", "vs_01_001_001_01", "vs_01_001_001_12", "vs_01_001_002_10" };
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
				}
			}
			if (_dic["startType"].Equals("2"))
			{
			}
			if (_dic["startType"].Equals("3"))
			{
				female.chaBody.animFace.GetComponent<FaceBlendShape>().enabled = true;
				if ((bool)female)
				{
					female.objRoot.SetActive(false);
				}
				CommandHelper.Instance.StartCoroutine(SetBenchVoiceWithDelay(2f));
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("startType", _list[num++]);
			return dictionary;
		}
	}
}
