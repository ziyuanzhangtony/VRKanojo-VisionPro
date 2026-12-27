using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ComboboxIconsItemComponent")]
	public class ComboboxIconsItemComponent : ListViewIconsItemComponent
	{
		public ComboboxIcons ComboboxIcons;

		public void Remove()
		{
			ComboboxIcons.ListView.Deselect(Index);
		}
	}
}
