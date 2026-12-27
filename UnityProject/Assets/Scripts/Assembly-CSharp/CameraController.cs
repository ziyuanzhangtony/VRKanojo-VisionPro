using UnityEngine;

public class CameraController : MonoBehaviour
{
	private Vector3 prevPosition;

	private void Start()
	{
		base.transform.LookAt(base.transform.parent.position);
	}

	private void Update()
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			base.transform.localPosition *= Mathf.Max(0.1f, 1f - axis);
		}
		Vector3 mousePosition = Input.mousePosition;
		if (Input.GetMouseButton(1))
		{
			Vector3 vector = mousePosition - prevPosition;
			if (0f < vector.magnitude)
			{
				Transform parent = base.transform.parent;
				parent.RotateAround(parent.position, Vector3.up, vector.x);
				parent.RotateAround(parent.position, parent.right, 0f - vector.y);
			}
		}
		prevPosition = mousePosition;
	}
}
