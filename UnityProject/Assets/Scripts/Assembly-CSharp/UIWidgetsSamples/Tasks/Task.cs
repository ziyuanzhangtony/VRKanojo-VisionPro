using System;
using UIWidgets;
using UnityEngine;
using UnityEngine.Serialization;

namespace UIWidgetsSamples.Tasks
{
	[Serializable]
	public class Task
	{
		public string Name;

		[SerializeField]
		[FormerlySerializedAs("Progress")]
		private int progress;

		public int Progress
		{
			get
			{
				return progress;
			}
			set
			{
				progress = value;
				OnProgressChange();
			}
		}

		public event OnChange OnProgressChange = () =>
		{
		};
	}
}
