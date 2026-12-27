using System;
using UnityEngine;
using UnityEngine.Events;

public class TouchShakeReaction : MonoBehaviour
{
	public enum PART
	{
		BUST_L = 0,
		BUST_R = 1,
		HIPS = 2
	}

	[Serializable]
	public class HitAction : UnityEvent<PART, TouchShakeHand, Vector3, Vector3>
	{
	}

	[SerializeField]
	private PART part;

	[SerializeField]
	private HitAction action;

	public void Shake(TouchShakeHand hand, Vector3 pos, Vector3 v)
	{
		if (action != null)
		{
			action.Invoke(part, hand, pos, v);
		}
	}
}
