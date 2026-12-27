using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewStringComponent")]
	public class ListViewStringComponent : ListViewItem
	{
		public Text Text;

		protected bool IsColorSetted;

		public virtual void SetData(string text)
		{
			Text.text = text.Replace("\\n", "\n");
		}

		public virtual void DefaultColoring(Color primary, Color background, float fadeDuration = 0f)
		{
			Coloring(primary, background, fadeDuration);
		}

		public virtual void HighlightColoring(Color primary, Color background, float fadeDuration = 0f)
		{
			Coloring(primary, background, fadeDuration);
		}

		public virtual void SelectColoring(Color primary, Color background, float fadeDuration = 0f)
		{
			Coloring(primary, background, fadeDuration);
		}

		protected virtual void Coloring(Color primary, Color background, float fadeDuration = 0f)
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
