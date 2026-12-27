using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class Reticle : MonoBehaviour
	{
		[SerializeField]
		private bool m_UseNormal;

		[SerializeField]
		private Image m_Image;

		[SerializeField]
		private Transform m_ReticleTransform;

		[SerializeField]
		private Transform m_Camera;

		private Vector3 m_OriginalScale;

		private Quaternion m_OriginalRotation;

		public bool UseNormal
		{
			get
			{
				return m_UseNormal;
			}
			set
			{
				m_UseNormal = value;
			}
		}

		public Image M_Image
		{
			get
			{
				return m_Image;
			}
			set
			{
				m_Image = value;
			}
		}

		public Transform M_ReticleTransform
		{
			get
			{
				return m_ReticleTransform;
			}
			set
			{
				m_ReticleTransform = value;
			}
		}

		public Transform ReticleTransform
		{
			get
			{
				return m_ReticleTransform;
			}
		}

		private void Awake()
		{
			if (null != m_ReticleTransform)
			{
				m_OriginalScale = m_ReticleTransform.localScale;
				m_OriginalRotation = m_ReticleTransform.localRotation;
			}
		}

		public void Hide()
		{
			m_Image.enabled = false;
		}

		public void Show()
		{
			m_Image.enabled = true;
		}

		public void SetPosition()
		{
			GlobalVRKanojo.Reticle_ = false;
			if (null != m_ReticleTransform && m_ReticleTransform.gameObject.activeSelf)
			{
				m_ReticleTransform.gameObject.SetActive(false);
			}
		}

		public void SetPosition(RaycastHit hit)
		{
			GlobalVRKanojo.Reticle_ = true;
			if (null != m_ReticleTransform && !m_ReticleTransform.gameObject.activeSelf)
			{
				m_ReticleTransform.gameObject.SetActive(true);
			}
			m_ReticleTransform.position = hit.point;
			m_ReticleTransform.localScale = m_OriginalScale * hit.distance * 0.3f;
			if (m_UseNormal)
			{
				m_ReticleTransform.rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
			}
			else
			{
				m_ReticleTransform.localRotation = m_OriginalRotation;
			}
		}
	}
}
