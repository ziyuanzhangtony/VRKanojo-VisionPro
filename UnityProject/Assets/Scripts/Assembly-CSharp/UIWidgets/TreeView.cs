using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TreeView")]
	public class TreeView : TreeViewCustom<TreeViewComponent, TreeViewItem>
	{
		protected override void SetData(TreeViewComponent component, ListNode<TreeViewItem> item)
		{
			component.SetData(item.Node, item.Depth);
		}

		protected override void HighlightColoring(TreeViewComponent component)
		{
			component.HighlightColoring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(TreeViewComponent component)
		{
			component.SelectColoring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(TreeViewComponent component)
		{
			if (component != null)
			{
				component.DefaultColoring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
			}
		}
	}
}
