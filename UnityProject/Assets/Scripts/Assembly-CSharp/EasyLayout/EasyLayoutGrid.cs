using System.Collections.Generic;
using UnityEngine;

namespace EasyLayout
{
	public static class EasyLayoutGrid
	{
		public static int GetMaxColumnsCount(List<RectTransform> uiElements, float baseLength, EasyLayout layout, int maxColumns)
		{
			float num = baseLength;
			float num2 = ((layout.Stacking != Stackings.Horizontal) ? layout.Spacing.y : layout.Spacing.x);
			bool flag = false;
			int num3 = maxColumns;
			int num4 = 0;
			for (int i = 0; i < uiElements.Count; i++)
			{
				float length = layout.GetLength(uiElements[i]);
				if (num4 == maxColumns)
				{
					flag = true;
					num3 = Mathf.Min(num3, num4);
					num4 = 1;
					num = baseLength - length;
				}
				else if (num4 == 0)
				{
					num4 = 1;
					num = baseLength - length;
				}
				else if (num >= length + num2)
				{
					num -= length + num2;
					num4++;
				}
				else
				{
					flag = true;
					num3 = Mathf.Min(num3, num4);
					num4 = 1;
					num = baseLength - length;
				}
			}
			if (!flag)
			{
				num3 = num4;
			}
			return num3;
		}

		public static void GroupByColumnsVertical(List<RectTransform> uiElements, EasyLayout layout, int max_columns, List<List<RectTransform>> group)
		{
			int num = 0;
			for (int i = 0; i < max_columns; i++)
			{
				int num2 = Mathf.CeilToInt((float)(uiElements.Count - num) / (float)(max_columns - i));
				for (int j = 0; j < num2; j++)
				{
					if (j == group.Count)
					{
						group.Add(layout.GetRectTransformList());
					}
					group[j].Add(uiElements[num]);
					num++;
				}
			}
		}

		public static void GroupByColumnsHorizontal(List<RectTransform> uiElements, EasyLayout layout, int max_columns, List<List<RectTransform>> group)
		{
			int num = -1;
			for (int i = 0; i < uiElements.Count; i++)
			{
				if (i % max_columns == 0)
				{
					group.Add(layout.GetRectTransformList());
					num++;
				}
				group[num].Add(uiElements[i]);
			}
		}

		public static void GroupByRowsVertical(List<RectTransform> uiElements, EasyLayout layout, int max_rows, List<List<RectTransform>> group)
		{
			for (int i = 0; i < uiElements.Count; i++)
			{
				int num = i % max_rows;
				if (group.Count == num)
				{
					group.Add(layout.GetRectTransformList());
				}
				group[num].Add(uiElements[i]);
			}
		}

		public static void GroupByRowsHorizontal(List<RectTransform> uiElements, EasyLayout layout, int max_rows, List<List<RectTransform>> group)
		{
			int num = 0;
			for (int i = 0; i < max_rows; i++)
			{
				group.Add(layout.GetRectTransformList());
				int num2 = Mathf.CeilToInt((float)(uiElements.Count - num) / (float)(max_rows - i));
				for (int j = 0; j < num2; j++)
				{
					group[i].Add(uiElements[num]);
					num++;
				}
			}
		}

		public static void GroupFlexible(List<RectTransform> uiElements, float baseLength, EasyLayout layout, List<List<RectTransform>> group)
		{
			int num = 999999;
			while (true)
			{
				int maxColumnsCount = GetMaxColumnsCount(uiElements, baseLength, layout, num);
				if (num == maxColumnsCount || maxColumnsCount == 1)
				{
					break;
				}
				num = maxColumnsCount;
			}
			if (layout.Stacking == Stackings.Horizontal)
			{
				GroupByColumnsHorizontal(uiElements, layout, num, group);
			}
			else
			{
				GroupByRowsVertical(uiElements, layout, num, group);
			}
		}
	}
}
