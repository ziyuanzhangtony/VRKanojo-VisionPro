using System;
using UnityEngine;

namespace UIWidgets
{
	public abstract class Picker<TValue, TPicker> : MonoBehaviour, ITemplatable where TPicker : Picker<TValue, TPicker>
	{
		private bool isTemplate = true;

		private static Templates<TPicker> templates;

		protected int? ModalKey;

		protected Action<TValue> OnSelect;

		protected Action OnCancel;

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

		public static Templates<TPicker> Templates
		{
			get
			{
				if (templates == null)
				{
					templates = new Templates<TPicker>();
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
			if (!IsTemplate)
			{
				templates = null;
			}
			else if (TemplateName != null)
			{
				Templates.Delete(TemplateName);
			}
		}

		public virtual TPicker Template()
		{
			if (TemplateName == null || !Templates.Exists(TemplateName))
			{
				if (!Templates.Exists(base.gameObject.name))
				{
					Templates.Add(base.gameObject.name, this as TPicker);
				}
				else if (Templates.Get(base.gameObject.name) != this)
				{
					Templates.Add(base.gameObject.name, this as TPicker);
				}
			}
			string text = base.gameObject.GetInstanceID().ToString();
			if (!Templates.Exists(text))
			{
				Templates.Add(text, this as TPicker);
			}
			else if (Templates.Get(text) != this)
			{
				Templates.Add(text, this as TPicker);
			}
			return Templates.Instance(text);
		}

		public virtual void Show(TValue defaultValue, Action<TValue> onSelect, Action onCancel = null, Sprite modalSprite = null, Color? modalColor = null, Canvas canvas = null)
		{
			OnSelect = onSelect;
			OnCancel = onCancel;
			Transform transform = ((!(canvas != null)) ? Utilites.FindTopmostCanvas(base.gameObject.transform) : canvas.transform);
			if (transform != null)
			{
				base.transform.SetParent(transform, false);
			}
			if (!modalColor.HasValue)
			{
				modalColor = new Color(0f, 0f, 0f, 0.8f);
			}
			ModalKey = ModalHelper.Open(this, modalSprite, modalColor, Close);
			base.transform.SetAsLastSibling();
			base.gameObject.SetActive(true);
			BeforeOpen(defaultValue);
		}

		public virtual void Selected(TValue value)
		{
			OnSelect(value);
			Close();
		}

		public virtual void Cancel()
		{
			if (OnCancel != null)
			{
				OnCancel();
			}
			Close();
		}

		public abstract void BeforeOpen(TValue defaultValue);

		public abstract void BeforeClose();

		protected virtual void Close()
		{
			BeforeClose();
			int? modalKey = ModalKey;
			if (modalKey.HasValue)
			{
				int? modalKey2 = ModalKey;
				ModalHelper.Close(modalKey2.Value);
			}
			Return();
		}

		protected virtual void Return()
		{
			Templates.ToCache(this as TPicker);
		}
	}
}
