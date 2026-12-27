using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

public class AibuScene3rd : VK_SceneBase
{
	private CharFemale chaFemale;

	private CharMale chaMale;

	[SerializeField]
	private Transform cameraInitPos;

	[SerializeField]
	private Transform femaleInitPos;

	[SerializeField]
	private Caress3rd caress3rd;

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
			if (null != chaFemale.chaBody.DrawTargetObject_ && !chaFemale.chaBody.DrawTargetObject_.enabled)
			{
				chaFemale.chaBody.DrawTargetObject_.enabled = true;
			}
			Manager.Config.EtcData.ALLClothChange(chaFemale);
			Manager.Config.EtcData.ALLAccessoryChange(chaFemale);
			chaFemale.SetHeadLookController();
			chaFemale.SetClothSimulator(true);
		}
		GlobalVRKanojo.IsThirdPerson_ = true;
		chaMale = Singleton<Character>.Instance.GetMale(0);
		if (chaMale == null)
		{
			chaMale = Singleton<Character>.Instance.CreateMale(Singleton<Manager.Scene>.Instance.commonSpace, 0);
			chaMale.Load();
		}
		if (null != chaMale)
		{
			chaMale.transform.localPosition = Vector3.zero;
			chaMale.transform.localRotation = Quaternion.identity;
			chaMale.SetPosition(femaleInitPos.position);
			chaMale.SetRotation(femaleInitPos.rotation.eulerAngles);
			chaMale.animBody.applyRootMotion = false;
			chaMale.animBody.transform.localPosition = Vector3.zero;
			if (null != chaMale.chaBody.DrawTargetObject_ && !chaMale.chaBody.DrawTargetObject_.enabled)
			{
				chaMale.chaBody.DrawTargetObject_.enabled = true;
			}
		}
		caress3rd.Setup(this, chaFemale, chaMale);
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
			Singleton<Character>.Instance.DeleteMaleAll();
		}
		GlobalVRKanojo.IsThirdPerson_ = false;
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
