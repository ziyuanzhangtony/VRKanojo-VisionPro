using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class DialogInputHelper : MonoBehaviour
	{
		[SerializeField]
		public InputField Username;

		[SerializeField]
		public InputField Password;

		public void Refresh()
		{
			Username.text = string.Empty;
			Password.text = string.Empty;
		}

		public bool Validate()
		{
			bool flag = Username.text.Trim().Length > 0;
			bool flag2 = Password.text.Length > 0;
			if (!flag)
			{
				Username.Select();
			}
			else if (!flag2)
			{
				Password.Select();
			}
			return flag && flag2;
		}
	}
}
