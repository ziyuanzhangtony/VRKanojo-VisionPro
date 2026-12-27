using System;
using UIWidgets;

namespace UIWidgetsSamples
{
	public class ListViewUnderlineSample : ListViewCustom<ListViewUnderlineSampleComponent, ListViewUnderlineSampleItemDescription>
	{
		private bool isStartedListViewCustomSample;

		private Comparison<ListViewUnderlineSampleItemDescription> itemsComparison = (ListViewUnderlineSampleItemDescription x, ListViewUnderlineSampleItemDescription y) => x.Name.CompareTo(y.Name);

		protected override void Awake()
		{
			Start();
		}

		public override void Start()
		{
			if (!isStartedListViewCustomSample)
			{
				isStartedListViewCustomSample = true;
				base.Start();
				DataSource.Comparison = itemsComparison;
			}
		}

		protected override void SetData(ListViewUnderlineSampleComponent component, ListViewUnderlineSampleItemDescription item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ListViewUnderlineSampleComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(ListViewUnderlineSampleComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(ListViewUnderlineSampleComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
