using System.Diagnostics;
using Manager;
using UnityEngine;
using VRKanojoManager;

public static class InitAddComponent
{
	public static void AddComponents(GameObject go)
	{
		go.AddComponent<Manager.Sound>();
		go.AddComponent<Manager.Config>();
		go.AddComponent<Voice>();
		go.AddComponent<Scene>();
		go.AddComponent<Key>();
		go.AddComponent<Character>();
		go.AddComponent<Map>();
		go.AddComponent<ADV>();
		go.AddComponent<HSceneManager>();
		go.AddComponent<Game>();
		go.AddComponent<Dress>();
		go.AddComponent<VRCamera>();
		go.AddComponent<VRDeviceCheck>();
	}

	[Conditional("__DEBUG_GUI__")]
	private static void DebugAddComponents(GameObject go)
	{
		go.AddComponent<DebugShow>();
		go.AddComponent<DebugRenderLog>();
	}
}
