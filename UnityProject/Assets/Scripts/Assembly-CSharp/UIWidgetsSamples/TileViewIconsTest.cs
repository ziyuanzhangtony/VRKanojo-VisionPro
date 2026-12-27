using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TileViewIconsTest : MonoBehaviour
	{
		public void ChangeLayoutSettings()
		{
			TileViewIcons component = GetComponent<TileViewIcons>();
			component.Layout.Spacing = new Vector2(5f, 50f);
			component.Layout.UpdateLayout();
			component.ScrollRect.GetComponent<ResizeListener>().OnResize.Invoke();
		}
	}
}
