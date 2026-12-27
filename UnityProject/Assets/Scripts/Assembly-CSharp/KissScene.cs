using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

public class KissScene : VK_SceneBase
{
	private CharFemale chaFemale;

	[SerializeField]
	private Transform cameraInitPos;

	[SerializeField]
	private Transform femaleInitPos;

	[SerializeField]
	private KissTest kiss;

	[SerializeField]
	private TouchShakeSetup touchShake;

	private new void Start()
	{
		base.Start();
		if ((bool)Singleton<Manager.Scene>.Instance)
		{
			Singleton<Manager.Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
			Singleton<Manager.Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation.eulerAngles);
		}
		GlobalVRKanojo.IsFemalePrefabMocapData_ = false;
		chaFemale = Singleton<Character>.Instance.GetFemale(0);
		if (chaFemale == null)
		{
			chaFemale = Singleton<Character>.Instance.CreateFemale(Singleton<Manager.Scene>.Instance.commonSpace, 0);
			chaFemale.Load();
		}
		if (null != chaFemale)
		{
			chaFemale.transform.localPosition = Vector3.zero;
			chaFemale.transform.localRotation = Quaternion.identity;
			chaFemale.SetPosition(femaleInitPos.position);
			chaFemale.SetRotation(femaleInitPos.rotation.eulerAngles);
			chaFemale.animBody.applyRootMotion = false;
			chaFemale.animBody.transform.localPosition = Vector3.zero;
			chaFemale.ChangeLookNeckTarget(1, Singleton<Manager.Scene>.Instance.MainCamera_.transform);
			Manager.Config.EtcData.ALLClothChange(chaFemale);
			Manager.Config.EtcData.ALLAccessoryChange(chaFemale);
			chaFemale.SetHeadLookController();
			chaFemale.SetClothSimulator(true);
			if (null != chaFemale.chaBody.DrawTargetObject_ && !chaFemale.chaBody.DrawTargetObject_.enabled)
			{
				chaFemale.chaBody.DrawTargetObject_.enabled = true;
			}
			if (GlobalVRKanojo.FromMainScenario_)
			{
				GlobalVRKanojo.FromMainScenario_ = false;
				if (GlobalVRKanojo.isEnableSexMode)
				{
					chaFemale.femaleClothes.SetClothesState(0, 2);
					chaFemale.femaleClothes.SetClothesState(1, 2);
					chaFemale.femaleClothes.SetAccessoryStateAll(false);
				}
			}
		}
		kiss.Setup(this, chaFemale);
		touchShake.Setup(chaFemale);
		if (null != Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_)
		{
			Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = true;
		}
		FadeIn(false);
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
		Singleton<Map>.Instance.ReleaseMap();
		if (Singleton<Character>.IsInstance())
		{
			Singleton<Character>.Instance.DeleteFemaleAll();
		}
	}

	private void OnGoToTitle()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/systemse.unity3d", "MenuLoad", 0f, base.transform);
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(SceneChanger("Title"));
		}
	}

	public void ChangeScene(string sceneName)
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(SceneChanger(sceneName));
		}
	}

	private IEnumerator SceneChanger(string sceneName)
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
			if (Singleton<Map>.IsInstance())
			{
				Singleton<Map>.Instance.ReleaseMap();
			}
			SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
		}
	}
}
