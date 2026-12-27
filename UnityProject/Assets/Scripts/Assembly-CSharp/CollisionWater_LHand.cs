using UnityEngine;

public class CollisionWater_LHand : MonoBehaviour
{
	public GameObject oLHandObj;

	public GameObject oLHandDammyObj;

	private void Start()
	{
	}

	private void Update()
	{
		if (oLHandObj == null)
		{
			vInit();
		}
		if (oLHandObj != null)
		{
			oLHandDammyObj.transform.position = oLHandObj.transform.position;
			oLHandDammyObj.transform.rotation = oLHandObj.transform.rotation;
		}
	}

	private void vInit()
	{
		if (oLHandObj == null)
		{
			oLHandObj = GameObject.Find("Hand_L_Null");
		}
		if (oLHandDammyObj == null)
		{
			oLHandDammyObj = GameObject.Find("WaterCollision_LHand");
		}
	}
}
