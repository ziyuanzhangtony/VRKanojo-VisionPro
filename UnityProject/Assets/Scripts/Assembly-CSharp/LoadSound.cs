using System.Collections;
using Manager;
using UnityEngine;
using Utility;

public class LoadSound : LoadAudioBase
{
	public Manager.Sound.Type type = Manager.Sound.Type.GameSE3D;

	public float fadeTime = 0.8f;

	public Transform seTrans_;

	protected override IEnumerator Start()
	{
		base.enabled = false;
		yield return StartCoroutine(base.Start());
		if (base.clip == null)
		{
			yield break;
		}
		audio_Source = Singleton<Manager.Sound>.Instance.Create(this);
		base.gameObject.name = "LoadAssetsAudio";
		if (!preLoad)
		{
			if (type == Manager.Sound.Type.BGM)
			{
				Singleton<Manager.Sound>.Instance.PlayBGM(audio_Source, fadeTime);
			}
			else
			{
				if (!audio_Source.playOnAwake)
				{
					audio_Source.PlayDelayed(delayTime);
				}
				if (type != Manager.Sound.Type.GameSE3D && !audio_Source.loop)
				{
					audio_Source.PlayEndDestroy(delayTime);
				}
			}
		}
		base.enabled = true;
	}

	protected override void Update()
	{
		base.Update();
		if (audio_Source != null && seTrans_ != null)
		{
			Transform transform = audio_Source.transform;
			transform.position = seTrans_.position;
			transform.rotation = seTrans_.rotation;
		}
	}
}
