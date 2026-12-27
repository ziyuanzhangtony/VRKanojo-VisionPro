using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;

namespace ADVSystem
{
	public class CommandSE : Command
	{
		public static string tag = "se";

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
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			float fadeOrdelayTime = ((!_dic.ContainsKey("delay")) ? 0f : float.Parse(_dic["delay"]));
			if (_dic.ContainsKey("Target"))
			{
				if (Singleton<CommandController>.Instance.sePositionsDic_.ContainsKey(_dic["Target"]))
				{
					if (_dic.ContainsKey("loop"))
					{
						Singleton<Manager.Sound>.Instance.PlayByTransLoop(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, Singleton<CommandController>.Instance.sePositionsDic_[_dic["Target"]]);
					}
					else
					{
						Singleton<Manager.Sound>.Instance.PlayByTrans(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, Singleton<CommandController>.Instance.sePositionsDic_[_dic["Target"]]);
					}
				}
			}
			else
			{
				Debug.Log("Non SE Pos Target:" + _dic["file"]);
			}
			if (null != female && female.objRoot.activeSelf)
			{
				if (_dic.ContainsKey("loop"))
				{
					if (_dic.ContainsKey("Trans"))
					{
						switch (_dic["Trans"])
						{
						case "chair00":
							Singleton<Manager.Sound>.Instance.PlayByTransLoop(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, Singleton<CommandController>.Instance.seTransTargets_[0]);
							break;
						case "electricFan00":
							Singleton<Manager.Sound>.Instance.PlayByTransLoop(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, Singleton<CommandController>.Instance.seTransTargets_[1]);
							break;
						case "kokan":
						{
							CameraAssist cameraAssist = Singleton<CommandController>.Instance.CameraAssist;
							Singleton<Manager.Sound>.Instance.PlayByTransLoop(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, cameraAssist.transTarget[4]);
							break;
						}
						}
					}
					else
					{
						Singleton<Manager.Sound>.Instance.PlayByTransLoop(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, female.chaBody.objHeadBone.transform);
					}
				}
				else if (_dic.ContainsKey("Trans"))
				{
					switch (_dic["Trans"])
					{
					case "chair00":
						Singleton<Manager.Sound>.Instance.PlayByTrans(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, Singleton<CommandController>.Instance.seTransTargets_[0]);
						break;
					case "electricFan00":
						Singleton<Manager.Sound>.Instance.PlayByTrans(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, Singleton<CommandController>.Instance.seTransTargets_[1]);
						break;
					case "kokan":
					{
						CameraAssist cameraAssist2 = Singleton<CommandController>.Instance.CameraAssist;
						Singleton<Manager.Sound>.Instance.PlayByTrans(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, cameraAssist2.transTarget[4]);
						break;
					}
					}
				}
				else
				{
					Singleton<Manager.Sound>.Instance.PlayByTrans(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime, female.chaBody.objHeadBone.transform);
				}
			}
			else if (_dic.ContainsKey("loop"))
			{
				Singleton<Manager.Sound>.Instance.PlayByTransLoop(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime);
			}
			else
			{
				Singleton<Manager.Sound>.Instance.PlayByTrans(Manager.Sound.Type.GameSE3D, Singleton<CommandController>.Instance.seTransDic_[_dic["file"]], fadeOrdelayTime);
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("assetbundle", _list[i++]);
			dictionary.Add("file", _list[i++]);
			for (; i < _list.Count; i++)
			{
				Match match = Regex.Match(_list[i], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			if (dictionary.ContainsKey("file") && dictionary.ContainsKey("assetbundle") && !Singleton<CommandController>.Instance.seAssetDic_.ContainsKey(dictionary["file"]))
			{
				Singleton<CommandController>.Instance.seAssetDic_.Add(dictionary["file"], dictionary["assetbundle"]);
			}
			if (!dictionary.ContainsKey("file") || dictionary.ContainsKey("Target"))
			{
			}
			return dictionary;
		}
	}
}
