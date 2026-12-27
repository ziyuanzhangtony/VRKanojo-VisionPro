using UIWidgets;

namespace UIWidgetsSamples.Shops
{
	public class TraderListView : ListViewCustom<TraderListViewComponent, JRPGOrderLine>
	{
		protected override void SetData(TraderListViewComponent component, JRPGOrderLine item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(TraderListViewComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(TraderListViewComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(TraderListViewComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}
	}
}
