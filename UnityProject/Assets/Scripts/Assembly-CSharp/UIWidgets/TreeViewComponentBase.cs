using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TreeViewComponentBase<T> : ListViewItem
	{
		public Image Icon;

		public Text Text;

		public TreeNodeToggle Toggle;

		private Image toggleImage;

		public NodeToggleEvent ToggleEvent = new NodeToggleEvent();

		public LayoutElement Filler;

		public NodeToggle OnNodeExpand;

		public bool AnimateArrow;

		public Sprite NodeOpened;

		public Sprite NodeClosed;

		public float PaddingPerLevel = 30f;

		public bool SetNativeSize = true;

		protected IEnumerator AnimationCorutine;

		protected Image ToggleImage
		{
			get
			{
				if (toggleImage == null)
				{
					toggleImage = Toggle.GetComponent<Image>();
				}
				return toggleImage;
			}
		}

		public TreeNode<T> Node { get; protected set; }

		protected override void Start()
		{
			base.Start();
			Toggle.OnClick.AddListener(ToggleNode);
		}

		protected override void OnDestroy()
		{
			if (Toggle != null)
			{
				Toggle.OnClick.RemoveListener(ToggleNode);
			}
			base.OnDestroy();
		}

		protected virtual void ToggleNode()
		{
			if (AnimationCorutine != null)
			{
				StopCoroutine(AnimationCorutine);
			}
			SetToggle(Node.IsExpanded);
			ToggleEvent.Invoke(Index);
			if (OnNodeExpand == NodeToggle.Rotate)
			{
				if (AnimateArrow)
				{
					IEnumerator animationCorutine;
					if (Node.IsExpanded)
					{
						IEnumerator enumerator = CloseCorutine();
						animationCorutine = enumerator;
					}
					else
					{
						animationCorutine = OpenCorutine();
					}
					AnimationCorutine = animationCorutine;
					StartCoroutine(AnimationCorutine);
				}
			}
			else
			{
				SetToggle(Node.IsExpanded);
			}
		}

		protected virtual void SeToggleSprite(bool isExpanded)
		{
			ToggleImage.sprite = ((!isExpanded) ? NodeClosed : NodeOpened);
		}

		protected virtual IEnumerator OpenCorutine()
		{
			RectTransform rect = Toggle.transform as RectTransform;
			yield return StartCoroutine(Animations.RotateZ(rect, 0.2f, -90f, 0f));
		}

		protected virtual IEnumerator CloseCorutine()
		{
			RectTransform rect = Toggle.transform as RectTransform;
			yield return StartCoroutine(Animations.RotateZ(rect, 0.2f, 0f, -90f));
		}

		protected virtual void SetToggleRotation(bool isExpanded)
		{
			if (!(Toggle == null))
			{
				Toggle.transform.localRotation = Quaternion.Euler(0f, 0f, isExpanded ? (-90) : 0);
			}
		}

		protected virtual void SetToggle(bool isExpanded)
		{
			if (OnNodeExpand == NodeToggle.Rotate)
			{
				SetToggleRotation(isExpanded);
			}
			else
			{
				SeToggleSprite(isExpanded);
			}
		}

		public virtual void SetData(TreeNode<T> node, int depth)
		{
			if (node != null)
			{
				Node = node;
				SetToggle(Node.IsExpanded);
			}
			if (Filler != null)
			{
				Filler.preferredWidth = (float)depth * PaddingPerLevel;
			}
			if (Toggle != null && Toggle.gameObject != null)
			{
				bool flag = node.Nodes != null && node.Nodes.Count > 0;
				if (Toggle.gameObject.activeSelf != flag)
				{
					Toggle.gameObject.SetActive(flag);
				}
			}
		}
	}
}
