using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ScrollRectPage")]
	public class ScrollRectPage : MonoBehaviour, ISubmitHandler, IPointerDownHandler, IPointerClickHandler, IPointerUpHandler, IEventSystemHandler
	{
		[HideInInspector]
		public int Page;

		[SerializeField]
		public ScrollRectPageSelect OnPageSelect = new ScrollRectPageSelect();

		public virtual void SetPage(int page)
		{
			Page = page;
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			OnPageSelect.Invoke(Page);
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
			OnPageSelect.Invoke(Page);
		}
	}
}
