using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	public class SelectUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
	{
		[SerializeField]
		private bool isSelect;

		public bool IsSelect
		{
			get
			{
				return isSelect;
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			isSelect = true;
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			isSelect = false;
		}

		protected virtual void OnDisable()
		{
			isSelect = false;
		}
	}
}
