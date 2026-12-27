using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(Image))]
	public class ListViewItem : UIBehaviour, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler, ICancelHandler, IMoveHandler, IPointerClickHandler, ISelectHandler, IEventSystemHandler, IDeselectHandler, IComparable<ListViewItem>
	{
		[HideInInspector]
		public int Index = -1;

		public UnityEvent onClick = new UnityEvent();

		public ListViewItemSelect onSubmit = new ListViewItemSelect();

		public ListViewItemSelect onCancel = new ListViewItemSelect();

		public ListViewItemSelect onSelect = new ListViewItemSelect();

		public ListViewItemSelect onDeselect = new ListViewItemSelect();

		public ListViewItemMove onMove = new ListViewItemMove();

		public PointerUnityEvent onPointerClick = new PointerUnityEvent();

		public PointerUnityEvent onPointerEnter = new PointerUnityEvent();

		public PointerUnityEvent onPointerExit = new PointerUnityEvent();

		public ListViewItemResize onResize = new ListViewItemResize();

		public ListViewItemClick onDoubleClick = new ListViewItemClick();

		private Image background;

		private RectTransform rectTransform;

		[SerializeField]
		protected bool LocalPositionZReset;

		private Rect oldRect;

		public Image Background
		{
			get
			{
				if (background == null)
				{
					background = GetComponent<Image>();
				}
				return background;
			}
		}

		protected RectTransform RectTransform
		{
			get
			{
				if (rectTransform == null)
				{
					rectTransform = base.transform as RectTransform;
				}
				return rectTransform;
			}
		}

		protected override void Awake()
		{
			if (LocalPositionZReset && base.transform.localPosition.z != 0f)
			{
				Vector3 localPosition = base.transform.localPosition;
				localPosition.z = 0f;
				base.transform.localPosition = localPosition;
			}
		}

		public virtual void OnMove(AxisEventData eventData)
		{
			onMove.Invoke(eventData, this);
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			onSubmit.Invoke(this);
		}

		public virtual void OnCancel(BaseEventData eventData)
		{
			onCancel.Invoke(this);
		}

		public virtual void OnSelect(BaseEventData eventData)
		{
			Select();
			onSelect.Invoke(this);
		}

		public virtual void OnDeselect(BaseEventData eventData)
		{
			onDeselect.Invoke(this);
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.clickCount == 2 && eventData.button == PointerEventData.InputButton.Left)
			{
				eventData.clickCount = 0;
				onDoubleClick.Invoke(Index);
			}
			onPointerClick.Invoke(eventData);
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				onClick.Invoke();
				Select();
			}
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			onPointerEnter.Invoke(eventData);
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
			onPointerExit.Invoke(eventData);
		}

		public virtual void Select()
		{
			if (!EventSystem.current.alreadySelecting)
			{
				ListViewItemEventData listViewItemEventData = new ListViewItemEventData(EventSystem.current);
				listViewItemEventData.NewSelectedObject = base.gameObject;
				ListViewItemEventData listViewItemEventData2 = listViewItemEventData;
				EventSystem.current.SetSelectedGameObject(listViewItemEventData2.NewSelectedObject, listViewItemEventData2);
			}
		}

		protected override void OnRectTransformDimensionsChange()
		{
			if (!oldRect.Equals(RectTransform.rect))
			{
				oldRect = RectTransform.rect;
				onResize.Invoke(Index, oldRect.size);
			}
		}

		public int CompareTo(ListViewItem compareItem)
		{
			return (compareItem == null) ? 1 : Index.CompareTo(compareItem.Index);
		}

		public virtual void MovedToCache()
		{
		}
	}
}
