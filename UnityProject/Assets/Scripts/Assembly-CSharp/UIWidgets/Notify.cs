using System;
using System.Collections;
using System.Collections.Generic;
using EasyLayout;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Notify")]
	public class Notify : MonoBehaviour, ITemplatable
	{
		[SerializeField]
		private Button hideButton;

		[SerializeField]
		private Text text;

		[SerializeField]
		private float HideDelay = 10f;

		[SerializeField]
		private bool unscaledTime;

		private bool isTemplate = true;

		private static Templates<Notify> templates;

		public Func<Notify, IEnumerator> ShowAnimation;

		public Func<Notify, IEnumerator> HideAnimation;

		private Func<Notify, IEnumerator> oldShowAnimation;

		private Func<Notify, IEnumerator> oldHideAnimation;

		private IEnumerator showCorutine;

		private IEnumerator hideCorutine;

		public bool SlideUpOnHide = true;

		private NotifyInfoBase notifyInfo;

		public float SequenceDelay;

		private static NotifySequenceManager notifyManager;

		private Action OnHideCallback;

		private static Stack<RectTransform> slides = new Stack<RectTransform>();

		public Button HideButton
		{
			get
			{
				return hideButton;
			}
			set
			{
				if (hideButton != null)
				{
					hideButton.onClick.RemoveListener(Hide);
				}
				hideButton = value;
				if (hideButton != null)
				{
					hideButton.onClick.AddListener(Hide);
				}
			}
		}

		public Text Text
		{
			get
			{
				return text;
			}
			set
			{
				text = value;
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

		public static Templates<Notify> Templates
		{
			get
			{
				if (templates == null)
				{
					templates = new Templates<Notify>(AddCloseCallback);
				}
				return templates;
			}
			set
			{
				templates = value;
			}
		}

		public NotifyInfoBase NotifyInfo
		{
			get
			{
				if (notifyInfo == null)
				{
					notifyInfo = GetComponent<NotifyInfoBase>();
				}
				return notifyInfo;
			}
		}

		public static NotifySequenceManager NotifyManager
		{
			get
			{
				if (notifyManager == null)
				{
					GameObject gameObject = new GameObject("NotifySequenceManager");
					notifyManager = gameObject.AddComponent<NotifySequenceManager>();
				}
				return notifyManager;
			}
		}

		private void Awake()
		{
			if (IsTemplate)
			{
				base.gameObject.SetActive(false);
			}
		}

		private static void FindTemplates()
		{
			Templates.FindTemplates();
		}

		private void OnDestroy()
		{
			HideButton = null;
			if (!IsTemplate)
			{
				templates = null;
			}
			else if (TemplateName != null)
			{
				DeleteTemplate(TemplateName);
			}
		}

		public static void ClearCache()
		{
			Templates.ClearCache();
		}

		public static void ClearCache(string templateName)
		{
			Templates.ClearCache(templateName);
		}

		public static Notify GetTemplate(string template)
		{
			return Templates.Get(template);
		}

		public static void DeleteTemplate(string template)
		{
			Templates.Delete(template);
		}

		public static void AddTemplate(string template, Notify notifyTemplate, bool replace = true)
		{
			Templates.Add(template, notifyTemplate, replace);
		}

		public static Notify Template(string template)
		{
			return Templates.Instance(template);
		}

		public Notify Template()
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

		private static void AddCloseCallback(Notify notify)
		{
			if (!(notify.hideButton == null))
			{
				notify.hideButton.onClick.AddListener(notify.Hide);
			}
		}

		public void Show(string message = null, float? customHideDelay = null, Transform container = null, Func<Notify, IEnumerator> showAnimation = null, Func<Notify, IEnumerator> hideAnimation = null, bool? slideUpOnHide = null, NotifySequence sequenceType = NotifySequence.None, float sequenceDelay = 0.3f, bool clearSequence = false, bool? newUnscaledTime = null)
		{
			if (clearSequence)
			{
				NotifyManager.Clear();
			}
			SequenceDelay = sequenceDelay;
			oldShowAnimation = ShowAnimation;
			oldHideAnimation = HideAnimation;
			SetMessage(message);
			if (container != null)
			{
				base.transform.SetParent(container, false);
			}
			if (newUnscaledTime.HasValue)
			{
				unscaledTime = newUnscaledTime.Value;
			}
			if (customHideDelay.HasValue)
			{
				HideDelay = customHideDelay.Value;
			}
			if (slideUpOnHide.HasValue)
			{
				SlideUpOnHide = slideUpOnHide.Value;
			}
			if (showAnimation != null)
			{
				ShowAnimation = showAnimation;
			}
			if (hideAnimation != null)
			{
				HideAnimation = hideAnimation;
			}
			if (sequenceType != NotifySequence.None)
			{
				NotifyManager.Add(this, sequenceType);
			}
			else
			{
				Display();
			}
		}

		public virtual void SetMessage(string message)
		{
			if (NotifyInfo != null)
			{
				NotifyInfo.SetInfo(message);
			}
			else if (message != null && Text != null)
			{
				Text.text = message;
			}
		}

		public void Display(Action onHideCallback = null)
		{
			base.transform.SetAsLastSibling();
			base.gameObject.SetActive(true);
			OnHideCallback = onHideCallback;
			if (ShowAnimation != null)
			{
				showCorutine = ShowAnimation(this);
				StartCoroutine(showCorutine);
			}
			else
			{
				showCorutine = null;
			}
			if (HideDelay > 0f)
			{
				hideCorutine = HideCorutine();
				StartCoroutine(hideCorutine);
			}
			else
			{
				hideCorutine = null;
			}
		}

		private IEnumerator HideCorutine()
		{
			yield return new WaitForSeconds(HideDelay);
			if (HideAnimation != null)
			{
				yield return StartCoroutine(HideAnimation(this));
			}
			Hide();
		}

		public void Hide()
		{
			if (SlideUpOnHide)
			{
				SlideUp();
			}
			if (OnHideCallback != null)
			{
				OnHideCallback();
			}
			Return();
		}

		public void Return()
		{
			Templates.ToCache(this);
			ShowAnimation = oldShowAnimation;
			HideAnimation = oldHideAnimation;
			SetMessage(Templates.Get(TemplateName).text.text);
		}

		private RectTransform GetSlide()
		{
			RectTransform rectTransform;
			if (slides.Count == 0)
			{
				GameObject gameObject = new GameObject("SlideUp");
				gameObject.SetActive(false);
				rectTransform = gameObject.AddComponent<RectTransform>();
				gameObject.AddComponent<SlideUp>();
				Image image = gameObject.AddComponent<Image>();
				image.color = Color.clear;
			}
			else
			{
				do
				{
					rectTransform = ((slides.Count <= 0) ? GetSlide() : slides.Pop());
				}
				while (rectTransform == null);
			}
			return rectTransform;
		}

		private void SlideUp()
		{
			RectTransform slide = GetSlide();
			SlideUp component = slide.GetComponent<SlideUp>();
			component.UnscaledTime = unscaledTime;
			RectTransform rectTransform = base.transform as RectTransform;
			slide.localRotation = rectTransform.localRotation;
			slide.localPosition = rectTransform.localPosition;
			slide.localScale = rectTransform.localScale;
			slide.anchorMin = rectTransform.anchorMin;
			slide.anchorMax = rectTransform.anchorMax;
			slide.anchoredPosition = rectTransform.anchoredPosition;
			slide.anchoredPosition3D = rectTransform.anchoredPosition3D;
			slide.sizeDelta = rectTransform.sizeDelta;
			slide.pivot = rectTransform.pivot;
			slide.transform.SetParent(base.transform.parent, false);
			slide.transform.SetSiblingIndex(base.transform.GetSiblingIndex());
			slide.gameObject.SetActive(true);
			component.Run();
		}

		public static void FreeSlide(RectTransform slide)
		{
			slides.Push(slide);
		}

		public static IEnumerator AnimationRotate(Notify notify)
		{
			RectTransform rect = notify.transform as RectTransform;
			Vector3 start_rotarion = rect.localRotation.eulerAngles;
			float length = 0.5f;
			float end_time = Time.time + length;
			while (Time.time <= end_time)
			{
				float rotation_x = Mathf.Lerp(0f, 90f, 1f - (end_time - Time.time) / length);
				rect.localRotation = Quaternion.Euler(rotation_x, start_rotarion.y, start_rotarion.z);
				yield return null;
			}
			rect.localRotation = Quaternion.Euler(start_rotarion);
		}

		public static IEnumerator AnimationRotateUnscaledTime(Notify notify)
		{
			RectTransform rect = notify.transform as RectTransform;
			Vector3 start_rotarion = rect.localRotation.eulerAngles;
			float length = 0.5f;
			float end_time = Time.unscaledTime + length;
			while (Time.unscaledTime <= end_time)
			{
				float rotation_x = Mathf.Lerp(0f, 90f, 1f - (end_time - Time.unscaledTime) / length);
				rect.localRotation = Quaternion.Euler(rotation_x, start_rotarion.y, start_rotarion.z);
				yield return null;
			}
			rect.localRotation = Quaternion.Euler(start_rotarion);
		}

		public static IEnumerator AnimationCollapse(Notify notify)
		{
			RectTransform rect = notify.transform as RectTransform;
			global::EasyLayout.EasyLayout layout = notify.GetComponentInParent<global::EasyLayout.EasyLayout>();
			float max_height = rect.rect.height;
			float speed = 200f;
			float time = max_height / speed;
			float end_time = Time.time + time;
			while (Time.time <= end_time)
			{
				float height = Mathf.Lerp(max_height, 0f, 1f - (end_time - Time.time) / time);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
				if (layout != null)
				{
					layout.UpdateLayout();
				}
				yield return null;
			}
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, max_height);
		}

		public static IEnumerator AnimationCollapseUnscaledTime(Notify notify)
		{
			RectTransform rect = notify.transform as RectTransform;
			global::EasyLayout.EasyLayout layout = notify.GetComponentInParent<global::EasyLayout.EasyLayout>();
			float max_height = rect.rect.height;
			float speed = 200f;
			float time = max_height / speed;
			float end_time = Time.unscaledTime + time;
			while (Time.unscaledTime <= end_time)
			{
				float height = Mathf.Lerp(max_height, 0f, 1f - (end_time - Time.unscaledTime) / time);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
				if (layout != null)
				{
					layout.UpdateLayout();
				}
				yield return null;
			}
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, max_height);
		}
	}
}
