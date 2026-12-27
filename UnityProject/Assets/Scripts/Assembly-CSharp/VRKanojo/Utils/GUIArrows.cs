using UnityEngine;

namespace VRKanojo.Utils
{
	public class GUIArrows : MonoBehaviour
	{
		private const string k_MaterialPropertyName = "_Alpha";

		[SerializeField]
		private float m_FadeDuration = 0.5f;

		[SerializeField]
		private float m_ShowAngle = 60f;

		[SerializeField]
		private Transform m_DesiredDirection;

		[SerializeField]
		private Transform m_Camera;

		[SerializeField]
		private Renderer[] m_ArrowRenderers;

		private float m_CurrentAlpha;

		private float m_TargetAlpha;

		private float m_FadeSpeed;

		private void Start()
		{
			m_FadeSpeed = 1f / m_FadeDuration;
			if (null == m_Camera)
			{
				m_Camera = Camera.main.transform;
			}
		}

		private void Update()
		{
			Vector3 vector = ((!(m_DesiredDirection == null)) ? m_DesiredDirection.forward : Vector3.forward);
			Vector3 normalized = Vector3.ProjectOnPlane(m_Camera.forward, Vector3.up).normalized;
			base.transform.position = new Vector3(base.transform.position.x, m_Camera.position.y, base.transform.position.z);
			float num = Vector3.Angle(vector, normalized);
			m_TargetAlpha = ((!(num > m_ShowAngle)) ? 0f : 1f);
			m_CurrentAlpha = Mathf.MoveTowards(m_CurrentAlpha, m_TargetAlpha, m_FadeSpeed * Time.deltaTime);
			for (int i = 0; i < m_ArrowRenderers.Length; i++)
			{
				m_ArrowRenderers[i].material.SetFloat("_Alpha", m_CurrentAlpha);
			}
		}

		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		public void Show()
		{
			base.gameObject.SetActive(true);
		}
	}
}
