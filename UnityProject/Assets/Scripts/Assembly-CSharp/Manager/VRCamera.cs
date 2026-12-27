using UnityEngine;
using UnityEngine.XR;
using VRKanojoTouch;

namespace Manager
{
	public class VRCamera : Singleton<VRCamera>
	{
		public VRKanojoTouch.Hand MouseHand_;

		protected new void Awake()
		{
			if (CheckInstance())
			{
				Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		public void SetShowDeviceView()
		{
			XRSettings.showDeviceView = !XRSettings.showDeviceView;
		}

		public void VRDeviceReCenter()
		{
			switch (VR_Manager.Platform)
			{
			case VR_Manager.PLATFORM.OculusRift:
				OVRManager.display.RecenterPose();
				break;
			case VR_Manager.PLATFORM.OpenVR:
				SteamVR.instance.hmd.ResetSeatedZeroPose();
				break;
			default:
				InputTracking.Recenter();
				break;
			}
			VK_Input.RecenterMenuButton = false;
		}
	}
}
