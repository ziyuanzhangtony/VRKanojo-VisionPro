using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class ListViewUnderlineSampleComponent : ListViewItem
	{
		[SerializeField]
		public Image Icon;

		[SerializeField]
		public Text Text;

		[SerializeField]
		public Image Underline;

		protected bool IsColorSetted;

		public void SetData(ListViewUnderlineSampleItemDescription item)
		{
			Icon.sprite = item.Icon;
			Text.text = item.Name;
			Icon.SetNativeSize();
			Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Underline.color = Color.white;
				Text.color = Color.white;
			}
			Underline.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Text.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
