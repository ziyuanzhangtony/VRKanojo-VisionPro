using UnityEngine;

namespace net.krej.Singleton
{
	public class Singleton<T> : SingletonBase where T : MonoBehaviour
	{
		public const string LOG_TAG = "[singleton] ";

		private static T instance;

		public static T Instance
		{
			get
			{
				Instantiate();
				return instance;
			}
		}

		public static T InstanceOrNull
		{
			get
			{
				return instance ?? (instance = (T)Object.FindObjectOfType(typeof(T)));
			}
		}

		public static Transform STransform
		{
			get
			{
				T val = Instance;
				return val.transform;
			}
		}

		public static Vector3 SPosition
		{
			get
			{
				T val = Instance;
				return val.transform.position;
			}
			set
			{
				T val = Instance;
				val.transform.position = value;
			}
		}

		public static GameObject SGameObject
		{
			get
			{
				T val = Instance;
				return val.gameObject;
			}
		}

		public static Rigidbody SRigidbody
		{
			get
			{
				T val = Instance;
				return val.GetComponent<Rigidbody>();
			}
		}

		public static bool Exists()
		{
			return InstanceOrNull != null;
		}

		public override void Elect()
		{
			instance = this as T;
		}

		public static void Instantiate()
		{
			if (object.ReferenceEquals(instance, null))
			{
				Object[] array = Object.FindObjectsOfType(typeof(T));
				if (array.Length > 1)
				{
					Debug.LogError("[singleton] <B>Doubleton?</B> Do you really want two instances of <B><i>" + typeof(T).Name + "</i></B>?\n", array[1]);
				}
				if (array.Length >= 1)
				{
					instance = (T)array[0];
				}
				if (object.ReferenceEquals(instance, null))
				{
					Debug.Log("[singleton] Creating " + typeof(T).Name + " Singleton instance on the fly. \n\tTo have it's fields configured, add it manually to a GameObject");
					instance = new GameObject(typeof(T).Name).AddComponent<T>();
					instance.SendMessage("OnInstantiate");
				}
			}
		}

		public static bool AreTooManyOnScene()
		{
			Object[] array = Object.FindObjectsOfType(typeof(T));
			return array.Length > 1;
		}

		protected virtual void OnInstantiate()
		{
		}

		public virtual void OnDestroy()
		{
			instance = (T)null;
		}
	}
}
