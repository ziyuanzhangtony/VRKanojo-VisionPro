using System.Collections;
using ADVSystem;
using Manager;
using UnityEngine;

public class LoadVoice : LoadAudioBase
{
	public int no_;

	public Transform voiceTrans_;

	public Voice.Type type;

	public bool isPlayEndDelete = true;

	public float pitch = 1f;

	public bool destroyNextCommand;

	protected override IEnumerator Start()
	{
		base.enabled = false;
		yield return StartCoroutine(base.Start());
		if (base.clip == null)
		{
			yield break;
		}
		if (Singleton<Voice>.Instance.isPreLoad)
		{
			Singleton<Voice>.Instance.isPreLoad = false;
			yield break;
		}
		audio_Source = Singleton<Voice>.Instance.Create(this);
		if (audio_Source == null)
		{
			Debug.LogError("AudioSource none\nVoice No:" + no_);
			Object.Destroy(base.gameObject);
			yield break;
		}
		base.gameObject.name = "LoadAssetsVoice";
		if (settingNo < 0)
		{
			audio_Source.loop = !isPlayEndDelete;
			audio_Source.spatialBlend = ((voiceTrans_ != null) ? 1 : 0);
		}
		audio_Source.pitch = pitch;
		StartCoroutine(Play());
		base.enabled = true;
	}

	protected override void Update()
	{
		base.Update();
		if (audio_Source != null && voiceTrans_ != null)
		{
			Transform transform = audio_Source.transform;
			transform.position = voiceTrans_.position;
			transform.rotation = voiceTrans_.rotation;
		}
	}

	protected override void OnDestroy()
	{
		if (destroyNextCommand && (bool)Singleton<CommandController>.Instance)
		{
			Debug.Log("IsCommandEnd TRUE:destroyed Voice");
			Singleton<CommandController>.Instance.IsCommandEnd = true;
		}
	}
}
