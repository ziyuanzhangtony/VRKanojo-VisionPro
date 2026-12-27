using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ADVSystem
{
	public class CommandSetSoapBubbles : Command
	{
		public static string tag = "Set SoapBubbles";

		private string AssetPath_ = string.Empty;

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

		public IEnumerator SetSoapBubblesWithDelay(Dictionary<string, string> _dic, float delayTime_)
		{
			if (Singleton<CommandController>.Instance.scenarioCancel)
			{
				yield break;
			}
			yield return new WaitForSeconds(delayTime_);
			SOAPBubbles soapBubbles = null;
			GameObject target = GameObject.Find("SOAPBubbles");
			if (target == null)
			{
				if (_dic.ContainsKey("AssetPath"))
				{
					AssetPath_ = _dic["AssetPath"];
				}
				SOAPBubbles.ResetReference();
				target = CommonLib.LoadAsset<GameObject>(AssetPath_, "SOAPBubbles", true, string.Empty);
				AssetBundleManager.UnloadAssetBundle(AssetPath_);
			}
			if (target != null)
			{
				soapBubbles = target.GetComponent<SOAPBubbles>();
				if (null == soapBubbles)
				{
					yield break;
				}
			}
			soapBubbles.Init(_dic["Head"], _dic["Body"], _dic["Breast"]);
			int enableNo = int.Parse(_dic["Enable"]);
			soapBubbles.SetParticleEneble(enableNo);
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (!_dic.ContainsKey("AssetPath"))
			{
				return true;
			}
			CommandHelper.Instance.StartCoroutine(SetSoapBubblesWithDelay(_dic, (!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"])));
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("AssetPath", _list[i++]);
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
