using UIWidgets;

namespace UIWidgetsSamples
{
	public class TileViewSample : TileView<TileViewComponentSample, TileViewItemSample>
	{
		private bool isStartedTileViewSample;

		protected override void Awake()
		{
			Start();
		}

		private void ItemSelected(int index, ListViewItem component)
		{
			if (component != null)
			{
			}
			Debug.Log(index);
			Debug.Log(DataSource[index].Name);
		}

		private void ItemSelected(int index)
		{
			Debug.Log(index);
			Debug.Log(DataSource[index].Name);
		}

		public override void Start()
		{
			if (!isStartedTileViewSample)
			{
				isStartedTileViewSample = true;
				base.Start();
			}
		}

		protected override void SetData(TileViewComponentSample component, TileViewItemSample item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(TileViewComponentSample component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(TileViewComponentSample component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(TileViewComponentSample component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
