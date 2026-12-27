using System;
using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class CalibrationIconControl : MonoBehaviour
	{
		private enum State
		{
			Fade = 0,
			FadeNow = 1,
			Wait = 2,
			End = 3,
			EndFadeNow = 4,
			End2 = 5
		}

		private State state;

		[SerializeField]
		private Slider CalibrationIconSlider_;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		public string JumpTag_ = string.Empty;

		[SerializeField]
		private float m_Duration = 2f;

		[SerializeField]
		private AudioSource m_Audio;

		[SerializeField]
		private AudioClip m_OnOverClip;

		[SerializeField]
		private AudioClip m_OnFilledClip;

		private bool m_GazeOver;

		private float m_Timer;

		[SerializeField]
		private bool m_DisableOnBarFill;

		public VRInteractiveItem M_InteractiveItem
		{
			get
			{
				return m_InteractiveItem;
			}
		}

		public event Action<CalibrationIconControl> OnButtonSelected;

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
			m_GazeOver = true;
			if (m_GazeOver)
			{
				StartCoroutine(FillBar());
			}
		}

		private void HandleOut()
		{
			m_GazeOver = false;
		}

		public void OnGoToTitle()
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				Singleton<Manager.Sound>.Instance.StopBGM(2f);
				StartCoroutine(ActivateButton("Title"));
				m_InteractiveItem.Click();
			}
		}

		private IEnumerator ActivateButton(string sceneName)
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
				SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
			}
		}

		private void SetSliderValue(float sliderValue)
		{
			if ((bool)CalibrationIconSlider_)
			{
				CalibrationIconSlider_.value = sliderValue;
			}
		}

		private IEnumerator FillBar()
		{
			m_Timer = 0f;
			float fillTime = m_Duration;
			while (m_Timer < fillTime)
			{
				m_Timer += Time.deltaTime;
				SetSliderValue(m_Timer / fillTime);
				yield return null;
				if (m_GazeOver)
				{
					continue;
				}
				m_Timer = 0f;
				SetSliderValue(0f);
				yield break;
			}
			if (null != Singleton<Manager.Scene>.Instance.VRCameraFade_)
			{
				Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(false);
			}
			state = State.EndFadeNow;
			if (m_DisableOnBarFill)
			{
				base.enabled = false;
			}
		}

		private void Update()
		{
			switch (state)
			{
			case State.Fade:
				state = State.FadeNow;
				if (null != Singleton<Manager.Scene>.Instance.VRCameraFade_)
				{
					Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeIn(false);
				}
				break;
			case State.FadeNow:
				if (null != Singleton<Manager.Scene>.Instance.VRCameraFade_ && !Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
				{
					state = State.Wait;
				}
				break;
			case State.Wait:
				break;
			case State.EndFadeNow:
				if (null != Singleton<Manager.Scene>.Instance.VRCameraFade_ && !Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
				{
					state = State.End;
				}
				break;
			case State.End:
				if (null != Singleton<Manager.Scene>.Instance.VRCameraFade_ && !Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
				{
					state = State.End2;
					Debug.Log("LoadScene:" + JumpTag_);
					SceneManager.LoadScene(JumpTag_, LoadSceneMode.Single);
				}
				break;
			case State.End2:
				break;
			}
		}
	}
}
