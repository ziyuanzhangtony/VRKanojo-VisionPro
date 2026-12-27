using System.Collections.Generic;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandHSceneInit : Command
	{
		public static string tag = "h init";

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
			CharMale male = Singleton<Character>.Instance.GetMale(0);
			if (null != female)
			{
				female.SetHeadLookController(true);
				female.SetClothSimulator();
			}
			CameraAssist cameraAssist = Singleton<CommandController>.Instance.CameraAssist;
			cameraAssist.transTarget[1] = male.chaBody.objKosi.transform;
			cameraAssist.transTarget[2] = male.chaBody.objHeadBone.transform;
			cameraAssist.transTarget[3] = male.chaBody.objTop.transform;
			cameraAssist.transTarget[4] = male.chaBody.objKosi.transform;
			if (_dic.ContainsKey("SEList") && 0 < Singleton<CommandController>.Instance.seAssetDic_.Count)
			{
				foreach (string key in Singleton<CommandController>.Instance.seAssetDic_.Keys)
				{
					string assetBundleName = Singleton<CommandController>.Instance.seAssetDic_[key];
					Singleton<CommandController>.Instance.seTransDic_[key] = Singleton<Manager.Sound>.Instance.PreLoad(Manager.Sound.Type.GameSE3D, assetBundleName, key);
				}
			}
			if (null != Singleton<CommandController>.Instance.VREventController_.AdviceObj_)
			{
				Singleton<CommandController>.Instance.VREventController_.AdviceObj_.localScale = Vector3.zero;
			}
			if (null != Singleton<CommandController>.Instance.VREventController_.TimerObj_)
			{
				Singleton<CommandController>.Instance.VREventController_.TimerObj_.localScale = Vector3.zero;
			}
			return true;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			string value = _list[num++].Replace("@", string.Empty);
			dictionary.Add("Tag", value);
			dictionary.Add("SEList", _list[num++]);
			return dictionary;
		}
	}
}
