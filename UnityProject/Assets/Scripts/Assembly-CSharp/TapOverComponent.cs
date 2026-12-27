using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class TapOverComponent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	[SerializeField]
	private AudioSource overAudio_;

	[SerializeField]
	private Selectable selectable_
	{
		get
		{
			return GetComponent<Selectable>();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (null != selectable_ && selectable_.interactable && null != overAudio_)
		{
			overAudio_.Play();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}
}
