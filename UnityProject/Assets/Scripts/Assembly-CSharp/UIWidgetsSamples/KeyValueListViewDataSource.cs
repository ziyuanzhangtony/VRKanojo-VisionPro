using System.Collections.Generic;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[RequireComponent(typeof(KeyValueListView))]
	public class KeyValueListViewDataSource : MonoBehaviour
	{
		private void Start()
		{
			ObservableList<KeyValuePair<string, string>> dataSource = GetComponent<KeyValueListView>().DataSource;
			dataSource.BeginUpdate();
			dataSource.Add(new KeyValuePair<string, string>("AT", "Austria"));
			dataSource.Add(new KeyValuePair<string, string>("CN", "China"));
			dataSource.Add(new KeyValuePair<string, string>("KR", "Korea"));
			dataSource.Add(new KeyValuePair<string, string>("JP", "Japan"));
			dataSource.Add(new KeyValuePair<string, string>("DE", "Germany"));
			dataSource.Add(new KeyValuePair<string, string>("FI", "Finland"));
			dataSource.EndUpdate();
		}
	}
}
