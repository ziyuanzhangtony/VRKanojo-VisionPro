using System;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo.Utils
{
	public class PlatformDependentText : MonoBehaviour
	{
		[Serializable]
		public class PlatformTextPair
		{
			public RuntimePlatform m_Platform;

			[Multiline]
			public string m_Text;

			public PlatformTextPair(RuntimePlatform platform)
			{
				m_Platform = platform;
			}
		}

		[SerializeField]
		private Text m_TextComponent;

		[SerializeField]
		private PlatformTextPair[] m_PlatformTextPairs = new PlatformTextPair[4]
		{
			new PlatformTextPair(RuntimePlatform.OSXEditor),
			new PlatformTextPair(RuntimePlatform.WindowsEditor),
			new PlatformTextPair(RuntimePlatform.WindowsPlayer),
			new PlatformTextPair(RuntimePlatform.Android)
		};

		private void OnValidate()
		{
			if ((bool)m_TextComponent && !(m_TextComponent.text == string.Empty) && m_PlatformTextPairs != null && m_PlatformTextPairs.Length != 0 && !(m_PlatformTextPairs[0].m_Text != string.Empty))
			{
				m_PlatformTextPairs[0].m_Text = m_TextComponent.text;
			}
		}

		private void Awake()
		{
			for (int i = 0; i < m_PlatformTextPairs.Length; i++)
			{
				if (m_PlatformTextPairs[i].m_Platform == Application.platform)
				{
					m_TextComponent.text = m_PlatformTextPairs[i].m_Text;
				}
			}
		}
	}
}
