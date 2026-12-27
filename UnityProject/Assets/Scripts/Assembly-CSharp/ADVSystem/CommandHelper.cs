using System.Collections;
using UnityEngine;

namespace ADVSystem
{
	public class CommandHelper : MonoBehaviour
	{
		private static CommandHelper _Instance;

		public static Coroutine _stopCoroutine;

		public static IEnumerator coroutineMethod;

		public static CommandHelper Instance
		{
			get
			{
				if (_Instance == null)
				{
					_Instance = new GameObject("CommandHelper").AddComponent<CommandHelper>();
				}
				return _Instance;
			}
		}
	}
}
