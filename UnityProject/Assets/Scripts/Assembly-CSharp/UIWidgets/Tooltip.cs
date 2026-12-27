using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("UI/UIWidgets/Tooltip")]
	public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IEventSystemHandler, IDeselectHandler
	{
		[SerializeField]
		private GameObject tooltipObject;

		[SerializeField]
		public float ShowDelay = 0.3f;

		private Vector2 anchoredPosition;

		private Transform canvasTransform;

		private Transform tooltipObjectParent;

		private IEnumerator currentCorutine;

		public GameObject TooltipObject
		{
			get
			{
				return tooltipObject;
			}
			set
			{
				tooltipObject = value;
				if (tooltipObject != null)
				{
					tooltipObjectParent = tooltipObject.transform.parent;
				}
			}
		}

		private void Start()
		{
			TooltipObject = tooltipObject;
			if (TooltipObject != null)
			{
				canvasTransform = Utilites.FindTopmostCanvas(tooltipObjectParent);
				TooltipObject.SetActive(false);
			}
		}

		private IEnumerator ShowCorutine()
		{
			yield return new WaitForSeconds(ShowDelay);
			if (canvasTransform != null)
			{
				anchoredPosition = (TooltipObject.transform as RectTransform).anchoredPosition;
				tooltipObjectParent = tooltipObject.transform.parent;
				TooltipObject.transform.SetParent(canvasTransform);
			}
			TooltipObject.SetActive(true);
		}

		public void Show()
		{
			if (!(TooltipObject == null))
			{
				currentCorutine = ShowCorutine();
				StartCoroutine(currentCorutine);
			}
		}

		private IEnumerator HideCoroutine()
		{
			if (currentCorutine != null)
			{
				StopCoroutine(currentCorutine);
			}
			if (TooltipObject != null)
			{
				TooltipObject.SetActive(false);
				yield return null;
				if (canvasTransform != null)
				{
					TooltipObject.transform.SetParent(tooltipObjectParent);
					(TooltipObject.transform as RectTransform).anchoredPosition = anchoredPosition;
				}
			}
		}

		public void Hide()
		{
			StartCoroutine(HideCoroutine());
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			Show();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			Hide();
		}

		public void OnSelect(BaseEventData eventData)
		{
			Show();
		}

		public void OnDeselect(BaseEventData eventData)
		{
			Hide();
		}
	}
}
