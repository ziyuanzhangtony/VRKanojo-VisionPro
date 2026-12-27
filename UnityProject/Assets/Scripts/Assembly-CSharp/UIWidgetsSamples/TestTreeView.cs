using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UIWidgetsSamples
{
	public class TestTreeView : MonoBehaviour
	{
		public TreeView Tree;

		private ObservableList<TreeNode<TreeViewItem>> nodes;

		private ObservableList<TreeNode<TreeViewItem>> UINodes;

		[Tooltip("Requirements: start value should be less than end value; Recommended start value = 0; end value = 1;")]
		[SerializeField]
		public AnimationCurve Movement = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		private Comparison<TreeNode<TreeViewItem>> comparisonAsc = (TreeNode<TreeViewItem> x, TreeNode<TreeViewItem> y) => (x.Item.LocalizedName ?? x.Item.Name).CompareTo(y.Item.LocalizedName ?? y.Item.Name);

		private Comparison<TreeNode<TreeViewItem>> comparisonDesc = (TreeNode<TreeViewItem> x, TreeNode<TreeViewItem> y) => -(x.Item.LocalizedName ?? x.Item.Name).CompareTo(y.Item.LocalizedName ?? y.Item.Name);

		private Dictionary<string, ObservableList<TreeNode<TreeViewItem>>> dNodes;

		private ObservableList<TreeNode<TreeViewItem>> nodes5k;

		private ObservableList<TreeNode<TreeViewItem>> nodes10k;

		private ObservableList<TreeNode<TreeViewItem>> nodes50k;

		public TestTreeView()
		{
			List<int> items = new List<int> { 5, 5, 2 };
			nodes = GenerateTreeNodes(items);
		}

		private void Start()
		{
			Tree.Start();
			Tree.Nodes = nodes;
		}

		public void UseDuplicates()
		{
			nodes.OnChange += UpdateUINodes;
			UpdateUINodes();
		}

		private void UpdateUINodes()
		{
			UINodes = DuplicateNodes(nodes);
			Tree.Nodes = UINodes;
		}

		private ObservableList<TreeNode<T>> DuplicateNodes<T>(ObservableList<TreeNode<T>> source)
		{
			ObservableList<TreeNode<T>> observableList = new ObservableList<TreeNode<T>>();
			foreach (TreeNode<T> item in (IEnumerable<TreeNode<T>>)source)
			{
				observableList.Add(new TreeNode<T>(item.Item, (item.Nodes != null) ? DuplicateNodes(item.Nodes as ObservableList<TreeNode<T>>) : null, item.IsExpanded, item.IsVisible));
			}
			return observableList;
		}

		public void SetComparison()
		{
			(nodes[0].Nodes as ObservableList<TreeNode<TreeViewItem>>).Comparison = comparisonDesc;
			nodes.Comparison = comparisonDesc;
		}

		public void AddSubNodes()
		{
			if (nodes.Count != 0)
			{
				TreeNode<TreeViewItem> treeNode = nodes[0];
				if (treeNode.Nodes == null)
				{
					treeNode.Nodes = new ObservableList<TreeNode<TreeViewItem>>();
				}
				TreeViewItem nodeItem = new TreeViewItem("Subnode 1");
				TreeNode<TreeViewItem> item = new TreeNode<TreeViewItem>(nodeItem);
				TreeViewItem nodeItem2 = new TreeViewItem("Subnode 2");
				TreeNode<TreeViewItem> item2 = new TreeNode<TreeViewItem>(nodeItem2);
				TreeViewItem nodeItem3 = new TreeViewItem("Subnode 3");
				TreeNode<TreeViewItem> item3 = new TreeNode<TreeViewItem>(nodeItem3);
				treeNode.Nodes.BeginUpdate();
				treeNode.Nodes.Add(item);
				treeNode.Nodes.Add(item2);
				treeNode.Nodes.Add(item3);
				treeNode.Nodes.EndUpdate();
			}
		}

		public void SelectNode()
		{
			TreeNode<TreeViewItem> node_to_select = nodes[0].Nodes[0];
			int index = Tree.DataSource.FindIndex((ListNode<TreeViewItem> x) => x.Node == node_to_select);
			Tree.Select(index);
		}

		public void ScrollToNewNode()
		{
			TreeViewItem nodeItem = new TreeViewItem("New node");
			TreeNode<TreeViewItem> treeNode = new TreeNode<TreeViewItem>(nodeItem);
			nodes.Add(treeNode);
			ScrollToNodeAnimated(treeNode);
		}

		public void ScrollToNode(TreeNode<TreeViewItem> node)
		{
			int num = Tree.DataSource.FindIndex((ListNode<TreeViewItem> x) => x.Node == node);
			if (num != -1)
			{
				Tree.ScrollTo(num);
			}
		}

		public void ScrollToNodeAnimated(TreeNode<TreeViewItem> node)
		{
			int num = Tree.DataSource.FindIndex((ListNode<TreeViewItem> x) => x.Node == node);
			if (num != -1)
			{
				StartCoroutine(RunAnimation(num, false));
			}
		}

		private IEnumerator RunAnimation(int index, bool unscaledTime)
		{
			float startPosition = ((!Tree.IsHorizontal()) ? Tree.ScrollRect.content.anchoredPosition.y : Tree.ScrollRect.content.anchoredPosition.x);
			float endPosition = Tree.GetItemPosition(index);
			if (endPosition > startPosition)
			{
				endPosition = Tree.GetItemPositionBottom(index);
			}
			float animationLength = Movement.keys[Movement.keys.Length - 1].time;
			float startTime = ((!unscaledTime) ? Time.time : Time.unscaledTime);
			float delta;
			do
			{
				delta = ((!unscaledTime) ? Time.time : Time.unscaledTime) - startTime;
				float value = Movement.Evaluate(delta);
				float position = startPosition + (endPosition - startPosition) * value;
				if (Tree.IsHorizontal())
				{
					Tree.ScrollRect.content.anchoredPosition = new Vector2(position, Tree.ScrollRect.content.anchoredPosition.y);
				}
				else
				{
					Tree.ScrollRect.content.anchoredPosition = new Vector2(Tree.ScrollRect.content.anchoredPosition.x, position);
				}
				yield return null;
			}
			while (delta < animationLength);
			if (Tree.IsHorizontal())
			{
				Tree.ScrollRect.content.anchoredPosition = new Vector2(endPosition, Tree.ScrollRect.content.anchoredPosition.y);
			}
			else
			{
				Tree.ScrollRect.content.anchoredPosition = new Vector2(Tree.ScrollRect.content.anchoredPosition.x, endPosition);
			}
		}

		public void GetSelectedNodes()
		{
			Debug.Log(Tree.SelectedIndex);
			Debug.Log(string.Join(",", Tree.SelectedIndicies.Select((int x) => x.ToString()).ToArray()));
			List<TreeNode<TreeViewItem>> selectedNodes = Tree.SelectedNodes;
			if (selectedNodes != null)
			{
				selectedNodes.ForEach((TreeNode<TreeViewItem> node) =>
				{
					Debug.Log(node.Item.Name);
				});
			}
		}

		public void GetNodePath()
		{
			List<TreeNode<TreeViewItem>> path = nodes[0].Nodes[0].Nodes[0].Path;
			path.ForEach((TreeNode<TreeViewItem> node) =>
			{
				Debug.Log(node.Item.Name);
			});
		}

		public void SelectNodes()
		{
			if (nodes.Count != 0 && nodes[0].Nodes.Count != 0)
			{
				TreeNode<TreeViewItem> node = nodes[0].Nodes[0];
				List<TreeNode<TreeViewItem>> list = new List<TreeNode<TreeViewItem>>();
				GetChildrenNodes(node, list);
				Tree.SelectedNodes = Tree.SelectedNodes.Union(list).ToList();
			}
		}

		public void DeselectNodes()
		{
			if (nodes.Count != 0 && nodes[0].Nodes.Count != 0)
			{
				TreeNode<TreeViewItem> node = nodes[0].Nodes[0];
				List<TreeNode<TreeViewItem>> list = new List<TreeNode<TreeViewItem>>();
				GetChildrenNodes(node, list);
				Tree.SelectedNodes = Tree.SelectedNodes.Except(list).ToList();
			}
		}

		private void GetChildrenNodes(TreeNode<TreeViewItem> node, List<TreeNode<TreeViewItem>> children)
		{
			if (node.Nodes != null)
			{
				children.AddRange(node.Nodes);
				node.Nodes.ForEach((TreeNode<TreeViewItem> x) =>
				{
					GetChildrenNodes(x, children);
				});
			}
		}

		public void SetOnlyOnSelectable()
		{
			Tree.Multiple = false;
		}

		public void SetMultipleSelectable()
		{
			Tree.Multiple = true;
		}

		public void SortAsc()
		{
			nodes.BeginUpdate();
			ApplyNodesSort(nodes, comparisonAsc);
			nodes.EndUpdate();
		}

		public void SortDesc()
		{
			nodes.BeginUpdate();
			ApplyNodesSort(nodes, comparisonDesc);
			nodes.EndUpdate();
		}

		private void ApplyNodesSort<T>(ObservableList<TreeNode<T>> nodes, Comparison<TreeNode<T>> comparison)
		{
			nodes.Sort(comparison);
			nodes.ForEach((TreeNode<T> node) =>
			{
				if (node.Nodes != null)
				{
					ApplyNodesSort(node.Nodes as ObservableList<TreeNode<T>>, comparison);
				}
			});
		}

		public void TestRemove(string name)
		{
			RemoveByName(nodes, name);
		}

		public void RemoveByName(ObservableList<TreeNode<TreeViewItem>> nodes, string name)
		{
			Remove(nodes, (TreeNode<TreeViewItem> x) => x.Item.Name == name);
		}

		public bool Remove<T>(ObservableList<TreeNode<T>> nodes, Predicate<TreeNode<T>> match)
		{
			TreeNode<T> treeNode = nodes.Find(match);
			if (treeNode != null)
			{
				treeNode.Parent = null;
				return true;
			}
			foreach (TreeNode<T> item in (IEnumerable<TreeNode<T>>)nodes)
			{
				if (item.Nodes == null || !Remove(item.Nodes as ObservableList<TreeNode<T>>, match))
				{
					continue;
				}
				return true;
			}
			return false;
		}

		public void TestReorder(string name)
		{
			ChangePositionByName(nodes, name, 0);
		}

		public void ChangePositionByName(ObservableList<TreeNode<TreeViewItem>> nodes, string name, int position)
		{
			ChangePosition(nodes, (TreeNode<TreeViewItem> x) => x.Item.Name == name, position);
		}

		public bool ChangePosition<T>(ObservableList<TreeNode<T>> nodes, Predicate<TreeNode<T>> match, int position)
		{
			TreeNode<T> treeNode = nodes.Find(match);
			if (treeNode != null)
			{
				nodes.BeginUpdate();
				nodes.Remove(treeNode);
				nodes.Insert(position, treeNode);
				nodes.EndUpdate();
				return true;
			}
			foreach (TreeNode<T> item in (IEnumerable<TreeNode<T>>)nodes)
			{
				if (item.Nodes == null || !ChangePosition(item.Nodes as ObservableList<TreeNode<T>>, match, position))
				{
					continue;
				}
				return true;
			}
			return false;
		}

		public void Test10K()
		{
			List<int> list = new List<int>();
			list.Add(10);
			list.Add(10);
			list.Add(10);
			list.Add(10);
			List<int> items = list;
			nodes = GenerateTreeNodes(items);
			Tree.Nodes = nodes;
		}

		public void LongNames()
		{
			List<int> list = new List<int>();
			list.Add(2);
			list.Add(2);
			list.Add(2);
			list.Add(2);
			list.Add(2);
			list.Add(2);
			list.Add(2);
			list.Add(2);
			list.Add(2);
			List<int> items = list;
			nodes = GenerateTreeNodes(items);
			Tree.Nodes = nodes;
		}

		public void PerformanceCheck(string k)
		{
			if (dNodes == null)
			{
				dNodes = new Dictionary<string, ObservableList<TreeNode<TreeViewItem>>>();
				List<int> list = new List<int>();
				list.Add(10);
				list.Add(10);
				list.Add(10);
				List<int> items = list;
				dNodes.Add("1k", GenerateTreeNodes(items));
				list = new List<int>();
				list.Add(5);
				list.Add(10);
				list.Add(10);
				list.Add(10);
				List<int> items2 = list;
				dNodes.Add("5k", GenerateTreeNodes(items2));
				list = new List<int>();
				list.Add(10);
				list.Add(10);
				list.Add(10);
				list.Add(10);
				List<int> items3 = list;
				dNodes.Add("10k", GenerateTreeNodes(items3));
				list = new List<int>();
				list.Add(5);
				list.Add(10);
				list.Add(10);
				list.Add(10);
				list.Add(10);
				List<int> items4 = list;
				dNodes.Add("50k", GenerateTreeNodes(items4));
			}
			nodes = dNodes[k];
			Tree.Nodes = dNodes[k];
		}

		public void SetTreeNodes()
		{
			Tree.Nodes = nodes;
			nodes.BeginUpdate();
			TreeViewItem nodeItem = new TreeViewItem("added");
			TreeNode<TreeViewItem> item = new TreeNode<TreeViewItem>(nodeItem);
			nodes.Add(item);
			nodes[1].IsVisible = false;
			nodes[2].Nodes[1].IsVisible = false;
			nodes.EndUpdate();
		}

		public void AddNode()
		{
			TreeViewItem nodeItem = new TreeViewItem("New node");
			TreeNode<TreeViewItem> item = new TreeNode<TreeViewItem>(nodeItem);
			nodes.Add(item);
		}

		public void ToggleNode()
		{
			nodes[0].Nodes[0].IsExpanded = !nodes[0].Nodes[0].IsExpanded;
		}

		public void ChangeNodesName()
		{
			nodes[0].Item.Name = "Node renamed from code";
			nodes[0].Nodes[1].Item.Name = "Another node renamed from code";
		}

		public void ResetFilter()
		{
			nodes.BeginUpdate();
			nodes.ForEach(SetVisible);
			nodes.EndUpdate();
		}

		private void SetVisible(TreeNode<TreeViewItem> node)
		{
			if (node.Nodes != null)
			{
				node.Nodes.ForEach(SetVisible);
			}
			node.IsVisible = true;
		}

		public void Filter(string nameContains)
		{
			nodes.BeginUpdate();
			SampleFilter(nodes, (TreeViewItem x) => x.Name.Contains(nameContains));
			nodes.EndUpdate();
		}

		public void Clear()
		{
			nodes = new ObservableList<TreeNode<TreeViewItem>>();
			Tree.Nodes = nodes;
		}

		private bool SampleFilter(IObservableList<TreeNode<TreeViewItem>> nodes, Func<TreeViewItem, bool> filterFunc)
		{
			return nodes.Count((TreeNode<TreeViewItem> x) =>
			{
				bool flag = x.Nodes != null && SampleFilter(x.Nodes, filterFunc);
				x.IsVisible = flag || filterFunc(x.Item);
				return x.IsVisible;
			}) > 0;
		}

		public static ObservableList<TreeNode<TreeViewItem>> GenerateTreeNodes(List<int> items, string nameStartsWith = "Node ", bool isExpanded = true)
		{
			return Enumerable.Range(1, items[0]).Select((int x) =>
			{
				string text = nameStartsWith + x;
				TreeViewItem nodeItem = new TreeViewItem(text);
				ObservableList<TreeNode<TreeViewItem>> nodeNodes = ((items.Count <= 1) ? null : GenerateTreeNodes(items.GetRange(1, items.Count - 1), text + " - ", isExpanded));
				return new TreeNode<TreeViewItem>(nodeItem, nodeNodes, isExpanded);
			}).ToObservableList();
		}

		public void ReloadScene()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
}
