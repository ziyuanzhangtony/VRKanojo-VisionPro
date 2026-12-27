using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Dialog")]
	public class Dialog : MonoBehaviour, ITemplatable
	{
		[SerializeField]
		private Button defaultButton;

		[SerializeField]
		private Text titleText;

		[SerializeField]
		private Text contentText;

		[SerializeField]
		private Image dialogIcon;

		private DialogInfoBase dialogInfo;

		private bool isTemplate = true;

		private static Templates<Dialog> templates;

		protected int? ModalKey;

		protected Stack<Button> buttonsCache = new Stack<Button>();

		protected Dictionary<string, Button> buttonsInUse = new Dictionary<string, Button>();

		protected Dictionary<string, UnityAction> buttonsActions = new Dictionary<string, UnityAction>();

		public Button DefaultButton
		{
			get
			{
				return defaultButton;
			}
			set
			{
				defaultButton = value;
			}
		}

		public Text TitleText
		{
			get
			{
				return titleText;
			}
			set
			{
				titleText = value;
			}
		}

		public Text ContentText
		{
			get
			{
				return contentText;
			}
			set
			{
				contentText = value;
			}
		}

		public Image Icon
		{
			get
			{
				return dialogIcon;
			}
			set
			{
				dialogIcon = value;
			}
		}

		public DialogInfoBase DialogInfo
		{
			get
			{
				if (dialogInfo == null)
				{
					dialogInfo = GetComponent<DialogInfoBase>();
				}
				return dialogInfo;
			}
		}

		public bool IsTemplate
		{
			get
			{
				return isTemplate;
			}
			set
			{
				isTemplate = value;
			}
		}

		public string TemplateName { get; set; }

		public static Templates<Dialog> Templates
		{
			get
			{
				if (templates == null)
				{
					templates = new Templates<Dialog>();
				}
				return templates;
			}
			set
			{
				templates = value;
			}
		}

		protected virtual void Awake()
		{
			if (IsTemplate)
			{
				base.gameObject.SetActive(false);
			}
		}

		protected virtual void OnDestroy()
		{
			DeactivateButtons();
			if (!IsTemplate)
			{
				templates = null;
			}
			else if (TemplateName != null)
			{
				Templates.Delete(TemplateName);
			}
		}

		public static Dialog Template(string template)
		{
			return Templates.Instance(template);
		}

		public Dialog Template()
		{
			if (TemplateName == null || !Templates.Exists(TemplateName))
			{
				if (!Templates.Exists(base.gameObject.name))
				{
					Templates.Add(base.gameObject.name, this);
				}
				else if (Templates.Get(base.gameObject.name) != this)
				{
					Templates.Add(base.gameObject.name, this);
				}
			}
			string text = base.gameObject.GetInstanceID().ToString();
			if (!Templates.Exists(text))
			{
				Templates.Add(text, this);
			}
			else if (Templates.Get(text) != this)
			{
				Templates.Add(text, this);
			}
			return Templates.Instance(text);
		}

		public virtual void Show(string title = null, string message = null, DialogActions buttons = null, string focusButton = null, Vector3? position = null, Sprite icon = null, bool modal = false, Sprite modalSprite = null, Color? modalColor = null, Canvas canvas = null)
		{
			if (!position.HasValue)
			{
				position = new Vector3(0f, 0f, 0f);
			}
			SetInfo(title, message, icon);
			Transform transform = ((!(canvas != null)) ? Utilites.FindTopmostCanvas(base.gameObject.transform) : canvas.transform);
			if (transform != null)
			{
				base.transform.SetParent(transform, false);
			}
			if (modal)
			{
				ModalKey = ModalHelper.Open(this, modalSprite, modalColor);
			}
			else
			{
				ModalKey = null;
			}
			base.transform.SetAsLastSibling();
			base.transform.localPosition = position.Value;
			base.gameObject.SetActive(true);
			CreateButtons(buttons, focusButton);
		}

		public virtual void SetInfo(string title = null, string message = null, Sprite icon = null)
		{
			if (DialogInfo != null)
			{
				DialogInfo.SetInfo(title, message, icon);
				return;
			}
			if (title != null && TitleText != null)
			{
				TitleText.text = title;
			}
			if (message != null && ContentText != null)
			{
				ContentText.text = message;
			}
			if (icon != null && Icon != null)
			{
				Icon.sprite = icon;
			}
		}

		public virtual void Hide()
		{
			int? modalKey = ModalKey;
			if (modalKey.HasValue)
			{
				int? modalKey2 = ModalKey;
				ModalHelper.Close(modalKey2.Value);
			}
			Return();
		}

		protected virtual void CreateButtons(DialogActions buttons, string focusButton)
		{
			defaultButton.gameObject.SetActive(false);
			if (buttons == null)
			{
				return;
			}
			buttons.ForEach((KeyValuePair<string, Func<bool>> x) =>
			{
				Button button = GetButton();
				UnityAction value = () =>
				{
					if (x.Value())
					{
						Hide();
					}
				};
				buttonsInUse.Add(x.Key, button);
				buttonsActions.Add(x.Key, value);
				button.gameObject.SetActive(true);
				button.transform.SetAsLastSibling();
				DialogButtonComponentBase componentInChildren = button.GetComponentInChildren<DialogButtonComponentBase>();
				if (componentInChildren != null)
				{
					componentInChildren.SetButtonName(x.Key);
				}
				else
				{
					Text componentInChildren2 = button.GetComponentInChildren<Text>();
					if (componentInChildren2 != null)
					{
						componentInChildren2.text = x.Key;
					}
				}
				button.onClick.AddListener(buttonsActions[x.Key]);
				if (x.Key == focusButton)
				{
					button.Select();
				}
			});
		}

		protected virtual Button GetButton()
		{
			if (buttonsCache.Count > 0)
			{
				return buttonsCache.Pop();
			}
			Button button = UnityEngine.Object.Instantiate(DefaultButton);
			button.transform.SetParent(DefaultButton.transform.parent, false);
			return button;
		}

		protected virtual void Return()
		{
			Templates.ToCache(this);
			DeactivateButtons();
			ResetParametres();
		}

		protected virtual void DeactivateButtons()
		{
			buttonsInUse.ForEach(DeactivateButton);
			buttonsInUse.Clear();
			buttonsActions.Clear();
		}

		protected virtual void DeactivateButton(KeyValuePair<string, Button> button)
		{
			button.Value.gameObject.SetActive(false);
			button.Value.onClick.RemoveListener(buttonsActions[button.Key]);
			buttonsCache.Push(button.Value);
		}

		protected virtual void ResetParametres()
		{
			Dialog dialog = Templates.Get(TemplateName);
			string title = ((!(dialog.TitleText != null)) ? string.Empty : dialog.TitleText.text);
			string message = ((!(dialog.ContentText != null)) ? string.Empty : dialog.ContentText.text);
			Sprite icon = ((!(dialog.Icon != null)) ? null : dialog.Icon.sprite);
			SetInfo(title, message, icon);
		}

		public static bool Close()
		{
			return true;
		}
	}
}
