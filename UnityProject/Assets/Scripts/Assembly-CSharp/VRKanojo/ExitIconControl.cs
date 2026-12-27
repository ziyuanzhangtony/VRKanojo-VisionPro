using System;
using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class ExitIconControl : MonoBehaviour
	{
		[SerializeField]
		private bool goToTitle;

		[SerializeField]
		private bool nextADV = true;

		[SerializeField]
		private Animator IconAnimator_;

		[SerializeField]
		private AudioSource AudioSource_;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		public string JumpTag_ = string.Empty;

		public VRInteractiveItem M_InteractiveItem
		{
			get
			{
				return m_InteractiveItem;
			}
		}

		public event Action<ExitIconControl> OnButtonSelected;

		private void OnEnable()
		{
			m_InteractiveItem.OnOver += HandleOver;
			m_InteractiveItem.OnOut += HandleOut;
		}

		private void OnDisable()
		{
			m_InteractiveItem.OnOver -= HandleOver;
			m_InteractiveItem.OnOut -= HandleOut;
		}

		private void HandleOver()
		{
			if ((bool)IconAnimator_)
			{
				IconAnimator_.Play("Count");
			}
		}

		private void HandleOut()
		{
			if ((bool)IconAnimator_)
			{
				IconAnimator_.Play("Idle");
			}
		}

		public void OnGoToTitle()
		{
			if (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				return;
			}
			AudioSource_.Play();
			base.transform.parent.localScale = Vector3.zero;
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/systemse.unity3d", "MenuLoad", 0f, base.transform);
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			}
			if (goToTitle)
			{
				StartCoroutine(ActivateButton("Title"));
			}
			else
			{
				if (GlobalVRKanojo.isOmakeModePlay_)
				{
					nextADV = false;
				}
				else if (Singleton<ADV>.Instance.nextFile.Equals(string.Empty))
				{
					nextADV = false;
				}
				else
				{
					Singleton<ADV>.Instance.assetbundle = Singleton<ADV>.Instance.nextAssetbundle;
					Singleton<ADV>.Instance.file = Singleton<ADV>.Instance.nextFile;
					Singleton<ADV>.Instance.fileNo = Singleton<ADV>.Instance.nextFileNo;
					nextADV = true;
				}
				StartCoroutine(ActivateButton((!nextADV) ? "InteractiveRoute" : "VK_Adv"));
			}
			m_InteractiveItem.Click();
		}

		private IEnumerator ActivateButton(string sceneName)
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
				SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
			}
		}
	}
}
