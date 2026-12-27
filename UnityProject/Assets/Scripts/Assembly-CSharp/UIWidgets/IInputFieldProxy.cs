using System;
using UnityEngine.UI;

namespace UIWidgets
{
	public interface IInputFieldProxy
	{
		string text { get; set; }

		[Obsolete("Use onValueChanged()")]
		InputField.OnChangeEvent onValueChange { get; set; }

		InputField.OnChangeEvent onValueChanged { get; set; }

		InputField.EndEditEvent onEndEdit { get; set; }

		int caretPosition { get; set; }

		bool interactable { get; set; }
	}
}
