using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRKanojo.Utils
{
	public class ReturnToMainMenu : MonoBehaviour
	{
		[SerializeField]
		private string m_MenuSceneName = "MainMenu";

		[SerializeField]
		private VRInput m_VRInput;

		[SerializeField]
		private VRCameraFade m_VRCameraFade;

		private void OnEnable()
		{
			m_VRInput.OnCancel += HandleCancel;
		}

		private void OnDisable()
		{
			m_VRInput.OnCancel -= HandleCancel;
		}

		private void HandleCancel()
		{
			StartCoroutine(FadeToMenu());
		}

		private IEnumerator FadeToMenu()
		{
			yield return StartCoroutine(m_VRCameraFade.BeginFadeOut(true));
			SceneManager.LoadScene(m_MenuSceneName, LoadSceneMode.Single);
		}
	}
}
