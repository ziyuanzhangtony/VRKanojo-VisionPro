using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EasyLayout
{
	[AddComponentMenu("UI/UIWidgets/EasyLayout")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(RectTransform))]
	public class EasyLayout : LayoutGroup, INotifyPropertyChanged
	{
		[SerializeField]
		public UnityEvent SettingsChanged = new UnityEvent();

		[FormerlySerializedAs("GroupPosition")]
		[SerializeField]
		private Anchors groupPosition;

		[FormerlySerializedAs("Stacking")]
		[SerializeField]
		private Stackings stacking;

		[FormerlySerializedAs("LayoutType")]
		[SerializeField]
		private LayoutTypes layoutType;

		[SerializeField]
		[FormerlySerializedAs("CompactConstraint")]
		private CompactConstraints compactConstraint;

		[FormerlySerializedAs("CompactConstraintCount")]
		[SerializeField]
		private int compactConstraintCount = 1;

		[FormerlySerializedAs("GridConstraint")]
		[SerializeField]
		private GridConstraints gridConstraint;

		[SerializeField]
		[FormerlySerializedAs("GridConstraintCount")]
		private int gridConstraintCount = 1;

		[FormerlySerializedAs("RowAlign")]
		[SerializeField]
		private HorizontalAligns rowAlign;

		[SerializeField]
		[FormerlySerializedAs("InnerAlign")]
		private InnerAligns innerAlign;

		[SerializeField]
		[FormerlySerializedAs("CellAlign")]
		private Anchors cellAlign;

		[FormerlySerializedAs("Spacing")]
		[SerializeField]
		private Vector2 spacing = new Vector2(5f, 5f);

		[SerializeField]
		[FormerlySerializedAs("Symmetric")]
		private bool symmetric = true;

		[SerializeField]
		[FormerlySerializedAs("Margin")]
		private Vector2 margin = new Vector2(5f, 5f);

		[SerializeField]
		[FormerlySerializedAs("PaddingInner")]
		private Padding paddingInner = default(Padding);

		[SerializeField]
		[FormerlySerializedAs("MarginTop")]
		private float marginTop = 5f;

		[SerializeField]
		[FormerlySerializedAs("MarginBottom")]
		private float marginBottom = 5f;

		[FormerlySerializedAs("MarginLeft")]
		[SerializeField]
		private float marginLeft = 5f;

		[SerializeField]
		[FormerlySerializedAs("MarginRight")]
		private float marginRight = 5f;

		[FormerlySerializedAs("RightToLeft")]
		[SerializeField]
		private bool rightToLeft;

		[SerializeField]
		[FormerlySerializedAs("TopToBottom")]
		private bool topToBottom = true;

		[SerializeField]
		[FormerlySerializedAs("SkipInactive")]
		private bool skipInactive = true;

		private Func<IEnumerable<GameObject>, IEnumerable<GameObject>> filter;

		[FormerlySerializedAs("ChildrenWidth")]
		[SerializeField]
		private ChildrenSize childrenWidth;

		[FormerlySerializedAs("ChildrenHeight")]
		[SerializeField]
		private ChildrenSize childrenHeight;

		[Obsolete("Use ChildrenWidth with ChildrenSize.SetPreferred instead.")]
		[SerializeField]
		public bool ControlWidth;

		[FormerlySerializedAs("ControlHeight")]
		[Obsolete("Use ChildrenHeight with ChildrenSize.SetPreferred instead.")]
		[SerializeField]
		public bool ControlHeight;

		[Obsolete("Use ChildrenWidth with ChildrenSize.SetMaxFromPreferred instead.")]
		[FormerlySerializedAs("MaxWidth")]
		[SerializeField]
		public bool MaxWidth;

		[Obsolete("Use ChildrenHeight with ChildrenSize.SetMaxFromPreferred instead.")]
		[FormerlySerializedAs("MaxHeight")]
		[SerializeField]
		public bool MaxHeight;

		private Vector2 _blockSize;

		private Vector2 _uiSize;

		private static readonly List<Vector2> groupPositions = new List<Vector2>
		{
			new Vector2(0f, 1f),
			new Vector2(0.5f, 1f),
			new Vector2(1f, 1f),
			new Vector2(0f, 0.5f),
			new Vector2(0.5f, 0.5f),
			new Vector2(1f, 0.5f),
			new Vector2(0f, 0f),
			new Vector2(0.5f, 0f),
			new Vector2(1f, 0f)
		};

		private static readonly List<float> rowAligns = new List<float> { 0f, 0.5f, 1f };

		private static readonly List<float> innerAligns = new List<float> { 0f, 0.5f, 1f };

		private List<float> RowsWidths = new List<float>();

		private List<float> MaxColumnsWidths = new List<float>();

		private List<float> ColumnsHeights = new List<float>();

		private List<float> MaxRowsHeights = new List<float>();

		private RectTransform currentUIElement;

		private float max_width = -1f;

		private float max_height = -1f;

		private DrivenRectTransformTracker propertiesTracker;

		private static Stack<List<RectTransform>> ListCache = new Stack<List<RectTransform>>();

		private List<List<RectTransform>> uiElementsGroup = new List<List<RectTransform>>();

		[SerializeField]
		private int version;

		public Anchors GroupPosition
		{
			get
			{
				return groupPosition;
			}
			set
			{
				groupPosition = value;
				Changed("GroupPosition");
			}
		}

		public Stackings Stacking
		{
			get
			{
				return stacking;
			}
			set
			{
				stacking = value;
				Changed("Stacking");
			}
		}

		public LayoutTypes LayoutType
		{
			get
			{
				return layoutType;
			}
			set
			{
				layoutType = value;
				Changed("LayoutType");
			}
		}

		public CompactConstraints CompactConstraint
		{
			get
			{
				return compactConstraint;
			}
			set
			{
				compactConstraint = value;
				Changed("CompactConstraint");
			}
		}

		public int CompactConstraintCount
		{
			get
			{
				return compactConstraintCount;
			}
			set
			{
				compactConstraintCount = value;
				Changed("CompactConstraintCount");
			}
		}

		public GridConstraints GridConstraint
		{
			get
			{
				return gridConstraint;
			}
			set
			{
				gridConstraint = value;
				Changed("GridConstraint");
			}
		}

		public int GridConstraintCount
		{
			get
			{
				return gridConstraintCount;
			}
			set
			{
				gridConstraintCount = value;
				Changed("GridConstraintCount");
			}
		}

		public HorizontalAligns RowAlign
		{
			get
			{
				return rowAlign;
			}
			set
			{
				rowAlign = value;
				Changed("RowAlign");
			}
		}

		public InnerAligns InnerAlign
		{
			get
			{
				return innerAlign;
			}
			set
			{
				innerAlign = value;
				Changed("InnerAlign");
			}
		}

		public Anchors CellAlign
		{
			get
			{
				return cellAlign;
			}
			set
			{
				cellAlign = value;
				Changed("CellAlign");
			}
		}

		public Vector2 Spacing
		{
			get
			{
				return spacing;
			}
			set
			{
				spacing = value;
				Changed("Spacing");
			}
		}

		public bool Symmetric
		{
			get
			{
				return symmetric;
			}
			set
			{
				symmetric = value;
				Changed("Symmetric");
			}
		}

		public Vector2 Margin
		{
			get
			{
				return margin;
			}
			set
			{
				margin = value;
				Changed("Margin");
			}
		}

		public Padding PaddingInner
		{
			get
			{
				return paddingInner;
			}
			set
			{
				paddingInner = value;
				Changed("PaddingInner");
			}
		}

		public float MarginTop
		{
			get
			{
				return marginTop;
			}
			set
			{
				marginTop = value;
				Changed("MarginTop");
			}
		}

		public float MarginBottom
		{
			get
			{
				return marginBottom;
			}
			set
			{
				marginBottom = value;
				Changed("MarginBottom");
			}
		}

		public float MarginLeft
		{
			get
			{
				return marginLeft;
			}
			set
			{
				marginLeft = value;
				Changed("MarginLeft");
			}
		}

		public float MarginRight
		{
			get
			{
				return marginRight;
			}
			set
			{
				marginRight = value;
				Changed("MarginRight");
			}
		}

		public bool RightToLeft
		{
			get
			{
				return rightToLeft;
			}
			set
			{
				rightToLeft = value;
				Changed("RightToLeft");
			}
		}

		public bool TopToBottom
		{
			get
			{
				return topToBottom;
			}
			set
			{
				topToBottom = value;
				Changed("TopToBottom");
			}
		}

		public bool SkipInactive
		{
			get
			{
				return skipInactive;
			}
			set
			{
				skipInactive = value;
				Changed("SkipInactive");
			}
		}

		public Func<IEnumerable<GameObject>, IEnumerable<GameObject>> Filter
		{
			get
			{
				return filter;
			}
			set
			{
				filter = value;
				Changed("Filter");
			}
		}

		public ChildrenSize ChildrenWidth
		{
			get
			{
				return childrenWidth;
			}
			set
			{
				childrenWidth = value;
				Changed("ChildrenWidth");
			}
		}

		public ChildrenSize ChildrenHeight
		{
			get
			{
				return childrenHeight;
			}
			set
			{
				childrenHeight = value;
				Changed("ChildrenHeight");
			}
		}

		public Vector2 BlockSize
		{
			get
			{
				return _blockSize;
			}
			protected set
			{
				_blockSize = value;
			}
		}

		public Vector2 UISize
		{
			get
			{
				return _uiSize;
			}
			protected set
			{
				_uiSize = value;
			}
		}

		public override float minHeight
		{
			get
			{
				return BlockSize[1];
			}
		}

		public override float minWidth
		{
			get
			{
				return BlockSize[0];
			}
		}

		public override float preferredHeight
		{
			get
			{
				return BlockSize[1];
			}
		}

		public override float preferredWidth
		{
			get
			{
				return BlockSize[0];
			}
		}

		public event PropertyChangedEventHandler PropertyChanged = (object x, PropertyChangedEventArgs y) =>
		{
		};

		protected void Changed(string propertyName)
		{
			SetDirty();
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			SettingsChanged.Invoke();
		}

		protected override void OnDisable()
		{
			propertiesTracker.Clear();
			base.OnDisable();
		}

		private void OnRectTransformRemoved()
		{
			SetDirty();
		}

		public override void SetLayoutHorizontal()
		{
			RepositionUIElements();
		}

		public override void SetLayoutVertical()
		{
			RepositionUIElements();
		}

		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			CalculateLayoutSize();
		}

		public override void CalculateLayoutInputVertical()
		{
			CalculateLayoutSize();
		}

		public float GetLength(RectTransform ui, bool scaled = true)
		{
			if (scaled)
			{
				return (Stacking != Stackings.Horizontal) ? EasyLayoutUtilites.ScaledHeight(ui) : EasyLayoutUtilites.ScaledWidth(ui);
			}
			return (Stacking != Stackings.Horizontal) ? ui.rect.height : ui.rect.width;
		}

		private Vector2 CalculateGroupSize(List<List<RectTransform>> group)
		{
			float num = 0f;
			if (LayoutType == LayoutTypes.Compact)
			{
				for (int i = 0; i < group.Count; i++)
				{
					float num2 = Spacing.x * (float)(group[i].Count - 1);
					for (int j = 0; j < group[i].Count; j++)
					{
						num2 += EasyLayoutUtilites.ScaledWidth(group[i][j]);
					}
					num = Mathf.Max(num, num2);
				}
			}
			else
			{
				GetMaxColumnsWidths(group, MaxColumnsWidths);
				for (int k = 0; k < MaxColumnsWidths.Count; k++)
				{
					num += MaxColumnsWidths[k];
				}
				num += (float)MaxColumnsWidths.Count * Spacing.x - Spacing.x;
			}
			float num3 = Spacing.y * (float)(group.Count - 1);
			for (int l = 0; l < group.Count; l++)
			{
				float num4 = 0f;
				for (int m = 0; m < group[l].Count; m++)
				{
					num4 = Mathf.Max(num4, EasyLayoutUtilites.ScaledHeight(group[l][m]));
				}
				num3 += num4;
			}
			num += PaddingInner.Left + PaddingInner.Right;
			num3 += PaddingInner.Top + PaddingInner.Bottom;
			return new Vector2(num, num3);
		}

		public void NeedUpdateLayout()
		{
			UpdateLayout();
		}

		private void UpdateBlockSize()
		{
			if (Symmetric)
			{
				BlockSize = new Vector2(UISize.x + Margin.x * 2f, UISize.y + Margin.y * 2f);
			}
			else
			{
				BlockSize = new Vector2(UISize.x + MarginLeft + MarginRight, UISize.y + MarginTop + MarginBottom);
			}
		}

		public void CalculateLayoutSize()
		{
			List<List<RectTransform>> list = GroupUIElements();
			if (list.Count == 0)
			{
				UISize = new Vector2(0f, 0f);
				UpdateBlockSize();
			}
			else
			{
				UISize = CalculateGroupSize(list);
				UpdateBlockSize();
			}
		}

		private void RepositionUIElements()
		{
			List<List<RectTransform>> list = GroupUIElements();
			if (list.Count == 0)
			{
				UISize = new Vector2(0f, 0f);
				UpdateBlockSize();
				return;
			}
			UISize = CalculateGroupSize(list);
			UpdateBlockSize();
			Vector2 vector = groupPositions[(int)GroupPosition];
			Vector2 startPosition = new Vector2(base.rectTransform.rect.width * (vector.x - base.rectTransform.pivot.x), base.rectTransform.rect.height * (vector.y - base.rectTransform.pivot.y));
			startPosition.x -= vector.x * UISize.x;
			startPosition.y += (1f - vector.y) * UISize.y;
			startPosition.x += GetMarginLeft() * ((1f - vector.x) * 2f - 1f);
			startPosition.y += GetMarginTop() * ((1f - vector.y) * 2f - 1f);
			startPosition.x += PaddingInner.Left;
			startPosition.y -= PaddingInner.Top;
			SetPositions(list, startPosition, UISize);
		}

		public void UpdateLayout()
		{
			CalculateLayoutInputHorizontal();
			SetLayoutHorizontal();
			CalculateLayoutInputVertical();
			SetLayoutVertical();
		}

		private Vector2 GetUIPosition(RectTransform ui, Vector2 position, Vector2 align)
		{
			float num = EasyLayoutUtilites.ScaledWidth(ui) * ui.pivot.x;
			float num2 = EasyLayoutUtilites.ScaledHeight(ui) * ui.pivot.y;
			float x = position.x + num + align.x;
			float y = position.y - EasyLayoutUtilites.ScaledHeight(ui) + num2 - align.y;
			return new Vector2(x, y);
		}

		private void GetRowsWidths(List<List<RectTransform>> group, List<float> widths)
		{
			widths.Clear();
			for (int i = 0; i < group.Count; i++)
			{
				float num = 0f;
				for (int j = 0; j < group[i].Count; j++)
				{
					num += EasyLayoutUtilites.ScaledWidth(group[i][j]);
				}
				widths.Add(num + (float)(group[i].Count - 1) * Spacing.x);
			}
		}

		private void GetMaxColumnsWidths(List<List<RectTransform>> group, List<float> maxColumnsWidths)
		{
			maxColumnsWidths.Clear();
			for (int i = 0; i < group.Count; i++)
			{
				for (int j = 0; j < group[i].Count; j++)
				{
					if (maxColumnsWidths.Count <= j)
					{
						maxColumnsWidths.Add(0f);
					}
					maxColumnsWidths[j] = Mathf.Max(maxColumnsWidths[j], EasyLayoutUtilites.ScaledWidth(group[i][j]));
				}
			}
		}

		private void GetColumnsHeights(List<List<RectTransform>> group, List<float> heights)
		{
			heights.Clear();
			for (int i = 0; i < group.Count; i++)
			{
				float num = 0f;
				for (int j = 0; j < group[i].Count; j++)
				{
					num += EasyLayoutUtilites.ScaledHeight(group[i][j]);
				}
				heights.Add(num + (float)(group[i].Count - 1) * Spacing.y);
			}
		}

		private float GetMaxRowHeight(List<RectTransform> row)
		{
			float num = 0f;
			for (int i = 0; i < row.Count; i++)
			{
				num = Mathf.Max(num, EasyLayoutUtilites.ScaledHeight(row[i]));
			}
			return num;
		}

		private void GetMaxRowsHeights(List<List<RectTransform>> group, List<float> heights)
		{
			heights.Clear();
			List<List<RectTransform>> list = EasyLayoutUtilites.Transpose(group);
			for (int i = 0; i < list.Count; i++)
			{
				heights.Add(GetMaxRowHeight(list[i]));
			}
		}

		private Vector2 GetMaxCellSize(List<List<RectTransform>> group)
		{
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < group.Count; i++)
			{
				for (int j = 0; j < group[i].Count; j++)
				{
					num = Mathf.Max(num, EasyLayoutUtilites.ScaledWidth(group[i][j]));
					num2 = Mathf.Max(num2, EasyLayoutUtilites.ScaledHeight(group[i][j]));
				}
			}
			return new Vector2(num, num2);
		}

		private Vector2 GetMaxCellSize(List<RectTransform> row)
		{
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < row.Count; i++)
			{
				num = Mathf.Max(num, EasyLayoutUtilites.ScaledWidth(row[i]));
				num2 = Mathf.Max(num2, EasyLayoutUtilites.ScaledHeight(row[i]));
			}
			return new Vector2(num, num2);
		}

		private Vector2 GetAlignByWidth(RectTransform ui, float maxWidth, Vector2 cellMaxSize, float emptyWidth)
		{
			if (LayoutType == LayoutTypes.Compact)
			{
				return new Vector2(emptyWidth * rowAligns[(int)RowAlign], (cellMaxSize.y - EasyLayoutUtilites.ScaledHeight(ui)) * innerAligns[(int)InnerAlign]);
			}
			Vector2 vector = groupPositions[(int)CellAlign];
			return new Vector2((maxWidth - EasyLayoutUtilites.ScaledWidth(ui)) * vector.x, (cellMaxSize.y - EasyLayoutUtilites.ScaledHeight(ui)) * (1f - vector.y));
		}

		private Vector2 GetAlignByHeight(RectTransform ui, float maxHeight, Vector2 cellMaxSize, float emptyHeight)
		{
			if (LayoutType == LayoutTypes.Compact)
			{
				return new Vector2((cellMaxSize.x - EasyLayoutUtilites.ScaledWidth(ui)) * innerAligns[(int)InnerAlign], emptyHeight * rowAligns[(int)RowAlign]);
			}
			Vector2 vector = groupPositions[(int)CellAlign];
			return new Vector2((cellMaxSize.x - EasyLayoutUtilites.ScaledWidth(ui)) * (1f - vector.x), (maxHeight - EasyLayoutUtilites.ScaledHeight(ui)) * vector.y);
		}

		private void SetPositions(List<List<RectTransform>> group, Vector2 startPosition, Vector2 groupSize)
		{
			if (Stacking == Stackings.Horizontal)
			{
				SetPositionsHorizontal(group, startPosition, groupSize);
			}
			else
			{
				SetPositionsVertical(group, startPosition, groupSize);
			}
		}

		private void SetPositionsHorizontal(List<List<RectTransform>> group, Vector2 startPosition, Vector2 groupSize)
		{
			Vector2 position = startPosition;
			GetRowsWidths(group, RowsWidths);
			GetMaxColumnsWidths(group, MaxColumnsWidths);
			Vector2 vector = new Vector2(0f, 0f);
			for (int i = 0; i < group.Count; i++)
			{
				Vector2 maxCellSize = GetMaxCellSize(group[i]);
				for (int j = 0; j < group[i].Count; j++)
				{
					currentUIElement = group[i][j];
					vector = GetAlignByWidth(currentUIElement, MaxColumnsWidths[j], maxCellSize, groupSize.x - RowsWidths[i]);
					Vector2 uIPosition = GetUIPosition(currentUIElement, position, vector);
					if (currentUIElement.localPosition.x != uIPosition.x || currentUIElement.localPosition.y != uIPosition.y)
					{
						currentUIElement.localPosition = uIPosition;
					}
					position.x += ((LayoutType != LayoutTypes.Compact) ? MaxColumnsWidths[j] : EasyLayoutUtilites.ScaledWidth(currentUIElement)) + Spacing.x;
				}
				position.x = startPosition.x;
				position.y -= maxCellSize.y + Spacing.y;
			}
		}

		private void SetPositionsVertical(List<List<RectTransform>> group, Vector2 startPosition, Vector2 groupSize)
		{
			Vector2 position = startPosition;
			group = EasyLayoutUtilites.Transpose(group);
			GetColumnsHeights(group, ColumnsHeights);
			GetMaxRowsHeights(group, MaxRowsHeights);
			Vector2 vector = new Vector2(0f, 0f);
			for (int i = 0; i < group.Count; i++)
			{
				Vector2 maxCellSize = GetMaxCellSize(group[i]);
				for (int j = 0; j < group[i].Count; j++)
				{
					currentUIElement = group[i][j];
					vector = GetAlignByHeight(currentUIElement, MaxRowsHeights[j], maxCellSize, groupSize.y - ColumnsHeights[i]);
					Vector2 uIPosition = GetUIPosition(currentUIElement, position, vector);
					if (currentUIElement.localPosition.x != uIPosition.x || currentUIElement.localPosition.y != uIPosition.y)
					{
						currentUIElement.localPosition = uIPosition;
					}
					position.y -= ((LayoutType != LayoutTypes.Compact) ? MaxRowsHeights[j] : EasyLayoutUtilites.ScaledHeight(currentUIElement)) + Spacing.y;
				}
				position.y = startPosition.y;
				position.x += maxCellSize.x + Spacing.x;
			}
		}

		private void ResizeElements(List<RectTransform> elements)
		{
			propertiesTracker.Clear();
			if ((ChildrenWidth != ChildrenSize.DoNothing || ChildrenHeight != ChildrenSize.DoNothing) && elements != null && elements.Count != 0)
			{
				if (LayoutType != LayoutTypes.Grid || GridConstraint != GridConstraints.Flexible)
				{
				}
				max_width = ((ChildrenWidth != ChildrenSize.SetMaxFromPreferred) ? (-1f) : elements.Select(EasyLayoutUtilites.GetPreferredWidth).Max());
				max_height = ((ChildrenHeight != ChildrenSize.SetMaxFromPreferred) ? (-1f) : elements.Select(EasyLayoutUtilites.GetPreferredHeight).Max());
				elements.ForEach(ResizeChild);
			}
		}

		private void Add2Tracker(RectTransform child)
		{
			DrivenTransformProperties drivenTransformProperties = DrivenTransformProperties.None;
			if (ChildrenWidth != ChildrenSize.DoNothing)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaX;
			}
			if (ChildrenHeight != ChildrenSize.DoNothing)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaY;
			}
			propertiesTracker.Add(this, child, drivenTransformProperties);
		}

		private void ResizeChild(RectTransform child)
		{
			DrivenTransformProperties drivenTransformProperties = DrivenTransformProperties.None;
			if (ChildrenWidth != ChildrenSize.DoNothing)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaX;
				float size = ((max_width == -1f) ? EasyLayoutUtilites.GetPreferredWidth(child) : max_width);
				child.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
			}
			if (ChildrenHeight != ChildrenSize.DoNothing)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaY;
				float size2 = ((max_height == -1f) ? EasyLayoutUtilites.GetPreferredHeight(child) : max_height);
				child.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
			}
			propertiesTracker.Add(this, child, drivenTransformProperties);
		}

		private bool IsIgnoreLayout(Transform rect)
		{
			ILayoutIgnorer component = rect.GetComponent<ILayoutIgnorer>();
			return component != null && component.ignoreLayout;
		}

		private List<RectTransform> GetUIElements()
		{
			List<RectTransform> list = base.rectChildren;
			if (!SkipInactive)
			{
				list = new List<RectTransform>();
				foreach (Transform item in base.transform)
				{
					if (!IsIgnoreLayout(item))
					{
						list.Add(item as RectTransform);
					}
				}
			}
			if (Filter != null)
			{
				IEnumerable<GameObject> source = Filter(list.Convert(GetGameObject));
				List<RectTransform> list2 = source.Select(GetRectTransform).ToList();
				ResizeElements(list2);
				return list2;
			}
			ResizeElements(list);
			return list;
		}

		private GameObject GetGameObject(RectTransform element)
		{
			return element.gameObject;
		}

		private RectTransform GetRectTransform(GameObject go)
		{
			return go.transform as RectTransform;
		}

		public float GetMarginTop()
		{
			return (!Symmetric) ? MarginTop : Margin.y;
		}

		public float GetMarginBottom()
		{
			return (!Symmetric) ? MarginBottom : Margin.y;
		}

		public float GetMarginLeft()
		{
			return (!Symmetric) ? MarginLeft : Margin.x;
		}

		public float GetMarginRight()
		{
			return (!Symmetric) ? MarginRight : Margin.y;
		}

		private void ReverseList(List<RectTransform> list)
		{
			list.Reverse();
		}

		private void ClearUIElementsGroup()
		{
			for (int i = 0; i < uiElementsGroup.Count; i++)
			{
				uiElementsGroup[i].Clear();
				ListCache.Push(uiElementsGroup[i]);
			}
			uiElementsGroup.Clear();
		}

		public List<RectTransform> GetRectTransformList()
		{
			if (ListCache.Count > 0)
			{
				return ListCache.Pop();
			}
			return new List<RectTransform>();
		}

		private List<List<RectTransform>> GroupUIElements()
		{
			float length = GetLength(base.rectTransform, false);
			length -= ((Stacking != Stackings.Horizontal) ? (GetMarginTop() + GetMarginBottom()) : (GetMarginLeft() + GetMarginRight()));
			List<RectTransform> uIElements = GetUIElements();
			ClearUIElementsGroup();
			if (LayoutType == LayoutTypes.Compact)
			{
				EasyLayoutCompact.Group(uIElements, length, this, uiElementsGroup);
				float num = 0f;
				float num2 = 0f;
				if (Stacking == Stackings.Vertical)
				{
					num2 = uiElementsGroup.Count;
					uiElementsGroup = EasyLayoutUtilites.Transpose(uiElementsGroup);
					num = uiElementsGroup.Count;
				}
				else
				{
					num = uiElementsGroup.Count;
					num2 = ((num > 0f) ? uiElementsGroup.Max((List<RectTransform> list) => list.Count) : 0);
				}
				CompactConstraintCount = Mathf.Max(1, CompactConstraintCount);
				if (CompactConstraint == CompactConstraints.MaxRowCount && num > (float)CompactConstraintCount)
				{
					ClearUIElementsGroup();
					if (Stacking == Stackings.Horizontal)
					{
						EasyLayoutGrid.GroupByRowsHorizontal(uIElements, this, CompactConstraintCount, uiElementsGroup);
					}
					else
					{
						EasyLayoutGrid.GroupByRowsVertical(uIElements, this, CompactConstraintCount, uiElementsGroup);
					}
				}
				else if (CompactConstraint == CompactConstraints.MaxColumnCount && num2 > (float)CompactConstraintCount)
				{
					ClearUIElementsGroup();
					if (Stacking == Stackings.Horizontal)
					{
						EasyLayoutGrid.GroupByColumnsHorizontal(uIElements, this, CompactConstraintCount, uiElementsGroup);
					}
					else
					{
						EasyLayoutGrid.GroupByColumnsVertical(uIElements, this, CompactConstraintCount, uiElementsGroup);
					}
				}
			}
			else
			{
				GridConstraintCount = Mathf.Max(1, GridConstraintCount);
				if (GridConstraint == GridConstraints.Flexible)
				{
					EasyLayoutGrid.GroupFlexible(uIElements, length, this, uiElementsGroup);
				}
				else if (GridConstraint == GridConstraints.FixedRowCount)
				{
					if (Stacking == Stackings.Vertical)
					{
						EasyLayoutGrid.GroupByRowsVertical(uIElements, this, GridConstraintCount, uiElementsGroup);
					}
					else
					{
						EasyLayoutGrid.GroupByRowsHorizontal(uIElements, this, GridConstraintCount, uiElementsGroup);
					}
				}
				else if (GridConstraint == GridConstraints.FixedColumnCount)
				{
					if (Stacking == Stackings.Vertical)
					{
						EasyLayoutGrid.GroupByColumnsVertical(uIElements, this, GridConstraintCount, uiElementsGroup);
					}
					else
					{
						EasyLayoutGrid.GroupByColumnsHorizontal(uIElements, this, GridConstraintCount, uiElementsGroup);
					}
				}
			}
			if (!TopToBottom)
			{
				uiElementsGroup.Reverse();
			}
			if (RightToLeft)
			{
				uiElementsGroup.ForEach(ReverseList);
			}
			float x = base.rectTransform.rect.width - (GetMarginLeft() + GetMarginRight());
			float y = base.rectTransform.rect.height - (GetMarginTop() + GetMarginBottom());
			Vector2 vector = new Vector2(x, y);
			if (ChildrenWidth == ChildrenSize.ShrinkOnOverflow && ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
			{
				if (uiElementsGroup.Count > 0)
				{
					UISize = CalculateGroupSize(uiElementsGroup);
					UpdateBlockSize();
					int num3 = uiElementsGroup.Count - 1;
					int num4 = uiElementsGroup.Max((List<RectTransform> list) => list.Count) - 1;
					Vector2 requiredSize = new Vector2(vector.x - Spacing.x * (float)num4, vector.y - Spacing.y * (float)num3);
					Vector2 currentSize = new Vector2(UISize.x - Spacing.x * (float)num4, UISize.y - Spacing.y * (float)num3);
					float shrinkScale = EasyLayoutUtilites.GetShrinkScale(requiredSize, currentSize);
					foreach (List<RectTransform> item in uiElementsGroup)
					{
						foreach (RectTransform item2 in item)
						{
							item2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, item2.rect.width * shrinkScale);
							item2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, item2.rect.height * shrinkScale);
						}
					}
				}
			}
			else if (LayoutType == LayoutTypes.Grid)
			{
				if (ChildrenWidth == ChildrenSize.FitContainer)
				{
					EasyLayoutUtilites.ResizeColumnWidthToFit(vector.x, uiElementsGroup, Spacing.x, PaddingInner.Left + PaddingInner.Right);
				}
				else if (ChildrenWidth == ChildrenSize.ShrinkOnOverflow)
				{
					EasyLayoutUtilites.ShrinkColumnWidthToFit(vector.x, uiElementsGroup, Spacing.x, PaddingInner.Left + PaddingInner.Right);
				}
				if (ChildrenHeight == ChildrenSize.FitContainer)
				{
					EasyLayoutUtilites.ResizeRowHeightToFit(vector.y, uiElementsGroup, Spacing.y, PaddingInner.Top + PaddingInner.Bottom);
				}
				else if (ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
				{
					EasyLayoutUtilites.ShrinkRowHeightToFit(vector.y, uiElementsGroup, Spacing.y, PaddingInner.Top + PaddingInner.Bottom);
				}
			}
			else if (Stacking == Stackings.Horizontal)
			{
				if (ChildrenWidth == ChildrenSize.FitContainer)
				{
					EasyLayoutUtilites.ResizeWidthToFit(vector.x, uiElementsGroup, Spacing.x);
				}
				else if (ChildrenWidth == ChildrenSize.ShrinkOnOverflow)
				{
					EasyLayoutUtilites.ShrinkWidthToFit(vector.x, uiElementsGroup, Spacing.x);
				}
				if (ChildrenHeight == ChildrenSize.FitContainer)
				{
					EasyLayoutUtilites.ResizeRowHeightToFit(vector.y, uiElementsGroup, Spacing.y, PaddingInner.Top + PaddingInner.Bottom);
				}
				else if (ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
				{
					EasyLayoutUtilites.ShrinkRowHeightToFit(vector.y, uiElementsGroup, Spacing.y, PaddingInner.Top + PaddingInner.Bottom);
				}
			}
			else
			{
				if (ChildrenWidth == ChildrenSize.FitContainer)
				{
					EasyLayoutUtilites.ResizeColumnWidthToFit(vector.x, uiElementsGroup, Spacing.x, PaddingInner.Left + PaddingInner.Right);
				}
				else if (ChildrenWidth == ChildrenSize.ShrinkOnOverflow)
				{
					EasyLayoutUtilites.ShrinkColumnWidthToFit(vector.x, uiElementsGroup, Spacing.x, PaddingInner.Left + PaddingInner.Right);
				}
				if (ChildrenHeight == ChildrenSize.FitContainer)
				{
					EasyLayoutUtilites.ResizeHeightToFit(vector.y, uiElementsGroup, Spacing.y);
				}
				else if (ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
				{
					EasyLayoutUtilites.ShrinkHeightToFit(vector.y, uiElementsGroup, Spacing.y);
				}
			}
			return uiElementsGroup;
		}

		protected override void Awake()
		{
			base.Awake();
			Upgrade();
		}

		public virtual void Upgrade()
		{
			if (version == 0)
			{
				if (ControlWidth)
				{
					ChildrenWidth = ((!MaxWidth) ? ChildrenSize.SetPreferred : ChildrenSize.SetMaxFromPreferred);
				}
				if (ControlHeight)
				{
					ChildrenHeight = ((!MaxHeight) ? ChildrenSize.SetPreferred : ChildrenSize.SetMaxFromPreferred);
				}
			}
			version = 1;
		}
	}
}
