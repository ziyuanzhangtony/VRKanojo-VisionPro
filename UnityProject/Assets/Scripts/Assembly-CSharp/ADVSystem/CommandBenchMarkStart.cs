using System.Collections;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using VRKanojo;

namespace ADVSystem
{
	public class CommandBenchMarkStart : Command
	{
		public static string tag = "benchmark start";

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
				Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().startCount = true;
			}
			if (_dic["startType"].Equals("3"))
			{
				if ((bool)Singleton<CommandController>.Instance.gameObject.GetComponent<VRKanojoSenpuukiController>())
				{
					Singleton<CommandController>.Instance.gameObject.GetComponent<VRKanojoSenpuukiController>().sennpuukiFlag = false;
				}
				female.chaBody.animFace.GetComponent<FaceBlendShape>().enabled = true;
				if ((bool)female)
				{
					female.objRoot.SetActive(false);
				}
				Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().startCount = false;
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKanojoLogo").transform.localPosition = new Vector3(141f, 126.9f, -640f);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKanojoLogo").transform.localEulerAngles = Vector3.zero;
				if (Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().benchmarkValue < 50000f)
				{
					Singleton<CommandController>.Instance.JumpToTag("bench0");
					Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().SetBenchStar(0);
				}
				else if (Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().benchmarkValue < 120000f)
				{
					Singleton<CommandController>.Instance.JumpToTag("bench1");
					Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().SetBenchStar(1);
				}
				else
				{
					Singleton<CommandController>.Instance.gameObject.GetComponent<BenchMarkMain>().SetBenchStar(2);
					Singleton<CommandController>.Instance.JumpToTag("bench2");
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
