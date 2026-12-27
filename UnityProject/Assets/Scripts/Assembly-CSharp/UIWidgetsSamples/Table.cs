using UIWidgets;

namespace UIWidgetsSamples
{
	public class Table : ListViewCustom<TableRowComponent, TableRow>
	{
		protected override void SetData(TableRowComponent component, TableRow item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(TableRowComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(TableRowComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(TableRowComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
