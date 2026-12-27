using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewIcons")]
	public class ListViewIcons : ListViewCustom<ListViewIconsItemComponent, ListViewIconsItemDescription>
	{
		[NonSerialized]
		private bool isStartedListViewIcons;

		protected Comparison<ListViewIconsItemDescription> ItemsComparison = (ListViewIconsItemDescription x, ListViewIconsItemDescription y) => (x.LocalizedName ?? x.Name).CompareTo(y.LocalizedName ?? y.Name);

		protected override void Awake()
		{
			Start();
		}

		public override void Start()
		{
			if (isStartedListViewIcons)
			{
				return;
			}
			isStartedListViewIcons = true;
			base.Start();
			base.SortFunc = (IEnumerable<ListViewIconsItemDescription> list) => list.OrderBy((ListViewIconsItemDescription item) => item.LocalizedName ?? item.Name);
		}

		protected override void SetData(ListViewIconsItemComponent component, ListViewIconsItemDescription item)
		{
			component.SetData(item);
		}

		protected override void HighlightColoring(ListViewIconsItemComponent component)
		{
			component.HighlightColoring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
		}

		protected override void SelectColoring(ListViewIconsItemComponent component)
		{
			component.SelectColoring(base.SelectedColor, base.SelectedBackgroundColor, FadeDuration);
		}

		protected override void DefaultColoring(ListViewIconsItemComponent component)
		{
			if (component != null)
			{
				component.DefaultColoring(base.DefaultColor, base.DefaultBackgroundColor, FadeDuration);
			}
		}
	}
}
