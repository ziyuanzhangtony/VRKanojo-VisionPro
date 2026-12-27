using UIWidgets;

namespace UIWidgetsSamples
{
	public class ListViewVariableHeight : ListViewCustomHeight<ListViewVariableHeightComponent, ListViewVariableHeightItemDescription>
	{
		protected override void SetData(ListViewVariableHeightComponent component, ListViewVariableHeightItemDescription item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ListViewVariableHeightComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(ListViewVariableHeightComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(ListViewVariableHeightComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
