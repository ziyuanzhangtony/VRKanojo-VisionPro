using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/RangeSliderVertical")]
	public class RangeSliderVertical : RangeSlider
	{
		protected override bool IsHorizontal()
		{
			return false;
		}
	}
}
