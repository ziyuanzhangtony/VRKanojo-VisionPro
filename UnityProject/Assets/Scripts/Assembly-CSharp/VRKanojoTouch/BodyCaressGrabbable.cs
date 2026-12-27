using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRKanojoTouch
{
	public class BodyCaressGrabbable : Grabbable
	{
		[SerializeField]
		private string parentName;

		[SerializeField]
		private BodyTouch.PART part;

		[SerializeField]
		private BodyTouch.SIDE side;

		[SerializeField]
		private string baseTransName;

		private Transform baseTrans;

		private Hand hand_;

		private Hand.HANDEDNESS handedness_ = Hand.HANDEDNESS.NONE;

		private BodyTouchManager bodyTouchMgr;

		private BodyTouch.USE use;

		private List<byte> m_proceduralClip = new List<byte>();

		[SerializeField]
		private float vibrationRate = 48f;

		public BodyTouch.PART Part
		{
			get
			{
				return part;
			}
		}

		public BodyTouch.SIDE Side
		{
			get
			{
				return side;
			}
		}

		public Transform BaseTrans
		{
			get
			{
				return baseTrans;
			}
		}

		public Collider GrabCollider { get; private set; }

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

		public void Setup(BodyTouchManager bodyTouchMgr, CharFemale charFemale_)
		{
			this.bodyTouchMgr = bodyTouchMgr;
			if (charFemale_.femaleBody.dictTransBone.ContainsKey(parentName))
			{
				Transform transform = charFemale_.femaleBody.dictTransBone[parentName];
				if (transform == null)
				{
					Debug.LogError("親無し");
					return;
				}
				Vector3 localPosition = base.transform.localPosition;
				Quaternion localRotation = base.transform.localRotation;
				Vector3 localScale = base.transform.localScale;
				base.transform.SetParent(transform);
				base.transform.localPosition = localPosition;
				base.transform.localRotation = localRotation;
				base.transform.localScale = localScale;
				if (charFemale_.femaleBody.dictTransBone.ContainsKey(parentName))
				{
					baseTrans = charFemale_.femaleBody.dictTransBone[baseTransName];
					if (baseTrans == null)
					{
						Debug.LogError("向き基準ボーン無し");
						return;
					}
				}
			}
			GrabCollider = GetComponent<Collider>();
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
			if (hand_ != null)
			{
				hand_.ForceRelease(this);
				hand_ = null;
				handedness_ = Hand.HANDEDNESS.NONE;
			}
			if (handedness_ != Hand.HANDEDNESS.NONE)
			{
				bodyTouchMgr.HandForceRelease(handedness_);
			}
			hand_ = hand;
			handedness_ = hand.Handedness;
			if (hand_ != null)
			{
				hand_.ChangeVisible(false);
			}
			GrabToCaress(hand, hand.Handedness);
			disableMaterial(false);
		}

		public void GrabBegin(Hand.HANDEDNESS handedness)
		{
			if (hand_ != null)
			{
				hand_.ForceRelease(this);
				hand_ = null;
				handedness_ = Hand.HANDEDNESS.NONE;
			}
			if (handedness_ != Hand.HANDEDNESS.NONE)
			{
				bodyTouchMgr.HandForceRelease(handedness_);
			}
			hand_ = null;
			handedness_ = handedness;
			if (hand_ != null)
			{
				hand_.ChangeVisible(false);
			}
			GrabToCaress(null, handedness);
			disableMaterial(false);
		}

		public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
		{
			GrabEnd();
		}

		public void GrabEnd()
		{
			bodyTouchMgr.Detach(this, handedness_, use);
			if (hand_ != null)
			{
				hand_.ChangeVisible(true);
				hand_ = null;
			}
			handedness_ = Hand.HANDEDNESS.NONE;
			Caress1st.HandTechniqueNow = false;
			disableMaterial(true);
			ChangeMaterial(false);
		}

		public void GrabToCaress(Hand hand, Hand.HANDEDNESS handedness)
		{
			int num = 0;
			if (Manager.Config.IntputData.controlType == 0)
			{
				num = Caress1st.NoneHandTechnique;
				Caress1st.HandTechniqueNow = true;
			}
			else
			{
				num = VK_Input.CaressTechnique(handedness);
			}
			if (num == 3)
			{
				use = BodyTouch.USE.TOUNGUE;
			}
			else
			{
				use = ((handedness != Hand.HANDEDNESS.L) ? BodyTouch.USE.HAND_R : BodyTouch.USE.HAND_L);
			}
			if (!bodyTouchMgr.Touch(hand, handedness, this, use, num) && (use == BodyTouch.USE.TOUNGUE || num != 0))
			{
				use = ((handedness != Hand.HANDEDNESS.L) ? BodyTouch.USE.HAND_R : BodyTouch.USE.HAND_L);
				num = 0;
				bodyTouchMgr.Touch(hand, handedness, this, use, num);
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected override void Start()
		{
			IsHint(Manager.Config.EtcData.HGuide);
		}

		private void Update()
		{
			if ((SceneManager.GetActiveScene().name.Equals("aibu") || SceneManager.GetActiveScene().name.Equals("VR_Houshi") || SceneManager.GetActiveScene().name.Equals("VR_Sonyu") || SceneManager.GetActiveScene().name.Equals("kiss")) && Manager.Config.EtcData.HGuide != base.m_isHint)
			{
				IsHint(Manager.Config.EtcData.HGuide);
			}
			PoseProc();
		}

		public bool PoseProc()
		{
			if (hand_ == null)
			{
				return false;
			}
			TrackedController controller = TrackedController.GetController(hand_.Handedness);
			Vector3 getLocalControllerVelocity = controller.GetLocalControllerVelocity;
			int num = (int)(Time.deltaTime * 320f);
			m_proceduralClip.Clear();
			byte item = (byte)(getLocalControllerVelocity.magnitude * vibrationRate);
			for (int i = 0; i < num; i++)
			{
				m_proceduralClip.Add(item);
			}
			controller.Vibration(m_proceduralClip.ToArray());
			return true;
		}
	}
}
