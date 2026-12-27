using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class TileViewComponentSample : ListViewItem
	{
		[SerializeField]
		public Image Icon;

		[SerializeField]
		public Text Name;

		[SerializeField]
		public Text Capital;

		[SerializeField]
		public Text Area;

		[SerializeField]
		public Text Population;

		[SerializeField]
		public Text Density;

		public bool SetNativeSize = true;

		public TileViewSample Tiles;

		public TileViewItemSample Item;

		protected bool IsColorSetted;

		public void Duplicate()
		{
			Tiles.DataSource.Add(Item);
		}

		public void Remove()
		{
			Tiles.DataSource.RemoveAt(Index);
		}

		public void SetData(TileViewItemSample item)
		{
			Item = item;
			if (Item == null)
			{
				if (Icon != null)
				{
					Icon.sprite = null;
				}
				if (Name != null)
				{
					Name.text = string.Empty;
				}
				if (Capital != null)
				{
					Capital.text = string.Empty;
				}
				if (Area != null)
				{
					Area.text = string.Empty;
				}
				if (Population != null)
				{
					Population.text = string.Empty;
				}
				if (Density != null)
				{
					Density.text = string.Empty;
				}
			}
			else
			{
				if (Icon != null)
				{
					Icon.sprite = Item.Icon;
				}
				if (Name != null)
				{
					Name.text = Item.Name;
				}
				if (Capital != null)
				{
					Capital.text = "Capital: " + Item.Capital;
				}
				if (Area != null)
				{
					Area.text = "Area: " + Item.Area.ToString("N0") + " sq. km";
				}
				if (Population != null)
				{
					Population.text = "Population: " + Item.Population.ToString("N0");
				}
				if (Density != null)
				{
					string text = ((Item.Area != 0) ? (Mathf.CeilToInt((float)Item.Population / (float)Item.Area).ToString("N") + " / sq. km") : "n/a");
					Density.text = "Density: " + text;
				}
			}
			if (Icon != null)
			{
				if (SetNativeSize)
				{
					Icon.SetNativeSize();
				}
				Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
			}
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration)
		{
			if (!IsColorSetted)
			{
				Name.color = Color.white;
				Capital.color = Color.white;
				Area.color = Color.white;
				Population.color = Color.white;
				Density.color = Color.white;
				base.Background.color = Color.white;
			}
			Name.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Capital.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Area.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Population.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			Density.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
