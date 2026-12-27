using System;
using System.Collections;
using ADVSystem;
using Manager;
using RootMotion.FinalIK;
using UnityEngine;
using VRKanojo;

public class VK_AdvScene_Bathroom : VK_SceneBase
{
	public readonly string loadScaleAsset_ = "scale/00.unity3d";

	public readonly string loadScale_ = "vk_scale_00";

	public string loadAssetBaseNo_ = "01";

	public string loadScenarioAsset_ = "command/00.unity3d";

	public string loadScenarioFile_ = "vk_adv_00_000";

	public string loadScenarioNo_ = "00";

	public CameraAssist CameraAssist_;

	private CharFemale chaFemale;

	public CommandController commandController;

	private int InitClothResetCount;

	private bool InitClothResetFlag;

	public CameraAssist CameraAssist
	{
		get
		{
			return CameraAssist_;
		}
	}

	private IEnumerator StartScenario()
	{
		for (int i = 0; i < 5; i++)
		{
			yield return null;
		}
		while (Singleton<Scene>.Instance.VRCameraFade_.IsFading)
		{
			yield return null;
		}
		commandController.SetNextLine();
	}

	private new void Start()
	{
		GlobalVRKanojo.fInteractiveGamePt = 0f;
		base.Start();
		if (null != Singleton<Map>.Instance.objMap)
		{
			commandController.MapItemController_ = Singleton<Map>.Instance.objMap.GetComponent<MapItemController>();
		}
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
			if (null != chaFemale.chaBody.DrawTargetObject_ && !chaFemale.chaBody.DrawTargetObject_.enabled)
			{
				chaFemale.chaBody.DrawTargetObject_.enabled = true;
			}
			chaFemale.LoadScale(loadScaleAsset_, loadScale_);
			Manager.Config.EtcData.ALLClothChange(chaFemale);
			Manager.Config.EtcData.ALLAccessoryChange(chaFemale);
			if ((bool)chaFemale.femaleBody && chaFemale.femaleBody.dictDynamicBone != null)
			{
				chaFemale.InitDynamicBone();
			}
			chaFemale.animBody.GetComponent<FullBodyBipedIK>().enabled = false;
		}
		if ((bool)CameraAssist_)
		{
			CameraAssist_.transTarget[2] = chaFemale.animBody.GetComponent<CommandControlBody>().commandTarget[0];
		}
		if (Singleton<ADV>.Instance.file.Equals(string.Empty))
		{
			Singleton<ADV>.Instance.assetbundleBaseNo = loadAssetBaseNo_;
			Singleton<ADV>.Instance.assetbundle = loadScenarioAsset_;
			Singleton<ADV>.Instance.file = loadScenarioFile_;
			Singleton<ADV>.Instance.fileNo = loadScenarioNo_;
		}
		string[] array = Singleton<ADV>.Instance.file.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
		int num = int.Parse(array[3]);
		Singleton<ADV>.Instance.assetbundleBaseNo = num.ToString("D2");
		if (commandController.LoadScenario(Singleton<ADV>.Instance.assetbundle, Singleton<ADV>.Instance.file + "_" + Singleton<ADV>.Instance.fileNo))
		{
			StartCoroutine("StartScenario");
		}
		else
		{
			Singleton<Scene>.Instance.LoadReserv("Title", true);
		}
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
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D);
		}
		if (Singleton<Character>.IsInstance())
		{
			Singleton<Character>.Instance.DeleteFemaleAll();
		}
	}
}
