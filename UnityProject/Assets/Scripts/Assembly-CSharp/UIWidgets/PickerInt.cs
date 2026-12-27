using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/PickerInt")]
	public class PickerInt : Picker<int, PickerInt>
	{
		[SerializeField]
		public ListViewInt ListView;

		public override void BeforeOpen(int defaultValue)
		{
			ListView.SelectedIndex = ListView.DataSource.IndexOf(defaultValue);
			ListView.OnSelectObject.AddListener(ListViewCallback);
		}

		private void ListViewCallback(int index)
		{
			Selected(ListView.DataSource[index]);
		}

		public override void BeforeClose()
		{
			ListView.OnSelectObject.RemoveListener(ListViewCallback);
		}
	}
}
