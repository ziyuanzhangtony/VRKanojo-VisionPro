using System.Collections;
using I2.Loc;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VRKanojo;

public class InteractiveRouteScene : VK_SceneBase
{
	[Header("---Init Position--------------")]
	[SerializeField]
	private Transform cameraInitPos;

	[SerializeField]
	private OVRRaycaster OVRRaycaster_;

	[SerializeField]
	private GameObject RouteCanvasObj_;

	[SerializeField]
	private GameObject RouteObj_;

	public void OnRoute()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			ObjectsDisabled();
		}
	}

	public void OnGoToTitle()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRInspector.instance.Hide();
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			ObjectsDisabled();
			StartCoroutine(ActivateButton("Title"));
		}
	}

	public void OnEnd()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRInspector.instance.Hide();
			OVRRaycaster_.enabled = false;
			CanvasDisabled();
			ObjectsDisabled();
			StartCoroutine(ActivateButton("Exit"));
		}
	}

	private void WaitFadeEnd()
	{
		StartCoroutine("WaitFadeEndCoroutine");
	}

	private IEnumerator WaitFadeEndCoroutine()
	{
		do
		{
			yield return null;
		}
		while (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading);
	}

	private void NextScene()
	{
		StartCoroutine("NextSceneCoroutine");
	}

	private IEnumerator NextSceneCoroutine()
	{
		while (true)
		{
			yield return null;
		}
	}

	private IEnumerator ActivateButton(string sceneName)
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

	private new void Start()
	{
		GlobalVRKanojo.fInteractiveGamePt = 0f;
		GlobalVRKanojo.isOmakeModePlay_ = true;
		base.Start();
		Singleton<Manager.Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
		Singleton<Manager.Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation);
		if (null != RouteObj_ && Singleton<Game>.IsInstance())
		{
			foreach (int key in Singleton<Game>.Instance.interactiveListDict_.Keys)
			{
				SetRouteNode(key);
			}
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_release", 0.5f);
		}
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.AddListener(() =>
			{
				OnGoToTitle();
			});
		}
		FadeIn(false);
	}

	private void SetRouteNode(int key)
	{
		string key2 = Singleton<Game>.Instance.interactiveListDict_[key].fileName + "_" + Singleton<Game>.Instance.interactiveListDict_[key].fileNo;
		bool flag = true;
		bool active = true;
		if (Singleton<Game>.Instance.interactiveListDict_[key].fileName.Equals("vk_interactive_00_001"))
		{
			if (!Singleton<Game>.Instance.storyPlayDict_.ContainsKey("vk_adv_00_001_02"))
			{
				flag = false;
			}
			if (!GlobalVRKanojo.isEnableSexMode)
			{
				active = false;
			}
		}
		else
		{
			if (!Singleton<Game>.Instance.interactivePlayDict_.ContainsKey(key2))
			{
				flag = false;
			}
			if (flag && Singleton<Game>.Instance.interactivePlayDict_[key2] == 0)
			{
				flag = false;
			}
		}
		GameObject gameObject = Object.Instantiate(RouteObj_);
		gameObject.transform.SetParent(RouteCanvasObj_.transform);
		gameObject.name = key.ToString();
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Button component2 = gameObject.GetComponent<Button>();
		RouteNode component3 = gameObject.GetComponent<RouteNode>();
		Localize component4 = component3.textOBJ.GetComponent<Localize>();
		component4.SetTerm((!flag) ? "? ? ?" : Singleton<Game>.Instance.interactiveListDict_[key].title);
		component.anchoredPosition = new Vector2(Singleton<Game>.Instance.interactiveListDict_[key].posX, Singleton<Game>.Instance.interactiveListDict_[key].posY);
		component.localPosition = new Vector3(component.localPosition.x, component.localPosition.y, 0f);
		component.localScale = new Vector3(1f, 3f, 1f);
		component2.onClick.AddListener(() =>
		{
			OnRoute();
		});
		component2.interactable = flag;
		component2.gameObject.SetActive(active);
	}

	private void OnDestroy()
	{
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
		}
		if (Singleton<Map>.IsInstance())
		{
			Singleton<Map>.Instance.ReleaseMap();
		}
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
			{
				OnGoToTitle();
			});
		}
	}
}
