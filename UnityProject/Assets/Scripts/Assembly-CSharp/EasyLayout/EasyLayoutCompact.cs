using System.Collections.Generic;
using UnityEngine;

namespace EasyLayout
{
	public static class EasyLayoutCompact
	{
		public static void Group(List<RectTransform> uiElements, float baseLength, EasyLayout layout, List<List<RectTransform>> group)
		{
			float num = baseLength;
			float num2 = ((layout.Stacking != Stackings.Horizontal) ? layout.Spacing.y : layout.Spacing.x);
			List<RectTransform> rectTransformList = layout.GetRectTransformList();
			for (int i = 0; i < uiElements.Count; i++)
			{
				float length = layout.GetLength(uiElements[i]);
				if (rectTransformList.Count == 0)
				{
					num -= length;
					rectTransformList.Add(uiElements[i]);
					continue;
				}
				if (num >= length + num2)
				{
					num -= length + num2;
					rectTransformList.Add(uiElements[i]);
					continue;
				}
				group.Add(rectTransformList);
				num = baseLength;
				num -= length;
				rectTransformList = layout.GetRectTransformList();
				rectTransformList.Add(uiElements[i]);
			}
			if (rectTransformList.Count > 0)
			{
				group.Add(rectTransformList);
			}
		}
	}
}
