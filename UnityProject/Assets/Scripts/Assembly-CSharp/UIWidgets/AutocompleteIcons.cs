using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/AutocompleteIcons")]
	[RequireComponent(typeof(ListViewIcons))]
	public class AutocompleteIcons : AutocompleteCustom<ListViewIconsItemDescription, ListViewIconsItemComponent, ListViewIcons>
	{
		public override bool Startswith(ListViewIconsItemDescription value)
		{
			if (CaseSensitive)
			{
				return value.Name.StartsWith(Input) || (value.LocalizedName != null && value.LocalizedName.StartsWith(Input));
			}
			return value.Name.ToLower().StartsWith(Input.ToLower()) || (value.LocalizedName != null && value.LocalizedName.ToLower().StartsWith(Input.ToLower()));
		}

		public override bool Contains(ListViewIconsItemDescription value)
		{
			if (CaseSensitive)
			{
				return value.Name.Contains(Input) || (value.LocalizedName != null && value.LocalizedName.Contains(Input));
			}
			return value.Name.ToLower().Contains(Input.ToLower()) || (value.LocalizedName != null && value.LocalizedName.ToLower().Contains(Input.ToLower()));
		}

		protected override string GetStringValue(ListViewIconsItemDescription value)
		{
			return value.LocalizedName ?? value.Name;
		}
	}
}
