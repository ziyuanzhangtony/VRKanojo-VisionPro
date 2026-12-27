using System;
using UIWidgets;

namespace UIWidgetsSamples.Tasks
{
	public class TaskView : ListViewCustom<TaskComponent, Task>
	{
		public static readonly Comparison<Task> ItemsComparison = (Task x, Task y) => x.Name.CompareTo(y.Name);

		private bool isStartedTaskView;

		public override void Start()
		{
			if (!isStartedTaskView)
			{
				isStartedTaskView = true;
				base.Start();
				DataSource.Comparison = ItemsComparison;
			}
		}

		protected override void SetData(TaskComponent component, Task item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(TaskComponent component)
		{
			component.Coloring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(TaskComponent component)
		{
			component.Coloring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(TaskComponent component)
		{
			component.Coloring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
		}
	}
}
