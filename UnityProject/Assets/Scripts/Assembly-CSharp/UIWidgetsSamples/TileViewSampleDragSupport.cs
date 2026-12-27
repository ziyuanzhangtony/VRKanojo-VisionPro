using UIWidgets;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(TileViewComponentSample))]
	public class TileViewSampleDragSupport : DragSupport<TileViewItemSample>
	{
		[SerializeField]
		public TileViewSample TileView;

		[SerializeField]
		public TileViewComponentSample DragInfo;

		private int index;

		protected virtual void Start()
		{
			if (DragInfo != null)
			{
				DragInfo.gameObject.SetActive(false);
			}
		}

		protected override void InitDrag(PointerEventData eventData)
		{
			TileViewComponentSample component = GetComponent<TileViewComponentSample>();
			base.Data = component.Item;
			index = component.Index;
			ShowDragInfo();
		}

		protected virtual void ShowDragInfo()
		{
			if (!(DragInfo == null))
			{
				DragInfo.transform.SetParent(base.DragPoint, false);
				DragInfo.transform.localPosition = new Vector3(-5f, 5f, 0f);
				DragInfo.SetData(base.Data);
				DragInfo.gameObject.SetActive(true);
			}
		}

		protected virtual void HideDragInfo()
		{
			if (!(DragInfo == null))
			{
				DragInfo.gameObject.SetActive(false);
			}
		}

		public override void Dropped(bool success)
		{
			HideDragInfo();
			if (success && TileView != null)
			{
				int num = TileView.DataSource.IndexOf(base.Data);
				int num2 = TileView.DataSource.LastIndexOf(base.Data);
				if (index == num)
				{
					TileView.DataSource.RemoveAt(index);
				}
				else if (index + 1 == num2)
				{
					TileView.DataSource.RemoveAt(index + 1);
				}
				else
				{
					TileView.DataSource.Remove(base.Data);
				}
			}
			base.Dropped(success);
		}
	}
}
