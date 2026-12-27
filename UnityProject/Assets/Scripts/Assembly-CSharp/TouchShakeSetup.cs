using System.Collections.Generic;
using ASA;
using UnityEngine;
using VRKanojoTouch;

public class TouchShakeSetup : MonoBehaviour
{
	[SerializeField]
	private TouchShakeReaction shakeBustL;

	[SerializeField]
	private TouchShakeReaction shakeBustR;

	[SerializeField]
	private TouchShakeReaction shakeHips;

	[SerializeField]
	private string colliderName_BustL;

	[SerializeField]
	private string colliderName_BustR;

	[SerializeField]
	private string colliderName_Hip;

	private List<TouchShakeHit> hits = new List<TouchShakeHit>();

	public TouchShakeHand handColL;

	public TouchShakeHand handColR;

	public void Setup(CharFemale female)
	{
		TrackedController controller = TrackedController.GetController(Hand.HANDEDNESS.L);
		Hand component = controller.GetComponent<Hand>();
		Transform child = ASA_Utility.FindTransform(controller.transform.parent, "Hand_L_Null").GetChild(0);
		handColL.Setup(child, component);
		TrackedController controller2 = TrackedController.GetController(Hand.HANDEDNESS.R);
		component = controller2.GetComponent<Hand>();
		child = ASA_Utility.FindTransform(controller.transform.parent, "Hand_R_Null").GetChild(0);
		handColR.Setup(child, component);
		Transform transform = ASA_Utility.FindTransform(female.animBody.transform, colliderName_BustL);
		TouchShakeHit touchShakeHit = transform.gameObject.AddComponent<TouchShakeHit>();
		touchShakeHit.Setup(shakeBustL);
		hits.Add(touchShakeHit);
		transform = ASA_Utility.FindTransform(female.animBody.transform, colliderName_BustR);
		touchShakeHit = transform.gameObject.AddComponent<TouchShakeHit>();
		touchShakeHit.Setup(shakeBustR);
		hits.Add(touchShakeHit);
		transform = ASA_Utility.FindTransform(female.animBody.transform, colliderName_Hip);
		touchShakeHit = transform.gameObject.AddComponent<TouchShakeHit>();
		touchShakeHit.Setup(shakeHips);
		hits.Add(touchShakeHit);
	}

	private void OnDestroy()
	{
		foreach (TouchShakeHit hit in hits)
		{
			Object.Destroy(hit);
		}
	}
}
