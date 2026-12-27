using System;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[Serializable]
	public class ChatLine : IItemHeight
	{
		[SerializeField]
		public string UserName;

		[SerializeField]
		public string Message;

		[SerializeField]
		public DateTime Time;

		[SerializeField]
		public ChatLineType Type;

		public float Height { get; set; }
	}
}
