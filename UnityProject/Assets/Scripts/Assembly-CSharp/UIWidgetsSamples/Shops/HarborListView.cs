using UIWidgets;

namespace UIWidgetsSamples.Shops
{
	public class HarborListView : ListViewCustom<HarborListViewComponent, HarborOrderLine>
	{
		protected override void SetData(HarborListViewComponent component, HarborOrderLine item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(HarborListViewComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(HarborListViewComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(HarborListViewComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
