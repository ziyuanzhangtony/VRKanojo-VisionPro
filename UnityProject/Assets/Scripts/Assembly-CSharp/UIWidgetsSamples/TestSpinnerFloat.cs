using System.Globalization;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TestSpinnerFloat : MonoBehaviour
	{
		[SerializeField]
		private SpinnerFloat spinner;

		public void ChangeCulture()
		{
			spinner.Culture = CultureInfo.GetCultureInfo("ru-RU");
		}
	}
}
