using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class ListViewVariableHeightComponent : ListViewItem
	{
		[SerializeField]
		public Text Name;

		[SerializeField]
		public Text Text;

		protected bool IsColorSetted;

		public float Height
		{
			get
			{
				return CalculateHeight();
			}
		}

		public void SetData(ListViewVariableHeightItemDescription item)
		{
			Name.text = item.Name;
			Text.text = item.Text.Replace("\\n", "\n");
		}

		private float CalculateHeight()
		{
			float num = 58f;
			float num2 = 21f;
			float num3 = 17f;
			float num4 = num - num2 - num3;
			return num4 + Name.preferredHeight + Text.preferredHeight;
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Name.color = Color.white;
				Text.color = Color.white;
				base.Background.color = Color.white;
			}
			Name.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Text.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
