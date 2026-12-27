using System.Collections.Generic;
using UnityEngine;

namespace VRStandardAssets.Utils
{
	public class ObjectPool : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] m_Prefabs;

		[SerializeField]
		private int m_NumberInPool;

		private List<GameObject> m_Pool = new List<GameObject>();

		private void Awake()
		{
			for (int i = 0; i < m_NumberInPool; i++)
			{
				AddToPool();
			}
		}

		private void AddToPool()
		{
			int num = Random.Range(0, m_Prefabs.Length);
			GameObject gameObject = Object.Instantiate(m_Prefabs[num]);
			gameObject.transform.parent = base.transform;
			gameObject.SetActive(false);
			m_Pool.Add(gameObject);
		}

		public GameObject GetGameObjectFromPool()
		{
			if (m_Pool.Count == 0)
			{
				AddToPool();
			}
			GameObject gameObject = m_Pool[0];
			m_Pool.RemoveAt(0);
			gameObject.SetActive(true);
			gameObject.transform.parent = null;
			return gameObject;
		}

		public void ReturnGameObjectToPool(GameObject go)
		{
			m_Pool.Add(go);
			go.SetActive(false);
			go.transform.parent = base.transform;
		}
	}
}
