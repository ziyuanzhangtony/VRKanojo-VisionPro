using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
	public Transform target;

	public Transform cam;

	public Vector3 offset = Vector3.zero;

	private float cameraRotSide;

	private float cameraRotUp;

	private float cameraRotSideCur;

	private float cameraRotUpCur;

	private float distance;

	private void Start()
	{
		cameraRotSide = base.transform.eulerAngles.y;
		cameraRotSideCur = base.transform.eulerAngles.y;
		cameraRotUp = base.transform.eulerAngles.x;
		cameraRotUpCur = base.transform.eulerAngles.x;
		distance = 0f - cam.localPosition.z;
	}

	private void Update()
	{
		if (Input.GetMouseButton(0))
		{
			cameraRotSide += Input.GetAxis("Mouse X") * 5f;
			cameraRotUp -= Input.GetAxis("Mouse Y") * 5f;
		}
		cameraRotSideCur = Mathf.LerpAngle(cameraRotSideCur, cameraRotSide, Time.deltaTime * 5f);
		cameraRotUpCur = Mathf.Lerp(cameraRotUpCur, cameraRotUp, Time.deltaTime * 5f);
		if (Input.GetMouseButton(1))
		{
			distance *= 1f - 0.1f * Input.GetAxis("Mouse Y");
		}
		distance *= 1f - 1f * Input.GetAxis("Mouse ScrollWheel");
		Vector3 position = target.position;
		base.transform.position = Vector3.Lerp(base.transform.position, position + offset, Time.deltaTime);
		base.transform.rotation = Quaternion.Euler(cameraRotUpCur, cameraRotSideCur, 0f);
		float num = Mathf.Lerp(0f - cam.transform.localPosition.z, distance, Time.deltaTime * 5f);
		cam.localPosition = -Vector3.forward * num;
	}
}
