using UnityEngine;
using Utility;

public class FollowUI : MonoBehaviour
{
	private Vector3 prevPos;

	[SerializeField]
	private float moveK = 2f;

	[SerializeField]
	private float rotK = 2f;

	[SerializeField]
	private Vector3 setPos;

	private Vector3 pos = Vector3.zero;

	private Quaternion rot;

	private void Start()
	{
		prevPos = base.transform.position;
		rot = base.transform.rotation;
	}

	private void Update()
	{
		Vector3 vector = base.transform.parent.TransformPoint(setPos);
		Quaternion rotation = base.transform.parent.rotation;
		pos.x = Tween.Spring(pos.x, vector.x, moveK, Time.deltaTime);
		pos.y = Tween.Spring(pos.y, vector.y, moveK, Time.deltaTime);
		pos.z = Tween.Spring(pos.z, vector.z, moveK, Time.deltaTime);
		rot = Quaternion.Slerp(rot, rotation, rotK * Time.deltaTime);
		base.transform.position = pos;
		base.transform.rotation = rot;
	}
}
