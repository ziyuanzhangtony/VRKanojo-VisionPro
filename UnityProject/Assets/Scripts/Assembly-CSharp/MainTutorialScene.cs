using System.Collections;
using ADVSystem;
using Manager;
using UnityEngine;

public class MainTutorialScene : VK_SceneBase
{
	[SerializeField]
	private string loadScenarioAsset_ = "command/00.unity3d";

	[SerializeField]
	private string loadScenario_ = "MainTutorial";

	public string loadScenarioNo_ = "00";

	public CommandController commandController;

	private IEnumerator StartScenario()
	{
		for (int i = 0; i < 5; i++)
		{
			yield return null;
		}
		while (Singleton<Scene>.Instance.VRCameraFade_.IsFading)
		{
			yield return null;
		}
		commandController.SetNextLine();
	}

	private new void Start()
	{
		base.Start();
		if (commandController.LoadScenario(loadScenarioAsset_, loadScenario_ + "_" + loadScenarioNo_))
		{
			StartCoroutine("StartScenario");
		}
		else
		{
			Singleton<Scene>.Instance.LoadReserv("Title", true);
		}
	}

	private void OnDestroy()
	{
		if (Singleton<Voice>.IsInstance())
		{
			Singleton<Voice>.Instance.StopAll();
		}
		if (Singleton<Map>.IsInstance())
		{
			Singleton<Map>.Instance.ReleaseMap();
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
		}
		if (Singleton<Scene>.IsInstance())
		{
			if (null != Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_AdviceObj_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_AdviceObj_.localScale = Vector3.zero;
			}
			if (null != Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TimerObj_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TimerObj_.localScale = Vector3.zero;
			}
		}
	}
}
