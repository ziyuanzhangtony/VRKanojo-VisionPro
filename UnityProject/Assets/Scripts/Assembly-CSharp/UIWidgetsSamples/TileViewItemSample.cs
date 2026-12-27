using System;
using UnityEngine;

namespace UIWidgetsSamples
{
	[Serializable]
	public class TileViewItemSample
	{
		[SerializeField]
		public Sprite Icon;

		[SerializeField]
		public string Name;

		[SerializeField]
		public string Capital;

		[SerializeField]
		public int Area;

		[SerializeField]
		public int Population;
	}
}
