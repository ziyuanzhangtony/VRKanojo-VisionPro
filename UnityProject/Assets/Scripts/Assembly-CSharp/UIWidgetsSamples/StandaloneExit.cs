using System.Collections;
using ADVSystem;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;

namespace UIWidgetsSamples
{
	public class StandaloneExit : MonoBehaviour
	{
		private void Start()
		{
		}

		public static IEnumerator GoToExit()
		{
			while (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return new WaitForSeconds(0.5f);
			}
			if (Singleton<Map>.IsInstance())
			{
				Singleton<Map>.Instance.objMap.SetActive(false);
			}
			if (Singleton<Character>.IsInstance())
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if ((bool)female)
				{
					Singleton<Character>.Instance.DeleteFemale(female);
				}
			}
			SceneManager.LoadScene("Exit");
		}

		public void Quit()
		{
			if (null != OVRInspector.instance && OVRInspector.instance.IsMenuActive())
			{
				OVRInspector.instance.Hide();
			}
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(false);
			CommandHelper.Instance.StartCoroutine(GoToExit());
		}
	}
}
