using UnityEngine;

public class OVRFieldOfViewChange : MonoBehaviour
{
	[SerializeField]
	private Camera _ovrCamera;

	[SerializeField]
	private float _fov = 60f;

	private void Start()
	{
		_fov = _ovrCamera.fieldOfView;
	}

	private void Update()
	{
		_ovrCamera.fieldOfView = _fov;
	}
}
