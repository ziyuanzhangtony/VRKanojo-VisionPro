using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class ListViewCustomSampleComponent : ListViewItem
	{
		[SerializeField]
		public Image Icon;

		[SerializeField]
		public Text Text;

		[SerializeField]
		public Progressbar Progressbar;

		protected bool IsColorSetted;

		public void SetData(ListViewCustomSampleItemDescription item)
		{
			if (item == null)
			{
				Icon.sprite = null;
				Text.text = string.Empty;
				Progressbar.Value = 0;
			}
			else
			{
				Icon.sprite = item.Icon;
				Text.text = item.Name;
				Progressbar.Value = item.Progress;
			}
			Icon.SetNativeSize();
			Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Text.color = Color.white;
				base.Background.color = Color.white;
			}
			Text.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
