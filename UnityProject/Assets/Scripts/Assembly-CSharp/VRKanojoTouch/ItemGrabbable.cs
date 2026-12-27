using System;
using Manager;
using UnityEngine;
using UnityEngine.Events;
using VRKanojo;

namespace VRKanojoTouch
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(BoxCollider))]
	public class ItemGrabbable : Grabbable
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
			if (!Manager.Config.DebugStatus.ThrowFlag_)
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if (null != female)
				{
					GameObject gameObject = null;
					switch (GlobalVRKanojo.ItemGrabbableType_)
					{
					case 0:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = ListTypeFbxComponent_.ltfData.DefaultParent;
							gameObject = female.GetReferenceInfo((CharReference.RefObjKey)(int)Enum.Parse(typeof(CharReference.RefObjKey), ListTypeFbxComponent_.ltfData.Parent));
						}
						else
						{
							base.transform.SetParent(DefParentInfo_);
						}
						break;
					case 1:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Head.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Head);
						break;
					case 2:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Megane.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Megane);
						break;
					case 3:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Hand_R.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Hand_R);
						break;
					case 4:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Hand_L.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Hand_L);
						break;
					case 5:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Neck.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Neck);
						break;
					case 6:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Tikubi_R.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Tikubi_R);
						break;
					case 7:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Tikubi_L.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Tikubi_L);
						break;
					case 8:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.AP_Chest.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.AP_Chest);
						break;
					case 9:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = CharReference.RefObjKey.H_Kokan.ToString();
						}
						gameObject = female.GetReferenceInfo(CharReference.RefObjKey.H_Kokan);
						break;
					case 10:
						if (null != ListTypeFbxComponent_)
						{
							ListTypeFbxComponent_.ltfData.Parent = "None";
							base.transform.SetParent(null);
						}
						else
						{
							base.transform.SetParent(null);
						}
						break;
					}
					if (null != gameObject)
					{
						base.transform.SetParent(gameObject.transform);
					}
				}
			}
			onGrip.Invoke(false);
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected override void Start()
		{
			base.Start();
			ListTypeFbxComponent_ = GetComponent<ListTypeFbxComponent>();
		}

		private void Update()
		{
		}
	}
}
