using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityEngineExtra
{
	public class DontDestroyParent : MonoBehaviour
	{
		private static DontDestroyParent instance;

		public static DontDestroyParent Instance
		{
			get
			{
				if (instance == null)
				{
					instance = Object.FindObjectOfType<DontDestroyParent>();
					if (instance == null)
					{
						GameObject gameObject = new GameObject("DontDestroyParent");
						instance = gameObject.AddComponent<DontDestroyParent>();
					}
					instance.gameObject.hideFlags = HideFlags.NotEditable;
				}
				return instance;
			}
		}

		private void Awake()
		{
			SceneManager.sceneLoaded += SceneWasLoaded;
			if (Instance == this)
			{
				Object.DontDestroyOnLoad(base.gameObject);
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}

		private void SceneWasLoaded(Scene scenename, LoadSceneMode SceneMode)
		{
			Object.Destroy(base.gameObject);
			instance = null;
		}

		public static void Register(GameObject obj)
		{
			obj.transform.parent = Instance.transform;
		}

		public static void Register(MonoBehaviour component)
		{
			Register(component.gameObject);
		}
	}
}
