using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class TreeViewCheckboxesComponent : TreeViewComponentBase<TreeViewCheckboxesItem>
	{
		private TreeViewCheckboxesItem item;

		public NodeToggleEvent NodeCheckboxChanged = new NodeToggleEvent();

		public Toggle Checkbox;

		protected bool IsColorSetted;

		public TreeViewCheckboxesItem Item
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

		public override void SetData(TreeNode<TreeViewCheckboxesItem> newNode, int depth)
		{
			base.Node = newNode;
			base.SetData(base.Node, depth);
			Item = ((!(base.Node == null)) ? base.Node.Item : null);
		}

		public void ToggleChanged()
		{
			Item.Selected = Checkbox.isOn;
			NodeCheckboxChanged.Invoke(Index);
		}

		protected virtual void UpdateView()
		{
			if (!(Icon == null) && !(Text == null))
			{
				if (Item == null)
				{
					Icon.sprite = null;
					Text.text = string.Empty;
					Checkbox.isOn = false;
				}
				else
				{
					Icon.sprite = Item.Icon;
					Text.text = Item.LocalizedName ?? Item.Name;
					Checkbox.isOn = Item.Selected;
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

		protected override void OnDestroy()
		{
			if (item != null)
			{
				item.OnChange -= UpdateView;
			}
			base.OnDestroy();
		}

		public virtual void Coloring(Color primary, Color background, float fadeDuration = 0f)
		{
			Text.color = Color.white;
			base.Background.color = Color.white;
			Text.CrossFadeColor(primary, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			base.Background.CrossFadeColor(background, (!IsColorSetted) ? 0f : fadeDuration, true, true);
			IsColorSetted = true;
		}
	}
}
