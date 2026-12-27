using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	public class TreeViewListeners : MonoBehaviour
	{
		public TreeView Tree;

		private void Start()
		{
			Tree.NodeSelected.AddListener(NodeSelected);
			Tree.NodeDeselected.AddListener(NodeDeselected);
		}

		public void NodeSelected(TreeNode<TreeViewItem> node)
		{
			Debug.Log(node.Item.Name + " selected");
		}

		public void NodeDeselected(TreeNode<TreeViewItem> node)
		{
			Debug.Log(node.Item.Name + " deselected");
		}

		private void OnDestroy()
		{
			if (Tree != null)
			{
				Tree.NodeSelected.RemoveListener(NodeSelected);
				Tree.NodeDeselected.RemoveListener(NodeDeselected);
			}
		}
	}
}
