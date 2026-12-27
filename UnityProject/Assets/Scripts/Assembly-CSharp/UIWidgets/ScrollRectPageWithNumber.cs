using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ScrollRectPageWithNumber")]
	public class ScrollRectPageWithNumber : ScrollRectPage
	{
		[SerializeField]
		public Text Number;

		public override void SetPage(int page)
		{
			base.SetPage(page);
			if (Number != null)
			{
				Number.text = (page + 1).ToString();
			}
		}
	}
}
