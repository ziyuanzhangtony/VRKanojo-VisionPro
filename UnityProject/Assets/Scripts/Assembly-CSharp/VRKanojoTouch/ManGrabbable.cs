using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace VRKanojoTouch
{
	public class ManGrabbable : Grabbable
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

		protected EjaculationEmitter ejaEmitter;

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

		private Vector2 mousePosDef = Vector2.zero;

		private float poseValue_;

		private bool GrabFlag;

		public Transform tinRoot;

		public float rate = 1f;

		private Vector3 camDef;

		public float maxX = 10f;

		public float minX = -10f;

		public float maxY = 10f;

		public float minY = -10f;

		public float maxZ = 10f;

		public float minZ = -10f;

		private Quaternion tinDef;

		private float semenValue;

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

		private void HandleClick()
		{
		}

		private void HandleOver()
		{
			base.GrabEnter();
		}

		private void HandleOut()
		{
			base.GrabExit();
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
			dummyHand_.transform.localScale = ((hand.Handedness != Hand.HANDEDNESS.R) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f));
			GrabFlag = true;
			handedness = hand.Handedness;
			trackedController = TrackedController.GetController(handedness);
			poseValue_ = 0f;
			camDef = trackedController.GetLocalControllerPosition;
			tinDef = tinRoot.localRotation;
			disableMaterial(false);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			hand_.ChangeVisible(true);
			hand_ = null;
			dummyHand_.SetActive(false);
			GrabFlag = false;
			handedness = Hand.HANDEDNESS.NONE;
			if ((350f < tinRoot.localEulerAngles.x || tinRoot.localEulerAngles.x < 10f) && (350f < tinRoot.localEulerAngles.y || tinRoot.localEulerAngles.y < 10f) && (350f < tinRoot.localEulerAngles.z || tinRoot.localEulerAngles.z < 10f))
			{
				tinRoot.localRotation = Quaternion.identity;
			}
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
			CharMale male = Singleton<Character>.Instance.GetMale(0);
			if (male.maleBody.dictTransBone.ContainsKey("cm_J_dan100_00"))
			{
				tinRoot = male.maleBody.dictTransBone["cm_J_dan100_00"];
			}
		}

		private void LateUpdate()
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
			if (_female == null || _male == null || _female.chaBody.objBody == null || _male.chaBody.objBody == null)
			{
				return false;
			}
			if (Manager.Config.IntputData.controlType == 0)
			{
				if (!GrabFlag)
				{
					return true;
				}
				float num = 0.1f;
				float num2 = Input.GetAxis("Mouse X") * num;
				float num3 = Input.GetAxis("Mouse Y") * num;
				bool mouseButton = Input.GetMouseButton(2);
				if (tinRoot != null)
				{
					if (mouseButton)
					{
						mousePosDef.x += num2 * 1.5f;
						mousePosDef.y += num3 * 1.5f;
						mousePosDef.x = Mathf.Clamp(mousePosDef.x, minX, maxX);
						mousePosDef.y = Mathf.Clamp(mousePosDef.y, minZ, maxZ);
						Quaternion quaternion = Quaternion.Euler(new Vector3(mousePosDef.y, mousePosDef.x, 0f));
						quaternion.z = 0f;
						tinRoot.localRotation = tinDef * quaternion;
					}
					else
					{
						poseValue_ += num3 * 0.4f;
						semenValue += Mathf.Abs(num3);
						if (2f < semenValue)
						{
							OutEjaculation_Start();
							semenValue = 0f;
						}
						poseValue_ = Mathf.Clamp(poseValue_, -0.1017f, 0.05f);
						dummyHand_.transform.localPosition = new Vector3(0f, 0f, poseValue_);
					}
				}
				return true;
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
				float num4 = magnitude - prevHapticsMag;
				float num5 = 0.0004f;
				if (Mathf.Abs(num4) > num5)
				{
					prevHapticsMag = magnitude;
					m_proceduralClip.Clear();
					float min = 0f;
					float num6 = 0.006f;
					float num7 = Mathf.Clamp(Mathf.Abs(num4), min, num6);
					float num8 = num7 / num6;
					if (num4 < 0f)
					{
						num8 *= 0.95f;
					}
					if (state == TapeState.Retracting)
					{
						num8 *= 1.4f;
					}
					int num9 = rand.Next(3, 9);
					if (num4 < 0f)
					{
						num9 = rand.Next(6, 8);
					}
					if (state == TapeState.Retracting)
					{
						num9 = rand.Next(7, 10);
					}
					for (int i = 0; i < num9; i++)
					{
						float num10 = 0f;
						if (state == TapeState.Retracting)
						{
							float num11 = (float)rand.NextDouble();
							if (num11 < 0.25f)
							{
								num11 += 0.15f;
							}
							num10 = Mathf.Clamp01(num8 * num11);
						}
						else if (num4 < 0f)
						{
							float num12 = (float)rand.NextDouble();
							if (num12 > 0.55f)
							{
								num12 -= 0.55f;
							}
							num10 = Mathf.Clamp01(num8 * num12);
						}
						else
						{
							num10 = Mathf.Clamp01(num8 * (float)rand.NextDouble());
						}
						m_proceduralClip.Add((byte)(num10 * 255f));
					}
					int num13 = (int)Mathf.Clamp(10f - getLocalControllerVelocity.magnitude * 5f, 0f, 10f);
					for (int j = num9; j <= num13; j++)
					{
						m_proceduralClip.Add(0);
					}
				}
				if (_male.chaBody.objTop.activeSelf)
				{
					poseValue_ += (getPosition.y - lockedBeforePos.y) * 1.2f;
					semenValue += Mathf.Abs(getPosition.y - lockedBeforePos.y);
					if (2f < semenValue)
					{
						OutEjaculation_Start();
						semenValue = 0f;
					}
					if (tinRoot != null)
					{
						Vector3 getLocalControllerPosition = trackedController.GetLocalControllerPosition;
						Vector3 vector = camDef - getLocalControllerPosition;
						vector.x = (0f - Mathf.Clamp(vector.x, minX, maxX)) * 150f;
						vector.z = (0f - Mathf.Clamp(vector.z, minZ, maxZ)) * 150f;
						Quaternion quaternion2 = Quaternion.Euler(new Vector3(vector.z, vector.x, 0f));
						quaternion2.z = 0f;
						tinRoot.localRotation = tinDef * quaternion2;
						poseValue_ = Mathf.Clamp(poseValue_, -0.1017f, 0.05f);
						dummyHand_.transform.localPosition = new Vector3(0f, 0f, poseValue_);
					}
					lockedBeforePos = getPosition;
				}
				TrackedController controller = TrackedController.GetController(handedness);
				controller.Vibration(m_proceduralClip.ToArray());
			}
			return true;
		}

		private void OutEjaculation_Start()
		{
			if (GlobalVRKanojo.GomuSonFlag_)
			{
				return;
			}
			if (ejaEmitter == null)
			{
				ejaEmitter = UnityEngine.Object.FindObjectOfType<EjaculationEmitter>();
				CharMale male = Singleton<Character>.Instance.GetMale(0);
				if (null != male && male.maleBody.dictTransBone.ContainsKey("cm_J_dan109_00"))
				{
					Transform parent = male.maleBody.dictTransBone["cm_J_dan109_00"];
					ejaEmitter.transform.SetParent(parent);
					ejaEmitter.transform.localPosition = Vector3.zero;
					ejaEmitter.transform.localRotation = Quaternion.identity;
					ejaEmitter.transform.localScale = Vector3.one;
				}
			}
			Animator component = ejaEmitter.GetComponent<Animator>();
			component.Play("EjaculationAnime");
		}
	}
}
