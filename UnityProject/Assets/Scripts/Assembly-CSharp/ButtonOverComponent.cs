using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonOverComponent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	[SerializeField]
	private AudioSource overAudio_;

	[SerializeField]
	private Button button_
	{
		get
		{
			return GetComponent<Button>();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (null != button_ && button_.interactable && null != overAudio_)
		{
			overAudio_.Play();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}
}
