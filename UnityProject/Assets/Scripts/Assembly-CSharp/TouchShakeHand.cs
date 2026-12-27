using System.Collections.Generic;
using UnityEngine;
using VRKanojoTouch;

public class TouchShakeHand : MonoBehaviour
{
	public BodyTouch.SIDE side;

	private Transform syncRoot;

	private Hand hand;

	private List<SyncHierarchySet> list = new List<SyncHierarchySet>();

	public float clampMin = 0.1f;

	public float clampMax = 2f;

	public float powMin = 5f;

	public float powMax = 64f;

	public float lenMin = 10f;

	public float lenMax = 32f;

	private void Start()
	{
	}

	public void Setup(Transform syncRoot, Hand hand)
	{
		this.syncRoot = syncRoot;
		this.hand = hand;
		int childCount = syncRoot.childCount;
		int childCount2 = base.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = syncRoot.GetChild(i);
			for (int j = 0; j < childCount2; j++)
			{
				Transform child2 = base.transform.GetChild(j);
				if (child.name == child2.name)
				{
					Setup_Child(child, child2);
				}
			}
		}
	}

	private void Setup_Child(Transform src, Transform dst)
	{
		list.Add(new SyncHierarchySet(src, dst));
		int childCount = src.childCount;
		int childCount2 = dst.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = src.GetChild(i);
			for (int j = 0; j < childCount2; j++)
			{
				Transform child2 = dst.GetChild(j);
				if (child.name == child2.name)
				{
					Setup_Child(child, child2);
				}
			}
		}
	}

	private void LateUpdate()
	{
		if (!(null != syncRoot))
		{
			return;
		}
		base.transform.position = syncRoot.position;
		base.transform.rotation = syncRoot.rotation;
		base.transform.localScale = syncRoot.localScale;
		if (list == null || 0 >= list.Count)
		{
			return;
		}
		foreach (SyncHierarchySet item in list)
		{
			item.Update();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(hand == null) && syncRoot.gameObject.activeInHierarchy)
		{
			TouchShakeHit component = other.GetComponent<TouchShakeHit>();
			if (component != null)
			{
				Hand.HANDEDNESS handedness = ((side != BodyTouch.SIDE.L) ? Hand.HANDEDNESS.R : Hand.HANDEDNESS.L);
				Vector3 getWorldControllerVelocity = TrackedController.GetController(handedness).GetWorldControllerVelocity;
				component.Shake(this, base.transform.position, getWorldControllerVelocity);
			}
		}
	}

	public void Vibration(float pow)
	{
		float value = Mathf.InverseLerp(clampMin, clampMax, pow);
		value = Mathf.Clamp01(value);
		int num = (int)Mathf.Lerp(lenMin, lenMax, value);
		byte b = (byte)Mathf.Lerp(powMin, powMax, value);
		byte[] array = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = b;
		}
		Hand.HANDEDNESS handedness = ((side != BodyTouch.SIDE.L) ? Hand.HANDEDNESS.R : Hand.HANDEDNESS.L);
		TrackedController controller = TrackedController.GetController(handedness);
		controller.Vibration(array);
	}
}
