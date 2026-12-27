using UnityEngine;
using UnityEngine.XR;

namespace VRKanojo.Utils
{
	public class VRTrackingReset : MonoBehaviour
	{
		private void OnApplicationPause(bool pauseStatus)
		{
			InputTracking.Recenter();
		}
	}
}
