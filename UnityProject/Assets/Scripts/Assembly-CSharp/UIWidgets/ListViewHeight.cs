using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewHeight")]
	public class ListViewHeight : ListView
	{
		protected Dictionary<string, float> Heights = new Dictionary<string, float>();

		private ListViewStringComponent defaultItemCopy;

		private RectTransform defaultItemCopyRect;

		private LayoutGroup defaultItemLayoutGroup;

		protected ListViewStringComponent DefaultItemCopy
		{
			get
			{
				if (defaultItemCopy == null)
				{
					ImageAdvanced imageAdvanced = UnityEngine.Object.Instantiate(DefaultItem);
					imageAdvanced.gameObject.SetActive(true);
					defaultItemCopy = imageAdvanced.GetComponent<ListViewStringComponent>();
					defaultItemCopy.transform.SetParent(DefaultItem.transform.parent, false);
					defaultItemCopy.gameObject.name = "DefaultItemCopy";
					defaultItemCopy.gameObject.SetActive(false);
					Utilites.FixInstantiated(DefaultItem, defaultItemCopy);
				}
				return defaultItemCopy;
			}
		}

		protected RectTransform DefaultItemCopyRect
		{
			get
			{
				if (defaultItemCopyRect == null)
				{
					defaultItemCopyRect = defaultItemCopy.transform as RectTransform;
				}
				return defaultItemCopyRect;
			}
		}

		protected override void Awake()
		{
			Start();
		}

		protected override void CalculateMaxVisibleItems()
		{
			SetItemsHeight(DataSource);
			float height = scrollHeight;
			maxVisibleItems = DataSource.OrderBy(GetItemHeight).TakeWhile((string x) =>
			{
				height -= Heights[x];
				return height > 0f;
			}).Count() + 2;
		}

		protected override void CalculateItemSize()
		{
			RectTransform rectTransform = DefaultItem.transform as RectTransform;
			ILayoutElement[] source = rectTransform.GetComponents<ILayoutElement>();
			if (itemHeight == 0f)
			{
				float num = source.Max((ILayoutElement x) => Mathf.Max(x.minHeight, x.preferredHeight));
				itemHeight = ((!(num > 0f)) ? rectTransform.rect.height : num);
			}
			if (itemWidth == 0f)
			{
				float num2 = source.Max((ILayoutElement x) => Mathf.Max(x.minWidth, x.preferredWidth));
				itemWidth = ((!(num2 > 0f)) ? rectTransform.rect.width : num2);
			}
		}

		public override void ScrollTo(int index)
		{
			if (CanOptimize())
			{
				float scrollValue = GetScrollValue();
				float num = GetScrollValue() + scrollHeight;
				float num2 = ItemStartAt(index);
				float num3 = ItemEndAt(index) + LayoutBridge.GetMargin();
				if (num2 < scrollValue)
				{
					SetScrollValue(num2);
				}
				else if (num3 > num)
				{
					SetScrollValue(num3 - GetScrollSize());
				}
			}
		}

		protected override float CalculateBottomFillerSize()
		{
			if (bottomHiddenItems == 0)
			{
				return 0f;
			}
			float num = DataSource.GetRange(topHiddenItems + visibleItems, bottomHiddenItems).SumFloat(GetItemHeight);
			return Mathf.Max(0f, num + LayoutBridge.GetSpacing() * (float)(bottomHiddenItems - 1));
		}

		protected override float CalculateTopFillerSize()
		{
			if (topHiddenItems == 0)
			{
				return 0f;
			}
			float num = DataSource.GetRange(0, topHiddenItems).SumFloat(GetItemHeight);
			return Mathf.Max(0f, num + LayoutBridge.GetSpacing() * (float)(topHiddenItems - 1));
		}

		private float GetItemHeight(string item)
		{
			return Heights[item];
		}

		private float ItemStartAt(int index)
		{
			float num = DataSource.GetRange(0, index).SumFloat(GetItemHeight);
			return num + LayoutBridge.GetSpacing() * (float)index;
		}

		private float ItemEndAt(int index)
		{
			float num = DataSource.GetRange(0, index + 1).SumFloat(GetItemHeight);
			return num + LayoutBridge.GetSpacing() * (float)index;
		}

		public override int Add(string item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "Item is null.");
			}
			if (!Heights.ContainsKey(item))
			{
				Heights.Add(item, CalculateItemHeight(item));
			}
			return base.Add(item);
		}

		private void SetItemsHeight(ObservableList<string> items, bool forceUpdate = true)
		{
			if (forceUpdate)
			{
				Heights.Clear();
			}
			items.Except(Heights.Keys).Distinct().ForEach((string x) =>
			{
				Heights.Add(x, CalculateItemHeight(x));
			});
		}

		public override void Resize()
		{
			SetItemsHeight(DataSource);
			base.Resize();
		}

		protected override void SetNewItems(ObservableList<string> newItems)
		{
			SetItemsHeight(newItems);
			CalculateMaxVisibleItems();
			base.SetNewItems(newItems);
		}

		private int GetIndexByHeight(float height)
		{
			float spacing = LayoutBridge.GetSpacing();
			return DataSource.TakeWhile((string item, int index) =>
			{
				height -= Heights[item];
				if (index > 0)
				{
					height -= spacing;
				}
				return height >= 0f;
			}).Count();
		}

		protected override int GetLastVisibleIndex(bool strict = false)
		{
			int indexByHeight = GetIndexByHeight(GetScrollValue() + scrollHeight);
			return (!strict) ? (indexByHeight + 2) : indexByHeight;
		}

		protected override int GetFirstVisibleIndex(bool strict = false)
		{
			int indexByHeight = GetIndexByHeight(GetScrollValue());
			if (strict)
			{
				return indexByHeight;
			}
			return Mathf.Min(indexByHeight, Mathf.Max(0, DataSource.Count - visibleItems));
		}

		private float CalculateItemHeight(string item)
		{
			if (defaultItemLayoutGroup == null)
			{
				defaultItemLayoutGroup = DefaultItemCopy.GetComponent<LayoutGroup>();
			}
			float result = 0f;
			if (defaultItemLayoutGroup != null)
			{
				DefaultItemCopy.gameObject.SetActive(true);
				DefaultItemCopy.SetData(item);
				Utilites.UpdateLayout(defaultItemLayoutGroup);
				result = LayoutUtility.GetPreferredHeight(DefaultItemCopyRect);
				DefaultItemCopy.gameObject.SetActive(false);
			}
			return result;
		}

		public override void ForEachComponent(Action<ListViewItem> func)
		{
			base.ForEachComponent(func);
			func(DefaultItemCopy);
		}

		public override int GetNearestItemIndex()
		{
			return GetIndexByHeight(GetScrollValue());
		}
	}
}
