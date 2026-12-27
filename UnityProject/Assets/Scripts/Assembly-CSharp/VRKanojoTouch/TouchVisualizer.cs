using Manager;
using UnityEngine;

namespace VRKanojoTouch
{
	public class TouchVisualizer : MonoBehaviour
	{
		private enum DisplayMode
		{
			Hand = 0,
			Aibu1 = 1,
			Aibu2 = 2,
			Max = 3
		}

		[SerializeField]
		private DisplayMode m_displayMode;

		[SerializeField]
		private GameObject m_hand;

		[SerializeField]
		private GameObject m_Aibu1;

		[SerializeField]
		private GameObject m_Aibu2;

		private bool m_wasButtonDown;

		private void Awake()
		{
			ModeChange(m_displayMode);
		}

		private void Update()
		{
			DisplayMode displayMode = m_displayMode;
			bool decisionDown = VK_Input.DecisionDown;
			if (decisionDown && !m_wasButtonDown)
			{
				displayMode = (DisplayMode)((int)(m_displayMode + 1) % 3);
			}
			m_wasButtonDown = decisionDown;
			if (m_displayMode != displayMode)
			{
				ModeChange(displayMode);
			}
		}

		private void ModeChange(DisplayMode nextDisplayMode)
		{
			switch (nextDisplayMode)
			{
			case DisplayMode.Hand:
				m_hand.SetActive(true);
				m_Aibu1.SetActive(false);
				m_Aibu2.SetActive(false);
				break;
			case DisplayMode.Aibu1:
				m_hand.SetActive(false);
				m_Aibu1.SetActive(true);
				m_Aibu2.SetActive(false);
				break;
			case DisplayMode.Aibu2:
				m_hand.SetActive(false);
				m_Aibu1.SetActive(false);
				m_Aibu2.SetActive(true);
				break;
			}
			m_displayMode = nextDisplayMode;
		}
	}
}
