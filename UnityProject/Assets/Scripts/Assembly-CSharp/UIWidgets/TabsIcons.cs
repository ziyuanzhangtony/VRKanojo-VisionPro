using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TabsIcons")]
	public class TabsIcons : TabsCustom<TabIcons, TabIconButtonBase>
	{
		protected override void SetButtonData(TabIconButtonBase button, int index)
		{
			button.SetData(base.TabObjects[index]);
		}
	}
}
