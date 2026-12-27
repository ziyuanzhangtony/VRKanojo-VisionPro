using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VRKanojo;

public class TitleScene : VK_SceneBase
{
	[SerializeField]
	[Header("---Game Version--------------")]
	private int gameVersion;

	[SerializeField]
	[Header("---Init Position--------------")]
	private Transform cameraInitPos;

	[Header("---for OVRRaycaster--------------")]
	[SerializeField]
	private OVRRaycaster OVRRaycaster_;

	[Header("---for Lesson--------------")]
	[SerializeField]
	private Button LessonButton_;

	[Header("---for BathRoom--------------")]
	[SerializeField]
	private Button BathButton_;

	[SerializeField]
	[Header("---for TitleCanvas--------------")]
	private Canvas TitleLogoCanvas_;

	[Header("---for DressRoom--------------")]
	[SerializeField]
	private Button DressRoom_;

	[SerializeField]
	[Header("---for PhotoRoom--------------")]
	private Button PhotoRoom_;

	[SerializeField]
	private Text VersionText_;

	private bool startCommand;

	public void OnStartMain()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			Singleton<ADV>.Instance.assetbundle = "command/00.unity3d";
			Singleton<ADV>.Instance.file = "vk_adv_00_000";
			Singleton<ADV>.Instance.fileNo = "100";
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			Singleton<Game>.Instance.isStartMainFlag = true;
			StartCoroutine(ActivateButton("VK_Adv"));
		}
	}

	public void OnRoute()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("Route"));
		}
	}

	public void OnInteractive()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("InteractiveRoute"));
		}
	}

	public void OnDressBox()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("DressRoom"));
		}
	}

	public void OnPhotoRoom()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("PhotoRoom"));
		}
	}

	public void OnBathRoom()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			if (Singleton<Game>.Instance.storyPlayDict_.ContainsKey("vk_adv_00_001_00"))
			{
				Singleton<ADV>.Instance.assetbundle = "command/01.unity3d";
				Singleton<ADV>.Instance.file = "vk_adv_00_001";
				Singleton<ADV>.Instance.fileNo = "00";
				StartCoroutine(ActivateButton("VK_Adv_Bathroom"));
			}
			else
			{
				StartCoroutine(ActivateButton("BathRoom"));
			}
		}
	}

	public void OnTrueLesson()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			GlobalVRKanojo.SelectedPageNow_ = 0;
			StartCoroutine(ActivateButton("TrueLesson"));
		}
	}

	public void OnConfig()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading && null != OVRInspector.instance)
		{
			if (OVRInspector.instance.IsMenuActive())
			{
				OVRInspector.instance.Hide();
			}
			else
			{
				OVRInspector.instance.Show(0f);
			}
		}
	}

	public void OnMainTutorial()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			startCommand = true;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("MainTutorial"));
		}
	}

	public void OnEnd()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			StartCoroutine(ActivateButton("Exit"));
		}
	}

	private IEnumerator ActivateButton(string sceneName)
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
			SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
		}
	}

	private new void Start()
	{
		GlobalVRKanojo.iSelectedMap_ = -1;
		GlobalVRKanojo.fInteractiveGamePt = 0f;
		GlobalVRKanojo.isOmakeModePlay_ = false;
		base.Start();
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			if (!startCommand)
			{
				if (Singleton<Game>.Instance.isFirst)
				{
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.BGM, "sound/data/bgm.unity3d", "01_title", 0.5f);
				}
				else
				{
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.BGM, "sound/data/bgm.unity3d", "mainbgm", 0.5f);
				}
			}
		}
		if (Singleton<Manager.Scene>.IsInstance())
		{
			if (null != Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_)
			{
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = false;
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.Play("off");
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.Play("off");
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_.Play("off");
			}
			if (null != TitleLogoCanvas_)
			{
				TitleLogoCanvas_.worldCamera = Singleton<Manager.Scene>.Instance.MainCamera_;
			}
			Singleton<Manager.Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
			Singleton<Manager.Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation);
			if (null != Singleton<Manager.Scene>.Instance.ConfigEffector_)
			{
				Singleton<Manager.Scene>.Instance.ConfigEffector_.EffectAllReset();
				Singleton<Manager.Scene>.Instance.ConfigEffector_.Set_Quality();
			}
		}
		TitleCommandInit();
		if (gameVersion > 0)
		{
			GlobalVRKanojo.GameVersion_ = gameVersion;
		}
		VersionText_.text = "Version: " + ((float)GlobalVRKanojo.GameVersion_ * 0.01f).ToString("0.00");
		if (Singleton<Game>.Instance.isFan)
		{
			Debug.Log("私は扇風機");
		}
		FadeIn(true);
	}

	private void TitleCommandInit()
	{
		if (Singleton<Game>.IsInstance())
		{
			if ((bool)BathButton_)
			{
				BathButton_.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
				BathButton_.interactable = Singleton<Game>.Instance.isEnding;
			}
			if ((bool)LessonButton_)
			{
				LessonButton_.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
				LessonButton_.interactable = Singleton<Game>.Instance.isEnding;
			}
			if ((bool)DressRoom_)
			{
				DressRoom_.interactable = Singleton<Game>.Instance.isEnding;
			}
			if ((bool)PhotoRoom_)
			{
				PhotoRoom_.interactable = Singleton<Game>.Instance.isEnding;
			}
		}
	}

	public void LessonSetActive()
	{
		if ((bool)LessonButton_)
		{
			LessonButton_.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
		}
	}

	private new void CanvasDisabled()
	{
		if (disableCanvas != null)
		{
			for (int i = 0; i < disableCanvas.Length; i++)
			{
				disableCanvas[i].enabled = false;
			}
		}
		if (disableObjs != null)
		{
			for (int j = 0; j < disableObjs.Length; j++)
			{
				disableObjs[j].SetActive(false);
			}
		}
	}

	private void OnDestroy()
	{
		if (Singleton<Map>.IsInstance())
		{
			Singleton<Map>.Instance.ReleaseMap();
		}
	}
}
