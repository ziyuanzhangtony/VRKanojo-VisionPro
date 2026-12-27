using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	public class ButtonPlaySE : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IPointerUpHandler, IEventSystemHandler
	{
		public enum Type
		{
			Click = 0,
			Down = 1,
			Up = 2
		}

		public enum SE
		{
			ok_s = 0,
			ok_l = 1,
			cancel = 2,
			sel = 3,
			ok_s2 = 4,
			window_o = 5,
			save = 6,
			photo = 7
		}

		public Type _Type;

		public SE _SE;

		private void PlaySE()
		{
			switch (_SE)
			{
			case SE.ok_s:
				break;
			case SE.ok_l:
				break;
			case SE.cancel:
				break;
			case SE.sel:
				break;
			case SE.ok_s2:
				break;
			case SE.window_o:
				break;
			case SE.save:
				break;
			case SE.photo:
				break;
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (_Type == Type.Click)
			{
				PlaySE();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (_Type == Type.Down)
			{
				PlaySE();
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (_Type == Type.Up)
			{
				PlaySE();
			}
		}
	}
}
