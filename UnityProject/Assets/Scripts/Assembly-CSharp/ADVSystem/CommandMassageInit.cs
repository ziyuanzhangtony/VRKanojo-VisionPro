using System.Collections.Generic;
using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class CommandMassageInit : Command
	{
		public static string tag = "Massage init";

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
			Singleton<CommandController>.Instance.scenarioCancel = false;
			if ((bool)Singleton<Map>.Instance)
			{
				Singleton<Map>.Instance.objMap.SetActive(false);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if ((bool)female)
			{
				female.objRoot.SetActive(false);
			}
			if ((bool)Singleton<CommandController>.Instance.VREventController_.TextCanvas_)
			{
				Singleton<CommandController>.Instance.VREventController_.TextCanvas_.enabled = false;
			}
			if ((bool)Singleton<CommandController>.Instance.TitleCanvas_)
			{
				Singleton<CommandController>.Instance.TitleCanvas_.enabled = true;
			}
			if ((bool)Singleton<CommandController>.Instance.TitleCanvas_)
			{
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("ILLUSIONLogo").gameObject.SetActive(false);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText").gameObject.SetActive(false);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKanojoLogo").gameObject.SetActive(true);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("VRKText 2").gameObject.SetActive(false);
				Singleton<CommandController>.Instance.TitleCanvas_.transform.FindChild("EndText").gameObject.SetActive(false);
			}
			if ((bool)Singleton<CommandController>.Instance.PlaygroundManager_)
			{
				Singleton<CommandController>.Instance.PlaygroundManager_.SetActive(false);
			}
			if ((bool)female)
			{
				female.SetHeadLookController();
				female.SetClothSimulator();
			}
			female.chaBody.animFace.GetComponent<FaceBlendShape>().enabled = false;
			for (int i = 0; i < female.chaBody.animFace.GetComponent<FaceBlendShape>().EyesCtrl.FBSTarget.Length; i++)
			{
				female.chaBody.animFace.GetComponent<FaceBlendShape>().EyesCtrl.FBSTarget[i].GetSkinnedMeshRenderer().SetBlendShapeWeight(0, 100f);
			}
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
