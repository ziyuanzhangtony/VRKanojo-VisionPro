using UnityEngine;

public class CursorHit : MonoBehaviour
{
	public HeadLookController headLook;

	private float offset = 1.5f;

	private void LateUpdate()
	{
		if (Input.GetKey(KeyCode.UpArrow))
		{
			offset += Time.deltaTime;
		}
		if (Input.GetKey(KeyCode.DownArrow))
		{
			offset -= Time.deltaTime;
		}
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo))
		{
			base.transform.position = hitInfo.point + offset * Vector3.up;
		}
		headLook.target = base.transform.position;
	}
}
