using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRKanojoTouch
{
	public class InteractiveGrabbable : Grabbable
	{
		private enum TapeState
		{
			Retracted = 0,
			Retracting = 1,
			Locked = 2
		}

		private Vector3 defScale = Vector3.zero;

		[SerializeField]
		private GameObject dummyHand_;

		private Hand hand_;

		[SerializeField]
		private CharDefine.ClothesKindFemale selectClothKindFemale_ = CharDefine.ClothesKindFemale.shorts;

		[SerializeField]
		private int morphNo_;

		private List<byte> m_proceduralClip = new List<byte>();

		private Hand.HANDEDNESS handedness = Hand.HANDEDNESS.NONE;

		private TrackedController trackedController;

		[SerializeField]
		private TapeState state;

		private float prevHapticsMag;

		private Vector3 lockedBeforePos = Vector3.zero;

		private Vector3 lockedPos = Vector3.zero;

		private System.Random rand = new System.Random();

		private float poseValue_;

		private bool GrabFlag;

		private GameObject objRef_;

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
			handedness = hand.Handedness;
			trackedController = TrackedController.GetController(handedness);
			poseValue_ = 0f;
			lockedPos = (lockedBeforePos = trackedController.GetPosition);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			switch (selectClothKindFemale_)
			{
			case CharDefine.ClothesKindFemale.bra:
				if (null != female.chaBody.objClothes[2])
				{
					objRef_ = female.GetReferenceInfo(CharReference.RefObjKey.S_BRA_DEF);
					if (null != objRef_)
					{
						objRef_.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(morphNo_, 20f);
					}
				}
				break;
			case CharDefine.ClothesKindFemale.shorts:
				if (null != female.chaBody.objClothes[3])
				{
					objRef_ = female.GetReferenceInfo(CharReference.RefObjKey.S_SHORTS_DEF);
					if (null != objRef_)
					{
						objRef_.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(morphNo_, 20f);
					}
				}
				break;
			}
			disableMaterial(false);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			hand_.ChangeVisible(true);
			hand_ = null;
			dummyHand_.SetActive(false);
			GrabFlag = false;
			handedness = Hand.HANDEDNESS.NONE;
			trackedController = null;
			if (null != objRef_)
			{
				objRef_.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(morphNo_, 0f);
				if (null != dummyHand_)
				{
					dummyHand_.transform.localPosition = new Vector3(0f, 0f, 0f);
				}
			}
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
			defScale = base.transform.localScale;
			if (SceneManager.GetActiveScene().name.Equals("Interactive"))
			{
				IsHint(Manager.Config.EtcData.InteractiveGuide);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}

		private void Update()
		{
			if (SceneManager.GetActiveScene().name.Equals("Interactive") && Manager.Config.EtcData.InteractiveGuide != base.m_isHint)
			{
				IsHint(Manager.Config.EtcData.InteractiveGuide);
			}
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			PoseProc(female);
			Visualable(female);
		}

		private void Visualable(CharFemale chaFemale)
		{
			bool flag = false;
			switch (selectClothKindFemale_)
			{
			case CharDefine.ClothesKindFemale.bra:
				if (null != chaFemale.chaBody.objClothes[2])
				{
					if (chaFemale.statusInfo.clothesState_[0] == 2)
					{
						flag = true;
					}
					if (chaFemale.statusInfo.clothesState_[2] != 0)
					{
						flag = false;
					}
				}
				break;
			case CharDefine.ClothesKindFemale.shorts:
				if (null != chaFemale.chaBody.objClothes[3])
				{
					if (chaFemale.statusInfo.clothesState_[1] == 2)
					{
						flag = true;
					}
					if (chaFemale.statusInfo.clothesState_[3] != 0)
					{
						flag = false;
					}
				}
				break;
			}
			if (!flag)
			{
				base.transform.localScale = Vector3.zero;
			}
			else
			{
				base.transform.localScale = new Vector3(defScale.x, defScale.y, defScale.z);
			}
		}

		public bool PoseProc(CharFemale _female)
		{
			if (_female.chaBody.objBody == null)
			{
				return false;
			}
			if (handedness == Hand.HANDEDNESS.NONE)
			{
				return false;
			}
			Vector3 getPosition = trackedController.GetPosition;
			Vector3 getLocalControllerVelocity = trackedController.GetLocalControllerVelocity;
			if (trackedController.GripTrigger < 0.5f)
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
					poseValue_ -= (getPosition.z - lockedBeforePos.z) * 3f;
					if (1f < poseValue_)
					{
						poseValue_ = 1f;
					}
					if (poseValue_ < 0.2f)
					{
						poseValue_ = 0.2f;
					}
					if (null != objRef_)
					{
						objRef_.GetComponent<SkinnedMeshRenderer>().SetBlendShapeWeight(morphNo_, poseValue_ * 100f);
						if (null != dummyHand_)
						{
							dummyHand_.transform.localPosition = new Vector3(0f, 0f, Mathf.Lerp(0.04f, -0.13f, poseValue_));
						}
					}
				}
				lockedBeforePos = getPosition;
				TrackedController controller = TrackedController.GetController(handedness);
				controller.Vibration(m_proceduralClip.ToArray());
			}
			return true;
		}
	}
}
