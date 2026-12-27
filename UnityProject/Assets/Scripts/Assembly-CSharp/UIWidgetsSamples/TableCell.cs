using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UIWidgetsSamples
{
	public class TableCell : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IPointerUpHandler, IEventSystemHandler
	{
		public UnityEvent CellClicked = new UnityEvent();

		public void OnPointerClick(PointerEventData eventData)
		{
			CellClicked.Invoke();
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}
	}
}
