using System.Collections.Generic;
using Manager;
using UnityEngine;

public class InteractiveItemController
{
	public Dictionary<string, InteractiveItem> interactiveItem_parentControlDic_ = new Dictionary<string, InteractiveItem>();

	public List<InteractiveItem> interactiveItem_parentControlUseList_ = new List<InteractiveItem>();

	public void ParentControl_Add(string anim, string objName, string parent, string target, Vector3 pos, Vector3 rot, Vector3 scale)
	{
		bool flag = false;
		GameObject gameObject = null;
		InteractiveItem interactiveItem = new InteractiveItem();
		if (interactiveItem_parentControlDic_ == null)
		{
			interactiveItem_parentControlDic_ = new Dictionary<string, InteractiveItem>();
		}
		for (int i = 0; i < Singleton<Map>.Instance.TouchHitCollision_.lstObj.Count; i++)
		{
			if (Singleton<Map>.Instance.TouchHitCollision_.lstObj[i].name == objName)
			{
				gameObject = Singleton<Map>.Instance.TouchHitCollision_.lstObj[i];
			}
		}
		if (gameObject == null)
		{
			return;
		}
		interactiveItem.defParentName = gameObject.transform.parent.name;
		interactiveItem.defPos = gameObject.transform.localPosition;
		interactiveItem.defRot = gameObject.transform.localEulerAngles;
		interactiveItem.defScale = gameObject.transform.localScale;
		interactiveItem.useColl = false;
		interactiveItem.useGravity = false;
		interactiveItem.useKinematic = false;
		Collider component = gameObject.GetComponent<Collider>();
		if ((bool)component)
		{
			if ((bool)component.attachedRigidbody)
			{
				interactiveItem.useGravity = component.attachedRigidbody.useGravity;
				interactiveItem.useKinematic = component.attachedRigidbody.isKinematic;
			}
			interactiveItem.useColl = component.enabled;
		}
		interactiveItem.AnimName = anim;
		interactiveItem.curObj = objName;
		interactiveItem.parent = parent;
		interactiveItem.target = target;
		interactiveItem.pos = pos;
		interactiveItem.rot = rot;
		interactiveItem.scale = scale;
		if (!flag)
		{
			interactiveItem_parentControlDic_[anim] = interactiveItem;
		}
	}

	public InteractiveItem ParentControl_CheckAnim(string anim)
	{
		if (interactiveItem_parentControlDic_ == null)
		{
			return null;
		}
		if (interactiveItem_parentControlDic_.ContainsKey(anim))
		{
			if (interactiveItem_parentControlUseList_ != null)
			{
				interactiveItem_parentControlUseList_ = new List<InteractiveItem>();
			}
			interactiveItem_parentControlUseList_.Add(interactiveItem_parentControlDic_[anim]);
			return interactiveItem_parentControlDic_[anim];
		}
		return null;
	}

	public void ParentControl_reset()
	{
		if (interactiveItem_parentControlUseList_ == null || interactiveItem_parentControlUseList_.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < interactiveItem_parentControlUseList_.Count; i++)
		{
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			gameObject = GameObject.Find(interactiveItem_parentControlUseList_[i].curObj);
			gameObject2 = GameObject.Find(interactiveItem_parentControlUseList_[i].defParentName);
			if (!(gameObject != null) || !(gameObject2 != null))
			{
				continue;
			}
			gameObject.transform.parent = gameObject2.transform;
			gameObject.transform.localPosition = interactiveItem_parentControlUseList_[i].defPos;
			gameObject.transform.localEulerAngles = interactiveItem_parentControlUseList_[i].defRot;
			gameObject.transform.localScale = interactiveItem_parentControlUseList_[i].defScale;
			Collider component = gameObject.GetComponent<Collider>();
			if ((bool)component)
			{
				component.enabled = interactiveItem_parentControlUseList_[i].useColl;
				if ((bool)component.attachedRigidbody)
				{
					component.attachedRigidbody.useGravity = interactiveItem_parentControlUseList_[i].useGravity;
					component.attachedRigidbody.isKinematic = interactiveItem_parentControlUseList_[i].useKinematic;
				}
			}
		}
		interactiveItem_parentControlUseList_.Clear();
	}
}
