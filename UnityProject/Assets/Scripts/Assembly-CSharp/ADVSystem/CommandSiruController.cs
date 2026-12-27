using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandSiruController : Command
	{
		public static string tag = "set siru";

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
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				switch (_dic["Target"])
				{
				case "顔汁":
				{
					int state11 = female.GetSiruFlags(CharDefine.SiruParts.SiruFace);
					state11 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruFace, (byte)state11);
					break;
				}
				case "顔舌":
				{
					int state10 = female.GetSiruFlags(CharDefine.SiruParts.SiruBero);
					state10 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruBero, (byte)state10);
					break;
				}
				case "胸汁":
				{
					int state9 = female.GetSiruFlags(CharDefine.SiruParts.SiruMune);
					state9 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruMune, (byte)state9);
					break;
				}
				case "背中汁":
				{
					int state8 = female.GetSiruFlags(CharDefine.SiruParts.SiruSenaka);
					state8 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruSenaka, (byte)state8);
					break;
				}
				case "腹汁":
				{
					int state7 = female.GetSiruFlags(CharDefine.SiruParts.SiruHara);
					state7 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruHara, (byte)state7);
					break;
				}
				case "腕左汁":
				{
					int state6 = female.GetSiruFlags(CharDefine.SiruParts.SiruHandL);
					state6 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruHandL, (byte)state6);
					break;
				}
				case "腕右汁":
				{
					int state5 = female.GetSiruFlags(CharDefine.SiruParts.SiruHandR);
					state5 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruHandR, (byte)state5);
					break;
				}
				case "股間汁":
				{
					int state4 = female.GetSiruFlags(CharDefine.SiruParts.SiruKokan);
					state4 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruKokan, (byte)state4);
					break;
				}
				case "尻汁":
				{
					int state3 = female.GetSiruFlags(CharDefine.SiruParts.SiruHip);
					state3 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruHip, (byte)state3);
					break;
				}
				case "脚左汁":
				{
					int state2 = female.GetSiruFlags(CharDefine.SiruParts.SiruLegL);
					state2 = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruLegL, (byte)state2);
					break;
				}
				case "脚右汁":
				{
					int state = female.GetSiruFlags(CharDefine.SiruParts.SiruLegR);
					state = int.Parse(_dic["LV"]);
					female.SetSiruFlags(CharDefine.SiruParts.SiruLegR, (byte)state);
					break;
				}
				}
				Singleton<CommandController>.Instance.IsCommandEnd = true;
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			if (!_dic.ContainsKey("Target") && !_dic.ContainsKey("LV"))
			{
				return true;
			}
			CommandHelper.Instance.StartCoroutine(SetSemenWithDelay(_dic, (!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"])));
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("Target", _list[i++].Replace("@", string.Empty));
			dictionary.Add("LV", _list[i++].Replace("@", string.Empty));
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
