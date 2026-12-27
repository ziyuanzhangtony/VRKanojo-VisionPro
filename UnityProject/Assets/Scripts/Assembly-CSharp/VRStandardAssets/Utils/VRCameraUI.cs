using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace VRStandardAssets.Utils
{
	public class VRCameraUI : MonoBehaviour
	{
		[SerializeField]
		private Canvas m_Canvas;

		[Header("---For TextController--------------")]
		public Text Text_textText;

		public Localize Text_Localize_;

		public TypefaceAnimator Text_typefaceAnimator;

		private void Awake()
		{
			m_Canvas.enabled = true;
			m_Canvas.sortingOrder = 32767;
			Canvas.ForceUpdateCanvases();
		}
	}
}
