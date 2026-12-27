using System.Linq;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class PopupTest : MonoBehaviour
	{
		[SerializeField]
		private Popup popup;

		private Popup currentPopup;

		private ListViewInt currentListView;

		public void ShowPicker()
		{
			currentPopup = popup.Template();
			currentPopup.Show();
			currentListView = currentPopup.GetComponentInChildren<ListViewInt>();
			currentListView.DataSource = Enumerable.Range(1, 100).ToObservableList();
			currentListView.SelectedIndex = -1;
			currentListView.OnSelectObject.AddListener(Callback);
		}

		private void Callback(int index)
		{
			Debug.Log(currentListView.DataSource[index]);
			currentListView.OnSelectObject.RemoveListener(Callback);
			currentPopup.Close();
		}
	}
}
