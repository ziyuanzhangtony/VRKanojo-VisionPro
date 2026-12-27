using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/PickerString")]
	public class PickerString : Picker<string, PickerString>
	{
		[SerializeField]
		public ListView ListView;

		public override void BeforeOpen(string defaultValue)
		{
			ListView.SelectedIndex = ListView.DataSource.IndexOf(defaultValue);
			ListView.OnSelectString.AddListener(ListViewCallback);
		}

		private void ListViewCallback(int index, string value)
		{
			Selected(value);
		}

		public override void BeforeClose()
		{
			ListView.OnSelectString.RemoveListener(ListViewCallback);
		}
	}
}
