using System;
using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class SelectionSlider : MonoBehaviour
	{
		private const string k_SliderMaterialPropertyName = "_SliderValue";

		[SerializeField]
		private float m_Duration = 2f;

		[SerializeField]
		private AudioSource m_Audio;

		[SerializeField]
		private AudioClip m_OnOverClip;

		[SerializeField]
		private AudioClip m_OnFilledClip;

		[SerializeField]
		private Slider m_Slider;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		[SerializeField]
		private VRInput m_VRInput;

		[SerializeField]
		private GameObject m_BarCanvas;

		[SerializeField]
		private Renderer m_Renderer;

		[SerializeField]
		private SelectionRadial m_SelectionRadial;

		[SerializeField]
		private UIFader m_UIFader;

		[SerializeField]
		private Collider m_Collider;

		[SerializeField]
		private bool m_DisableOnBarFill;

		[SerializeField]
		private bool m_DisappearOnBarFill;

		private bool m_BarFilled;

		private bool m_GazeOver;

		private float m_Timer;

		private Coroutine m_FillBarRoutine;

		public event Action OnBarFilled;

		private void OnEnable()
		{
			if ((bool)Singleton<Scene>.Instance && null != Singleton<Scene>.Instance.CameraRig_)
			{
				m_VRInput = Camera.main.GetComponent<VRInput>();
			}
			if (null != m_VRInput)
			{
				m_VRInput.OnDown += HandleDown;
				m_VRInput.OnUp += HandleUp;
			}
			m_InteractiveItem.OnOver += HandleOver;
			m_InteractiveItem.OnOut += HandleOut;
		}

		private void OnDisable()
		{
			m_VRInput.OnDown -= HandleDown;
			m_VRInput.OnUp -= HandleUp;
			m_InteractiveItem.OnOver -= HandleOver;
			m_InteractiveItem.OnOut -= HandleOut;
		}

		private void Update()
		{
			if ((bool)m_UIFader)
			{
				m_Collider.enabled = m_UIFader.Visible;
			}
		}

		public IEnumerator WaitForBarToFill()
		{
			if ((bool)m_BarCanvas && m_DisappearOnBarFill)
			{
				m_BarCanvas.SetActive(true);
			}
			m_BarFilled = false;
			m_Timer = 0f;
			SetSliderValue(0f);
			while (!m_BarFilled)
			{
				yield return null;
			}
			if ((bool)m_BarCanvas && m_DisappearOnBarFill)
			{
				m_BarCanvas.SetActive(false);
			}
		}

		private IEnumerator FillBar()
		{
			m_Timer = 0f;
			float fillTime = ((!(m_SelectionRadial != null)) ? m_Duration : m_SelectionRadial.SelectionDuration);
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
			m_BarFilled = true;
			if (OnBarFilled != null)
			{
				OnBarFilled();
			}
			m_Audio.clip = m_OnFilledClip;
			m_Audio.Play();
			if (m_DisableOnBarFill)
			{
				base.enabled = false;
			}
		}

		private void SetSliderValue(float sliderValue)
		{
			if ((bool)m_Slider)
			{
				m_Slider.value = sliderValue;
			}
			if ((bool)m_Renderer)
			{
				m_Renderer.sharedMaterial.SetFloat("_SliderValue", sliderValue);
			}
		}

		private void HandleDown()
		{
			if (m_GazeOver)
			{
				m_FillBarRoutine = StartCoroutine(FillBar());
			}
		}

		private void HandleUp()
		{
			if (m_FillBarRoutine != null)
			{
				StopCoroutine(m_FillBarRoutine);
			}
			m_Timer = 0f;
			SetSliderValue(0f);
		}

		private void HandleOver()
		{
			m_GazeOver = true;
			PlaySE();
		}

		private void HandleOut()
		{
			m_GazeOver = false;
			if (m_FillBarRoutine != null)
			{
				StopCoroutine(m_FillBarRoutine);
			}
			m_Timer = 0f;
			SetSliderValue(0f);
		}

		private void PlaySE()
		{
			if (null != Singleton<Manager.Sound>.Instance)
			{
				Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, "sound/data/systemse.unity3d", "MenuGazeOver", 0f);
			}
		}
	}
}
