using UnityEngine;

namespace VRKanojo.Utils
{
	public class UIMovement : MonoBehaviour
	{
		[SerializeField]
		private bool m_LookatCamera = true;

		[SerializeField]
		private Transform m_UIElement;

		[SerializeField]
		private Transform m_Camera;

		[SerializeField]
		private bool m_RotateWithCamera;

		[SerializeField]
		private float m_FollowSpeed = 10f;

		private float m_DistanceFromCamera;

		private void Start()
		{
			m_DistanceFromCamera = Vector3.Distance(m_UIElement.position, m_Camera.position);
		}

		private void Update()
		{
			if (m_LookatCamera)
			{
				m_UIElement.rotation = Quaternion.LookRotation(m_UIElement.position - m_Camera.position);
			}
			if (m_RotateWithCamera)
			{
				Vector3 normalized = Vector3.ProjectOnPlane(m_Camera.forward, Vector3.up).normalized;
				Vector3 b = m_Camera.position + normalized * m_DistanceFromCamera;
				b = Vector3.Lerp(m_UIElement.position, b, m_FollowSpeed * Time.deltaTime);
				b.y = m_UIElement.position.y;
				m_UIElement.position = b;
			}
		}
	}
}
