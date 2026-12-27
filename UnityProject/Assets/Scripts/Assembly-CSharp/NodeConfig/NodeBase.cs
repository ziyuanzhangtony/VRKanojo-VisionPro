using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace NodeConfig
{
	public abstract class NodeBase : MonoBehaviour
	{
		[Serializable]
		protected class Toggles
		{
			public Toggle[] toggle = new Toggle[2];

			public bool IsOn
			{
				get
				{
					return toggle[0].isOn;
				}
				set
				{
					toggle[0].isOn = value;
					toggle[1].isOn = !value;
				}
			}

			public UnityAction<bool> AddListener
			{
				set
				{
					toggle[0].onValueChanged.AddListener(value);
				}
			}

			public Transform Parent
			{
				get
				{
					return toggle[0].transform.parent;
				}
			}
		}

		[Serializable]
		protected class ToggleGroup
		{
			public Toggle[] toggle;

			public int Select
			{
				get
				{
					return Array.FindIndex(toggle, (Toggle v) => v.isOn);
				}
				set
				{
					for (int i = 0; i < toggle.Length; i++)
					{
						toggle[i].isOn = i == value;
					}
				}
			}

			public UnityAction<bool> AddListener
			{
				set
				{
					for (int i = 0; i < toggle.Length; i++)
					{
						toggle[i].onValueChanged.AddListener(value);
					}
				}
			}
		}

		public abstract void Init();

		public abstract void SetParam();
	}
}
