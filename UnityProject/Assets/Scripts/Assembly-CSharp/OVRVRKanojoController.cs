using Manager;
using UnityEngine;
using UnityEngine.XR;

public class OVRVRKanojoController : MonoBehaviour
{
	public float speedRotationIncrement = 0.05f;

	private void Start()
	{
		if (!Application.isEditor)
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}
		if ((bool)Singleton<VRCamera>.Instance)
		{
			Singleton<VRCamera>.Instance.VRDeviceReCenter();
		}
	}

	private void Update()
	{
		UpdateRecenterPose();
		if (Input.GetKeyDown(KeyCode.F11))
		{
			Screen.fullScreen = !Screen.fullScreen;
		}
		if (Input.GetKeyDown(KeyCode.M))
		{
			XRSettings.showDeviceView = !XRSettings.showDeviceView;
		}
	}

	private void UpdateRecenterPose()
	{
		if ((Input.GetKeyDown(KeyCode.R) || VK_Input.RecenterButtonDown) && (bool)Singleton<VRCamera>.Instance)
		{
			Singleton<VRCamera>.Instance.VRDeviceReCenter();
		}
	}
}
