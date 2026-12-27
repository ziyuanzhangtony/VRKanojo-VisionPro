using System;
using System.Collections;
using UnityEngine;

namespace VRKanojo.Utils
{
	public class UIFader : MonoBehaviour
	{
		[SerializeField]
		private float m_FadeSpeed = 1f;

		[SerializeField]
		private CanvasGroup[] m_GroupsToFade;

		private bool m_Fading;

		public bool Visible { get; private set; }

		public event Action OnFadeInComplete;

		public event Action OnFadeOutComplete;

		public IEnumerator WaitForFadeIn()
		{
			while (m_Fading)
			{
				yield return null;
			}
			yield return StartCoroutine(FadeIn());
		}

		public IEnumerator InteruptAndFadeIn()
		{
			StopAllCoroutines();
			yield return StartCoroutine(FadeIn());
		}

		public IEnumerator CheckAndFadeIn()
		{
			if (!m_Fading)
			{
				yield return StartCoroutine(FadeIn());
			}
		}

		public IEnumerator FadeIn()
		{
			m_Fading = true;
			float lowestAlpha;
			do
			{
				lowestAlpha = 1f;
				for (int i = 0; i < m_GroupsToFade.Length; i++)
				{
					m_GroupsToFade[i].alpha += m_FadeSpeed * Time.deltaTime;
					if (m_GroupsToFade[i].alpha < lowestAlpha)
					{
						lowestAlpha = m_GroupsToFade[i].alpha;
					}
				}
				yield return null;
			}
			while (lowestAlpha < 1f);
			if (OnFadeInComplete != null)
			{
				OnFadeInComplete();
			}
			m_Fading = false;
			Visible = true;
		}

		public IEnumerator WaitForFadeOut()
		{
			while (m_Fading)
			{
				yield return null;
			}
			yield return StartCoroutine(FadeOut());
		}

		public IEnumerator InteruptAndFadeOut()
		{
			StopAllCoroutines();
			yield return StartCoroutine(FadeOut());
		}

		public IEnumerator CheckAndFadeOut()
		{
			if (!m_Fading)
			{
				yield return StartCoroutine(FadeOut());
			}
		}

		public IEnumerator FadeOut()
		{
			m_Fading = true;
			float highestAlpha;
			do
			{
				highestAlpha = 0f;
				for (int i = 0; i < m_GroupsToFade.Length; i++)
				{
					m_GroupsToFade[i].alpha -= m_FadeSpeed * Time.deltaTime;
					if (m_GroupsToFade[i].alpha > highestAlpha)
					{
						highestAlpha = m_GroupsToFade[i].alpha;
					}
				}
				yield return null;
			}
			while (highestAlpha > 0f);
			if (OnFadeOutComplete != null)
			{
				OnFadeOutComplete();
			}
			m_Fading = false;
			Visible = false;
		}

		public void SetVisible()
		{
			for (int i = 0; i < m_GroupsToFade.Length; i++)
			{
				m_GroupsToFade[i].alpha = 1f;
			}
			Visible = true;
		}

		public void SetInvisible()
		{
			for (int i = 0; i < m_GroupsToFade.Length; i++)
			{
				m_GroupsToFade[i].alpha = 0f;
			}
			Visible = false;
		}
	}
}
