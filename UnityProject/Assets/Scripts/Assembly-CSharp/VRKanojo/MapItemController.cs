using System.Collections.Generic;
using UnityEngine;

namespace VRKanojo
{
	public class MapItemController : MonoBehaviour
	{
		public GameObject[] mapItems_;

		public Dictionary<string, Transform> items_ = new Dictionary<string, Transform>();

		private void Awake()
		{
			items_.Clear();
			for (int i = 0; i < mapItems_.Length; i++)
			{
				items_.Add(mapItems_[i].name, mapItems_[i].transform);
			}
		}
	}
}
