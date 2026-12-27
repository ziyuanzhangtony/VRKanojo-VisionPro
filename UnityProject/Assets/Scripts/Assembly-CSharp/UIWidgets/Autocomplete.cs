using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Autocomplete")]
	public class Autocomplete : MonoBehaviour
	{
		[SerializeField]
		protected InputField InputField;

		private IInputFieldProxy inputFieldProxy;

		[SerializeField]
		public ListView DisplayListView;

		[SerializeField]
		public ListView TargetListView;

		[SerializeField]
		public List<string> DataSource;

		[SerializeField]
		protected AutocompleteFilter filter;

		[SerializeField]
		public bool CaseSensitive;

		[SerializeField]
		public char[] DelimiterChars = new char[2] { ' ', '\n' };

		public Func<string, ObservableList<string>> CustomFilter;

		[SerializeField]
		protected AutocompleteInput InputType;

		[SerializeField]
		protected AutocompleteResult Result;

		public UnityEvent OnOptionSelected = new UnityEvent();

		[HideInInspector]
		protected string Input = string.Empty;

		protected int CaretPosition;

		private bool isStarted;

		protected bool AllowItemSelectionEvent;

		protected Transform CanvasTransform;

		protected Vector2 DisplayListViewAnchoredPosition;

		protected Transform DisplayListViewParent;

		protected string PrevInput;

		protected int FixCaretPosition = -1;

		protected virtual IInputFieldProxy InputFieldProxy
		{
			get
			{
				if (inputFieldProxy == null)
				{
					inputFieldProxy = new InputFieldProxy(InputField);
				}
				return inputFieldProxy;
			}
		}

		public AutocompleteFilter Filter
		{
			get
			{
				return filter;
			}
			set
			{
				filter = value;
				CustomFilter = null;
			}
		}

		public virtual bool Startswith(string value)
		{
			if (CaseSensitive)
			{
				return value.StartsWith(Input);
			}
			return value.ToLower().StartsWith(Input.ToLower());
		}

		public virtual bool Contains(string value)
		{
			if (CaseSensitive)
			{
				return value.Contains(Input);
			}
			return value.ToLower().Contains(Input.ToLower());
		}

		protected virtual string GetStringValue(string value)
		{
			return value;
		}

		protected virtual void Start()
		{
			if (!isStarted)
			{
				isStarted = true;
				InputFieldProxy.onValueChanged.AddListener(ApplyFilter);
				InputFieldListener inputFieldListener = InputField.GetComponent<InputFieldListener>();
				if (inputFieldListener == null)
				{
					inputFieldListener = InputField.gameObject.AddComponent<InputFieldListener>();
				}
				inputFieldListener.OnMoveEvent.AddListener(SelectResult);
				inputFieldListener.OnSubmitEvent.AddListener(SubmitResult);
				inputFieldListener.onDeselect.AddListener(InputDeselected);
				DisplayListView.gameObject.SetActive(false);
				DisplayListView.Multiple = false;
				DisplayListView.OnSelect.AddListener(ItemSelected);
			}
		}

		protected virtual void InputDeselected(BaseEventData eventData)
		{
			PointerEventData pointerEventData = eventData as PointerEventData;
			if (pointerEventData != null && pointerEventData.pointerEnter.transform.IsChildOf(DisplayListView.Container))
			{
				AllowItemSelectionEvent = true;
			}
			else
			{
				HideOptions();
			}
		}

		protected virtual void ItemSelected(int index, ListViewItem component)
		{
			if (AllowItemSelectionEvent)
			{
				AllowItemSelectionEvent = false;
				SubmitResult(null);
			}
		}

		protected virtual void HideOptions(string input)
		{
			HideOptions();
		}

		protected virtual void HideOptions()
		{
			if (CanvasTransform != null)
			{
				DisplayListView.transform.SetParent(DisplayListViewParent);
				(DisplayListView.transform as RectTransform).anchoredPosition = DisplayListViewAnchoredPosition;
			}
			DisplayListView.gameObject.SetActive(false);
		}

		protected virtual void ShowOptions()
		{
			CanvasTransform = Utilites.FindTopmostCanvas(DisplayListView.transform);
			if (CanvasTransform != null)
			{
				DisplayListViewAnchoredPosition = (DisplayListView.transform as RectTransform).anchoredPosition;
				DisplayListViewParent = DisplayListView.transform.parent;
				DisplayListView.transform.SetParent(CanvasTransform);
			}
			DisplayListView.gameObject.SetActive(true);
		}

		protected virtual ObservableList<string> GetResults()
		{
			if (CustomFilter != null)
			{
				return CustomFilter(Input);
			}
			if (Filter == AutocompleteFilter.Startswith)
			{
				return DataSource.Where(Startswith).ToObservableList();
			}
			return DataSource.Where(Contains).ToObservableList();
		}

		protected virtual void SetInput()
		{
			if (InputType == AutocompleteInput.AllInput)
			{
				Input = InputFieldProxy.text;
				return;
			}
			int caretPosition = InputFieldProxy.caretPosition;
			string text = InputFieldProxy.text.Substring(0, caretPosition);
			int startIndex = text.LastIndexOfAny(DelimiterChars) + 1;
			Input = text.Substring(startIndex).Trim();
		}

		protected virtual void ApplyFilter(string input)
		{
			SetInput();
			if (Input == PrevInput)
			{
				return;
			}
			PrevInput = Input;
			if (Input.Length == 0)
			{
				DisplayListView.DataSource.Clear();
				HideOptions();
				return;
			}
			DisplayListView.Start();
			DisplayListView.Multiple = false;
			DisplayListView.DataSource = GetResults();
			if (DisplayListView.DataSource.Count > 0)
			{
				ShowOptions();
				DisplayListView.SelectedIndex = 0;
			}
			else
			{
				HideOptions();
			}
		}

		protected virtual void Update()
		{
			if (!AllowItemSelectionEvent)
			{
				CaretPosition = InputFieldProxy.caretPosition;
			}
		}

		protected virtual void SelectResult(AxisEventData eventData)
		{
			if (!DisplayListView.gameObject.activeInHierarchy || DisplayListView.DataSource.Count == 0)
			{
				return;
			}
			switch (eventData.moveDir)
			{
			case MoveDirection.Up:
				if (DisplayListView.SelectedIndex > 0)
				{
					DisplayListView.SelectedIndex--;
				}
				else
				{
					DisplayListView.SelectedIndex = DisplayListView.DataSource.Count - 1;
				}
				DisplayListView.ScrollTo(DisplayListView.SelectedIndex);
				InputFieldProxy.caretPosition = CaretPosition;
				break;
			case MoveDirection.Down:
				if (DisplayListView.SelectedIndex == DisplayListView.DataSource.Count - 1)
				{
					DisplayListView.SelectedIndex = 0;
				}
				else
				{
					DisplayListView.SelectedIndex++;
				}
				DisplayListView.ScrollTo(DisplayListView.SelectedIndex);
				InputFieldProxy.caretPosition = CaretPosition;
				break;
			default:
			{
				string input = Input;
				SetInput();
				if (input != Input)
				{
					ApplyFilter(string.Empty);
				}
				break;
			}
			}
		}

		protected virtual void SubmitResult(BaseEventData eventData)
		{
			SubmitResult(eventData, false);
		}

		protected virtual void SubmitResult(BaseEventData eventData, bool isEnter)
		{
			if (DisplayListView.SelectedIndex == -1)
			{
				return;
			}
			if (InputField.lineType == InputField.LineType.MultiLineNewline)
			{
				if (!DisplayListView.gameObject.activeInHierarchy)
				{
					return;
				}
				isEnter = false;
			}
			if (TargetListView != null && TargetListView.gameObject.activeInHierarchy)
			{
				TargetListView.Start();
				TargetListView.Set(DisplayListView.DataSource[DisplayListView.SelectedIndex]);
			}
			int num = ((!DisplayListView.gameObject.activeInHierarchy || eventData == null || isEnter) ? CaretPosition : InputFieldProxy.caretPosition);
			string text = InputFieldProxy.text.Substring(0, num);
			int num2 = text.LastIndexOfAny(DelimiterChars) + 1;
			string stringValue = GetStringValue(DisplayListView.DataSource[DisplayListView.SelectedIndex]);
			InputFieldProxy.text = InputFieldProxy.text.Substring(0, num2) + stringValue + InputFieldProxy.text.Substring(num);
			InputFieldProxy.caretPosition = num2 + stringValue.Length;
			if (isEnter)
			{
				FixCaretPosition = num2 + stringValue.Length;
				InputField.ActivateInputField();
			}
			OnOptionSelected.Invoke();
			HideOptions();
		}

		protected virtual void LateUpdate()
		{
			if (FixCaretPosition != -1)
			{
				InputField.caretPosition = FixCaretPosition;
				FixCaretPosition = -1;
			}
		}

		protected virtual void OnDestroy()
		{
			if (DisplayListView != null)
			{
				DisplayListView.OnSelect.RemoveListener(ItemSelected);
			}
			if (InputField != null)
			{
				InputFieldProxy.onValueChanged.RemoveListener(ApplyFilter);
				InputFieldListener component = InputField.GetComponent<InputFieldListener>();
				if (component != null)
				{
					component.OnMoveEvent.RemoveListener(SelectResult);
					component.OnSubmitEvent.RemoveListener(SubmitResult);
					component.onDeselect.RemoveListener(InputDeselected);
				}
			}
		}
	}
}
