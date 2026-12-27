using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TreeViewSampleComponent : TreeViewComponentBase<ITreeViewSampleItem>
	{
		private ITreeViewSampleItem item;

		protected bool IsColorSetted;

		public ITreeViewSampleItem Item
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

		public override void SetData(TreeNode<ITreeViewSampleItem> node, int depth)
		{
			base.SetData(node, depth);
			ITreeViewSampleItem treeViewSampleItem2;
			if (node == null)
			{
				ITreeViewSampleItem treeViewSampleItem = null;
				treeViewSampleItem2 = treeViewSampleItem;
			}
			else
			{
				treeViewSampleItem2 = node.Item;
			}
			Item = treeViewSampleItem2;
		}

		protected virtual void UpdateView()
		{
			if (Item == null)
			{
				Icon.sprite = null;
				Text.text = string.Empty;
			}
			else
			{
				Item.Display(this);
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (item != null)
			{
				item.OnChange -= UpdateView;
			}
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
