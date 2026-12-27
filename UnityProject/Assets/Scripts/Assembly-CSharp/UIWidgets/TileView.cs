using System.Collections.Generic;
using System.Linq;
using EasyLayout;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TileView<TComponent, TItem> : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		private int itemsPerRow;

		private int itemsPerColumn;

		protected override bool CanOptimize()
		{
			bool flag = scrollRect != null;
			LayoutGroup layoutGroup = ((!(Container != null)) ? null : ((!(layout != null)) ? Container.GetComponent<LayoutGroup>() : layout));
			bool flag2 = layoutGroup is global::EasyLayout.EasyLayout;
			return flag && flag2;
		}

		public override void ScrollTo(int index)
		{
			if (CanOptimize())
			{
				int firstVisibleIndex = GetFirstVisibleIndex(true);
				int lastVisibleIndex = GetLastVisibleIndex(true);
				int num = Mathf.FloorToInt((float)index / (float)ItemsPerBlock());
				if (firstVisibleIndex > num)
				{
					SetScrollValue(GetItemPosition(index));
				}
				else if (lastVisibleIndex < num)
				{
					SetScrollValue(GetItemPositionBottom(index));
				}
			}
		}

		public override float GetItemPosition(int index)
		{
			int num = Mathf.FloorToInt((float)index / (float)ItemsPerBlock());
			return (float)num * GetItemSize();
		}

		protected override void CalculateMaxVisibleItems()
		{
			float spacing = LayoutBridge.GetSpacing();
			if (IsHorizontal())
			{
				float num = scrollHeight + spacing - LayoutBridge.GetFullMargin();
				itemsPerRow = Mathf.CeilToInt(scrollWidth / itemWidth) + 1;
				itemsPerRow = Mathf.Max(2, itemsPerRow);
				itemsPerColumn = Mathf.FloorToInt(num / (itemHeight + spacing));
				itemsPerColumn = Mathf.Max(1, itemsPerColumn);
				itemsPerColumn = LayoutBridge.ColumnsConstraint(itemsPerColumn);
			}
			else
			{
				float num2 = scrollWidth + spacing - LayoutBridge.GetFullMargin();
				itemsPerRow = Mathf.FloorToInt(num2 / (itemWidth + spacing));
				itemsPerRow = Mathf.Max(1, itemsPerRow);
				itemsPerRow = LayoutBridge.RowsConstraint(itemsPerRow);
				itemsPerColumn = Mathf.CeilToInt(scrollHeight / itemHeight) + 1;
				itemsPerColumn = Mathf.Max(2, itemsPerColumn);
			}
			maxVisibleItems = itemsPerRow * itemsPerColumn;
		}

		protected override int GetFirstVisibleIndex(bool strict = false)
		{
			return Mathf.Max(0, base.GetFirstVisibleIndex(strict) * ItemsPerBlock());
		}

		protected override int GetLastVisibleIndex(bool strict = false)
		{
			return (base.GetLastVisibleIndex(strict) + 1) * ItemsPerBlock() - 1;
		}

		protected override void ScrollUpdate()
		{
			int num = topHiddenItems;
			topHiddenItems = GetFirstVisibleIndex();
			if (topHiddenItems > DataSource.Count - 1)
			{
				topHiddenItems = Mathf.Max(0, DataSource.Count - 2);
			}
			if (num == topHiddenItems)
			{
				return;
			}
			if (CanOptimize() && DataSource.Count > 0)
			{
				visibleItems = ((maxVisibleItems >= DataSource.Count) ? DataSource.Count : maxVisibleItems);
			}
			else
			{
				visibleItems = DataSource.Count;
			}
			if (topHiddenItems + visibleItems > DataSource.Count)
			{
				visibleItems = DataSource.Count - topHiddenItems;
				if (visibleItems < ItemsPerBlock())
				{
					visibleItems = Mathf.Min(DataSource.Count, visibleItems + ItemsPerBlock());
					topHiddenItems = DataSource.Count - visibleItems;
				}
			}
			RemoveCallbacks();
			UpdateComponentsCount();
			bottomHiddenItems = Mathf.Max(0, DataSource.Count - visibleItems - topHiddenItems);
			List<int> new_visible_range = Enumerable.Range(topHiddenItems, visibleItems).ToList();
			List<int> second = components.Convert(base.GetComponentIndex);
			List<int> list = new_visible_range.Except(second).ToList();
			Stack<TComponent> components_to_change = new Stack<TComponent>(components.Where((TComponent x) => !new_visible_range.Contains(x.Index)));
			list.ForEach((int index) =>
			{
				TComponent val = components_to_change.Pop();
				val.Index = index;
				SetData(val, DataSource[index]);
				Coloring(val);
			});
			components.Sort(base.ComponentsComparer);
			components.ForEach(base.SetComponentAsLastSibling);
			AddCallbacks();
			if (LayoutBridge != null)
			{
				LayoutBridge.SetFiller(CalculateTopFillerSize(), CalculateBottomFillerSize());
				LayoutBridge.UpdateLayout();
			}
		}

		protected override void OnItemMove(AxisEventData eventData, ListViewItem item)
		{
			int num = item.Index % ItemsPerBlock();
			switch (eventData.moveDir)
			{
			case MoveDirection.Left:
				if (num > 0)
				{
					SelectComponentByIndex(item.Index - 1);
				}
				break;
			case MoveDirection.Right:
				if (num < ItemsPerBlock() - 1)
				{
					SelectComponentByIndex(item.Index + 1);
				}
				break;
			case MoveDirection.Up:
			{
				int index2 = item.Index - ItemsPerBlock();
				if (IsValid(index2))
				{
					SelectComponentByIndex(index2);
				}
				break;
			}
			case MoveDirection.Down:
			{
				int index = item.Index + ItemsPerBlock();
				if (IsValid(index))
				{
					SelectComponentByIndex(index);
				}
				break;
			}
			}
		}

		public override int GetNearestIndex(Vector2 point)
		{
			if (IsSortEnabled())
			{
				return -1;
			}
			float num = ((!IsHorizontal()) ? (0f - point.y) : point.x);
			int num2 = Mathf.RoundToInt(num / GetItemSize());
			float num3 = ((!IsHorizontal()) ? point.x : (0f - point.y));
			float num4 = ((!IsHorizontal()) ? (itemWidth + LayoutBridge.GetSpacing()) : (itemHeight + LayoutBridge.GetSpacing()));
			int num5 = Mathf.FloorToInt(num3 / num4);
			return num2 * GetItemsPerBlock() + num5;
		}

		private int ItemsPerBlock()
		{
			return (!IsHorizontal()) ? itemsPerRow : itemsPerColumn;
		}

		private int GetBlocksCount(int items)
		{
			return Mathf.CeilToInt((float)items / (float)ItemsPerBlock());
		}

		protected override float CalculateBottomFillerSize()
		{
			int blocksCount = GetBlocksCount(bottomHiddenItems);
			if (blocksCount == 0)
			{
				return 0f;
			}
			return Mathf.Max(0f, (float)blocksCount * GetItemSize());
		}

		protected override float CalculateTopFillerSize()
		{
			if (GetBlocksCount(topHiddenItems) == 0)
			{
				return 0f;
			}
			return Mathf.Max(0f, (float)GetBlocksCount(topHiddenItems) * GetItemSize());
		}

		public override int GetItemsPerBlock()
		{
			return ItemsPerBlock();
		}

		public override int GetNearestItemIndex()
		{
			return base.GetNearestItemIndex() * ItemsPerBlock();
		}
	}
}
