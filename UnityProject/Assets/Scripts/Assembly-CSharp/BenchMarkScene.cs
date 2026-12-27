using System.Collections;
using ADVSystem;
using I2.Loc;
using Manager;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.UI;

public class BenchMarkScene : VK_SceneBase
{
	[SerializeField]
	private string loadScaleAsset_ = "scale/00.unity3d";

	[SerializeField]
	private string loadScale_ = "vk_scale_00";

	[SerializeField]
	private string loadScenarioAsset_ = "command/00.unity3d";

	[SerializeField]
	private string loadScenario_ = "fan";

	public string loadScenarioNo_ = "00";

	[SerializeField]
	private Text TimeLimitText_;

	public CameraAssist CameraAssist_;

	private CharFemale chaFemale;

	public CommandController commandController;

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
		base.Start();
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
			DynamicBoneCollider dynamicBoneCollider = null;
			dynamicBoneCollider = chaFemale.animBody.transform.FindChild("cf_J_Root").FindChild("cf_N_height").FindChild("cf_J_Hips")
				.FindChild("cf_J_Spine01")
				.FindChild("cf_J_Spine02")
				.FindChild("cf_J_Spine03")
				.FindChild("cf_J_Spine03_s")
				.GetComponent<DynamicBoneCollider>();
			DynamicBone_VRKanojo[] components = chaFemale.chaBody.objHeadBone.transform.FindChild("sakura_hair_bone").GetComponents<DynamicBone_VRKanojo>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].m_Colliders[0] = dynamicBoneCollider;
			}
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
		if (Singleton<ADV>.Instance.file.Equals(string.Empty))
		{
			Singleton<ADV>.Instance.assetbundle = loadScenarioAsset_;
			Singleton<ADV>.Instance.file = loadScenario_;
			Singleton<ADV>.Instance.fileNo = loadScenarioNo_;
		}
		if (commandController.LoadScenario(Singleton<ADV>.Instance.assetbundle, Singleton<ADV>.Instance.file + "_" + Singleton<ADV>.Instance.fileNo))
		{
			StartCoroutine("StartScenario");
		}
		else
		{
			Singleton<Scene>.Instance.LoadReserv("Title", true);
		}
		if (null != TimeLimitText_)
		{
			if (LocalizationManager.CurrentLanguage.Equals("Japanese"))
			{
				TimeLimitText_.text = "制限時間";
			}
			else
			{
				TimeLimitText_.text = "Time Limit";
			}
		}
	}

	private void OnDestroy()
	{
		if (Singleton<Voice>.IsInstance())
		{
			Singleton<Voice>.Instance.StopAll();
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
}
