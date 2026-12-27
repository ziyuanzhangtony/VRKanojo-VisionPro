using UIWidgets;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(TileViewSample))]
	public class TileViewSampleDropSupport : MonoBehaviour, IDropSupport<TileViewItemSample>
	{
		private TileViewSample tistView;

		[SerializeField]
		protected ListViewDropIndicator DropIndicator;

		public TileViewSample TistView
		{
			get
			{
				if (tistView == null)
				{
					tistView = GetComponent<TileViewSample>();
				}
				return tistView;
			}
		}

		public bool CanReceiveDrop(TileViewItemSample data, PointerEventData eventData)
		{
			int nearestIndex = TistView.GetNearestIndex(eventData);
			ShowDropIndicator(nearestIndex);
			return true;
		}

		public void Drop(TileViewItemSample data, PointerEventData eventData)
		{
			int nearestIndex = TistView.GetNearestIndex(eventData);
			DropItem(data, nearestIndex);
			HideDropIndicator();
		}

		public void DropCanceled(TileViewItemSample data, PointerEventData eventData)
		{
			HideDropIndicator();
		}

		private void ShowDropIndicator(int index)
		{
			if (DropIndicator != null)
			{
				DropIndicator.Show(index, TistView);
			}
		}

		private void HideDropIndicator()
		{
			if (DropIndicator != null)
			{
				DropIndicator.Hide();
			}
		}

		private void DropItem(TileViewItemSample item, int index)
		{
			if (index == -1)
			{
				TistView.DataSource.Add(item);
			}
			else
			{
				TistView.DataSource.Insert(index, item);
			}
		}
	}
}
