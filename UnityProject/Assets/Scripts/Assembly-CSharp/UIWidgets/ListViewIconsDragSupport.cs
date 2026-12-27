using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewIconsDragSupport")]
	[RequireComponent(typeof(ListViewIconsItemComponent))]
	public class ListViewIconsDragSupport : DragSupport<ListViewIconsItemDescription>
	{
		[SerializeField]
		public ListViewIcons ListView;

		[SerializeField]
		public ListViewIconsItemComponent DragInfo;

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
			ListViewIconsItemComponent component = GetComponent<ListViewIconsItemComponent>();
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
			if (success && ListView != null)
			{
				int num = ListView.DataSource.IndexOf(base.Data);
				int num2 = ListView.DataSource.LastIndexOf(base.Data);
				if (index == num)
				{
					ListView.DataSource.RemoveAt(index);
				}
				else if (index + 1 == num2)
				{
					ListView.DataSource.RemoveAt(index + 1);
				}
				else
				{
					ListView.DataSource.Remove(base.Data);
				}
			}
			base.Dropped(success);
		}
	}
}
