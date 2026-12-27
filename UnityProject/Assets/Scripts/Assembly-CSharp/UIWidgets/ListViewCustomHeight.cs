using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewCustomHeight<TComponent, TItem> : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem where TItem : IItemHeight
	{
		[Tooltip("Calculate height automaticly without using IListViewItemHeight.Height.")]
		[SerializeField]
		private bool ForceAutoHeightCalculation = true;

		private TComponent defaultItemCopy;

		private RectTransform defaultItemCopyRect;

		private bool IsCanCalculateHeight;

		private LayoutGroup defaultItemLayoutGroup;

		protected TComponent DefaultItemCopy
		{
			get
			{
				if (defaultItemCopy == null)
				{
					defaultItemCopy = (TComponent)UnityEngine.Object.Instantiate(DefaultItem);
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

		public ListViewCustomHeight()
		{
			IsCanCalculateHeight = typeof(IListViewItemHeight).IsAssignableFrom(typeof(TComponent));
		}

		protected override void Awake()
		{
			Start();
		}

		protected override void CalculateMaxVisibleItems()
		{
			SetItemsHeight(DataSource, false);
			CalculateMaxVisibleItems(DataSource);
		}

		protected virtual void CalculateMaxVisibleItems(ObservableList<TItem> data)
		{
			float height = scrollHeight;
			maxVisibleItems = data.OrderBy(GetItemHeight).TakeWhile((TItem x) =>
			{
				height -= x.Height;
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
			return GetItemsHeight(topHiddenItems + visibleItems, bottomHiddenItems);
		}

		protected override float CalculateTopFillerSize()
		{
			return GetItemsHeight(0, topHiddenItems);
		}

		private float GetItemsHeight(int start, int count)
		{
			if (count == 0)
			{
				return 0f;
			}
			float num = DataSource.GetRange(start, count).SumFloat(GetItemHeight);
			return Mathf.Max(0f, num + LayoutBridge.GetSpacing() * (float)(count - 1));
		}

		private float GetItemHeight(TItem item)
		{
			return item.Height;
		}

		public override float GetItemPosition(int index)
		{
			return Mathf.Max(0f, DataSource.GetRange(0, index).SumFloat(GetItemHeight) + LayoutBridge.GetSpacing() * (float)(index - 1));
		}

		public override float GetItemPositionBottom(int index)
		{
			return GetItemPosition(index) + DataSource[index].Height - LayoutBridge.GetSpacing() + LayoutBridge.GetMargin() - GetScrollSize();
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

		public override int Add(TItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "Item is null.");
			}
			if (item.Height == 0f)
			{
				item.Height = CalculateItemHeight(item);
			}
			return base.Add(item);
		}

		private void SetItemsHeight(ObservableList<TItem> items, bool forceUpdate = true)
		{
			items.ForEach((TItem x) =>
			{
				if (x.Height == 0f || forceUpdate)
				{
					x.Height = CalculateItemHeight(x);
				}
			});
		}

		public override void Resize()
		{
			SetItemsHeight(DataSource);
			base.Resize();
		}

		protected override void SetNewItems(ObservableList<TItem> newItems)
		{
			SetItemsHeight(newItems);
			CalculateMaxVisibleItems(newItems);
			base.SetNewItems(newItems);
		}

		private int GetIndexByHeight(float height)
		{
			float spacing = LayoutBridge.GetSpacing();
			return DataSource.TakeWhile((TItem item, int index) =>
			{
				height -= item.Height;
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

		private float CalculateItemHeight(TItem item)
		{
			if (defaultItemLayoutGroup == null)
			{
				TComponent val = DefaultItemCopy;
				defaultItemLayoutGroup = val.GetComponent<LayoutGroup>();
			}
			float result = 0f;
			if (!IsCanCalculateHeight || ForceAutoHeightCalculation)
			{
				if (defaultItemLayoutGroup != null)
				{
					TComponent val2 = DefaultItemCopy;
					val2.gameObject.SetActive(true);
					SetData(DefaultItemCopy, item);
					Utilites.UpdateLayout(defaultItemLayoutGroup);
					result = LayoutUtility.GetPreferredHeight(DefaultItemCopyRect);
					TComponent val3 = DefaultItemCopy;
					val3.gameObject.SetActive(false);
				}
			}
			else
			{
				SetData(DefaultItemCopy, item);
				result = (DefaultItemCopy as IListViewItemHeight).Height;
			}
			return result;
		}

		protected override void AddCallback(ListViewItem item, int index)
		{
			item.onResize.AddListener(SizeChanged);
			base.AddCallback(item, index);
		}

		protected override void RemoveCallback(ListViewItem item, int index)
		{
			item.onResize.RemoveListener(SizeChanged);
			base.RemoveCallback(item, index);
		}

		private void SizeChanged(int index, Vector2 size)
		{
			if (DataSource[index].Height != size.y)
			{
				TItem val = DataSource[index];
				val.Height = size.y;
				int num = maxVisibleItems;
				CalculateMaxVisibleItems();
				if (maxVisibleItems > num)
				{
					UpdateView();
				}
				else
				{
					ScrollUpdate();
				}
			}
		}

		public override void ForEachComponent(Action<ListViewItem> func)
		{
			base.ForEachComponent(func);
			func(DefaultItemCopy);
		}

		public override int GetNearestIndex(Vector2 point)
		{
			if (IsSortEnabled())
			{
				return -1;
			}
			int num = GetIndexByHeight(0f - point.y);
			if (num != DataSource.Count - 1)
			{
				float itemsHeight = GetItemsHeight(0, num);
				float num2 = 0f - point.y - itemsHeight;
				float num3 = 0f - point.y - (itemsHeight + DataSource[num + 1].Height + LayoutBridge.GetSpacing());
				if (num3 < num2)
				{
					num++;
				}
			}
			return Mathf.Min(num, DataSource.Count - 1);
		}

		public override int GetNearestItemIndex()
		{
			return GetIndexByHeight(GetScrollValue());
		}
	}
}
