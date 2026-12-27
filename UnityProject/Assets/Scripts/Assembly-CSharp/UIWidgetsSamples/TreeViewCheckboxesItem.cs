using System;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[Serializable]
	public class TreeViewCheckboxesItem : TreeViewItem
	{
		[SerializeField]
		public bool Selected;

		public TreeViewCheckboxesItem(string itemName, Sprite itemIcon = null, bool itemSelected = false)
			: base(itemName, itemIcon)
		{
			Selected = itemSelected;
		}
	}
}
