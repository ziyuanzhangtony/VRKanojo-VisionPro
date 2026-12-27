using System.Collections.Generic;
using UIWidgets;

namespace UIWidgetsSamples
{
	public class KeyValueCombobox : ComboboxCustom<KeyValueListView, KeyValueListViewItem, KeyValuePair<string, string>>
	{
		protected override void SetData(KeyValueListViewItem component, KeyValuePair<string, string> item)
		{
			component.SetData(item);
		}
	}
}
