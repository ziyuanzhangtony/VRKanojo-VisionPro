using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace VRKanojoTouch
{
	public class TouchGrabbable : Grabbable
	{
		private enum TapeState
		{
			Retracted = 0,
			Retracting = 1,
			Locked = 2
		}

		[SerializeField]
		private GameObject dummyHand_;

		private Hand hand_;

		public override void GrabEnter()
		{
			base.GrabEnter();
		}

		public override void GrabExit()
		{
			base.GrabExit();
		}

		public override void GrabBegin(Hand hand, Collider grabbableCollider)
		{
			if (null != hand_ && hand_ != hand)
			{
				hand_.ForceRelease(this);
			}
			hand_ = hand;
			disableMaterial(false);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			hand_.ChangeVisible(true);
			hand_ = null;
			disableMaterial(true);
			ChangeMaterial(false);
		}

		protected override void Awake()
		{
			base.Awake();
			if (!SceneManager.GetActiveScene().name.Equals("Interactive"))
			{
				base.gameObject.SetActive(false);
			}
			else if (null != dummyHand_)
			{
				dummyHand_.SetActive(false);
			}
		}

		protected override void Start()
		{
			if (SceneManager.GetActiveScene().name.Equals("Interactive"))
			{
				IsHint(Manager.Config.EtcData.InteractiveGuide);
			}
		}

		private void Update()
		{
			if (SceneManager.GetActiveScene().name.Equals("Interactive") && Manager.Config.EtcData.InteractiveGuide != base.m_isHint)
			{
				IsHint(Manager.Config.EtcData.InteractiveGuide);
			}
		}

		private void OnEnable()
		{
			if (null != base.M_InteractiveItem)
			{
				base.M_InteractiveItem.OnOver += HandleOver;
				base.M_InteractiveItem.OnOut += HandleOut;
				base.M_InteractiveItem.OnClick += HandleClick;
			}
		}

		private void OnDisable()
		{
			if (null != base.M_InteractiveItem)
			{
				base.M_InteractiveItem.OnOver -= HandleOver;
				base.M_InteractiveItem.OnOut -= HandleOut;
				base.M_InteractiveItem.OnClick -= HandleClick;
			}
		}

		private void HandleOver()
		{
			base.GrabEnter();
		}

		private void HandleOut()
		{
			base.GrabExit();
		}

		private void HandleClick()
		{
			if (Singleton<InteractiveCommandController>.IsInstance())
			{
				Singleton<InteractiveCommandController>.Instance.InteractiveProc(null);
			}
		}
	}
}
