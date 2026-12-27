using System.Collections.Generic;
using UnityEngine;

namespace VRKanojo
{
	public class ItemMainController : MonoBehaviour
	{
		public Dictionary<string, Transform> items_ = new Dictionary<string, Transform>();

		public Dictionary<string, string> itemAnimeNames_ = new Dictionary<string, string>();

		public Dictionary<string, Animator> itemAnimes_ = new Dictionary<string, Animator>();

		private void Awake()
		{
			items_.Clear();
			itemAnimeNames_.Clear();
			itemAnimes_.Clear();
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform child = base.transform.GetChild(i);
				items_.Add(child.name, child);
			}
		}

		private void OnDestroy()
		{
			foreach (KeyValuePair<string, Transform> item in items_)
			{
				if (null != item.Value)
				{
					Object.Destroy(item.Value.gameObject);
				}
			}
			items_.Clear();
		}
	}
}
