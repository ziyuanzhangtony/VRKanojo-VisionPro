using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples.Tasks
{
	public class TaskPicker : Picker<Task, TaskPicker>
	{
		[SerializeField]
		public TaskView TaskView;

		public override void BeforeOpen(Task defaultValue)
		{
			TaskView.SelectedIndex = TaskView.DataSource.IndexOf(defaultValue);
			TaskView.OnSelectObject.AddListener(ListViewCallback);
		}

		private void ListViewCallback(int index)
		{
			Selected(TaskView.DataSource[index]);
		}

		public override void BeforeClose()
		{
			TaskView.OnSelectObject.RemoveListener(ListViewCallback);
		}
	}
}
