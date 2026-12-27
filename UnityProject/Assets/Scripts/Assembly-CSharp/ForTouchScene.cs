using System.Collections;
using ADVSystem;
using I2.Loc;
using Manager;
using RootMotion.FinalIK;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class ForTouchScene : VK_SceneBase
{
	[SerializeField]
	private string loadScenarioAsset_ = "command/00.unity3d";

	[SerializeField]
	private string loadScenario_ = "release_00";

	[SerializeField]
	private Text TimeLimitText_;

	[SerializeField]
	private Progressbar BenchMarkProgressbar_;

	[SerializeField]
	private float totalFrame_;

	private CharFemale chaFemale;

	public CommandController commandController;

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
		}
		if (commandController.LoadScenario(Singleton<ADV>.Instance.assetbundle, Singleton<ADV>.Instance.file))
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
				TimeLimitText_.text = "バッテリー残量";
			}
			else
			{
				TimeLimitText_.text = "Battery Level";
			}
		}
		if ((bool)BenchMarkProgressbar_)
		{
			BenchMarkProgressbar_.Value = 100;
		}
	}

	private void Update()
	{
		int eventCase = Singleton<CommandController>.Instance.VRMassageController_.GetEventCase();
		if (eventCase == 3 && null != BenchMarkProgressbar_)
		{
			BenchMarkProgressbar_.Value = 100 - (int)(totalFrame_ / 60f * 100f);
			totalFrame_ += Time.deltaTime;
			if (BenchMarkProgressbar_.Value < 0)
			{
				BenchMarkProgressbar_.Value = 0;
				Singleton<CommandController>.Instance.VRMassageController_.SetEventCase(4);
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
