using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class OVRGazeScroller : MonoBehaviour
{
	public OVRGazeEventTrigger upTrigger;

	public OVRGazeEventTrigger downTrigger;

	private ScrollRect scrollRect;

	private float scrollDirection;

	private float scrollRange;

	private float scrollPower = 60f;

	private bool scrollEnabled = true;

	private void Start()
	{
		scrollRect = GetComponent<ScrollRect>();
		upTrigger.onEnter.AddListener(StartScrollUp);
		upTrigger.onExit.AddListener(StopScroll);
		downTrigger.onEnter.AddListener(StartScrollDown);
		downTrigger.onExit.AddListener(StopScroll);
		RefreshContentSize();
	}

	public void MarkContentChanged()
	{
	}

	public void StartScrollUp()
	{
		scrollDirection = 1f;
	}

	public void StopScroll()
	{
		scrollDirection = 0f;
	}

	public void StartScrollDown()
	{
		scrollDirection = -1f;
	}

	public void SetEnabled(bool enabled)
	{
		scrollEnabled = enabled;
	}

	private void OnEnable()
	{
		scrollDirection = 0f;
	}

	private void RefreshContentSize()
	{
		float height = GetComponent<RectTransform>().rect.height;
		float height2 = scrollRect.content.GetComponent<RectTransform>().rect.height;
		if (height2 != 0f)
		{
			scrollRange = height2 - height;
		}
	}

	public void GotoTop()
	{
		if (scrollRect != null)
		{
			scrollRect.verticalNormalizedPosition = 1f;
		}
	}

	private void Update()
	{
		RefreshContentSize();
		bool flag = scrollRect.verticalNormalizedPosition * scrollRange < scrollRange - 0.01f;
		bool flag2 = scrollRect.verticalNormalizedPosition * scrollRange > 0.01f;
		if ((scrollDirection > 0f && flag) || (scrollDirection < 0f && flag2))
		{
			scrollRect.verticalNormalizedPosition += Time.deltaTime * scrollDirection * scrollPower * scrollRect.scrollSensitivity / scrollRange;
		}
		if (!scrollEnabled)
		{
			flag2 = (flag = false);
		}
		upTrigger.gameObject.SetActive(flag);
		downTrigger.gameObject.SetActive(flag2);
		if (scrollDirection > 0f && !flag)
		{
			scrollDirection = 0f;
		}
		if (scrollDirection < 0f && !flag2)
		{
			scrollDirection = 0f;
		}
	}
}
