using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewIntComponent : ListViewIntComponentBase
	{
		[SerializeField]
		public Text Number;

		protected bool IsColorSetted;

		public override void SetData(int item)
		{
			Number.text = item.ToString();
		}

		public override void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Number.color = Color.white;
				base.Background.color = Color.white;
			}
			Number.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
