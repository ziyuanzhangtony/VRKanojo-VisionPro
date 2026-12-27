using System.Collections;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace ADVSystem
{
	public class CommandReleaseEnd : Command
	{
		public static string tag = "release end";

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

		public static IEnumerator SetTextAnimatorStartTime(float startTime_)
		{
			if (!Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield return new WaitForSeconds(startTime_);
				TypefaceAnimator tya_ = Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.GetComponent<TypefaceAnimator>();
				if (null != tya_)
				{
					tya_.timeMode = TypefaceAnimator.TimeMode.Time;
					tya_.duration = (float)Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.GetComponent<Text>().text.Length * 0.1f;
					tya_.Play();
				}
			}
		}

		public static IEnumerator SetReleseText(float startTime_)
		{
			if (!Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield return new WaitForSeconds(startTime_);
				if ((bool)Singleton<CommandController>.Instance.TitleCanvas_)
				{
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("ILLUSIONLogo").gameObject.SetActive(false);
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKanojoLogo").gameObject.SetActive(false);
					Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.SetActive(false);
				}
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if ((bool)Singleton<Map>.Instance)
			{
				Singleton<Map>.Instance.objMap.SetActive(false);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if ((bool)female)
			{
				female.objRoot.SetActive(false);
			}
			if ((bool)Singleton<Character>.Instance)
			{
				Singleton<Character>.Instance.DeleteFemaleAll();
			}
			if ((bool)Singleton<CommandController>.Instance.VREventController_.TextCanvas_)
			{
				Singleton<CommandController>.Instance.VREventController_.TextCanvas_.enabled = false;
			}
			if ((bool)Singleton<CommandController>.Instance.TitleCanvas_)
			{
				Singleton<CommandController>.Instance.TitleCanvas_.enabled = true;
			}
			if ((bool)Singleton<CommandController>.Instance.PlaygroundManager_)
			{
				Singleton<CommandController>.Instance.PlaygroundManager_.SetActive(true);
			}
			Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.SetActive(true);
			if (_dic.ContainsKey("JPText"))
			{
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.GetComponent<Text>().text = _dic["JPText"];
			}
			CommandHelper.Instance.StartCoroutine(SetTextAnimatorStartTime(5f));
			CommandHelper.Instance.StartCoroutine(SetReleseText(12f));
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("JPText", _list[num++]);
			dictionary.Add("ENText", _list[num++]);
			return dictionary;
		}
	}
}
