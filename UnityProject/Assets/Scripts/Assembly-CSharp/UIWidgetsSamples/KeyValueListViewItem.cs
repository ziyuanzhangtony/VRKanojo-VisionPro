using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class KeyValueListViewItem : ListViewItem
	{
		[SerializeField]
		public Text Text;

		public void SetData(KeyValuePair<string, string> item)
		{
			Text.text = item.Value;
		}
	}
}
