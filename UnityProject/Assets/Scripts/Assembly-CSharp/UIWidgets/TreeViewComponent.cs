using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TreeViewComponent")]
	public class TreeViewComponent : TreeViewComponentBase<TreeViewItem>
	{
		private TreeViewItem item;

		protected bool IsColorSetted;

		public TreeViewItem Item
		{
			get
			{
				return item;
			}
			set
			{
				if (item != null)
				{
					item.OnChange -= UpdateView;
				}
				item = value;
				if (item != null)
				{
					item.OnChange += UpdateView;
				}
				UpdateView();
			}
		}

		public override void SetData(TreeNode<TreeViewItem> newNode, int depth)
		{
			base.Node = newNode;
			base.SetData(base.Node, depth);
			Item = ((!(base.Node == null)) ? base.Node.Item : null);
		}

		protected virtual void UpdateView()
		{
			if (!(Icon == null) && !(Text == null))
			{
				if (Item == null)
				{
					Icon.sprite = null;
					Text.text = string.Empty;
				}
				else
				{
					Icon.sprite = Item.Icon;
					Text.text = Item.LocalizedName ?? Item.Name;
				}
				if (SetNativeSize)
				{
					Icon.SetNativeSize();
				}
				Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
			}
		}

		public override void MovedToCache()
		{
			if (Icon != null)
			{
				Icon.sprite = null;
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

		protected override void OnDestroy()
		{
			if (item != null)
			{
				item.OnChange -= UpdateView;
			}
			base.OnDestroy();
		}
	}
}
