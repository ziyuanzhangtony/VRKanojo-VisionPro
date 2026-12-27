using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TestNotify : MonoBehaviour
	{
		[SerializeField]
		private Notify notifyPrefab;

		public void ShowNotify()
		{
			notifyPrefab.Template().Show("Achievement unlocked. Hide after 3 seconds.", 3f);
		}
	}
}
