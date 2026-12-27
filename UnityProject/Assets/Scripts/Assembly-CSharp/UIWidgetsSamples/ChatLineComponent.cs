using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgetsSamples
{
	public class ChatLineComponent : ListViewItem
	{
		[SerializeField]
		public Text UserName;

		[SerializeField]
		public Text Message;

		[SerializeField]
		public Text Time;

		public void SetData(ChatLine item)
		{
			UserName.text = item.UserName;
			Message.text = item.Message;
			Time.text = item.Time.ToString("[HH:mm:ss]");
			if (item.Type == ChatLineType.System)
			{
				UserName.color = Color.red;
				Message.color = Color.red;
			}
			else
			{
				UserName.color = Color.white;
				Message.color = Color.white;
			}
			Utilites.UpdateLayout(GetComponent<LayoutGroup>());
		}
	}
}
