using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewDropIndicator : MonoBehaviour
	{
		private LayoutElement layoutElement;

		public LayoutElement LayoutElement
		{
			get
			{
				if (layoutElement == null)
				{
					layoutElement = GetComponent<LayoutElement>();
					if (layoutElement == null)
					{
						layoutElement = base.gameObject.AddComponent<LayoutElement>();
					}
				}
				return layoutElement;
			}
		}

		public virtual void Show(int index, ListViewBase listView)
		{
			if (index == -1)
			{
				Hide();
				return;
			}
			float size = ((!listView.IsHorizontal()) ? listView.GetDefaultItemWidth() : listView.GetDefaultItemHeight());
			float num = listView.GetItemPosition(index) + listView.GetItemSpacing();
			Vector2 anchoredPosition = ((!listView.IsHorizontal()) ? new Vector2(0f, 0f - num) : new Vector2(num, 0f));
			RectTransform rectTransform = base.transform as RectTransform;
			if (listView.IsHorizontal())
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 2f);
			}
			else
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 2f);
			}
			int itemsPerBlock = listView.GetItemsPerBlock();
			if (itemsPerBlock == 1)
			{
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				if (listView.IsHorizontal())
				{
					rectTransform.anchorMin = new Vector2(0f, 0.5f);
					rectTransform.anchorMax = new Vector2(0f, 0.5f);
				}
				else
				{
					rectTransform.anchorMin = new Vector2(0.5f, 1f);
					rectTransform.anchorMax = new Vector2(0.5f, 1f);
				}
			}
			else
			{
				int num2 = index % itemsPerBlock;
				if (listView.IsHorizontal())
				{
					rectTransform.pivot = new Vector2(0f, 1f);
					rectTransform.anchorMin = new Vector2(0f, 1f);
					rectTransform.anchorMax = new Vector2(0f, 1f);
					anchoredPosition.y = (float)(-num2) * (listView.GetDefaultItemHeight() + listView.GetItemSpacing());
				}
				else
				{
					rectTransform.pivot = new Vector2(0f, 0f);
					rectTransform.anchorMin = new Vector2(0f, 1f);
					rectTransform.anchorMax = new Vector2(0f, 1f);
					anchoredPosition.x = (float)num2 * (listView.GetDefaultItemWidth() + listView.GetItemSpacing());
				}
			}
			rectTransform.anchoredPosition = anchoredPosition;
			rectTransform.SetParent(listView.Container, false);
			rectTransform.SetAsLastSibling();
			LayoutElement.ignoreLayout = true;
			base.gameObject.SetActive(true);
		}

		public virtual void Hide()
		{
			base.gameObject.SetActive(false);
		}
	}
}
