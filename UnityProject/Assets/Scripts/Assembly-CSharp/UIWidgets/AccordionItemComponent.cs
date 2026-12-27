using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/AccordionItemComponent")]
	public class AccordionItemComponent : MonoBehaviour, ISubmitHandler, IPointerClickHandler, IEventSystemHandler
	{
		public UnityEvent OnClick = new UnityEvent();

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left && GetComponent<Selectable>().IsInteractable())
			{
				OnClick.Invoke();
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			OnClick.Invoke();
		}
	}
}
