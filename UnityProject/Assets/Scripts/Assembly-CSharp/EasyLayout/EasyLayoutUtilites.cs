using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace EasyLayout
{
	public static class EasyLayoutUtilites
	{
		private struct Sizes
		{
			public float Min;

			public float Preferred;

			public float Flexible;
		}

		private struct SizesInfo
		{
			public float TotalMin;

			public float TotalPreferred;

			public float TotalFlexible;

			public Sizes[] Sizes;
		}

		private static SizesInfo GetSizesInfo(Sizes[] sizes)
		{
			SizesInfo result = new SizesInfo
			{
				Sizes = sizes
			};
			for (int i = 0; i < sizes.Length; i++)
			{
				result.TotalMin += sizes[i].Min;
				result.TotalPreferred += sizes[i].Preferred;
				result.TotalFlexible += sizes[i].Flexible;
			}
			if (result.TotalFlexible == 0f)
			{
				for (int j = 0; j < sizes.Length; j++)
				{
					sizes[j].Flexible = 1f;
				}
				result.TotalFlexible += sizes.Length;
			}
			return result;
		}

		private static SizesInfo GetWidths(List<RectTransform> elems)
		{
			Sizes[] array = new Sizes[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = new Sizes
				{
					Min = GetMinWidth(elems[i]),
					Preferred = GetPreferredWidth(elems[i]),
					Flexible = GetFlexibleWidth(elems[i])
				};
			}
			return GetSizesInfo(array);
		}

		private static SizesInfo GetHeights(List<RectTransform> elems)
		{
			Sizes[] array = new Sizes[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = new Sizes
				{
					Min = GetMinHeight(elems[i]),
					Preferred = GetPreferredHeight(elems[i]),
					Flexible = GetFlexibleHeight(elems[i])
				};
			}
			return GetSizesInfo(array);
		}

		private static SizesInfo GetWidths(List<List<RectTransform>> elems)
		{
			Sizes[] array = new Sizes[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = new Sizes
				{
					Min = GetMaxMinWidth(elems[i]),
					Preferred = GetMaxPreferredWidth(elems[i]),
					Flexible = GetMaxFlexibleWidth(elems[i])
				};
			}
			return GetSizesInfo(array);
		}

		private static SizesInfo GetHeights(List<List<RectTransform>> elems)
		{
			Sizes[] array = new Sizes[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = new Sizes
				{
					Min = GetMaxMinHeight(elems[i]),
					Preferred = GetMaxPreferredHeight(elems[i]),
					Flexible = GetMaxFlexibleHeight(elems[i])
				};
			}
			return GetSizesInfo(array);
		}

		private static void ResizeToFit(float size, List<RectTransform> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? GetHeights(elems) : GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
			float t = 0f;
			if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
			{
				t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
			}
			for (int i = 0; i < elems.Count; i++)
			{
				float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
				elems[i].SetSizeWithCurrentAnchors(axis, size2);
			}
		}

		private static void ResizeToFit(float size, List<List<RectTransform>> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? GetHeights(elems) : GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
			float t = 0f;
			if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
			{
				t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
			}
			for (int i = 0; i < elems.Count; i++)
			{
				float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
				for (int j = 0; j < elems[i].Count; j++)
				{
					elems[i][j].SetSizeWithCurrentAnchors(axis, size2);
				}
			}
		}

		private static void ShrinkToFit(float size, List<RectTransform> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? GetHeights(elems) : GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			if (!(num > 0f))
			{
				float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
				float t = 0f;
				if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
				{
					t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
				}
				for (int i = 0; i < elems.Count; i++)
				{
					float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
					elems[i].SetSizeWithCurrentAnchors(axis, size2);
				}
			}
		}

		private static void ShrinkToFit(float size, List<List<RectTransform>> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? GetHeights(elems) : GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			if (num > 0f)
			{
				return;
			}
			float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
			float t = 0f;
			if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
			{
				t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
			}
			for (int i = 0; i < elems.Count; i++)
			{
				float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
				for (int j = 0; j < elems[i].Count; j++)
				{
					elems[i][j].SetSizeWithCurrentAnchors(axis, size2);
				}
			}
		}

		public static void ResizeWidthToFit(float width, List<List<RectTransform>> group, float spacing)
		{
			for (int i = 0; i < group.Count; i++)
			{
				ResizeToFit(width, group[i], spacing, RectTransform.Axis.Horizontal);
			}
		}

		public static void ShrinkWidthToFit(float width, List<List<RectTransform>> group, float spacing)
		{
			for (int i = 0; i < group.Count; i++)
			{
				ShrinkToFit(width, group[i], spacing, RectTransform.Axis.Horizontal);
			}
		}

		public static void ResizeHeightToFit(float height, List<List<RectTransform>> group, float spacing)
		{
			List<List<RectTransform>> list = Transpose(group);
			for (int i = 0; i < list.Count; i++)
			{
				ResizeToFit(height, list[i], spacing, RectTransform.Axis.Vertical);
			}
		}

		public static void ShrinkHeightToFit(float height, List<List<RectTransform>> group, float spacing)
		{
			List<List<RectTransform>> list = Transpose(group);
			for (int i = 0; i < list.Count; i++)
			{
				ShrinkToFit(height, list[i], spacing, RectTransform.Axis.Vertical);
			}
		}

		public static void ResizeColumnWidthToFit(float width, List<List<RectTransform>> group, float spacing, float padding)
		{
			List<List<RectTransform>> elems = Transpose(group);
			ResizeToFit(width - padding, elems, spacing, RectTransform.Axis.Horizontal);
		}

		public static void ShrinkToFit(Vector2 size, List<List<RectTransform>> group, Vector2 spacing, Padding padding)
		{
		}

		public static float GetShrinkScale(Vector2 requiredSize, Vector2 currentSize)
		{
			float num = requiredSize.x / currentSize.x;
			if (num > 1f || currentSize.y * num > requiredSize.y)
			{
				return Math.Min(1f, requiredSize.y / currentSize.y);
			}
			return Math.Min(1f, num);
		}

		public static Vector2 GetShrinkSize(Vector2 requiredSize, Vector2 currentSize)
		{
			if (currentSize.x >= requiredSize.x && currentSize.y >= requiredSize.y)
			{
				return requiredSize;
			}
			float num = requiredSize.x / currentSize.x;
			if (num > 1f || currentSize.y * num > requiredSize.y)
			{
				num = requiredSize.y / currentSize.y;
				return new Vector2(currentSize.x * num, requiredSize.y);
			}
			return new Vector2(requiredSize.x, currentSize.y * num);
		}

		public static void ShrinkColumnWidthToFit(float width, List<List<RectTransform>> group, float spacing, float padding)
		{
			List<List<RectTransform>> elems = Transpose(group);
			ShrinkToFit(width - padding, elems, spacing, RectTransform.Axis.Horizontal);
		}

		public static void ResizeRowHeightToFit(float height, List<List<RectTransform>> group, float spacing, float padding)
		{
			ResizeToFit(height - padding, group, spacing, RectTransform.Axis.Vertical);
		}

		public static void ShrinkRowHeightToFit(float height, List<List<RectTransform>> group, float spacing, float padding)
		{
			ShrinkToFit(height - padding, group, spacing, RectTransform.Axis.Vertical);
		}

		public static float GetMaxPreferredHeight(List<RectTransform> column)
		{
			return ((IEnumerable<RectTransform>)column).Max<RectTransform, float>((Func<RectTransform, float>)GetPreferredHeight);
		}

		public static float GetMaxMinHeight(List<RectTransform> column)
		{
			return ((IEnumerable<RectTransform>)column).Max<RectTransform, float>((Func<RectTransform, float>)GetMinHeight);
		}

		public static float GetMaxFlexibleHeight(List<RectTransform> column)
		{
			return ((IEnumerable<RectTransform>)column).Max<RectTransform, float>((Func<RectTransform, float>)GetFlexibleHeight);
		}

		public static float GetMaxPreferredWidth(List<RectTransform> row)
		{
			return ((IEnumerable<RectTransform>)row).Max<RectTransform, float>((Func<RectTransform, float>)GetPreferredWidth);
		}

		public static float GetMaxMinWidth(List<RectTransform> row)
		{
			return ((IEnumerable<RectTransform>)row).Max<RectTransform, float>((Func<RectTransform, float>)GetMinWidth);
		}

		public static float GetMaxFlexibleWidth(List<RectTransform> row)
		{
			return ((IEnumerable<RectTransform>)row).Max<RectTransform, float>((Func<RectTransform, float>)GetFlexibleWidth);
		}

		public static List<List<T>> Transpose<T>(List<List<T>> group)
		{
			List<List<T>> list = new List<List<T>>();
			for (int i = 0; i < group.Count; i++)
			{
				for (int j = 0; j < group[i].Count; j++)
				{
					if (list.Count <= j)
					{
						list.Add(new List<T>());
					}
					list[j].Add(group[i][j]);
				}
			}
			return list;
		}

		private static void Log(IEnumerable<float> values)
		{
			Debug.Log("[" + string.Join("; ", values.Select((float x) => x.ToString()).ToArray()) + "]");
		}

		public static float GetPreferredWidth(RectTransform rect)
		{
			if (rect == null)
			{
				return 0f;
			}
			if (rect.gameObject.activeInHierarchy)
			{
				return Mathf.Max(0f, LayoutUtility.GetPreferredWidth(rect));
			}
			float num = 0f;
			ILayoutElement[] components = rect.GetComponents<ILayoutElement>();
			int num2 = components.Max((ILayoutElement x) => x.layoutPriority);
			ILayoutElement[] array = components;
			foreach (ILayoutElement layoutElement in array)
			{
				if (layoutElement.layoutPriority == num2)
				{
					num = Mathf.Max(num, Mathf.Max(layoutElement.preferredWidth, layoutElement.minWidth));
				}
			}
			return num;
		}

		public static float GetMinWidth(RectTransform rect)
		{
			if (rect == null)
			{
				return 0f;
			}
			if (rect.gameObject.activeInHierarchy)
			{
				return Mathf.Max(0f, LayoutUtility.GetMinWidth(rect));
			}
			float num = 0f;
			ILayoutElement[] components = rect.GetComponents<ILayoutElement>();
			int num2 = components.Max((ILayoutElement x) => x.layoutPriority);
			ILayoutElement[] array = components;
			foreach (ILayoutElement layoutElement in array)
			{
				if (layoutElement.layoutPriority == num2)
				{
					num = Mathf.Max(num, layoutElement.minWidth);
				}
			}
			return num;
		}

		public static float GetPreferredHeight(RectTransform rect)
		{
			if (rect == null)
			{
				return 0f;
			}
			if (rect.gameObject.activeInHierarchy)
			{
				return Mathf.Max(0f, LayoutUtility.GetPreferredHeight(rect));
			}
			float num = 0f;
			ILayoutElement[] components = rect.GetComponents<ILayoutElement>();
			int num2 = components.Max((ILayoutElement x) => x.layoutPriority);
			ILayoutElement[] array = components;
			foreach (ILayoutElement layoutElement in array)
			{
				if (layoutElement.layoutPriority == num2)
				{
					num = Mathf.Max(num, Mathf.Max(layoutElement.preferredHeight, layoutElement.minHeight));
				}
			}
			return num;
		}

		public static float GetMinHeight(RectTransform rect)
		{
			if (rect == null)
			{
				return 0f;
			}
			if (rect.gameObject.activeInHierarchy)
			{
				return Mathf.Max(0f, LayoutUtility.GetMinHeight(rect));
			}
			float num = 0f;
			ILayoutElement[] components = rect.GetComponents<ILayoutElement>();
			int num2 = components.Max((ILayoutElement x) => x.layoutPriority);
			ILayoutElement[] array = components;
			foreach (ILayoutElement layoutElement in array)
			{
				if (layoutElement.layoutPriority == num2)
				{
					num = Mathf.Max(num, layoutElement.minHeight);
				}
			}
			return num;
		}

		public static float GetFlexibleWidth(RectTransform rect)
		{
			if (rect == null)
			{
				return 0f;
			}
			if (rect.gameObject.activeInHierarchy)
			{
				return Mathf.Max(0f, LayoutUtility.GetFlexibleWidth(rect));
			}
			float num = 0f;
			ILayoutElement[] components = rect.GetComponents<ILayoutElement>();
			int num2 = components.Max((ILayoutElement x) => x.layoutPriority);
			ILayoutElement[] array = components;
			foreach (ILayoutElement layoutElement in array)
			{
				if (layoutElement.layoutPriority == num2)
				{
					num = Mathf.Max(num, layoutElement.flexibleWidth);
				}
			}
			return num;
		}

		public static float GetFlexibleHeight(RectTransform rect)
		{
			if (rect == null)
			{
				return 0f;
			}
			if (rect.gameObject.activeInHierarchy)
			{
				return Mathf.Max(0f, LayoutUtility.GetFlexibleHeight(rect));
			}
			float num = 0f;
			ILayoutElement[] components = rect.GetComponents<ILayoutElement>();
			int num2 = components.Max((ILayoutElement x) => x.layoutPriority);
			ILayoutElement[] array = components;
			foreach (ILayoutElement layoutElement in array)
			{
				if (layoutElement.layoutPriority == num2)
				{
					num = Mathf.Max(num, layoutElement.flexibleHeight);
				}
			}
			return num;
		}

		public static float ScaledWidth(RectTransform ui)
		{
			return ui.rect.width * ui.localScale.x;
		}

		public static float ScaledHeight(RectTransform ui)
		{
			return ui.rect.height * ui.localScale.y;
		}
	}
}
