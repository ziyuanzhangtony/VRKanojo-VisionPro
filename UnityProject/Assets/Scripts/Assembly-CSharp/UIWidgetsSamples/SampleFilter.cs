using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(Combobox))]
	public class SampleFilter : MonoBehaviour
	{
		public GameObject Container;

		private Combobox combobox;

		private void Start()
		{
			combobox = GetComponent<Combobox>();
			if (combobox != null)
			{
				combobox.OnSelect.AddListener(Filter);
			}
		}

		private void Filter(int index, string item)
		{
			foreach (Transform item2 in Container.transform)
			{
				bool active = item == "All" || item2.gameObject.name.StartsWith(item);
				item2.gameObject.SetActive(active);
			}
		}

		private void OnDestroy()
		{
			if (combobox != null)
			{
				combobox.OnSelect.RemoveListener(Filter);
			}
		}
	}
}
