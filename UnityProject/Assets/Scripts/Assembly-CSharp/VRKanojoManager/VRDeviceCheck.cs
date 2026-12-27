namespace VRKanojoManager
{
	public class VRDeviceCheck : Singleton<VRDeviceCheck>
	{
		public bool HMDAcquired_;

		private void OVRManager_HMDAcquired()
		{
			HMDAcquired_ = true;
		}

		private void OVRManager_HMDLost()
		{
		}

		private void OVRManager_TrackingAcquired()
		{
		}

		private void OVRManager_TrackingLost()
		{
		}

		private void OVRManager_HSWDismissed()
		{
		}

		private void OVRManager_HMDMounted()
		{
		}

		private void OVRManager_HMDUnmounted()
		{
		}

		private void OnEnable()
		{
			OVRManager.HMDAcquired += OVRManager_HMDAcquired;
			OVRManager.HMDLost += OVRManager_HMDLost;
			OVRManager.TrackingAcquired += OVRManager_TrackingAcquired;
			OVRManager.TrackingLost += OVRManager_TrackingLost;
			OVRManager.HMDUnmounted += OVRManager_HMDUnmounted;
			OVRManager.HMDMounted += OVRManager_HMDMounted;
		}

		private void OnDisable()
		{
			OVRManager.HMDAcquired -= OVRManager_HMDAcquired;
			OVRManager.HMDLost -= OVRManager_HMDLost;
			OVRManager.TrackingAcquired -= OVRManager_TrackingAcquired;
			OVRManager.TrackingLost -= OVRManager_TrackingLost;
			OVRManager.HMDUnmounted -= OVRManager_HMDUnmounted;
			OVRManager.HMDMounted -= OVRManager_HMDMounted;
		}
	}
}
