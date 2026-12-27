using UIWidgets;

namespace UIWidgetsSamples
{
	public class TreeViewSample : TreeViewCustom<TreeViewSampleComponent, ITreeViewSampleItem>
	{
		protected override void SetData(TreeViewSampleComponent component, ListNode<ITreeViewSampleItem> item)
		{
			component.SetData(item.Node, item.Depth);
		}

		protected override void HighlightColoring(TreeViewSampleComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(TreeViewSampleComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(TreeViewSampleComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
