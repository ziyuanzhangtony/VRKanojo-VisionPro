using System.Linq;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class PickerIntTest : MonoBehaviour
	{
		[SerializeField]
		private PickerInt PickerTemplate;

		[SerializeField]
		private Text Info;

		private int currentValue;

		public void Test()
		{
			PickerInt pickerInt = PickerTemplate.Template();
			pickerInt.ListView.DataSource = PickerTemplate.ListView.DataSource.ToObservableList();
			pickerInt.Show(currentValue, ValueSelected, Canceled);
		}

		private void ValueSelected(int value)
		{
			currentValue = value;
		}

		private void Canceled()
		{
			Debug.Log("canceled");
		}

		public void TestShow()
		{
			PickerInt pickerInt = PickerTemplate.Template();
			pickerInt.ListView.DataSource = Enumerable.Range(1, 100).ToObservableList();
			pickerInt.Show(currentValue, ShowValueSelected, ShowCanceled);
		}

		private void ShowValueSelected(int value)
		{
			currentValue = value;
			Info.text = "Value: " + value;
		}

		private void ShowCanceled()
		{
			Info.text = "Canceled";
		}
	}
}
