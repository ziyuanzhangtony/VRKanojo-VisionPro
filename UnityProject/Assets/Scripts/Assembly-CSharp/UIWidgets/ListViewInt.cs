using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewInt")]
	public class ListViewInt : ListViewCustom<ListViewIntComponentBase, int>
	{
		protected override void SetData(ListViewIntComponentBase component, int item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ListViewIntComponentBase component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(ListViewIntComponentBase component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(ListViewIntComponentBase component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
