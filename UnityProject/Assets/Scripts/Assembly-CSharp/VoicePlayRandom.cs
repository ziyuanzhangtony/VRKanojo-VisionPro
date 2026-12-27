using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;

public class VoicePlayRandom : MonoBehaviour
{
	public class VoiceData
	{
		public string voiceName;

		public VoiceData(string voiceName)
		{
			this.voiceName = voiceName;
		}
	}

	public int playVoiceID = -1;

	private int nowIndex;

	private int prevIndex = -1;

	private List<VoiceData> randomPlayList;

	public void Set(List<VoiceData> voiceDatas)
	{
		randomPlayList = voiceDatas;
	}

	private void Update()
	{
		if (randomPlayList == null || randomPlayList.Count == 0 || Singleton<Voice>.Instance.IsVoiceCheck(playVoiceID, base.transform))
		{
			return;
		}
		if (randomPlayList.Count >= 3)
		{
			do
			{
				System.Random random = new System.Random();
				prevIndex = nowIndex;
				nowIndex = random.Next(randomPlayList.Count);
			}
			while (prevIndex == nowIndex);
		}
		else if (randomPlayList.Count >= 2)
		{
			nowIndex = ((prevIndex == 0) ? 1 : 0);
		}
		else if (randomPlayList.Count >= 1)
		{
			nowIndex = 0;
		}
		VoiceData voiceData = randomPlayList[nowIndex];
		Singleton<Voice>.Instance.Play(0, "sound/data/pcm/map00/00.unity3d", voiceData.voiceName, 0f);
	}
}
