using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class TestColorPickerRange : MonoBehaviour
	{
		[SerializeField]
		private ColorPickerRange ColorRange;

		[SerializeField]
		private Image Image;

		private void Start()
		{
			ColorRange.OnChange.AddListener(ColorChanged);
			ColorChanged(ColorRange.Color);
		}

		private void ColorChanged(Color32 color)
		{
			Image.color = color;
		}

		public void TestGreen()
		{
			ColorRange.Color = Color.green;
		}

		public void TestGray()
		{
			ColorRange.Color = Color.gray;
		}

		public void TestColor()
		{
			ColorRange.Color = ColorRange.Color;
		}

		public void TestRG()
		{
			ColorRange.Color = new Color32(100, 50, 0, byte.MaxValue);
		}
	}
}
