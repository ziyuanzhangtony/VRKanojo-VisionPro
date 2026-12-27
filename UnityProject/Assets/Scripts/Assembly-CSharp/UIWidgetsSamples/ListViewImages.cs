using UIWidgets;

namespace UIWidgetsSamples
{
	public class ListViewImages : ListViewCustomHeight<ListViewImagesComponent, ListViewImagesItem>
	{
		protected override void SetData(ListViewImagesComponent component, ListViewImagesItem item)
		{
			component.SetData(item);
		}
	}
}
