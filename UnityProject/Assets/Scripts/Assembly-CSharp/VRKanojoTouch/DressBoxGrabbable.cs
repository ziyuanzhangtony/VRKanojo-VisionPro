using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace VRKanojoTouch
{
	public class DressBoxGrabbable : Grabbable
	{
		private enum TapeState
		{
			Retracted = 0,
			Retracting = 1,
			Locked = 2
		}

		[SerializeField]
		private DressMoveGlobal DressMoveGlobal_;

		[SerializeField]
		private GameObject dummyHand_;

		[SerializeField]
		private TapeState state;

		private float prevHapticsMag;

		private Vector3 lockedPos = Vector3.zero;

		private System.Random rand = new System.Random();

		private bool GrabFlag;

		private List<byte> m_proceduralClip = new List<byte>();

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
			hand_.ChangeVisible(false);
			dummyHand_.SetActive(true);
			dummyHand_.transform.localScale = ((hand.Handedness != Hand.HANDEDNESS.R) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f));
			GrabFlag = true;
			disableMaterial(false);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			if (null != hand_)
			{
				hand_.ChangeVisible(true);
				hand_ = null;
			}
			dummyHand_.SetActive(false);
			GrabFlag = false;
			disableMaterial(true);
			ChangeMaterial(false);
		}

		protected override void Awake()
		{
			base.Awake();
			dummyHand_.SetActive(false);
		}

		protected override void Start()
		{
			IsHint(Manager.Config.EtcData.DressBoxGuide);
		}

		private void Update()
		{
			if (SceneManager.GetActiveScene().name.Equals("DressRoom") && Manager.Config.EtcData.DressBoxGuide != base.m_isHint)
			{
				IsHint(Manager.Config.EtcData.DressBoxGuide);
			}
			if (GrabFlag)
			{
				PoseProc();
			}
		}

		private void OnDestroy()
		{
			if (null != hand_)
			{
				hand_.ChangeVisible(true);
				hand_ = null;
			}
		}

		public bool PoseProc()
		{
			if (hand_ == null)
			{
				return false;
			}
			TrackedController controller = TrackedController.GetController(hand_.Handedness);
			Vector3 getPosition = controller.GetPosition;
			Vector3 getLocalControllerVelocity = controller.GetLocalControllerVelocity;
			if (controller.GripTrigger < 0.5f)
			{
				if (state == TapeState.Locked)
				{
					state = TapeState.Retracted;
				}
			}
			else if (state != TapeState.Locked)
			{
				lockedPos = getPosition;
				state = TapeState.Locked;
			}
			if (state == TapeState.Retracting)
			{
				state = TapeState.Retracted;
			}
			if (state != TapeState.Retracted)
			{
				float magnitude = (lockedPos - getPosition).magnitude;
				float num = magnitude - prevHapticsMag;
				float num2 = 0.0004f;
				if (Mathf.Abs(num) > num2)
				{
					prevHapticsMag = magnitude;
					m_proceduralClip.Clear();
					float min = 0f;
					float num3 = 0.006f;
					float num4 = Mathf.Clamp(Mathf.Abs(num), min, num3);
					float num5 = num4 / num3;
					if (num < 0f)
					{
						num5 *= 0.95f;
					}
					if (state == TapeState.Retracting)
					{
						num5 *= 1.4f;
					}
					int num6 = rand.Next(3, 9);
					if (num < 0f)
					{
						num6 = rand.Next(6, 8);
					}
					if (state == TapeState.Retracting)
					{
						num6 = rand.Next(7, 10);
					}
					for (int i = 0; i < num6; i++)
					{
						float num7 = 0f;
						if (state == TapeState.Retracting)
						{
							float num8 = (float)rand.NextDouble();
							if (num8 < 0.25f)
							{
								num8 += 0.15f;
							}
							num7 = Mathf.Clamp01(num5 * num8);
						}
						else if (num < 0f)
						{
							float num9 = (float)rand.NextDouble();
							if (num9 > 0.55f)
							{
								num9 -= 0.55f;
							}
							num7 = Mathf.Clamp01(num5 * num9);
						}
						else
						{
							num7 = Mathf.Clamp01(num5 * (float)rand.NextDouble());
						}
						m_proceduralClip.Add((byte)(num7 * 255f));
					}
					int num10 = (int)Mathf.Clamp(10f - getLocalControllerVelocity.magnitude * 5f, 0f, 10f);
					for (int j = num6; j <= num10; j++)
					{
						m_proceduralClip.Add(0);
					}
				}
				DressMoveGlobal_.DressBoxMove_ += (0f - getLocalControllerVelocity.z) * Time.deltaTime * 3f;
				if (1.0 < (double)DressMoveGlobal_.DressBoxMove_)
				{
					DressMoveGlobal_.DressBoxMove_ = 1f;
				}
				if (DressMoveGlobal_.DressBoxMove_ < 0f)
				{
					DressMoveGlobal_.DressBoxMove_ = 0f;
				}
				if (0.5f < DressMoveGlobal_.DressBoxMove_)
				{
					DressMoveGlobal_.DressBoxState_ = DressMoveGlobal.DRESSBOXSTATE.Open;
				}
				if (DressMoveGlobal_.DressBoxMove_ < 0.5f)
				{
					DressMoveGlobal_.DressBoxState_ = DressMoveGlobal.DRESSBOXSTATE.Close;
				}
				controller.Vibration(m_proceduralClip.ToArray());
			}
			return true;
		}
	}
}
