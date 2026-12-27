using System;
using System.Collections.Generic;
using System.Linq;
using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace VRKanojoTouch
{
	[RequireComponent(typeof(VelocityTracker))]
	[RequireComponent(typeof(Rigidbody))]
	public class Hand : MonoBehaviour
	{
		public enum HANDEDNESS
		{
			NONE = -1,
			L = 0,
			R = 1
		}

		private struct SampleList_position
		{
			public float timestamp;

			public Vector3 position;

			public SampleList_position(float timestamp, Vector3 pos)
			{
				this.timestamp = timestamp;
				position = pos;
			}
		}

		private struct SampleList_grip
		{
			public float timestamp;

			public int iGrable;

			public SampleList_grip(float timestamp, int grable)
			{
				this.timestamp = timestamp;
				iGrable = grable;
			}
		}

		public enum HAND_TOUCHSTATUS
		{
			NONE = 0,
			SHAKE = 1,
			TICKLE = 2,
			HARDGRIP = 3
		}

		public const string ANIM_LAYER_NAME_POINT = "Point Layer";

		public const string ANIM_LAYER_NAME_THUMB = "Thumb Layer";

		public const string ANIM_PARAM_NAME_FLEX = "Flex";

		public const string ANIM_PARAM_NAME_POSE = "Pose";

		public const int HMD_REFRESH_RATE = 90;

		public const float INPUT_RATE_CHANGE = 20f;

		public const float THRESH_COLLISION_FLEX = 0.9f;

		public const float THRESH_GRAB_BEGIN = 0.55f;

		public const float THRESH_GRAB_END = 0.35f;

		public const float THRESH_THROW_SPEED = 1f;

		public const float COLLIDER_SCALE_MIN = 0.01f;

		public const float COLLIDER_SCALE_MAX = 1f;

		public const float COLLIDER_SCALE_PER_SECOND = 1f;

		private const float samplePosition_distance = 0.03f;

		private const float samplePosition_Time = 1f;

		private const int sampleGrip_count = 3;

		private const float sampleGrip_Time = 1f;

		private const float sampleTime_HardGrip = 1f;

		[SerializeField]
		private Canvas APCanvas_;

		[SerializeField]
		private Switch[] APSwitch_;

		[SerializeField]
		private bool m_useFixedJointForGrabbedObject;

		[SerializeField]
		private bool m_parentHeldObject;

		private Transform m_touchAnchor;

		private Rigidbody m_rigid;

		[SerializeField]
		private Transform m_gripTransform;

		[SerializeField]
		private Animator m_animator;

		[SerializeField]
		private Collider[] m_grabVolumes;

		[SerializeField]
		private HandPose m_defaultGrabPose;

		private TrackedController m_trackedController;

		private VelocityTracker m_velocityTracker;

		private Collider[] m_colliders;

		private bool m_collisionEnabled = true;

		private bool m_grabVolumeEnabled = true;

		private Vector3 m_lastPos;

		private Quaternion m_lastRot;

		private Quaternion m_anchorOffsetRotation;

		private Vector3 m_anchorOffsetPosition;

		private int m_HandsStatus_shake;

		private int m_HandsStatus_tickle;

		private int m_HandsStatus_longgrip;

		private int m_animParamIndexFlex = -1;

		private int m_animParamIndexPose = -1;

		private float m_flex;

		private float m_point;

		private float m_thumbsUp;

		private HandPose m_grabbedHandPose;

		private Grabbable m_grabbedObj;

		private Dictionary<Grabbable, int> m_grabCandidates = new Dictionary<Grabbable, int>();

		private bool m_handVisible = true;

		private RaycastHit BeforeHit_;

		[SerializeField]
		private GameObject m_handAnchor;

		private List<byte> m_proceduralClip = new List<byte>();

		private LinkedList<SampleList_position> samples_pos;

		private LinkedList<SampleList_grip> samples_grip;

		[SerializeField]
		private HANDEDNESS m_handedness;

		private float m_collisionScaleCurrent;

		private float m_fHandStatus_GripTime = -1f;

		private bool m_bHandStatus_Grip;

		public bool HandVisible
		{
			get
			{
				return m_handVisible;
			}
			set
			{
				if (m_handVisible != value)
				{
					m_handVisible = value;
					int childCount = m_animator.gameObject.transform.childCount;
					for (int i = 0; i < childCount; i++)
					{
						m_animator.gameObject.transform.GetChild(i).gameObject.SetActive(value);
					}
				}
			}
		}

		private HandPose GrabPose
		{
			get
			{
				return m_grabbedHandPose ?? m_defaultGrabPose;
			}
		}

		public Transform M_gripTransform
		{
			get
			{
				return m_gripTransform;
			}
		}

		public HANDEDNESS Handedness
		{
			get
			{
				return m_handedness;
			}
		}

		private void OnValueChangeAP_Default(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 0;
			}
		}

		private void OnValueChangeAP_Head(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 1;
			}
		}

		private void OnValueChangeAP_Megane(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 2;
			}
		}

		private void OnValueChangeAP_HandR(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 3;
			}
		}

		private void OnValueChangeAP_HandL(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 4;
			}
		}

		private void OnValueChangeAP_Neck(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 5;
			}
		}

		private void OnValueChangeAP_NipR(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 6;
			}
		}

		private void OnValueChangeAP_NipL(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 7;
			}
		}

		private void OnValueChangeAP_Chest(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 8;
			}
		}

		private void OnValueChangeAP_Kokan(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 9;
			}
		}

		private void OnValueChangeAP_None(bool value_)
		{
			if (value_)
			{
				GlobalVRKanojo.ItemGrabbableType_ = 10;
			}
		}

		public void ForceRelease(Grabbable grabbable)
		{
			if (m_grabbedObj != null && m_grabbedObj == grabbable)
			{
				GrabEnd();
			}
		}

		private void Awake()
		{
			m_anchorOffsetPosition = base.transform.position;
			m_anchorOffsetRotation = base.transform.rotation;
			SceneManager.sceneLoaded += OnWasLevelLoad;
		}

		private void Start()
		{
			m_trackedController = TrackedController.GetController(Handedness);
			m_touchAnchor = m_trackedController.TrackTrans;
			m_rigid = GetComponent<Rigidbody>();
			m_colliders = (from childCollider in GetComponentsInChildren<Collider>()
				where !childCollider.isTrigger
				select childCollider).ToArray();
			CollisionEnable(false);
			m_velocityTracker = GetComponent<VelocityTracker>();
			m_animParamIndexFlex = Animator.StringToHash("Flex");
			m_animParamIndexPose = Animator.StringToHash("Pose");
			m_lastPos = base.transform.position;
			m_lastRot = base.transform.rotation;
			float num = Mathf.CeilToInt(1f / Time.fixedDeltaTime);
			if (num < 90f)
			{
				Debug.LogError("Hand: Hands should use a fixed timestep that is at least the refresh rate of the hmd (90hz) for responsive physics behavior.");
			}
			if (null != APCanvas_)
			{
				APCanvas_.enabled = false;
			}
			APSwitch_[0].OnValueChanged.AddListener(OnValueChangeAP_Default);
			APSwitch_[1].OnValueChanged.AddListener(OnValueChangeAP_Head);
			APSwitch_[2].OnValueChanged.AddListener(OnValueChangeAP_Megane);
			APSwitch_[3].OnValueChanged.AddListener(OnValueChangeAP_HandR);
			APSwitch_[4].OnValueChanged.AddListener(OnValueChangeAP_HandL);
			APSwitch_[5].OnValueChanged.AddListener(OnValueChangeAP_Neck);
			APSwitch_[6].OnValueChanged.AddListener(OnValueChangeAP_NipR);
			APSwitch_[7].OnValueChanged.AddListener(OnValueChangeAP_NipL);
			APSwitch_[8].OnValueChanged.AddListener(OnValueChangeAP_Chest);
			APSwitch_[9].OnValueChanged.AddListener(OnValueChangeAP_Kokan);
			APSwitch_[10].OnValueChanged.AddListener(OnValueChangeAP_None);
			if (samples_pos == null)
			{
				samples_pos = new LinkedList<SampleList_position>();
			}
			if (samples_grip == null)
			{
				samples_grip = new LinkedList<SampleList_grip>();
			}
		}

		private void Update()
		{
			float flex = m_flex;
			m_flex = m_trackedController.GripTrigger;
			m_point = InputValueRateChange(m_trackedController.IsPoint, m_point);
			m_thumbsUp = InputValueRateChange(m_trackedController.IsThumbsUp, m_thumbsUp);
			CheckForGrabOrRelease(flex);
			bool flag = m_grabbedObj != null || m_flex >= 0.9f;
			CollisionEnable(flag);
			HandVisible = m_trackedController.IsActiveTracking;
			if (SceneManager.GetActiveScene().name.Equals("Logo") || SceneManager.GetActiveScene().name.Equals("Logo2") || SceneManager.GetActiveScene().name.Equals("Attention") || SceneManager.GetActiveScene().name.Equals("Exit") || SceneManager.GetActiveScene().name.Equals("beforeSonyu") || SceneManager.GetActiveScene().name.Equals("beforeHoushi") || SceneManager.GetActiveScene().name.Equals("beforeAibu") || SceneManager.GetActiveScene().name.Equals("beforeKiss"))
			{
				HandVisible = false;
			}
			if (m_handVisible)
			{
				UpdateAnimStates();
				HandsStatus_ShakeStatusCheck();
				HandsStatus_DetectHandShake();
				HandsStatus_DetectHandTickle();
				HandsStatus_DetectHandHardGrip();
			}
			if (null != m_handAnchor)
			{
				m_handAnchor.transform.position = base.transform.position;
				m_handAnchor.transform.rotation = base.transform.rotation;
			}
		}

		private void FixedUpdate()
		{
			if (m_touchAnchor != null)
			{
				m_rigid.MovePosition(m_anchorOffsetPosition + m_touchAnchor.position);
				m_rigid.MoveRotation(m_touchAnchor.rotation * m_anchorOffsetRotation);
			}
			if (!m_useFixedJointForGrabbedObject && !m_parentHeldObject)
			{
				MoveGrabbedObject();
			}
			m_lastPos = base.transform.position;
			m_lastRot = base.transform.rotation;
		}

		private void LateUpdate()
		{
			if (m_collisionEnabled && m_collisionScaleCurrent + Mathf.Epsilon < 1f)
			{
				m_collisionScaleCurrent = Mathf.Min(1f, m_collisionScaleCurrent + Time.deltaTime * 1f);
				for (int i = 0; i < m_colliders.Length; i++)
				{
					Collider collider = m_colliders[i];
					collider.transform.localScale = new Vector3(m_collisionScaleCurrent, m_collisionScaleCurrent, m_collisionScaleCurrent);
				}
			}
		}

		private void OnDestroy()
		{
			if (m_grabbedObj != null)
			{
				GrabEnd();
			}
			SceneManager.sceneLoaded -= OnWasLevelLoad;
		}

		private void OnTriggerStay(Collider otherCollider)
		{
			if (otherCollider.gameObject.layer == LayerMask.NameToLayer("TouchCollider"))
			{
				TrackedController controller = TrackedController.GetController(m_handedness);
				m_proceduralClip.Add(30);
				controller.Vibration(m_proceduralClip.ToArray());
				if (UnityEngine.Random.Range(0, 3) == 1 && Singleton<InteractiveCommandController>.IsInstance() && !Singleton<InteractiveCommandController>.Instance.InteractiveIsVoiceCheck())
				{
					Singleton<InteractiveCommandController>.Instance.InteractiveProc(otherCollider.name, m_HandsStatus_shake, m_HandsStatus_tickle, m_HandsStatus_longgrip);
				}
			}
			else if (otherCollider.gameObject.layer == LayerMask.NameToLayer("Map") && null != Singleton<Map>.Instance.TouchHitCollision_ && 0 < Singleton<Map>.Instance.TouchHitCollision_.lstObj.Count)
			{
				GameObject gameObject = Singleton<Map>.Instance.TouchHitCollision_.lstObj.Find((GameObject x) => x.gameObject.name.Equals(otherCollider.name));
				if (null != gameObject && UnityEngine.Random.Range(0, 3) == 1 && Singleton<InteractiveCommandController>.IsInstance() && !Singleton<InteractiveCommandController>.Instance.InteractiveIsVoiceCheck())
				{
					Singleton<InteractiveCommandController>.Instance.InteractiveProc(otherCollider.name, m_HandsStatus_shake, m_HandsStatus_tickle, m_HandsStatus_longgrip);
				}
			}
		}

		private void OnTriggerEnter(Collider otherCollider)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (null != female && null != female.chaBody.TouchHitCollision_ && 0 < female.chaBody.TouchHitCollision_.lstObj.Count)
			{
				GameObject gameObject = female.chaBody.TouchHitCollision_.lstObj.Find((GameObject x) => x.gameObject.name.Equals(otherCollider.name));
				if (null != gameObject && UnityEngine.Random.Range(0, 3) == 1 && Singleton<InteractiveCommandController>.IsInstance() && !Singleton<InteractiveCommandController>.Instance.InteractiveIsVoiceCheck())
				{
					Singleton<InteractiveCommandController>.Instance.InteractiveProc(otherCollider.name, m_HandsStatus_shake, m_HandsStatus_tickle, m_HandsStatus_longgrip);
				}
			}
			Grabbable grabbable = otherCollider.GetComponent<Grabbable>() ?? otherCollider.GetComponentInParent<Grabbable>();
			if (!(grabbable == null))
			{
				grabbable.GrabEnter();
				int value = 0;
				m_grabCandidates.TryGetValue(grabbable, out value);
				m_grabCandidates[grabbable] = value + 1;
			}
		}

		private void OnTriggerExit(Collider otherCollider)
		{
			if (otherCollider.gameObject.layer == LayerMask.NameToLayer("TouchCollider"))
			{
				TrackedController controller = TrackedController.GetController(m_handedness);
				m_proceduralClip.Clear();
				controller.Vibration(m_proceduralClip.ToArray());
			}
			Grabbable grabbable = otherCollider.GetComponent<Grabbable>() ?? otherCollider.GetComponentInParent<Grabbable>();
			if (grabbable == null)
			{
				return;
			}
			grabbable.GrabExit();
			int value = 0;
			if (m_grabCandidates.TryGetValue(grabbable, out value))
			{
				if (value > 1)
				{
					m_grabCandidates[grabbable] = value - 1;
				}
				else
				{
					m_grabCandidates.Remove(grabbable);
				}
			}
		}

		private float InputValueRateChange(bool isDown, float value)
		{
			float num = Time.deltaTime * 20f;
			float num2 = ((!isDown) ? (-1f) : 1f);
			return Mathf.Clamp01(value + num * num2);
		}

		private void UpdateAnimStates()
		{
			if (m_handAnchor.activeSelf)
			{
				m_animator.SetInteger(m_animParamIndexPose, GlobalVRKanojo.handPoseId);
				m_animator.SetFloat(m_animParamIndexFlex, m_flex);
			}
		}

		private void CollisionEnable(bool enabled)
		{
			if (m_collisionEnabled == enabled)
			{
				return;
			}
			m_collisionEnabled = enabled;
			if (enabled)
			{
				m_collisionScaleCurrent = 0.01f;
				for (int i = 0; i < m_colliders.Length; i++)
				{
					Collider collider = m_colliders[i];
					collider.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
					collider.enabled = true;
				}
			}
			else
			{
				m_collisionScaleCurrent = 1f;
				for (int j = 0; j < m_colliders.Length; j++)
				{
					Collider collider2 = m_colliders[j];
					collider2.enabled = false;
					collider2.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
				}
			}
		}

		private void CheckForGrabOrRelease(float prevFlex)
		{
			if (m_flex >= 0.55f && prevFlex < 0.55f)
			{
				GrabBegin();
				HandsStatus_GripStatusCheck(1);
			}
			else if (m_flex <= 0.35f && prevFlex > 0.35f)
			{
				GrabEnd();
				HandsStatus_GripStatusCheck(0);
			}
		}

		private void GrabBegin()
		{
			float num = float.MaxValue;
			Grabbable grabbable = null;
			Collider grabPoint = null;
			foreach (Grabbable key in m_grabCandidates.Keys)
			{
				if (key.IsGrabbed && !key.AllowOffhandGrab)
				{
					continue;
				}
				for (int i = 0; i < key.GrabPoints.Length; i++)
				{
					Collider collider = key.GrabPoints[i];
					if (null != m_gripTransform && null != collider)
					{
						Vector3 vector = collider.ClosestPointOnBounds(m_gripTransform.position);
						float sqrMagnitude = (m_gripTransform.position - vector).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							grabbable = key;
							grabPoint = collider;
						}
					}
				}
			}
			if (!(grabbable != null))
			{
				return;
			}
			if (grabbable.IsGrabbed)
			{
				grabbable.GrabbedHand.OffhandGrabbed(grabbable);
			}
			m_grabbedObj = grabbable;
			m_grabbedObj.GrabBegin(this, grabPoint);
			if (m_grabbedObj == null)
			{
				m_grabbedObj = grabbable;
				return;
			}
			m_grabbedHandPose = m_grabbedObj.HandPose;
			ItemGrabbable component = m_grabbedObj.GetComponent<ItemGrabbable>();
			MassageGrabbable component2 = m_grabbedObj.GetComponent<MassageGrabbable>();
			if ((null != component || null != component2) && null != APCanvas_ && !Manager.Config.DebugStatus.ThrowFlag_ && null != Singleton<Character>.Instance.GetFemale(0))
			{
				APCanvas_.enabled = true;
				APSwitch_[m_grabbedObj.parentNo_].IsOn = true;
				GlobalVRKanojo.ItemGrabbableType_ = m_grabbedObj.parentNo_;
			}
			if (m_useFixedJointForGrabbedObject)
			{
				FixedJoint fixedJoint = base.gameObject.GetComponent<FixedJoint>() ?? base.gameObject.AddComponent<FixedJoint>();
				fixedJoint.connectedBody = m_grabbedObj.GetComponent<Rigidbody>();
			}
			else
			{
				m_lastPos = base.transform.position;
				m_lastRot = base.transform.rotation;
				MoveGrabbedObject(true);
				if (m_parentHeldObject)
				{
					m_grabbedObj.transform.SetParent(base.transform);
				}
			}
			m_grabbedObj.DelayResetPosStop();
			GlobalVRKanojo.disableGrabItemCount_ = 0f;
		}

		private void MoveGrabbedObject(bool forceTeleport = false)
		{
			if (m_grabbedObj == null || m_grabbedObj.GrabbedRigidbody == null)
			{
				return;
			}
			GlobalVRKanojo.m_grabbedObjName_ = m_grabbedObj.name;
			Vector3 lastPos = m_lastPos;
			Quaternion lastRot = m_lastRot;
			Vector3 position = base.transform.position;
			Quaternion rotation = base.transform.rotation;
			Quaternion quaternion = rotation * Quaternion.Inverse(lastRot);
			bool flag = GrabPose.AttachType == HandPoseAttachType.Snap || GrabPose.AttachType == HandPoseAttachType.SnapPosition;
			bool flag2 = GrabPose.AttachType == HandPoseAttachType.Snap;
			Rigidbody grabbedRigidbody = m_grabbedObj.GrabbedRigidbody;
			Transform transform = grabbedRigidbody.transform;
			if (null != m_gripTransform)
			{
				Vector3 position2 = ((!flag) ? (position + quaternion * (transform.position - lastPos)) : (m_gripTransform.position + quaternion * (position - lastPos)));
				Quaternion quaternion2 = ((!flag2) ? (quaternion * transform.rotation) : (quaternion * m_gripTransform.rotation));
				if (forceTeleport)
				{
					grabbedRigidbody.transform.position = position2;
					grabbedRigidbody.transform.rotation = quaternion2;
				}
				else
				{
					grabbedRigidbody.MovePosition(position2);
					grabbedRigidbody.MoveRotation(quaternion2);
				}
			}
		}

		private void GrabEnd()
		{
			if (null != APCanvas_ && APCanvas_.enabled)
			{
				APCanvas_.enabled = false;
			}
			if (m_grabbedObj != null)
			{
				m_grabbedObj.parentNo_ = GlobalVRKanojo.ItemGrabbableType_;
				bool flag = m_velocityTracker.TrackedLinearVelocity.magnitude >= 1f;
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				if (flag)
				{
					zero = m_velocityTracker.TrackedLinearVelocity;
					zero2 = m_velocityTracker.TrackedAngularVelocity;
				}
				else
				{
					zero = m_velocityTracker.FrameLinearVelocity;
					zero2 = m_velocityTracker.FrameAngularVelocity;
				}
				GrabbableRelease(zero, zero2);
			}
			GrabVolumeEnable(true);
		}

		public void GrabbableOff()
		{
			if (m_grabbedObj != null)
			{
				GrabbableRelease(Vector3.zero, Vector3.zero);
			}
			m_grabCandidates.Clear();
		}

		private void GrabbableRelease(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			if (m_grabbedObj.GrabbedRigidbody != null)
			{
				GlobalVRKanojo.disableGrabItemCount_ = 0f;
				m_grabbedObj.DelayResetPosPlay();
			}
			UnityEngine.Object.Destroy(base.gameObject.GetComponent<FixedJoint>());
			m_grabbedObj.GrabEnd(linearVelocity, angularVelocity);
			m_grabbedHandPose = null;
			if (m_parentHeldObject)
			{
				m_grabbedObj.transform.parent = null;
			}
			m_grabbedObj = null;
			GlobalVRKanojo.m_grabbedObjName_ = string.Empty;
		}

		private void GrabVolumeEnable(bool enabled)
		{
			if (m_grabVolumeEnabled != enabled)
			{
				m_grabVolumeEnabled = enabled;
				for (int i = 0; i < m_grabVolumes.Length; i++)
				{
					Collider collider = m_grabVolumes[i];
					collider.enabled = m_grabVolumeEnabled;
				}
				if (!m_grabVolumeEnabled)
				{
					m_grabCandidates.Clear();
				}
			}
		}

		private void OffhandGrabbed(Grabbable grabbable)
		{
			if (m_grabbedObj == grabbable)
			{
				GrabbableRelease(Vector3.zero, Vector3.zero);
			}
		}

		public void ALLReset()
		{
			if (!m_grabVolumeEnabled)
			{
				m_grabCandidates.Clear();
			}
		}

		private void OnWasLevelLoad(UnityEngine.SceneManagement.Scene scenename, LoadSceneMode SceneMode)
		{
			ChangeVisible(true);
		}

		public void ChangeVisible(bool show)
		{
			m_handAnchor.SetActive(show);
			m_handAnchor.transform.localScale = ((!show) ? Vector3.zero : Vector3.one);
		}

		private IEnumerable<SampleList_position> Range_pos(float startTime, float endTime)
		{
			return samples_pos.Where((SampleList_position sample) => sample.timestamp < Time.time - startTime && sample.timestamp >= Time.time - endTime);
		}

		private void HandsStatus_ShakeStatusCheck()
		{
			Vector3 position = base.transform.position;
			samples_pos.AddFirst(new SampleList_position(Time.time, position));
			if (samples_pos.Count >= 120)
			{
				samples_pos.RemoveLast();
			}
		}

		private void HandsStatus_DetectHandShake()
		{
			try
			{
				Vector3 vector = default(Vector3);
				vector.x = Range_pos(0.2f, 1f).Max((SampleList_position samples_pos) => samples_pos.position.x);
				vector.y = Range_pos(0.2f, 1f).Max((SampleList_position samples_pos) => samples_pos.position.y);
				vector.z = Range_pos(0.2f, 1f).Max((SampleList_position samples_pos) => samples_pos.position.z);
				Vector3 vector2 = default(Vector3);
				vector2.x = Range_pos(0.2f, 1f).Min((SampleList_position samples_pos) => samples_pos.position.x);
				vector2.y = Range_pos(0.2f, 1f).Min((SampleList_position samples_pos) => samples_pos.position.y);
				vector2.z = Range_pos(0.2f, 1f).Min((SampleList_position samples_pos) => samples_pos.position.z);
				Vector3 position = base.transform.position;
				if ((vector.x - position.x > 0.03f && position.x - vector2.x > 0.03f) || (vector.y - position.y > 0.03f && position.y - vector2.y > 0.03f) || (vector.z - position.z > 0.03f && position.z - vector2.z > 0.03f))
				{
					m_HandsStatus_shake = 1;
				}
				else
				{
					m_HandsStatus_shake = 0;
				}
			}
			catch (InvalidOperationException)
			{
				m_HandsStatus_shake = 0;
			}
		}

		private IEnumerable<SampleList_grip> Range_Grip(float startTime, float endTime)
		{
			return samples_grip.Where((SampleList_grip sample) => sample.timestamp < Time.time - startTime && sample.timestamp >= Time.time - endTime);
		}

		private void HandsStatus_GripStatusCheck(int iGrip)
		{
			if (samples_grip == null)
			{
				samples_grip = new LinkedList<SampleList_grip>();
			}
			m_fHandStatus_GripTime = 0f;
			if (0 < iGrip)
			{
				m_bHandStatus_Grip = true;
			}
			else
			{
				m_bHandStatus_Grip = false;
			}
			samples_grip.AddFirst(new SampleList_grip(Time.time, iGrip));
			if (samples_grip.Count >= 60)
			{
				samples_grip.RemoveLast();
			}
		}

		private void HandsStatus_DetectHandTickle()
		{
			int num = 0;
			try
			{
				num = Range_Grip(0.1f, 1f).Sum((SampleList_grip samples_grip) => samples_grip.iGrable);
				if (3 < num)
				{
					m_HandsStatus_tickle = 1;
				}
				else
				{
					m_HandsStatus_tickle = 0;
				}
			}
			catch (InvalidOperationException)
			{
				m_HandsStatus_tickle = 0;
			}
		}

		private void HandsStatus_DetectHandHardGrip()
		{
			if (m_bHandStatus_Grip)
			{
				m_fHandStatus_GripTime += Time.deltaTime;
			}
			if (1f <= m_fHandStatus_GripTime)
			{
				m_HandsStatus_longgrip = 1;
			}
			else
			{
				m_HandsStatus_longgrip = 0;
			}
		}
	}
}
