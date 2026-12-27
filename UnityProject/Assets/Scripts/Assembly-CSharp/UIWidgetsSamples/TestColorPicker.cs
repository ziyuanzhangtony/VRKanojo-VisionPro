using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class TestColorPicker : MonoBehaviour
	{
		[SerializeField]
		public ColorPicker ColorPicker;

		[SerializeField]
		public Image Image;

		public void UpdateColor()
		{
			if (!(Image == null) && !(ColorPicker == null))
			{
				Image.color = ColorPicker.Color;
			}
		}

		public void SetColor()
		{
			ColorPicker.Color = Color.cyan;
		}
	}
}
