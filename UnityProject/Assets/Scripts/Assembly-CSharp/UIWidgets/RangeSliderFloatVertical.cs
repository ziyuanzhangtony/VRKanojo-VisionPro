using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/RangeSliderFloatVertical")]
	public class RangeSliderFloatVertical : RangeSliderFloat
	{
		protected override bool IsHorizontal()
		{
			return false;
		}
	}
}
