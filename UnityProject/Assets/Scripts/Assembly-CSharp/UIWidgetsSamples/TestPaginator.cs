using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TestPaginator : MonoBehaviour
	{
		[SerializeField]
		private ScrollRectPaginator paginator;

		public void Test()
		{
			Debug.Log(paginator.Pages);
			paginator.CurrentPage = 2;
		}
	}
}
