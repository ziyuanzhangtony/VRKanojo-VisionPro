using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples.Tasks
{
	public class TaskComponent : ListViewItem
	{
		public Text Name;

		public Progressbar Progressbar;

		private Task item;

		protected bool IsColorSetted;

		public Task Item
		{
			get
			{
				return item;
			}
			set
			{
				if (item != null)
				{
					item.OnProgressChange -= UpdateProgressbar;
				}
				item = value;
				if (item != null)
				{
					Name.text = item.Name;
					Progressbar.Value = item.Progress;
					item.OnProgressChange += UpdateProgressbar;
				}
			}
		}

		public void SetData(Task item)
		{
			Item = item;
		}

		private void UpdateProgressbar()
		{
			Progressbar.Animate(item.Progress);
		}

		protected override void OnDestroy()
		{
			Item = null;
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Name.color = Color.white;
				base.Background.color = Color.white;
			}
			Name.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
