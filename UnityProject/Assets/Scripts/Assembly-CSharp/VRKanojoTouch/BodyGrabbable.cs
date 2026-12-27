using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace VRKanojoTouch
{
	public class BodyGrabbable : Grabbable
	{
		private enum TapeState
		{
			Retracted = 0,
			Retracting = 1,
			Locked = 2
		}

		[SerializeField]
		private GameObject dummyHand_;

		[SerializeField]
		private Transform dummyHandTrans_;

		private Hand hand_;

		public string moveType = string.Empty;

		public string reverse = string.Empty;

		private List<byte> m_proceduralClip = new List<byte>();

		private Hand.HANDEDNESS handedness = Hand.HANDEDNESS.NONE;

		private TrackedController trackedController;

		[SerializeField]
		private TapeState state;

		private float prevHapticsMag;

		private Vector3 lockedBeforePos = Vector3.zero;

		private Vector3 lockedPos = Vector3.zero;

		private System.Random rand = new System.Random();

		private bool GrabFlag;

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
		}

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
			if (reverse.Equals("x"))
			{
				dummyHand_.transform.localScale = ((hand.Handedness != Hand.HANDEDNESS.R) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f));
			}
			else
			{
				dummyHand_.transform.localScale = ((hand.Handedness != Hand.HANDEDNESS.R) ? new Vector3(1f, -1f, 1f) : new Vector3(1f, 1f, 1f));
			}
			GrabFlag = true;
			handedness = hand.Handedness;
			trackedController = TrackedController.GetController(handedness);
			lockedPos = (lockedBeforePos = trackedController.GetPosition);
			disableMaterial(false);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			hand_.ChangeVisible(true);
			hand_ = null;
			dummyHand_.SetActive(false);
			GrabFlag = false;
			handedness = Hand.HANDEDNESS.NONE;
			lockedPos = (lockedBeforePos = Vector3.zero);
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
			IsHint(Manager.Config.EtcData.HGuide);
		}

		private void Update()
		{
			if ((SceneManager.GetActiveScene().name.Equals("VR_Houshi") || SceneManager.GetActiveScene().name.Equals("VR_Sonyu")) && Manager.Config.EtcData.HGuide != base.m_isHint)
			{
				IsHint(Manager.Config.EtcData.HGuide);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			CharMale male = Singleton<Character>.Instance.GetMale(0);
			PoseProc(female, male);
		}

		public void SetHandTrans(Vector3 pos_, Vector3 rot_)
		{
			if (null != dummyHandTrans_)
			{
				dummyHandTrans_.localPosition = new Vector3(pos_.x, pos_.y, pos_.z);
				dummyHandTrans_.localEulerAngles = new Vector3(rot_.x, rot_.y, rot_.z);
			}
		}

		private void Visualable(CharFemale chaFemale)
		{
		}

		public bool PoseProc(CharFemale _female, CharMale _male)
		{
			if (_female.chaBody.objBody == null || _male.chaBody.objBody == null)
			{
				return false;
			}
			if (handedness == Hand.HANDEDNESS.NONE)
			{
				return false;
			}
			TrackedController controller = TrackedController.GetController(handedness);
			Vector3 getPosition = controller.GetPosition;
			Vector3 getLocalControllerVelocity = TrackedController.GetController(handedness).GetLocalControllerVelocity;
			if (controller.GripTrigger < 0.5f)
			{
				if (state == TapeState.Locked)
				{
					state = TapeState.Retracted;
				}
			}
			else if (state != TapeState.Locked && GrabFlag)
			{
				lockedBeforePos = getPosition;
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
				if (_female.chaBody.objTop.activeSelf)
				{
					switch (moveType)
					{
					case "Forward":
						GlobalVRKanojo.poseValue_ += (getPosition.z - lockedBeforePos.z) * 3f;
						break;
					case "Back":
						GlobalVRKanojo.poseValue_ -= (getPosition.z - lockedBeforePos.z) * 3f;
						break;
					case "Up":
						GlobalVRKanojo.poseValue_ += (getPosition.y - lockedBeforePos.y) * 3f;
						break;
					case "Down":
						GlobalVRKanojo.poseValue_ -= (getPosition.y - lockedBeforePos.y) * 3f;
						break;
					case "Right":
						GlobalVRKanojo.poseValue_ += (getPosition.x - lockedBeforePos.x) * 3f;
						break;
					case "Left":
						GlobalVRKanojo.poseValue_ -= (getPosition.x - lockedBeforePos.x) * 3f;
						break;
					}
					if (1.0 < (double)GlobalVRKanojo.poseValue_)
					{
						GlobalVRKanojo.poseValue_ = 1f;
					}
					if (GlobalVRKanojo.poseValue_ < 0f)
					{
						GlobalVRKanojo.poseValue_ = 0f;
					}
					if (controller.GripTrigger >= 0.5f)
					{
						_female.setAnimatorParamFloat("pose", GlobalVRKanojo.poseValue_);
						_male.setAnimatorParamFloat("pose", GlobalVRKanojo.poseValue_);
						_female.setLayerWeight(Mathf.PingPong(GlobalVRKanojo.poseValue_ * 2f, 1f), 1);
					}
					else
					{
						_female.setAnimatorParamFloat("step", GlobalVRKanojo.poseValue_ * 3.5f);
						_male.setAnimatorParamFloat("step", GlobalVRKanojo.poseValue_ * 3.5f);
						_female.setLayerWeight(Mathf.PingPong(GlobalVRKanojo.poseValue_ * 2f, 1f), 1);
					}
				}
				lockedBeforePos = getPosition;
				TrackedController controller2 = TrackedController.GetController(handedness);
				controller2.Vibration(m_proceduralClip.ToArray());
			}
			return true;
		}
	}
}
