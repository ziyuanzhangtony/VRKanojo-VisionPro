using EasyLayout;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(global::EasyLayout.EasyLayout))]
	public class TileViewIconsLayoutWidthExtender : MonoBehaviour, ILayoutElement
	{
		[SerializeField]
		protected TileViewIcons TileViewIcons;

		private global::EasyLayout.EasyLayout layout;

		public float flexibleHeight
		{
			get
			{
				return -1f;
			}
		}

		public float flexibleWidth
		{
			get
			{
				return -1f;
			}
		}

		public int layoutPriority
		{
			get
			{
				return 1;
			}
		}

		public float minHeight
		{
			get
			{
				return -1f;
			}
		}

		public float minWidth
		{
			get
			{
				if (TileViewIcons == null)
				{
					return -1f;
				}
				float num = WidthMin();
				float num2 = WidthStep();
				float num3 = Mathf.Ceil((Layout.minWidth - num) / num2);
				return num + num2 * num3;
			}
		}

		public float preferredHeight
		{
			get
			{
				return -1f;
			}
		}

		public float preferredWidth
		{
			get
			{
				if (TileViewIcons == null)
				{
					return -1f;
				}
				float num = WidthMin();
				float num2 = WidthStep();
				float num3 = Mathf.Ceil((Layout.preferredWidth - num) / num2);
				return num + num2 * num3;
			}
		}

		public global::EasyLayout.EasyLayout Layout
		{
			get
			{
				if (layout == null)
				{
					layout = GetComponent<global::EasyLayout.EasyLayout>();
				}
				return layout;
			}
		}

		private float WidthMin()
		{
			float width = (TileViewIcons.ScrollRect.transform as RectTransform).rect.width;
			float width2 = (TileViewIcons.DefaultItem.transform as RectTransform).rect.width;
			float f = (width - width2) / (width2 + Layout.Spacing.x);
			f = Mathf.Max(0f, Mathf.Floor(f)) + 1f;
			return width2 * f + Layout.Spacing.x * (f - 1f);
		}

		private float WidthStep()
		{
			return WidthMin() + Layout.Spacing.x;
		}

		public void CalculateLayoutInputHorizontal()
		{
		}

		public void CalculateLayoutInputVertical()
		{
		}
	}
}
