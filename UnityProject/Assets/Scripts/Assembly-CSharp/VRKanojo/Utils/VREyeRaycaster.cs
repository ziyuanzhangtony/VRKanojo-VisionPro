using System;
using Manager;
using UnityEngine;

namespace VRKanojo.Utils
{
	public class VREyeRaycaster : MonoBehaviour
	{
		[SerializeField]
		private Transform m_Camera;

		[SerializeField]
		private LayerMask m_ExclusionLayers;

		[SerializeField]
		private Reticle m_Reticle;

		[SerializeField]
		private VRInput m_VrInput;

		[SerializeField]
		private bool m_ShowDebugRay;

		[SerializeField]
		private float m_DebugRayLength = 5f;

		[SerializeField]
		private float m_DebugRayDuration = 1f;

		[SerializeField]
		private float m_RayLength = 500f;

		private VRInteractiveItem m_CurrentInteractible;

		private VRInteractiveItem m_LastInteractible;

		public Transform M_Camera
		{
			get
			{
				return m_Camera;
			}
			set
			{
				m_Camera = value;
			}
		}

		public LayerMask M_ExclusionLayers
		{
			get
			{
				return m_ExclusionLayers;
			}
			set
			{
				m_ExclusionLayers = value;
			}
		}

		public VRInput M_VrInput
		{
			get
			{
				return m_VrInput;
			}
			set
			{
				m_VrInput = value;
			}
		}

		public VRInteractiveItem CurrentInteractible
		{
			get
			{
				return m_CurrentInteractible;
			}
		}

		public event Action<RaycastHit> OnRaycasthit;

		public void SetVRControllerType()
		{
			if (Manager.Config.IntputData.controlType == 0)
			{
				M_ExclusionLayers = -1 - ((1 << LayerMask.NameToLayer("H_PosiChangeCollider")) | (1 << LayerMask.NameToLayer("VRRaycast")) | (1 << LayerMask.NameToLayer("VRRaycastCommand")) | (1 << LayerMask.NameToLayer("TouchCollider")));
			}
			else
			{
				M_ExclusionLayers = -1 - (1 << LayerMask.NameToLayer("VRRaycastCommand"));
			}
		}

		private void OnEnable()
		{
			SetVRControllerType();
			m_VrInput.OnClick += HandleClick;
			m_VrInput.OnDoubleClick += HandleDoubleClick;
			m_VrInput.OnUp += HandleUp;
			m_VrInput.OnDown += HandleDown;
		}

		private void OnDisable()
		{
			m_VrInput.OnClick -= HandleClick;
			m_VrInput.OnDoubleClick -= HandleDoubleClick;
			m_VrInput.OnUp -= HandleUp;
			m_VrInput.OnDown -= HandleDown;
		}

		private void Update()
		{
			EyeRaycast();
		}

		private void EyeRaycast()
		{
			if (m_ShowDebugRay)
			{
			}
			Ray ray = new Ray(m_Camera.position, m_Camera.forward);
			RaycastHit hitInfo;
			if (Physics.Raycast(ray, out hitInfo, m_RayLength, ~(int)m_ExclusionLayers))
			{
				VRInteractiveItem component = hitInfo.collider.GetComponent<VRInteractiveItem>();
				if (!(null != component))
				{
					return;
				}
				float num = Vector3.Distance(m_Camera.position, hitInfo.collider.transform.position);
				Vector3 direction = m_Camera.transform.TransformDirection(Vector3.forward) * num;
				bool flag = false;
				RaycastHit[] array = Physics.RaycastAll(m_Camera.position, direction, num);
				for (int i = 0; i < array.Length; i++)
				{
					if (!array[i].collider.name.Equals(hitInfo.collider.name) && array[i].transform.gameObject.layer != 11)
					{
						flag = true;
					}
				}
				if (flag)
				{
					DeactiveLastInteractible();
					m_CurrentInteractible = null;
					if ((bool)m_Reticle)
					{
						m_Reticle.SetPosition();
					}
					return;
				}
				m_CurrentInteractible = component;
				if ((bool)component && component != m_LastInteractible)
				{
					component.Over();
				}
				if (component != m_LastInteractible)
				{
					DeactiveLastInteractible();
				}
				m_LastInteractible = component;
				if ((bool)m_Reticle)
				{
					m_Reticle.SetPosition(hitInfo);
				}
				if (OnRaycasthit != null)
				{
					OnRaycasthit(hitInfo);
				}
			}
			else
			{
				DeactiveLastInteractible();
				m_CurrentInteractible = null;
				if ((bool)m_Reticle)
				{
					m_Reticle.SetPosition();
				}
			}
		}

		private void DeactiveLastInteractible()
		{
			if (!(m_LastInteractible == null))
			{
				m_LastInteractible.Out();
				m_LastInteractible = null;
			}
		}

		private void HandleUp()
		{
			if (m_CurrentInteractible != null)
			{
				m_CurrentInteractible.Up();
			}
		}

		private void HandleDown()
		{
			if (m_CurrentInteractible != null)
			{
				m_CurrentInteractible.Down();
			}
		}

		private void HandleClick()
		{
			if (m_CurrentInteractible != null)
			{
				m_CurrentInteractible.Click();
			}
		}

		private void HandleDoubleClick()
		{
			if (m_CurrentInteractible != null)
			{
				m_CurrentInteractible.DoubleClick();
			}
		}
	}
}
