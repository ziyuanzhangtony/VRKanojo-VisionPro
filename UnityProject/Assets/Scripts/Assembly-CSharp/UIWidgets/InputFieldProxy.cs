using UnityEngine.UI;

namespace UIWidgets
{
	public class InputFieldProxy : IInputFieldProxy
	{
		private InputField inputField;

		public string text
		{
			get
			{
				return inputField.text;
			}
			set
			{
				inputField.text = value;
			}
		}

		public InputField.OnChangeEvent onValueChange
		{
			get
			{
				return inputField.onValueChanged;
			}
			set
			{
				inputField.onValueChanged = value;
			}
		}

		public InputField.OnChangeEvent onValueChanged
		{
			get
			{
				return inputField.onValueChanged;
			}
			set
			{
				inputField.onValueChanged = value;
			}
		}

		public InputField.EndEditEvent onEndEdit
		{
			get
			{
				return inputField.onEndEdit;
			}
			set
			{
				inputField.onEndEdit = value;
			}
		}

		public int caretPosition
		{
			get
			{
				return inputField.caretPosition;
			}
			set
			{
				inputField.caretPosition = value;
			}
		}

		public bool interactable
		{
			get
			{
				return inputField.interactable;
			}
			set
			{
				inputField.interactable = value;
			}
		}

		public InputFieldProxy(InputField input)
		{
			inputField = input;
		}
	}
}
