using System;
using Manager;
using RootMotion.FinalIK;
using UnityEngine;

namespace VRKanojo
{
	public class VK_Interactive : VK_SceneBase
	{
		private struct Sample
		{
			public float timestamp;

			public Quaternion orientation;

			public Vector3 eulerAngles;

			public Sample(float timestamp, Quaternion orientation)
			{
				this.timestamp = timestamp;
				this.orientation = orientation;
				eulerAngles = orientation.eulerAngles;
				eulerAngles.x = MathfEx.WrapAngle(eulerAngles.x);
				eulerAngles.y = MathfEx.WrapAngle(eulerAngles.y);
			}
		}

		[Header("---InteractiveCommandController--------------")]
		public InteractiveCommandController commandController;

		[Header("---File Names--------------")]
		public string loadAsset_ = "command/00.unity3d";

		public string loadFile_ = "vk_interactive_00_000";

		public string loadFileNo_ = "00";

		[SerializeField]
		[Header("---ExitIconControl--------------")]
		private ExitIconControl ExitIconControl_;

		public readonly string loadScaleAsset_ = "scale/00.unity3d";

		public readonly string loadScale_ = "vk_scale_00";

		private CharFemale chaFemale;

		private int InitClothResetCount;

		private bool InitClothResetFlag;

		private int bockyCont;

		private new void Start()
		{
			base.Start();
			if (Singleton<ADV>.Instance.interactiveFile.Equals(string.Empty))
			{
				Singleton<ADV>.Instance.interactiveAssetbundle = loadAsset_;
				Singleton<ADV>.Instance.interactiveFile = loadFile_;
				Singleton<ADV>.Instance.interactiveFileNo = loadFileNo_;
			}
			string[] array = Singleton<ADV>.Instance.interactiveFile.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
			int num = int.Parse(array[3]);
			Singleton<ADV>.Instance.interactiveAssetbundleVerID = num.ToString("D2");
			Singleton<Game>.Instance.interactivePlayDict_[Singleton<ADV>.Instance.interactiveFile + "_" + Singleton<ADV>.Instance.interactiveFileNo] = 1;
			if (null != Singleton<Scene>.Instance.VRKanojoCommandControl_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = true;
			}
			GlobalVRKanojo.IsFemalePrefabMocapData_ = true;
			chaFemale = Singleton<Character>.Instance.GetFemale(0);
			if (chaFemale == null)
			{
				chaFemale = Singleton<Character>.Instance.CreateFemale(Singleton<Scene>.Instance.commonSpace, 0);
				chaFemale.Load();
			}
			if (null != chaFemale)
			{
				chaFemale.transform.localPosition = Vector3.zero;
				chaFemale.transform.localRotation = Quaternion.identity;
				chaFemale.animBody.applyRootMotion = false;
				chaFemale.animBody.transform.localPosition = Vector3.zero;
				chaFemale.femaleBody.objTop.transform.localPosition = new Vector3(0f, 0.018f, 0f);
				chaFemale.ChangeLookNeckPtn(3);
				chaFemale.ChangeLookEyesPtn(0);
				Manager.Config.EtcData.ALLClothChange(chaFemale);
				Manager.Config.EtcData.ALLAccessoryChange(chaFemale);
				if (null != chaFemale.chaBody.DrawTargetObject_ && !chaFemale.chaBody.DrawTargetObject_.enabled)
				{
					chaFemale.chaBody.DrawTargetObject_.enabled = true;
				}
				string assetBundleName = "animator/female/vk/" + Singleton<ADV>.Instance.interactiveAssetbundleVerID + ".unity3d";
				string assetName = Singleton<ADV>.Instance.interactiveFile + "_" + Singleton<ADV>.Instance.interactiveFileNo + "_motion";
				chaFemale.chaBody.LoadAnimation(assetBundleName, assetName);
				assetBundleName = "animator/female/face/" + Singleton<ADV>.Instance.interactiveAssetbundleVerID + ".unity3d";
				assetName = Singleton<ADV>.Instance.interactiveFile + "_" + Singleton<ADV>.Instance.interactiveFileNo + "_face";
				chaFemale.chaBody.LoadFaceAnimation(assetBundleName, assetName);
				chaFemale.SetHeadLookController();
				chaFemale.SetClothSimulator(true);
				chaFemale.LoadScale(loadScaleAsset_, loadScale_);
				if ((bool)chaFemale.femaleBody && chaFemale.femaleBody.dictDynamicBone != null)
				{
					chaFemale.InitDynamicBone();
				}
				chaFemale.animBody.GetComponent<HeadLookController>().Target_ = Singleton<Scene>.Instance.MainCamera_.transform;
				chaFemale.animBody.GetComponent<FullBodyBipedIK>().enabled = false;
			}
			VRInteractiveLoad(Singleton<ADV>.Instance.interactiveAssetbundle, Singleton<ADV>.Instance.interactiveFile + "_" + Singleton<ADV>.Instance.interactiveFileNo);
			if (Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_000") && Singleton<ADV>.Instance.interactiveFileNo.Equals("04"))
			{
				chaFemale.chaBody.neckLookCtrl.enabled = true;
				chaFemale.chaBody.neckLookCtrl.target = Singleton<Scene>.Instance.MainCamera_.transform;
				chaFemale.chaBody.neckLookCtrl.ptnNo = 3;
				chaFemale.chaBody.eyeLookCtrl.enabled = true;
				chaFemale.chaBody.eyeLookCtrl.target = Singleton<Scene>.Instance.MainCamera_.transform;
				chaFemale.chaBody.eyeLookCtrl.ptnNo = 1;
			}
			if (Singleton<Manager.Sound>.IsInstance())
			{
				if (Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_000"))
				{
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_release", 0.5f, Singleton<InteractiveCommandController>.Instance.seTransTargets_[0]);
				}
				if (Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_001"))
				{
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_bathroom", 0.5f, Singleton<InteractiveCommandController>.Instance.seTransTargets_[0]);
				}
			}
			vSettingTouchCollision();
			vSettingItemActive();
			FadeIn(false);
		}

		private void Update()
		{
			if (!InitClothResetFlag)
			{
				InitClothResetCount++;
				if (null != chaFemale)
				{
					chaFemale.SetClothEnable(false);
					chaFemale.SetClothEnable(true);
				}
				if (4 < InitClothResetCount)
				{
					InitClothResetFlag = true;
				}
			}
			if (!Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_000") || !Singleton<ADV>.Instance.interactiveFileNo.Equals("04"))
			{
				return;
			}
			float num = Vector3.Distance(Singleton<Scene>.Instance.MainCamera_.transform.position, chaFemale.chaBody.objHeadBone.transform.position);
			switch (bockyCont)
			{
			case 0:
				if (num <= 0.3f)
				{
					Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].Play("im_bocky_00_037_01", 0);
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/se.unity3d", "bocky", 0f, Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].transform);
					bockyCont = 1;
					chaFemale.ChangeEyesOpen(0f);
				}
				break;
			case 1:
				if (num <= 0.25f)
				{
					Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].Play("im_bocky_00_037_02", 0);
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/se.unity3d", "bocky", 0f, Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].transform);
					bockyCont = 2;
				}
				break;
			case 2:
				if (num <= 0.2f)
				{
					Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].Play("im_bocky_00_037_03", 0);
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/se.unity3d", "bocky", 0f, Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].transform);
					bockyCont = 3;
				}
				break;
			case 3:
				if (num <= 0.15f)
				{
					Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].Play("im_bocky_00_037_04", 0);
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/se.unity3d", "bocky", 0f, Singleton<InteractiveCommandController>.Instance.ItemMainController_.itemAnimes_["im_bocky_head"].transform);
					bockyCont = 4;
					ExitIconControl_.OnGoToTitle();
				}
				break;
			}
		}

		public bool VRInteractiveLoad(string _assetbundleFolder, string _strFile, bool _isDirect = false)
		{
			if (!Singleton<Scene>.Instance.CameraRig_.transform)
			{
				return false;
			}
			commandController.femaleTransList_.Clear();
			Transform[] componentsInChildren = chaFemale.animBody.GetComponentsInChildren<Transform>();
			Transform[] array = componentsInChildren;
			foreach (Transform transform in array)
			{
				if (!commandController.femaleTransList_.ContainsKey(transform.name))
				{
					commandController.femaleTransList_.Add(transform.name, transform);
				}
			}
			if (!commandController.LoadScenario(_assetbundleFolder, _strFile))
			{
				return false;
			}
			commandController.DoCommand();
			return true;
		}

		private void OnDestroy()
		{
			if (Singleton<Voice>.IsInstance())
			{
				Singleton<Voice>.Instance.StopAll();
			}
			if (Singleton<Map>.IsInstance())
			{
				Singleton<Map>.Instance.ReleaseMap();
			}
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			}
			if (Singleton<Character>.IsInstance())
			{
				Singleton<Character>.Instance.DeleteFemaleAll();
			}
		}

		private void vSettingTouchCollision()
		{
			if (Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_000"))
			{
				chaFemale.chaBody.TouchHitCollision_.lstObj[15].SetActive(false);
				chaFemale.chaBody.TouchHitCollision_.lstObj[16].SetActive(false);
				chaFemale.chaBody.TouchHitCollision_.lstObj[17].SetActive(false);
				chaFemale.chaBody.TouchHitCollision_.lstObj[18].SetActive(false);
				chaFemale.chaBody.TouchHitCollision_.lstObj[19].SetActive(false);
			}
			if (Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_001"))
			{
				Vector3 position = chaFemale.chaBody.TouchHitCollision_.lstObj[4].transform.position;
				position.y -= 0.05f;
				position.x += 0.05f;
				position.z += 0.025f;
				chaFemale.chaBody.TouchHitCollision_.lstObj[4].transform.position = new Vector3(position.x, position.y, position.z);
				position = chaFemale.chaBody.TouchHitCollision_.lstObj[4].transform.position;
				position = chaFemale.chaBody.TouchHitCollision_.lstObj[5].transform.position;
				position.y -= 0.05f;
				position.x -= 0.05f;
				position.z += 0.025f;
				chaFemale.chaBody.TouchHitCollision_.lstObj[5].transform.position = new Vector3(position.x, position.y, position.z);
				position = chaFemale.chaBody.TouchHitCollision_.lstObj[5].transform.position;
			}
		}

		private void vSettingItemActive()
		{
			if (Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_001"))
			{
				GameObject.Find("im_door").SetActive(false);
				GameObject.Find("im_electricFan").SetActive(false);
				GameObject.Find("p_s_item_massajiki").SetActive(false);
			}
		}
	}
}
