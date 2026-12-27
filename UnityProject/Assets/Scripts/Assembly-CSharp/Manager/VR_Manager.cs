using ASA;
using UnityEngine;
using UnityEngine.XR;

namespace Manager
{
	public static class VR_Manager
	{
		public enum PLATFORM
		{
			UNKNOWN = -1,
			OculusRift = 0,
			OpenVR = 1,
			NUM = 2
		}

		public static PLATFORM Platform { get; private set; }

		public static Transform CenterEye { get; private set; }

		public static Transform TrackingRoot { get; private set; }

		public static Transform PhoneTarget { get; private set; }

		public static void CheckDevice()
		{
			string[] array = new string[2] { "Oculus", "OpenVR" };
			if (!XRSettings.isDeviceActive)
			{
				return;
			}
			Platform = PLATFORM.UNKNOWN;
			for (int i = 0; i < array.Length; i++)
			{
				if (XRSettings.loadedDeviceName.IndexOf(array[i]) != -1)
				{
					Platform = (PLATFORM)i;
					break;
				}
			}
		}

		public static void Setup(GameObject oculusRoot, GameObject viveRoot)
		{
			oculusRoot.SetActive(false);
			viveRoot.SetActive(false);
			if (Platform == PLATFORM.OculusRift)
			{
				oculusRoot.SetActive(true);
				TrackingRoot = oculusRoot.transform;
				CenterEye = ASA_Utility.FindTransform(TrackingRoot, "CenterEyeAnchor");
				PhoneTarget = ASA_Utility.FindTransform(CenterEye, "PhoneTarget");
			}
			else if (Platform == PLATFORM.OpenVR)
			{
				viveRoot.SetActive(true);
				TrackingRoot = viveRoot.transform;
				CenterEye = ASA_Utility.FindTransform(TrackingRoot, "Camera (eye)");
				PhoneTarget = ASA_Utility.FindTransform(CenterEye, "PhoneTarget");
			}
		}
	}
}
