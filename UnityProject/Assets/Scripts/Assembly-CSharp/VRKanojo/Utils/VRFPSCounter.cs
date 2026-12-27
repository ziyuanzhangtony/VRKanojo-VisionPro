using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class VRFPSCounter : MonoBehaviour
	{
		private const float k_SmoothingCoef = 0.1f;

		private float m_DeltaTime;

		private Text m_Text;

		private void Start()
		{
			m_Text = GetComponent<Text>();
		}

		private void Update()
		{
			m_DeltaTime += (Time.deltaTime - m_DeltaTime) * 0.1f;
			float f = 1f / m_DeltaTime;
			m_Text.text = Mathf.FloorToInt(f) + " fps";
			if (Input.GetKeyDown(KeyCode.F))
			{
				m_Text.enabled = !m_Text.enabled;
			}
		}
	}
}
