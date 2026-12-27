using System;
using System.Collections;
using Manager;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class VRCameraFade : MonoBehaviour
	{
		public enum Fade
		{
			In = 0,
			Out = 1
		}

		public Fade _Fade;

		[SerializeField]
		private Image m_FadeImage;

		[SerializeField]
		private AudioMixerSnapshot m_DefaultSnapshot;

		[SerializeField]
		private AudioMixerSnapshot m_FadedSnapshot;

		[SerializeField]
		private Color m_FadeColor = Color.white;

		[SerializeField]
		private float m_FadeDuration = 2f;

		[SerializeField]
		private bool m_FadeInOnSceneLoad;

		[SerializeField]
		private bool m_FadeInOnStart;

		[SerializeField]
		private VROverlay VROverlay_;

		private bool m_IsFading;

		private float m_FadeStartTime;

		private Color m_FadeOutColor;

		public bool IsFading
		{
			get
			{
				return m_IsFading;
			}
		}

		public Color SetFadeColor
		{
			get
			{
				return m_FadeColor;
			}
			set
			{
				m_FadeColor = value;
			}
		}

		public float SetFadeDuration
		{
			get
			{
				return m_FadeDuration;
			}
			set
			{
				m_FadeDuration = value;
			}
		}

		public Image M_FadeImage
		{
			get
			{
				return m_FadeImage;
			}
			set
			{
				m_FadeImage = value;
			}
		}

		public float M_FadeAlpha
		{
			get
			{
				return m_FadeImage.color.a;
			}
		}

		public VROverlay M_VROverlay
		{
			get
			{
				return VROverlay_;
			}
			set
			{
				VROverlay_ = value;
			}
		}

		public event Action OnFadeComplete;

		private void Awake()
		{
			SceneManager.sceneLoaded += SceneWasLoaded;
			if (null == m_FadeImage && !base.transform.FindChild("Fader"))
			{
				GameObject gameObject = null;
				gameObject = UnityEngine.Object.Instantiate((GameObject)Resources.Load("Prefabs/Fader", typeof(GameObject)));
				gameObject.name = "Fader";
				gameObject.transform.parent = Camera.main.transform;
				gameObject.GetComponent<Canvas>().worldCamera = Camera.main;
				m_FadeImage = gameObject.transform.FindChild("FadePanel").GetComponent<Image>();
			}
			if (null == VROverlay_ && !base.transform.FindChild("VROverlay"))
			{
				GameObject gameObject2 = null;
				gameObject2 = UnityEngine.Object.Instantiate((GameObject)Resources.Load("Prefabs/VROverlay", typeof(GameObject)));
				gameObject2.name = "VROverlay";
				gameObject2.transform.parent = Camera.main.transform;
				VROverlay_ = gameObject2.GetComponent<VROverlay>();
			}
			m_FadeOutColor = new Color(m_FadeColor.r, m_FadeColor.g, m_FadeColor.b, 0f);
			if (null != m_FadeImage)
			{
				m_FadeImage.enabled = true;
			}
		}

		private void Start()
		{
			if (m_FadeInOnStart)
			{
				if (null != m_FadeImage)
				{
					m_FadeImage.color = m_FadeColor;
				}
				FadeIn(true);
			}
		}

		private void SceneWasLoaded(UnityEngine.SceneManagement.Scene scenename, LoadSceneMode SceneMode)
		{
			if (m_FadeInOnSceneLoad)
			{
				if (null != m_FadeImage)
				{
					m_FadeImage.color = m_FadeColor;
				}
				FadeIn(true);
			}
		}

		public void FadeOut(bool fadeAudio)
		{
			FadeOut(m_FadeDuration, fadeAudio);
		}

		public void FadeOut(float duration, bool fadeAudio)
		{
			if (!m_IsFading)
			{
				_Fade = Fade.Out;
				if (null != OVRInspector.instance && OVRInspector.instance.IsMenuActive())
				{
					OVRInspector.instance.Hide();
				}
				StartCoroutine(BeginFadeOut(m_FadeOutColor, m_FadeColor, duration));
			}
		}

		public void FadeIn(bool fadeAudio)
		{
			FadeIn(m_FadeDuration, fadeAudio);
		}

		public void FadeIn(float duration, bool fadeAudio)
		{
			if (!m_IsFading)
			{
				_Fade = Fade.In;
				StartCoroutine(BeginFade(m_FadeColor, m_FadeOutColor, duration));
				if ((bool)m_DefaultSnapshot && fadeAudio)
				{
					m_DefaultSnapshot.TransitionTo(duration);
				}
			}
		}

		public IEnumerator BeginFadeOut(bool fadeAudio)
		{
			if (Singleton<Voice>.Instance.isPreLoad)
			{
				yield return null;
			}
			yield return StartCoroutine(BeginFadeOut(m_FadeOutColor, m_FadeColor, m_FadeDuration));
		}

		public IEnumerator BeginFadeOut(float duration, bool fadeAudio)
		{
			yield return StartCoroutine(BeginFadeOut(m_FadeOutColor, m_FadeColor, duration));
		}

		public IEnumerator BeginFadeIn(bool fadeAudio)
		{
			yield return StartCoroutine(BeginFade(m_FadeColor, m_FadeOutColor, m_FadeDuration));
		}

		public IEnumerator BeginFadeIn(float duration, bool fadeAudio)
		{
			yield return StartCoroutine(BeginFade(m_FadeColor, m_FadeOutColor, duration));
		}

		private IEnumerator BeginFade(Color startCol, Color endCol, float duration)
		{
			_Fade = Fade.In;
			m_IsFading = true;
			float timer = 0f;
			while (timer <= duration)
			{
				if (null != VROverlay_ && 0.3f < timer)
				{
					VROverlay_.gameObject.SetActive(false);
				}
				m_FadeImage.color = Color.Lerp(startCol, endCol, timer / duration);
				timer += Time.deltaTime;
				yield return null;
			}
			m_FadeImage.color = endCol;
			m_IsFading = false;
			if (OnFadeComplete != null)
			{
				OnFadeComplete();
			}
		}

		private IEnumerator BeginFadeOut(Color startCol, Color endCol, float duration)
		{
			_Fade = Fade.Out;
			m_IsFading = true;
			float timer = 0f;
			while (timer <= duration)
			{
				m_FadeImage.color = Color.Lerp(startCol, endCol, timer / duration);
				timer += Time.deltaTime;
				yield return null;
			}
			if (null != OVRInspector.instance && OVRInspector.instance.IsMenuActive())
			{
				OVRInspector.instance.Hide();
			}
			if (Singleton<Manager.Scene>.IsInstance() && null != Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_)
			{
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.Play("off");
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.Play("off");
				Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_.Play("off");
			}
			if (null != VROverlay_)
			{
				VROverlay_.gameObject.SetActive(true);
			}
			m_FadeImage.color = endCol;
			m_IsFading = false;
			if (OnFadeComplete != null)
			{
				OnFadeComplete();
			}
		}
	}
}
