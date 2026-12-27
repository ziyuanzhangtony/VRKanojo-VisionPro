using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/CenteredSliderVertical")]
	public class CenteredSliderVertical : CenteredSlider
	{
		protected override bool IsHorizontal()
		{
			return false;
		}
	}
}
