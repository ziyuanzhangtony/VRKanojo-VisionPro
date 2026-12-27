using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/PickerIcons")]
	public class PickerIcons : Picker<ListViewIconsItemDescription, PickerIcons>
	{
		[SerializeField]
		public ListViewIcons ListView;

		public override void BeforeOpen(ListViewIconsItemDescription defaultValue)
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
