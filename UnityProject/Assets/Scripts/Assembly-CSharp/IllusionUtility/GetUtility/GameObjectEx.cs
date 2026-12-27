using System.Collections.Generic;
using UnityEngine;

namespace IllusionUtility.GetUtility
{
	public static class GameObjectEx
	{
		public static T Get<T>(this GameObject obj) where T : MonoBehaviour
		{
			T component = obj.GetComponent<T>();
			if (!component)
			{
				Debug.LogError(string.Concat("Expected to find component of type ", typeof(T), " but found none"), obj);
			}
			return component;
		}

		public static T SearchComponent<T>(this GameObject obj, string searchName) where T : MonoBehaviour
		{
			T[] componentsInChildren = obj.GetComponentsInChildren<T>(true);
			T[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				T result = array[i];
				if (searchName == result.name)
				{
					return result;
				}
			}
			return (T)null;
		}

		public static GameObject[] CreateChild(this GameObject topObj, string pathName)
		{
			GameObject gameObject = null;
			List<GameObject> list = new List<GameObject>();
			string[] array = pathName.Split('/');
			foreach (string name in array)
			{
				GameObject gameObject2 = new GameObject(name);
				list.Add(gameObject2);
				if (gameObject != null)
				{
					gameObject2.transform.SetParent(gameObject.transform);
				}
				gameObject = gameObject2;
			}
			list[0].transform.SetParent(topObj.transform);
			return list.ToArray();
		}
	}
}
