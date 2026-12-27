using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TestTreeViewCheckboxes : MonoBehaviour
	{
		public TreeViewCheckboxes Tree;

		private void Start()
		{
			Tree.Start();
			SetTreeNodes();
			Tree.OnNodeCheckboxChanged.AddListener(CheckboxChanged);
		}

		private void SetTreeNodes()
		{
			ObservableList<TreeNode<TreeViewCheckboxesItem>> observableList = new ObservableList<TreeNode<TreeViewCheckboxesItem>>();
			observableList.Add(new TreeNode<TreeViewCheckboxesItem>(new TreeViewCheckboxesItem("Item 1")));
			observableList.Add(new TreeNode<TreeViewCheckboxesItem>(new TreeViewCheckboxesItem("Item 2")));
			observableList.Add(new TreeNode<TreeViewCheckboxesItem>(new TreeViewCheckboxesItem("Item 3")));
			observableList[0].Nodes = new ObservableList<TreeNode<TreeViewCheckboxesItem>>();
			observableList[0].Nodes.Add(new TreeNode<TreeViewCheckboxesItem>(new TreeViewCheckboxesItem("Item 1-1")));
			observableList[0].Nodes.Add(new TreeNode<TreeViewCheckboxesItem>(new TreeViewCheckboxesItem("Item 1-2")));
			Tree.Nodes = observableList;
		}

		public void CheckboxChanged(TreeNode<TreeViewCheckboxesItem> node)
		{
			if (node.Item.Selected)
			{
				Debug.Log(node.Item.Name + " selected");
			}
			else
			{
				Debug.Log(node.Item.Name + " deselected");
			}
		}

		private void OnDestroy()
		{
			if (Tree != null)
			{
				Tree.OnNodeCheckboxChanged.RemoveListener(CheckboxChanged);
			}
		}
	}
}
