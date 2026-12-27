using System.Collections;
using Manager;
using SceneAssist;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RouteNode : PointerAction
{
	private enum ClickSound
	{
		NoSound = 0,
		OK = 1,
		Cancel = 2
	}

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image imageCover;

	[SerializeField]
	private Image imageSelect;

	[SerializeField]
	private Text content;

	[SerializeField]
	[Tooltip("クリックされた時にかぶせを解除する")]
	private bool isAddCoverDisabled;

	[SerializeField]
	private ClickSound clickSound;

	public bool interactable
	{
		get
		{
			return (bool)button && button.interactable;
		}
		set
		{
			if ((bool)button)
			{
				button.interactable = value;
			}
			if (!value && (bool)imageCover)
			{
				imageCover.enabled = false;
			}
		}
	}

	public bool select
	{
		get
		{
			return (bool)imageSelect && imageSelect.enabled;
		}
		set
		{
			if ((bool)imageSelect)
			{
				imageSelect.enabled = value;
			}
		}
	}

	public Sprite selectSprite
	{
		set
		{
			if ((bool)imageSelect)
			{
				imageSelect.sprite = value;
			}
		}
	}

	public string text
	{
		get
		{
			return (!content) ? string.Empty : content.text;
		}
		set
		{
			if ((bool)content)
			{
				content.text = value;
			}
		}
	}

	public GameObject textOBJ
	{
		get
		{
			return content.gameObject;
		}
	}

	private void SetCoverEnabled(bool _enabled)
	{
		if ((!button || button.interactable) && (bool)imageCover)
		{
			imageCover.enabled = _enabled;
		}
	}

	private void PlaySelectSE()
	{
		if (!button || button.interactable)
		{
			Assist.PlaySelectSE();
		}
	}

	public void AddActionToButton(UnityAction _action)
	{
		if ((bool)button)
		{
			button.onClick.AddListener(_action);
		}
	}

	public void AddCoverDisabled()
	{
		if (!button)
		{
			return;
		}
		button.onClick.AddListener(() =>
		{
			if ((bool)imageCover)
			{
				imageCover.enabled = false;
			}
		});
	}

	public void Destroy()
	{
		Object.Destroy(base.gameObject);
	}

	public void SetActive(bool _value)
	{
		base.gameObject.SetActive(_value);
	}

	public void OnRoute()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			int key = int.Parse(base.gameObject.name);
			Singleton<ADV>.Instance.assetbundle = Singleton<Game>.Instance.storyListDict_[key].assetPath;
			Singleton<ADV>.Instance.file = Singleton<Game>.Instance.storyListDict_[key].fileName;
			Singleton<ADV>.Instance.fileNo = Singleton<Game>.Instance.storyListDict_[key].fileNo;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("VK_Adv"));
		}
	}

	public void OnInteractiveRoute()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			int key = int.Parse(base.gameObject.name);
			Singleton<ADV>.Instance.interactiveAssetbundle = Singleton<Game>.Instance.interactiveListDict_[key].assetPath;
			Singleton<ADV>.Instance.interactiveFile = Singleton<Game>.Instance.interactiveListDict_[key].fileName;
			Singleton<ADV>.Instance.interactiveFileNo = Singleton<Game>.Instance.interactiveListDict_[key].fileNo;
			Singleton<ADV>.Instance.nextFile = string.Empty;
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("Interactive"));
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

	private void Awake()
	{
		listEnterAction.Add(() =>
		{
			SetCoverEnabled(true);
		});
		listEnterAction.Add(PlaySelectSE);
		listExitAction.Add(() =>
		{
			SetCoverEnabled(false);
		});
		if (isAddCoverDisabled)
		{
			AddCoverDisabled();
		}
		switch (clickSound)
		{
		case ClickSound.OK:
			AddActionToButton(() =>
			{
				Assist.PlayDecisionSE();
			});
			break;
		case ClickSound.Cancel:
			AddActionToButton(() =>
			{
				Assist.PlayCancelSE();
			});
			break;
		}
	}
}
