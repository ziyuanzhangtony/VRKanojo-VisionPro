using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewIconsItemComponent")]
	public class ListViewIconsItemComponent : ListViewItem, IResizableItem
	{
		[SerializeField]
		public Image Icon;

		[SerializeField]
		public Text Text;

		public bool SetNativeSize = true;

		protected ListViewIconsItemDescription item;

		protected bool IsColorSetted;

		public GameObject[] ObjectsToResize
		{
			get
			{
				return new GameObject[2]
				{
					Icon.transform.parent.gameObject,
					Text.gameObject
				};
			}
		}

		public ListViewIconsItemDescription Item
		{
			get
			{
				return item;
			}
		}

		public virtual void SetData(ListViewIconsItemDescription newItem)
		{
			item = newItem;
			base.name = ((newItem != null) ? newItem.Name : "DefaultItem (Clone)");
			if (item == null)
			{
				if (Icon != null)
				{
					Icon.sprite = null;
				}
				Text.text = string.Empty;
			}
			else
			{
				if (Icon != null)
				{
					Icon.sprite = item.Icon;
				}
				Text.text = item.LocalizedName ?? item.Name;
			}
			if (SetNativeSize && Icon != null)
			{
				Icon.SetNativeSize();
			}
			if (Icon != null)
			{
				Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
			}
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

		public override void MovedToCache()
		{
			if (Icon != null)
			{
				Icon.sprite = null;
			}
		}
	}
}
