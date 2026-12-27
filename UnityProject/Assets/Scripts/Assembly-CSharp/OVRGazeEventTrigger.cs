using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class OVRGazeEventTrigger : Graphic, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	[Serializable]
	public class PointerEnterEvent : UnityEvent
	{
	}

	public PointerEnterEvent onEnter = new PointerEnterEvent();

	public PointerEnterEvent onExit = new PointerEnterEvent();

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		onEnter.Invoke();
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
		onExit.Invoke();
	}

	public override bool Raycast(Vector2 sp, Camera eventCamera)
	{
		return true;
	}

	[Obsolete]
	protected override void OnFillVBO(List<UIVertex> vbo)
	{
	}
}
