using Manager;
using UnityEngine;
using Utility;

[RequireComponent(typeof(AudioSource))]
public sealed class AudioSetting : BaseLoader
{
	public int no = -1;

	private bool isInit;

	private void Start()
	{
		if (!isInit)
		{
			Init();
		}
	}

	public void Init()
	{
		isInit = true;
		if (no >= 0)
		{
			AudioSource component = GetComponent<AudioSource>();
			float num = 0f;
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Manager.Sound.OutputSettingData outputSettingData = Singleton<Manager.Sound>.Instance.AudioSettingData(component, no);
				num = outputSettingData.delayTime;
			}
			if (component.playOnAwake)
			{
				component.PlayDelayed(num);
				if (!component.loop && component.clip != null)
				{
					component.PlayEndDestroy(num);
				}
			}
			else
			{
				component.Stop();
			}
		}
		Object.Destroy(this);
	}
}
