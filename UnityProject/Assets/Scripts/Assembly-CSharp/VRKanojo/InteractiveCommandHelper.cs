using UnityEngine;

namespace VRKanojo
{
	public class InteractiveCommandHelper : MonoBehaviour
	{
		private static InteractiveCommandHelper _Instance;

		public static Coroutine _stopCoroutine;

		public static InteractiveCommandHelper Instance
		{
			get
			{
				if (_Instance == null)
				{
					_Instance = new GameObject("InteractiveCommandHelper").AddComponent<InteractiveCommandHelper>();
				}
				return _Instance;
			}
		}
	}
}
