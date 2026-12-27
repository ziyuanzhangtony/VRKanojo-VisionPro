using System.Collections;
using ADVSystem;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRKanojo
{
	public class UILeftPanelControl : MonoBehaviour
	{
		public static IEnumerator GoToTitle()
		{
			while (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return new WaitForSeconds(0.5f);
			}
			SceneManager.LoadSceneAsync("Title");
		}

		public void GoTitle()
		{
			if (!SceneManager.GetActiveScene().name.Equals("Title") && !Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				if (null != OVRInspector.instance && OVRInspector.instance.IsMenuActive())
				{
					OVRInspector.instance.Hide();
				}
				Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(false);
				CommandHelper.Instance.StartCoroutine(GoToTitle());
			}
		}
	}
}
