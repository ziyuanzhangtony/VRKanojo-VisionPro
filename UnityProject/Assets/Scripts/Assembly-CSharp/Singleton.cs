using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T instance;

	public static T Instance
	{
		get
		{
			if (!instance)
			{
				instance = (T)Object.FindObjectOfType(typeof(T));
				if (!instance)
				{
					Debug.LogError(string.Concat(typeof(T), " is none."));
				}
			}
			return instance;
		}
	}

	public static bool IsInstance()
	{
		return (null != instance) ? true : false;
	}

	protected virtual void Awake()
	{
		CheckInstance();
	}

	protected bool CheckInstance()
	{
		if (this == Instance)
		{
			return true;
		}
		Object.Destroy(this);
		return false;
	}
}
