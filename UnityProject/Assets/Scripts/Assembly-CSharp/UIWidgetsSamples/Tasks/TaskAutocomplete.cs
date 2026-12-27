using UIWidgets;

namespace UIWidgetsSamples.Tasks
{
	public class TaskAutocomplete : AutocompleteCustom<Task, TaskComponent, TaskView>
	{
		public override bool Startswith(Task value)
		{
			if (CaseSensitive)
			{
				return value.Name.StartsWith(Input);
			}
			return value.Name.ToLower().StartsWith(Input.ToLower());
		}

		public override bool Contains(Task value)
		{
			if (CaseSensitive)
			{
				return value.Name.Contains(Input);
			}
			return value.Name.ToLower().Contains(Input.ToLower());
		}

		protected override string GetStringValue(Task value)
		{
			return value.Name;
		}
	}
}
