using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class SelectionRadial : MonoBehaviour
	{
		[SerializeField]
		private float m_SelectionDuration = 2f;

		[SerializeField]
		private bool m_HideOnStart = true;

		[SerializeField]
		private Image m_Selection;

		[SerializeField]
		private VRInput m_VRInput;

		private Coroutine m_SelectionFillRoutine;

		private bool m_IsSelectionRadialActive;

		private bool m_RadialFilled;

		public float SelectionDuration
		{
			get
			{
				return m_SelectionDuration;
			}
		}

		public event Action OnSelectionComplete;

		private void OnEnable()
		{
			m_VRInput.OnDown += HandleDown;
			m_VRInput.OnUp += HandleUp;
		}

		private void OnDisable()
		{
			m_VRInput.OnDown -= HandleDown;
			m_VRInput.OnUp -= HandleUp;
		}

		private void Start()
		{
			if (null != m_Selection)
			{
				m_Selection.fillAmount = 0f;
			}
			if (m_HideOnStart)
			{
				Hide();
			}
		}

		public void Show()
		{
			if (null != m_Selection)
			{
				m_Selection.gameObject.SetActive(true);
			}
			m_IsSelectionRadialActive = true;
		}

		public void Hide()
		{
			if (null != m_Selection)
			{
				m_Selection.gameObject.SetActive(false);
			}
			m_IsSelectionRadialActive = false;
			if (null != m_Selection)
			{
				m_Selection.fillAmount = 0f;
			}
		}

		private IEnumerator FillSelectionRadial()
		{
			m_RadialFilled = false;
			float timer = 0f;
			if (null != m_Selection)
			{
				m_Selection.fillAmount = 0f;
			}
			while (timer < m_SelectionDuration)
			{
				if (null != m_Selection)
				{
					m_Selection.fillAmount = timer / m_SelectionDuration;
				}
				timer += Time.deltaTime;
				yield return null;
			}
			if (null != m_Selection)
			{
				m_Selection.fillAmount = 1f;
			}
			m_IsSelectionRadialActive = false;
			m_RadialFilled = true;
			if (OnSelectionComplete != null)
			{
				OnSelectionComplete();
			}
		}

		public IEnumerator WaitForSelectionRadialToFill()
		{
			m_RadialFilled = false;
			Show();
			while (!m_RadialFilled)
			{
				yield return null;
			}
			Hide();
		}

		private void HandleDown()
		{
			if (m_IsSelectionRadialActive)
			{
				m_SelectionFillRoutine = StartCoroutine(FillSelectionRadial());
			}
		}

		private void HandleUp()
		{
			if (m_IsSelectionRadialActive)
			{
				if (m_SelectionFillRoutine != null)
				{
					StopCoroutine(m_SelectionFillRoutine);
				}
				if (null != m_Selection)
				{
					m_Selection.fillAmount = 0f;
				}
			}
		}
	}
}
