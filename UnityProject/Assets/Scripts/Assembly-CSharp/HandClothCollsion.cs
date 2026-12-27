using UnityEngine;

public class HandClothCollsion : MonoBehaviour
{
	private void OnCollisionEnter(Collision collision)
	{
		Debug.Log(collision.gameObject.name);
	}

	private void OnTriggerEnter(Collider otherCollider)
	{
		Debug.Log(otherCollider.name);
	}
}
