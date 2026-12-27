using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ComboboxIcons")]
	public class ComboboxIcons : ComboboxCustom<ListViewIcons, ListViewIconsItemComponent, ListViewIconsItemDescription>
	{
		protected override void SetData(ListViewIconsItemComponent component, ListViewIconsItemDescription item)
		{
			component.SetData(item);
		}
	}
}
