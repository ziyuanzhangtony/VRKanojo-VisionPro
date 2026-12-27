using System;
using System.Collections;
using Manager;
using UnityEngine;
using VRKanojo.Utils;

namespace VRKanojoTouch
{
	public class Grabbable : MonoBehaviour
	{
		private bool isHint_;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		[SerializeField]
		private Material defMaterial;

		[SerializeField]
		private Material onMaterial;

		[SerializeField]
		private MeshRenderer m_meshRenderer_;

		[SerializeField]
		private MeshRenderer m_Arrow_meshRenderer_;

		[SerializeField]
		public ListTypeFbxComponent ListTypeFbxComponent_;

		[SerializeField]
		private bool m_allowOffhandGrab = true;

		[SerializeField]
		private Collider[] m_grabPoints;

		[SerializeField]
		private HandPose m_grabPose;

		[SerializeField]
		private bool isKinematicFlag;

		private bool m_grabbedKinematic;

		private Collider m_grabbedCollider;

		private Hand m_grabbedHand;

		public Transform DefParentInfo_;

		public Vector3 def_pos = Vector3.zero;

		public Quaternion def_rot = Quaternion.identity;

		public Vector3 m_pos = Vector3.zero;

		public Quaternion m_rot = Quaternion.identity;

		public Vector3 def_scalse = Vector3.zero;

		public Vector3 m_scale = Vector3.zero;

		private Coroutine _stopCoroutine;

		public int parentNo_;

		public bool AllowOffhandGrab
		{
			get
			{
				return m_allowOffhandGrab;
			}
		}

		public HandPose HandPose
		{
			get
			{
				return m_grabPose;
			}
		}

		public bool IsGrabbed
		{
			get
			{
				return m_grabbedHand != null;
			}
		}

		public Hand GrabbedHand
		{
			get
			{
				return m_grabbedHand;
			}
		}

		public Transform GrabbedTransform
		{
			get
			{
				return m_grabbedCollider.transform;
			}
		}

		public Rigidbody GrabbedRigidbody
		{
			get
			{
				return (!(null != m_grabbedCollider)) ? null : m_grabbedCollider.attachedRigidbody;
			}
		}

		public Collider[] GrabPoints
		{
			get
			{
				return m_grabPoints;
			}
		}

		public bool m_isHint
		{
			get
			{
				return isHint_;
			}
			set
			{
				isHint_ = value;
			}
		}

		public MeshRenderer M_meshRenderer_
		{
			get
			{
				if (null != m_meshRenderer_)
				{
					return m_meshRenderer_;
				}
				return null;
			}
			set
			{
				if (null != m_meshRenderer_)
				{
					m_meshRenderer_ = value;
				}
			}
		}

		public VRInteractiveItem M_InteractiveItem
		{
			get
			{
				return m_InteractiveItem;
			}
			set
			{
				m_InteractiveItem = value;
			}
		}

		public void ChangeMaterial(bool flag_)
		{
			if (null != m_meshRenderer_)
			{
				m_meshRenderer_.material = ((!flag_) ? defMaterial : onMaterial);
			}
		}

		public virtual void GrabBegin(Hand hand, Collider grabPoint)
		{
			m_pos = base.transform.position;
			m_rot = base.transform.rotation;
			m_scale = base.transform.localScale;
			m_grabbedHand = hand;
			m_grabbedCollider = grabPoint;
			base.gameObject.GetComponent<Rigidbody>().isKinematic = true;
		}

		public virtual void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			Rigidbody component = base.gameObject.GetComponent<Rigidbody>();
			component.isKinematic = m_grabbedKinematic;
			component.velocity = linearVelocity;
			component.angularVelocity = angularVelocity;
			m_grabbedHand = null;
			m_grabbedCollider = null;
			if (!isKinematicFlag)
			{
				component.isKinematic = !Manager.Config.DebugStatus.ThrowFlag_;
			}
			else
			{
				component.isKinematic = isKinematicFlag;
			}
		}

		protected virtual void Awake()
		{
			if (m_grabPoints.Length == 0)
			{
				Collider component = GetComponent<Collider>();
				if (component == null)
				{
					throw new ArgumentException("Grabbable: Grabbables cannot have zero grab points and no collider -- please add a grab point or collider.");
				}
				m_grabPoints = new Collider[1] { component };
			}
			if (null == m_InteractiveItem)
			{
				m_InteractiveItem = GetComponent<VRInteractiveItem>();
			}
		}

		protected virtual void Start()
		{
			m_grabbedKinematic = GetComponent<Rigidbody>().isKinematic;
			DefParentInfo_ = base.transform.parent;
			def_pos = base.transform.localPosition;
			def_rot = base.transform.localRotation;
			def_scalse = base.transform.localScale;
		}

		private void OnDestroy()
		{
			if (m_grabbedHand != null)
			{
				DelayResetPosStop();
				m_grabbedHand.ForceRelease(this);
			}
		}

		private void SendMsg(string msgName, object msg)
		{
			base.transform.SendMessage(msgName, msg, SendMessageOptions.DontRequireReceiver);
		}

		public virtual void GrabEnter()
		{
			ChangeMaterial(true);
		}

		public virtual void GrabExit()
		{
			ChangeMaterial(false);
		}

		public void SetMeshEnabled(bool flag_)
		{
			if (null != m_meshRenderer_)
			{
				m_meshRenderer_.enabled = flag_;
			}
		}

		public void disableMaterial(bool flag_)
		{
			if (isHint_)
			{
				SetMeshEnabled(flag_);
			}
		}

		public void IsHint(bool flag_)
		{
			isHint_ = flag_;
			SetMeshEnabled(flag_);
			if (null != m_Arrow_meshRenderer_)
			{
				m_Arrow_meshRenderer_.enabled = flag_;
			}
		}

		public void ResetPosPlay()
		{
			_stopCoroutine = StartCoroutine(DelayResetPos(0.01f));
		}

		public void DelayResetPosPlay()
		{
			if (!isKinematicFlag && Manager.Config.DebugStatus.ThrowFlag_)
			{
				_stopCoroutine = StartCoroutine(DelayResetPos(Manager.Config.DebugStatus.ThrowTime_));
			}
		}

		public void DelayResetPosStop()
		{
			if (_stopCoroutine != null)
			{
				StopCoroutine(_stopCoroutine);
				_stopCoroutine = null;
			}
		}

		private IEnumerator DelayResetPos(float resetTime_)
		{
			yield return new WaitForSeconds(resetTime_);
			if (!Manager.Config.DebugStatus.ThrowFlag_)
			{
				base.transform.position = m_pos;
				base.transform.rotation = m_rot;
			}
			else
			{
				base.transform.SetParent(DefParentInfo_, false);
				base.transform.localPosition = def_pos;
				base.transform.localRotation = def_rot;
			}
			Rigidbody rb = base.gameObject.GetComponent<Rigidbody>();
			rb.isKinematic = true;
		}
	}
}
