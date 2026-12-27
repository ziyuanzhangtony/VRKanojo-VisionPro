using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class SwitchTest : MonoBehaviour
	{
		[SerializeField]
		private Switch Switch;

		private void Start()
		{
			if (Switch != null)
			{
				Switch.OnValueChanged.AddListener(OnSwitchChanged);
			}
		}

		private void OnSwitchChanged(bool status)
		{
			Debug.Log("switch status: " + status);
		}

		private void OnDestroy()
		{
			if (Switch != null)
			{
				Switch.OnValueChanged.RemoveListener(OnSwitchChanged);
			}
		}
	}
}
