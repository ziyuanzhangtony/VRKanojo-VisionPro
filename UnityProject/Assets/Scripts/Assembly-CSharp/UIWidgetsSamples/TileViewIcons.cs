using UIWidgets;

namespace UIWidgetsSamples
{
	public class TileViewIcons : TileView<ListViewIconsItemComponent, ListViewIconsItemDescription>
	{
		protected override void SetData(ListViewIconsItemComponent component, ListViewIconsItemDescription item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ListViewIconsItemComponent component)
		{
			component.HighlightColoring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(ListViewIconsItemComponent component)
		{
			component.SelectColoring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(ListViewIconsItemComponent component)
		{
			component.DefaultColoring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
