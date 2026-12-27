using System.Linq;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TestListViewSlider : MonoBehaviour
	{
		[SerializeField]
		private ListViewSlider ListView;

		public void SetList()
		{
			ObservableList<ListViewSliderItem> observableList = new ObservableList<ListViewSliderItem>();
			foreach (int item in Enumerable.Range(0, 100))
			{
				observableList.Add(new ListViewSliderItem
				{
					Value = item
				});
				observableList[item].Value = Random.Range(0, 100);
			}
			ListView.DataSource = observableList;
		}
	}
}
