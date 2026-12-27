using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class ChatViewTest : MonoBehaviour
	{
		[SerializeField]
		public ChatView Chat;

		[SerializeField]
		public InputField Message;

		[SerializeField]
		public InputField UserName;

		public void SendMessage()
		{
			if (!(UserName.text.Trim() == string.Empty) && !(Message.text.Trim() == string.Empty))
			{
				Chat.DataSource.Add(new ChatLine
				{
					UserName = UserName.text,
					Message = Message.text,
					Time = DateTime.Now,
					Type = ((!(UserName.text == "System")) ? ChatLineType.User : ChatLineType.System)
				});
				Message.text = string.Empty;
				Chat.ScrollRect.verticalNormalizedPosition = 0f;
			}
		}
	}
}
