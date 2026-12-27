using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

public class AibuScene : VK_SceneBase
{
	private CharFemale chaFemale;

	[SerializeField]
	private Transform cameraInitPos;

	[SerializeField]
	private Transform femaleInitPos;

	[SerializeField]
	private TouchShakeSetup touchShake;

	[SerializeField]
	private Caress1st caress1st;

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
			touchShake.Setup(chaFemale);
			caress1st.Setup(this, chaFemale);
		}
		if (null != Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_)
		{
			Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = true;
		}
		FadeIn(false);
	}

	private void Update()
	{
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
