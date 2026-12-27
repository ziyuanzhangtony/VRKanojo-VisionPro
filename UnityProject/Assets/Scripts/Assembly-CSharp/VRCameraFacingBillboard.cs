using UnityEngine;

public class VRCameraFacingBillboard : MonoBehaviour
{
	public Camera m_Camera;

	private void Update()
	{
		base.transform.LookAt(base.transform.position + m_Camera.transform.rotation * Vector3.forward, m_Camera.transform.rotation * Vector3.up);
	}
}
