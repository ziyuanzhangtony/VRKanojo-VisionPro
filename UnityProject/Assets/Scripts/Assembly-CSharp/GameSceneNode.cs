using I2.Loc;
using SceneAssist;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameSceneNode : PointerAction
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
	private Localize Localize_;

	[SerializeField]
	private int hNo_;

	[SerializeField]
	private Image lockImage_;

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

	public bool LockImage
	{
		get
		{
			return (bool)lockImage_ && lockImage_.enabled;
		}
		set
		{
			if ((bool)lockImage_)
			{
				lockImage_.enabled = value;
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

	public Localize M_Localize
	{
		get
		{
			return Localize_;
		}
		set
		{
			if ((bool)Localize_)
			{
				Localize_ = value;
			}
		}
	}

	public int HNo_
	{
		get
		{
			return hNo_;
		}
		set
		{
			hNo_ = value;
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
