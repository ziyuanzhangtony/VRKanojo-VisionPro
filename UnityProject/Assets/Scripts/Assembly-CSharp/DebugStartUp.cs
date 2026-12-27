using Manager;
using UnityEngine;
using UnityEngine.XR;
using VRKanojo;

public class DebugStartUp : MonoBehaviour
{
	private void Start()
	{
		CheckHMD();
	}

	private void Update()
	{
	}

	private bool CheckHMD()
	{
		bool flag = false;
		if (!XRSettings.isDeviceActive)
		{
			UnityAnalySet("NoHMD", true);
			if (Input.GetKey(KeyCode.Home))
			{
				Singleton<Game>.Instance.playCount++;
				GlobalVRKanojo.ForceMouse_ = true;
				return true;
			}
			return false;
		}
		if (!XRSettings.loadedDeviceName.Equals(string.Empty))
		{
			switch (XRSettings.loadedDeviceName)
			{
			case "Oculus":
				UnityAnalySet(XRSettings.loadedDeviceName, true);
				Singleton<Game>.Instance.playCount++;
				return true;
			case "OpenVR":
				UnityAnalySet(XRSettings.loadedDeviceName, true);
				Singleton<Game>.Instance.playCount++;
				return true;
			case "FOVE":
				UnityAnalySet(XRSettings.loadedDeviceName, true);
				Singleton<Game>.Instance.playCount++;
				return true;
			default:
				UnityAnalySet(XRSettings.loadedDeviceName, true);
				return false;
			}
		}
		UnityAnalySet("NoHMD2", true);
		return false;
	}

	private void UnityAnalySet(string Seg_, bool IsYes)
	{
	}
}
