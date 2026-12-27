using System;
using UnityEngine;
using UnityEngine.Events;

namespace VRKanojoTouch
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(BoxCollider))]
	public class MenuGrabbable : Grabbable
	{
		[Serializable]
		public class TouchGripEvent : UnityEvent<bool>
		{
		}

		[SerializeField]
		public TouchGripEvent onGrip = new TouchGripEvent();

		public override void GrabBegin(Hand hand, Collider grabbableCollider)
		{
			base.GrabBegin(hand, grabbableCollider);
			onGrip.Invoke(true);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			base.GrabEnd(linearVelocity, angularVelocity);
			onGrip.Invoke(false);
		}

		protected override void Awake()
		{
			base.Awake();
		}
	}
}
