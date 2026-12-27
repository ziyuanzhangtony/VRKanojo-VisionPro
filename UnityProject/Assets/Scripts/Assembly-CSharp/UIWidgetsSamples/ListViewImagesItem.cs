using System;
using UIWidgets;
using UnityEngine;

namespace UIWidgetsSamples
{
	[Serializable]
	public class ListViewImagesItem : IItemHeight
	{
		[SerializeField]
		public string Url;

		[SerializeField]
		private float height;

		public float Height
		{
			get
			{
				return height;
			}
			set
			{
				height = value;
			}
		}
	}
}
