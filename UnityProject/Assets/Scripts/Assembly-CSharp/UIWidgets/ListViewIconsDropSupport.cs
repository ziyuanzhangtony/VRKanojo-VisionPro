using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewIconsDropSupport")]
	[RequireComponent(typeof(ListViewIcons))]
	public class ListViewIconsDropSupport : MonoBehaviour, IDropSupport<TreeNode<TreeViewItem>>, IDropSupport<ListViewIconsItemDescription>
	{
		private ListViewIcons listView;

		[SerializeField]
		protected ListViewDropIndicator DropIndicator;

		public ListViewIcons ListView
		{
			get
			{
				if (listView == null)
				{
					listView = GetComponent<ListViewIcons>();
				}
				return listView;
			}
		}

		public bool CanReceiveDrop(TreeNode<TreeViewItem> data, PointerEventData eventData)
		{
			bool flag = data.Nodes == null || data.Nodes.Count == 0;
			if (flag)
			{
				int nearestIndex = ListView.GetNearestIndex(eventData);
				ShowDropIndicator(nearestIndex);
			}
			return flag;
		}

		public void Drop(TreeNode<TreeViewItem> data, PointerEventData eventData)
		{
			int nearestIndex = ListView.GetNearestIndex(eventData);
			ListViewIconsItemDescription listViewIconsItemDescription = new ListViewIconsItemDescription();
			listViewIconsItemDescription.Name = data.Item.Name;
			listViewIconsItemDescription.LocalizedName = data.Item.LocalizedName;
			listViewIconsItemDescription.Icon = data.Item.Icon;
			listViewIconsItemDescription.Value = data.Item.Value;
			ListViewIconsItemDescription item = listViewIconsItemDescription;
			AddItem(item, nearestIndex);
			data.Parent = null;
			HideDropIndicator();
		}

		public void DropCanceled(TreeNode<TreeViewItem> data, PointerEventData eventData)
		{
			HideDropIndicator();
		}

		public bool CanReceiveDrop(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			int nearestIndex = ListView.GetNearestIndex(eventData);
			ShowDropIndicator(nearestIndex);
			return true;
		}

		public void Drop(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			int nearestIndex = ListView.GetNearestIndex(eventData);
			AddItem(data, nearestIndex);
			HideDropIndicator();
		}

		public void DropCanceled(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			HideDropIndicator();
		}

		private void ShowDropIndicator(int index)
		{
			if (DropIndicator != null)
			{
				DropIndicator.Show(index, ListView);
			}
		}

		private void HideDropIndicator()
		{
			if (DropIndicator != null)
			{
				DropIndicator.Hide();
			}
		}

		private void AddItem(ListViewIconsItemDescription item, int index)
		{
			if (index == -1)
			{
				ListView.DataSource.Add(item);
			}
			else
			{
				ListView.DataSource.Insert(index, item);
			}
		}
	}
}
