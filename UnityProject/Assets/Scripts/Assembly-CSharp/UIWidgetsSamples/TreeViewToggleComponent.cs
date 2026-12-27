using UIWidgets;

namespace UIWidgetsSamples
{
	public class TreeViewToggleComponent : TreeViewComponent
	{
		public void ProcessClick()
		{
			base.Item.Value = ((base.Item.Value == 0) ? 1 : 0);
			if (base.Item.Value == 1)
			{
				Debug.Log("selected: " + base.Item.Name);
			}
			else
			{
				Debug.Log("deselected: " + base.Item.Name);
			}
		}
	}
}
