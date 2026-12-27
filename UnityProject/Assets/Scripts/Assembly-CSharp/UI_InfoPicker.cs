using UnityEngine;
using UnityEngine.EventSystems;

public class UI_InfoPicker : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IEndDragHandler, IBeginDragHandler, IEventSystemHandler
{
	public Vector2 imagePos = Vector2.zero;

	public Vector2 imageRate = Vector2.zero;

	public RectTransform rtCanvas;

	public bool isOn { get; private set; }

	private void Start()
	{
		SearchCanvas();
	}

	private void SearchCanvas()
	{
		GameObject gameObject = base.gameObject;
		while (true)
		{
			Canvas component = gameObject.GetComponent<Canvas>();
			if ((bool)component)
			{
				rtCanvas = gameObject.transform as RectTransform;
				break;
			}
			if (null == gameObject.transform.parent)
			{
				break;
			}
			gameObject = gameObject.transform.parent.gameObject;
		}
	}

	private void SetImagePosition(Vector2 cursorPos)
	{
		if (!(null == rtCanvas))
		{
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(GetComponent<RectTransform>(), cursorPos, Camera.main, out localPoint);
			RectTransform rectTransform = base.transform as RectTransform;
			float x = localPoint.x;
			float y = localPoint.y;
			imagePos.x = Mathf.Clamp(x, 0f, rectTransform.sizeDelta.x);
			imagePos.y = Mathf.Clamp(y, 0f, rectTransform.sizeDelta.y);
			imageRate.x = Mathf.InverseLerp(0f, rectTransform.sizeDelta.x, x);
			imageRate.y = Mathf.InverseLerp(0f, rectTransform.sizeDelta.y, y);
		}
	}

	public void OnPointerDown(PointerEventData ped)
	{
		isOn = true;
		SetImagePosition(ped.position);
	}

	public void OnBeginDrag(PointerEventData ped)
	{
		SetImagePosition(ped.position);
	}

	public void OnDrag(PointerEventData ped)
	{
		SetImagePosition(ped.position);
	}

	public void OnEndDrag(PointerEventData ped)
	{
		SetImagePosition(ped.position);
	}

	public void OnPointerUp(PointerEventData ped)
	{
		isOn = false;
		SetImagePosition(ped.position);
	}
}
