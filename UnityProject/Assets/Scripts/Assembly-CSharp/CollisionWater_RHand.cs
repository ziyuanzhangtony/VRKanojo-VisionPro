using UnityEngine;

public class CollisionWater_RHand : MonoBehaviour
{
	public GameObject oRHandObj;

	public GameObject oRHandDammyObj;

	public Vector3 lastRHandPosition = default(Vector3);

	private void Start()
	{
	}

	private void Update()
	{
		if (oRHandObj == null)
		{
			vInit();
		}
		if (oRHandObj != null)
		{
			oRHandDammyObj.transform.position = oRHandObj.transform.position;
			oRHandDammyObj.transform.rotation = oRHandObj.transform.rotation;
			lastRHandPosition = oRHandObj.transform.position;
		}
	}

	private void LateUpdate()
	{
		lastRHandPosition = oRHandObj.transform.position;
	}

	private void vInit()
	{
		if (oRHandObj == null)
		{
			oRHandObj = GameObject.Find("Hand_R_Null");
		}
		if (oRHandDammyObj == null)
		{
			oRHandDammyObj = GameObject.Find("WaterCollision_RHand");
		}
	}

	private void OnCollisionEnter(Collision col)
	{
		if (!(col.collider.tag != "Water") && col.collider.name == "Collider_WaterSurface")
		{
			Debug.Log("OnCllisionEnter");
		}
	}
}
