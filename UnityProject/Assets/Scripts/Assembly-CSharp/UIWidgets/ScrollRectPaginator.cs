using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ScrollRectPaginator")]
	public class ScrollRectPaginator : MonoBehaviour
	{
		[SerializeField]
		protected ScrollRect ScrollRect;

		[SerializeField]
		protected RectTransform DefaultPage;

		protected ScrollRectPage SRDefaultPage;

		[SerializeField]
		protected RectTransform ActivePage;

		protected ScrollRectPage SRActivePage;

		[SerializeField]
		protected RectTransform PrevPage;

		protected ScrollRectPage SRPrevPage;

		[SerializeField]
		protected RectTransform NextPage;

		protected ScrollRectPage SRNextPage;

		[SerializeField]
		public PaginatorDirection Direction;

		[SerializeField]
		protected PageSizeType pageSizeType;

		[SerializeField]
		protected float pageSpacing;

		[SerializeField]
		public float FastDragDistance = 30f;

		[SerializeField]
		public float FastDragTime = 0.5f;

		[SerializeField]
		protected float pageSize;

		private int pages;

		[SerializeField]
		protected int currentPage;

		[SerializeField]
		public bool ForceScrollOnPage;

		[SerializeField]
		public bool Animation = true;

		[FormerlySerializedAs("Curve")]
		[Tooltip("Requirements: start value should be less than end value; Recommended start value = 0; end value = 1;")]
		[SerializeField]
		public AnimationCurve Movement = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		public bool UnscaledTime = true;

		[SerializeField]
		public ScrollRectPageSelect OnPageSelect = new ScrollRectPageSelect();

		protected List<ScrollRectPage> DefaultPages = new List<ScrollRectPage>();

		protected List<ScrollRectPage> DefaultPagesCache = new List<ScrollRectPage>();

		protected IEnumerator currentAnimation;

		protected bool isAnimationRunning;

		protected bool isDragging;

		protected Vector2 CursorStartPosition;

		private bool isStarted;

		protected Vector2 DragDelta = Vector2.zero;

		protected float DragStarted;

		public float PageSpacing
		{
			get
			{
				return pageSpacing;
			}
			set
			{
				pageSpacing = value;
				RecalculatePages();
			}
		}

		public virtual PageSizeType PageSizeType
		{
			get
			{
				return pageSizeType;
			}
			set
			{
				pageSizeType = value;
				RecalculatePages();
			}
		}

		public virtual float PageSize
		{
			get
			{
				return pageSize;
			}
			set
			{
				pageSize = value;
				RecalculatePages();
			}
		}

		public virtual int Pages
		{
			get
			{
				return pages;
			}
			protected set
			{
				pages = value;
				UpdatePageButtons();
			}
		}

		public int CurrentPage
		{
			get
			{
				return currentPage;
			}
			set
			{
				GoToPage(value);
			}
		}

		protected virtual void Start()
		{
			if (isStarted)
			{
				return;
			}
			isStarted = true;
			ResizeListener resizeListener = ScrollRect.GetComponent<ResizeListener>();
			if (resizeListener == null)
			{
				resizeListener = ScrollRect.gameObject.AddComponent<ResizeListener>();
			}
			resizeListener.OnResize.AddListener(RecalculatePages);
			ResizeListener resizeListener2 = ScrollRect.content.GetComponent<ResizeListener>();
			if (resizeListener2 == null)
			{
				resizeListener2 = ScrollRect.content.gameObject.AddComponent<ResizeListener>();
			}
			resizeListener2.OnResize.AddListener(RecalculatePages);
			OnDragListener onDragListener = ScrollRect.GetComponent<OnDragListener>();
			if (onDragListener == null)
			{
				onDragListener = ScrollRect.gameObject.AddComponent<OnDragListener>();
			}
			onDragListener.OnDragStartEvent.AddListener(OnScrollRectDragStart);
			onDragListener.OnDragEvent.AddListener(OnScrollRectDrag);
			onDragListener.OnDragEndEvent.AddListener(OnScrollRectDragEnd);
			ScrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
			if (DefaultPage != null)
			{
				SRDefaultPage = DefaultPage.GetComponent<ScrollRectPage>();
				if (SRDefaultPage == null)
				{
					SRDefaultPage = DefaultPage.gameObject.AddComponent<ScrollRectPage>();
				}
				SRDefaultPage.gameObject.SetActive(false);
			}
			if (ActivePage != null)
			{
				SRActivePage = ActivePage.GetComponent<ScrollRectPage>();
				if (SRActivePage == null)
				{
					SRActivePage = ActivePage.gameObject.AddComponent<ScrollRectPage>();
				}
			}
			if (PrevPage != null)
			{
				SRPrevPage = PrevPage.GetComponent<ScrollRectPage>();
				if (SRPrevPage == null)
				{
					SRPrevPage = PrevPage.gameObject.AddComponent<ScrollRectPage>();
				}
				SRPrevPage.SetPage(0);
				SRPrevPage.OnPageSelect.AddListener(Prev);
			}
			if (NextPage != null)
			{
				SRNextPage = NextPage.GetComponent<ScrollRectPage>();
				if (SRNextPage == null)
				{
					SRNextPage = NextPage.gameObject.AddComponent<ScrollRectPage>();
				}
				SRNextPage.OnPageSelect.AddListener(Next);
			}
			RecalculatePages();
			int page = currentPage;
			currentPage = -1;
			GoToPage(page);
		}

		protected bool IsNullComponent(ScrollRectPage pageComponent)
		{
			return pageComponent == null;
		}

		protected virtual void UpdatePageButtons()
		{
			if (SRDefaultPage == null)
			{
				return;
			}
			DefaultPages.RemoveAll(IsNullComponent);
			if (DefaultPages.Count == Pages)
			{
				return;
			}
			if (DefaultPages.Count < Pages)
			{
				DefaultPagesCache.RemoveAll(IsNullComponent);
				Enumerable.Range(DefaultPages.Count, Pages - DefaultPages.Count).ForEach(AddComponent);
				if (SRNextPage != null)
				{
					SRNextPage.SetPage(Pages - 1);
					SRNextPage.transform.SetAsLastSibling();
				}
			}
			else
			{
				List<ScrollRectPage> range = DefaultPages.GetRange(Pages, DefaultPages.Count - Pages);
				range.ForEach((ScrollRectPage x) =>
				{
					x.gameObject.SetActive(false);
				});
				DefaultPagesCache.AddRange(range);
				DefaultPages.RemoveRange(Pages, DefaultPages.Count - Pages);
				if (SRNextPage != null)
				{
					SRNextPage.SetPage(Pages - 1);
				}
			}
			Utilites.UpdateLayout(DefaultPage.parent.GetComponent<LayoutGroup>());
		}

		protected virtual void AddComponent(int page)
		{
			ScrollRectPage scrollRectPage;
			if (DefaultPagesCache.Count > 0)
			{
				scrollRectPage = DefaultPagesCache[DefaultPagesCache.Count - 1];
				DefaultPagesCache.RemoveAt(DefaultPagesCache.Count - 1);
			}
			else
			{
				scrollRectPage = Object.Instantiate(SRDefaultPage);
				scrollRectPage.transform.SetParent(SRDefaultPage.transform.parent, false);
				scrollRectPage.OnPageSelect.AddListener(GoToPage);
				Utilites.FixInstantiated(SRDefaultPage, scrollRectPage);
			}
			scrollRectPage.transform.SetAsLastSibling();
			scrollRectPage.gameObject.SetActive(true);
			scrollRectPage.SetPage(page);
			DefaultPages.Add(scrollRectPage);
		}

		protected int GetPageNumber(ScrollRectPage pageComponent)
		{
			return pageComponent.Page;
		}

		protected bool IsHorizontal()
		{
			if (Direction == PaginatorDirection.Horizontal)
			{
				return true;
			}
			if (Direction == PaginatorDirection.Vertical)
			{
				return false;
			}
			Rect rect = ScrollRect.content.rect;
			return rect.width >= rect.height;
		}

		protected virtual float GetPageSize()
		{
			if (PageSizeType == PageSizeType.Fixed)
			{
				return PageSize + PageSpacing;
			}
			if (IsHorizontal())
			{
				return (ScrollRect.transform as RectTransform).rect.width + PageSpacing;
			}
			return (ScrollRect.transform as RectTransform).rect.height + PageSpacing;
		}

		private void Next(int x)
		{
			Next();
		}

		private void Prev(int x)
		{
			Prev();
		}

		public virtual void Next()
		{
			if (CurrentPage != Pages - 1)
			{
				CurrentPage++;
			}
		}

		public virtual void Prev()
		{
			if (CurrentPage != 0)
			{
				CurrentPage--;
			}
		}

		protected virtual bool IsValidDrag(PointerEventData eventData)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return false;
			}
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return false;
			}
			if (!ScrollRect.IsActive())
			{
				return false;
			}
			return true;
		}

		protected virtual void OnScrollRectDragStart(PointerEventData eventData)
		{
			if (!IsValidDrag(eventData))
			{
				return;
			}
			DragDelta = Vector2.zero;
			isDragging = true;
			CursorStartPosition = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(ScrollRect.transform as RectTransform, eventData.position, eventData.pressEventCamera, out CursorStartPosition);
			DragStarted = Time.unscaledTime;
			if (isAnimationRunning)
			{
				isAnimationRunning = false;
				if (currentAnimation != null)
				{
					StopCoroutine(currentAnimation);
				}
			}
		}

		protected virtual void OnScrollRectDrag(PointerEventData eventData)
		{
			Vector2 localPoint;
			if (IsValidDrag(eventData) && RectTransformUtility.ScreenPointToLocalPointInRectangle(ScrollRect.transform as RectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
			{
				DragDelta = localPoint - CursorStartPosition;
			}
		}

		protected virtual void OnScrollRectDragEnd(PointerEventData eventData)
		{
			if (IsValidDrag(eventData))
			{
				isDragging = false;
				if (ForceScrollOnPage)
				{
					ScrollChanged();
				}
			}
		}

		protected virtual void OnScrollRectValueChanged(Vector2 value)
		{
			if (!isAnimationRunning && base.gameObject.activeInHierarchy && !isDragging && !ForceScrollOnPage)
			{
			}
		}

		protected virtual void ScrollChanged()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			float num = Mathf.Abs((!IsHorizontal()) ? DragDelta.y : DragDelta.x);
			float num2 = Time.unscaledTime - DragStarted;
			if (!(num >= FastDragDistance) || !(num2 <= FastDragTime))
			{
				float num3 = ((!IsHorizontal()) ? ScrollRect.content.anchoredPosition.y : (0f - ScrollRect.content.anchoredPosition.x));
				int page = Mathf.RoundToInt(num3 / GetPageSize());
				GoToPage(page, true);
				DragDelta = Vector2.zero;
				DragStarted = 0f;
				return;
			}
			float num4 = ((!IsHorizontal()) ? (0f - DragDelta.y) : DragDelta.x);
			DragDelta = Vector2.zero;
			if (num4 != 0f)
			{
				int page2 = ((!(num4 < 0f)) ? (CurrentPage - 1) : (CurrentPage + 1));
				GoToPage(page2, false);
			}
		}

		protected virtual float GetContentSize()
		{
			return (!IsHorizontal()) ? ScrollRect.content.rect.height : ScrollRect.content.rect.width;
		}

		protected virtual void RecalculatePages()
		{
			SetScrollRectMaxDrag();
			Pages = Mathf.Max(1, Mathf.CeilToInt(GetContentSize() / GetPageSize()));
		}

		protected virtual void SetScrollRectMaxDrag()
		{
			ScrollRectRestrictedDrag scrollRectRestrictedDrag = ScrollRect as ScrollRectRestrictedDrag;
			if (scrollRectRestrictedDrag != null)
			{
				if (IsHorizontal())
				{
					scrollRectRestrictedDrag.MaxDrag.x = GetPageSize();
					scrollRectRestrictedDrag.MaxDrag.y = 0f;
				}
				else
				{
					scrollRectRestrictedDrag.MaxDrag.x = 0f;
					scrollRectRestrictedDrag.MaxDrag.y = GetPageSize();
				}
			}
		}

		protected virtual void GoToPage(int page)
		{
			GoToPage(page, false);
		}

		protected virtual float GetPagePosition(int page)
		{
			return (float)page * GetPageSize();
		}

		protected virtual void GoToPage(int page, bool forceUpdate)
		{
			page = Mathf.Clamp(page, 0, Pages - 1);
			if (currentPage == page && !forceUpdate)
			{
				return;
			}
			if (isAnimationRunning)
			{
				isAnimationRunning = false;
				if (currentAnimation != null)
				{
					StopCoroutine(currentAnimation);
				}
			}
			float num = GetPagePosition(page);
			if (IsHorizontal())
			{
				num *= -1f;
			}
			if (Animation)
			{
				isAnimationRunning = true;
				float startPosition = ((!IsHorizontal()) ? ScrollRect.content.anchoredPosition.y : ScrollRect.content.anchoredPosition.x);
				currentAnimation = RunAnimation(IsHorizontal(), startPosition, num, UnscaledTime);
				StartCoroutine(currentAnimation);
			}
			else if (IsHorizontal())
			{
				ScrollRect.content.anchoredPosition = new Vector2(num, ScrollRect.content.anchoredPosition.y);
			}
			else
			{
				ScrollRect.content.anchoredPosition = new Vector2(ScrollRect.content.anchoredPosition.x, num);
			}
			if (SRDefaultPage != null && currentPage != page)
			{
				if (currentPage >= 0)
				{
					DefaultPages[currentPage].gameObject.SetActive(true);
				}
				DefaultPages[page].gameObject.SetActive(false);
				SRActivePage.SetPage(page);
				SRActivePage.transform.SetSiblingIndex(DefaultPages[page].transform.GetSiblingIndex());
			}
			if (SRPrevPage != null)
			{
				SRPrevPage.gameObject.SetActive(page != 0);
			}
			if (SRNextPage != null)
			{
				SRNextPage.gameObject.SetActive(page != Pages - 1);
			}
			currentPage = page;
			OnPageSelect.Invoke(currentPage);
		}

		protected virtual IEnumerator RunAnimation(bool isHorizontal, float startPosition, float endPosition, bool unscaledTime)
		{
			float animationLength = Movement.keys[Movement.keys.Length - 1].time;
			float startTime = ((!unscaledTime) ? Time.time : Time.unscaledTime);
			float delta;
			do
			{
				delta = ((!unscaledTime) ? Time.time : Time.unscaledTime) - startTime;
				float value = Movement.Evaluate(delta);
				float position = startPosition + (endPosition - startPosition) * value;
				if (isHorizontal)
				{
					ScrollRect.content.anchoredPosition = new Vector2(position, ScrollRect.content.anchoredPosition.y);
				}
				else
				{
					ScrollRect.content.anchoredPosition = new Vector2(ScrollRect.content.anchoredPosition.x, position);
				}
				yield return null;
			}
			while (delta < animationLength);
			if (isHorizontal)
			{
				ScrollRect.content.anchoredPosition = new Vector2(endPosition, ScrollRect.content.anchoredPosition.y);
			}
			else
			{
				ScrollRect.content.anchoredPosition = new Vector2(ScrollRect.content.anchoredPosition.x, endPosition);
			}
			isAnimationRunning = false;
		}

		protected virtual void RemoveCallback(ScrollRectPage page)
		{
			page.OnPageSelect.RemoveListener(GoToPage);
		}

		protected virtual void OnDestroy()
		{
			DefaultPages.RemoveAll(IsNullComponent);
			DefaultPages.ForEach(RemoveCallback);
			DefaultPagesCache.RemoveAll(IsNullComponent);
			DefaultPagesCache.ForEach(RemoveCallback);
			if (ScrollRect != null)
			{
				OnDragListener component = ScrollRect.GetComponent<OnDragListener>();
				if (component != null)
				{
					component.OnDragStartEvent.RemoveListener(OnScrollRectDragStart);
					component.OnDragEvent.RemoveListener(OnScrollRectDrag);
					component.OnDragEndEvent.RemoveListener(OnScrollRectDragEnd);
				}
				ResizeListener component2 = ScrollRect.GetComponent<ResizeListener>();
				if (component2 != null)
				{
					component2.OnResize.RemoveListener(RecalculatePages);
				}
				if (ScrollRect.content != null)
				{
					ResizeListener component3 = ScrollRect.content.GetComponent<ResizeListener>();
					if (component3 != null)
					{
						component3.OnResize.RemoveListener(RecalculatePages);
					}
				}
				ScrollRect.onValueChanged.RemoveListener(OnScrollRectValueChanged);
			}
			if (SRPrevPage != null)
			{
				SRPrevPage.OnPageSelect.RemoveListener(Prev);
			}
			if (SRNextPage != null)
			{
				SRNextPage.OnPageSelect.RemoveListener(Next);
			}
		}
	}
}
