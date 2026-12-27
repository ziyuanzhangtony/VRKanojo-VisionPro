using System.Collections;
using Manager;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class HMDReCenter : MonoBehaviour
	{
		public void ReCenter()
		{
			StartCoroutine(ReCenterWithDelay(1f));
		}

		private IEnumerator ReCenterWithDelay(float delay_)
		{
			yield return new WaitForSeconds(delay_);
			VK_Input.RecenterMenuButton = true;
		}
	}
}
