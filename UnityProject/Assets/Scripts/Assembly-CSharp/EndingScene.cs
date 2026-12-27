using System.Collections;
using ADVSystem;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class EndingScene : VK_SceneBase
{
	[SerializeField]
	private string loadScenarioAsset_ = "command/00.unity3d";

	[SerializeField]
	private string loadScenario_ = "Ending";

	public string loadScenarioNo_ = "00";

	public CommandController commandController;

	[Header("---For Ending--------------")]
	[SerializeField]
	private Text[] EndingTexts_;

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
		for (int i = 0; i < EndingTexts_.Length; i++)
		{
			EndingTexts_[i].text = string.Empty;
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.BGM, "sound/data/bgm.unity3d", "01_title", 0.5f);
		}
		if (commandController.LoadScenario(loadScenarioAsset_, loadScenario_ + "_" + loadScenarioNo_))
		{
			StartCoroutine("StartScenario");
		}
		else
		{
			Singleton<Scene>.Instance.LoadReserv("Title", true);
		}
	}

	private void Update()
	{
		for (int i = 0; i < EndingTexts_.Length; i++)
		{
			if (!EndingTexts_[i].text.Equals(string.Empty))
			{
				Vector3 localPosition = EndingTexts_[i].GetComponent<RectTransform>().localPosition;
				localPosition.y += Time.deltaTime * 80f;
				if (42f < localPosition.y)
				{
					localPosition.y = -1000f;
					EndingTexts_[i].text = string.Empty;
				}
				EndingTexts_[i].GetComponent<RectTransform>().localPosition = localPosition;
			}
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
			Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TimerObj_.localScale = Vector3.zero;
		}
	}
}
