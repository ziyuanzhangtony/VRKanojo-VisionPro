using UIWidgets;

namespace UIWidgetsSamples.ToDoList
{
	public class ToDoListView : ListViewCustomHeight<ToDoListViewComponent, ToDoListItem>
	{
		private bool isStarted;

		protected override void Awake()
		{
			Start();
		}

		public override void Start()
		{
			if (!isStarted)
			{
				isStarted = true;
				base.Start();
			}
		}

		protected override void SetData(ToDoListViewComponent component, ToDoListItem item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ToDoListViewComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(ToDoListViewComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(ToDoListViewComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
