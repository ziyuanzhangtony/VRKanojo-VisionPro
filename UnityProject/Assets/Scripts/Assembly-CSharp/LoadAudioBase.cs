using System.Collections;
using Manager;
using UnityEngine;

public class LoadAudioBase : AssetLoader
{
	public float delayTime;

	public int settingNo = -1;

	public AudioSource audio_Source;

	public AudioClip clip { get; private set; }

	protected override IEnumerator Start()
	{
		isUnloadForce = false;
		yield return StartCoroutine(base.Start());
		clip = base.loadObject as AudioClip;
		if (clip == null && isLoad)
		{
			Object.Destroy(base.gameObject);
		}
	}

	protected IEnumerator Play()
	{
		if (!audio_Source.playOnAwake)
		{
			yield return new WaitForSecondsRealtime(delayTime);
			if (audio_Source.isActiveAndEnabled)
			{
				audio_Source.Play();
			}
			if (!audio_Source.loop)
			{
				yield return new WaitForSecondsRealtime(audio_Source.clip.length);
				Object.Destroy(audio_Source.gameObject);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Remove(clip);
		}
	}
}
