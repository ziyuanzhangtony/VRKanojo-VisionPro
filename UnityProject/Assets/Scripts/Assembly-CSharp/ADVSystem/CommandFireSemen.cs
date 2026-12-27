using System.Collections;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using VRKanojo;

namespace ADVSystem
{
	public class CommandFireSemen : Command
	{
		public static string tag = "set semen";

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

		public static IEnumerator SetSemenWithDelay(Dictionary<string, string> _dic, float startTime_)
		{
			if (!Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield return new WaitForSeconds(startTime_);
				CharMale male = Singleton<Character>.Instance.GetMale(0);
				if (_dic["Status"].Equals("Start"))
				{
					male.animBody.GetComponent<SakuraKokanRandom>().StartSemen();
				}
				if (_dic["Status"].Equals("End"))
				{
					male.animBody.GetComponent<SakuraKokanRandom>().EndSemen();
				}
				Singleton<CommandController>.Instance.IsCommandEnd = true;
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (!_dic.ContainsKey("Status"))
			{
				return true;
			}
			CommandHelper.Instance.StartCoroutine(SetSemenWithDelay(_dic, (!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"])));
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			dictionary.Add("Tag", _list[num++].Replace("@", string.Empty));
			dictionary.Add("Status", _list[num++].Replace("@", string.Empty));
			return dictionary;
		}
	}
}
