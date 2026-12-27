using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class InputWarnings : MonoBehaviour
	{
		private const float k_ClickIsHoldTime = 0.5f;

		[SerializeField]
		private float m_WarningDisplayTime = 2f;

		[SerializeField]
		private bool m_ShowDoubleTapWarnings;

		[SerializeField]
		private string m_DoubleTapWarningMessage = "HOLD, DON'T TAP!";

		[SerializeField]
		private bool m_ShowSingleTapWarnings;

		[SerializeField]
		private string m_SingleTapWarningMessage = "HOLD, DON'T TAP!";

		[SerializeField]
		private Text m_WarningText;

		[SerializeField]
		private Image m_BackgroundImage;

		[SerializeField]
		private Transform m_TextTransform;

		[SerializeField]
		private Transform m_Camera;

		[SerializeField]
		private Reticle m_Reticle;

		[SerializeField]
		private VRInput m_VRInput;

		private Coroutine m_WarningCoroutine;

		private Coroutine m_SingleClickDelayCoroutine;

		private bool m_DisplayingWarning;

		private VRInput.SwipeDirection m_CurrentSwipe;

		private float m_DownTime;

		private Vector3 m_WarningPosition;

		private float m_ScaleMultiplier;

		private void Awake()
		{
			m_ScaleMultiplier = m_TextTransform.localScale.x / m_Reticle.ReticleTransform.localScale.x;
			m_WarningText.text = string.Empty;
			m_BackgroundImage.enabled = false;
		}

		private void OnEnable()
		{
			m_VRInput.OnDoubleClick += HandleDoubleClick;
			m_VRInput.OnClick += HandleClick;
			m_VRInput.OnSwipe += HandleSwipe;
			m_VRInput.OnDown += HandleDown;
		}

		private void OnDisable()
		{
			m_VRInput.OnDoubleClick -= HandleDoubleClick;
			m_VRInput.OnClick -= HandleClick;
			m_VRInput.OnSwipe -= HandleSwipe;
			m_VRInput.OnDown -= HandleDown;
		}

		private void HandleDoubleClick()
		{
			if (m_SingleClickDelayCoroutine != null)
			{
				StopCoroutine(m_SingleClickDelayCoroutine);
			}
			if (m_ShowDoubleTapWarnings)
			{
				m_WarningCoroutine = StartCoroutine(DisplayWarning(m_DoubleTapWarningMessage));
			}
		}

		private void HandleClick()
		{
			if (!(Time.time - m_DownTime >= 0.5f) && m_ShowSingleTapWarnings && m_CurrentSwipe == VRInput.SwipeDirection.NONE)
			{
				m_SingleClickDelayCoroutine = StartCoroutine(SingleClickCheckDelay());
			}
		}

		private void HandleSwipe(VRInput.SwipeDirection swipe)
		{
			m_CurrentSwipe = swipe;
		}

		private void HandleDown()
		{
			m_DownTime = Time.time;
		}

		private IEnumerator SingleClickCheckDelay()
		{
			yield return new WaitForSeconds(m_VRInput.DoubleClickTime);
			m_WarningCoroutine = StartCoroutine(DisplayWarning(m_SingleTapWarningMessage));
		}

		private IEnumerator DisplayWarning(string message)
		{
			if (!m_DisplayingWarning)
			{
				m_DisplayingWarning = true;
				m_WarningText.text = message;
				m_BackgroundImage.enabled = true;
				m_TextTransform.position = m_Reticle.ReticleTransform.position;
				m_TextTransform.rotation = Quaternion.LookRotation(m_Camera.forward);
				m_TextTransform.localScale = m_Reticle.ReticleTransform.localScale * m_ScaleMultiplier;
				yield return new WaitForSeconds(m_WarningDisplayTime);
				m_WarningText.text = string.Empty;
				m_BackgroundImage.enabled = false;
				m_DisplayingWarning = false;
			}
		}

		public void TurnOnDoubleTapWarnings()
		{
			if (!m_ShowDoubleTapWarnings)
			{
				m_ShowDoubleTapWarnings = true;
				if (m_WarningCoroutine != null)
				{
					StopCoroutine(m_WarningCoroutine);
				}
				m_WarningText.text = string.Empty;
			}
		}

		public void TurnOffDoubleTapWarnings()
		{
			m_ShowDoubleTapWarnings = false;
		}

		public void TurnOnSingleTapWarnings()
		{
			if (!m_ShowSingleTapWarnings)
			{
				m_ShowSingleTapWarnings = true;
				if (m_WarningCoroutine != null)
				{
					StopCoroutine(m_WarningCoroutine);
				}
				m_WarningText.text = string.Empty;
			}
		}

		public void TurnOffSingleTapWarnings()
		{
			m_ShowSingleTapWarnings = false;
		}
	}
}
