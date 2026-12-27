using System.Collections.Generic;
using UnityEngine;

public class VoicePlayConnector : MonoBehaviour
{
	public class VoiceData
	{
		public string voiceName;

		public int charaNo;

		public Transform voiceTrans;

		public VoiceData(string voiceName, int charaNo, Transform voiceTrans)
		{
			this.voiceName = voiceName;
			this.charaNo = charaNo;
			this.voiceTrans = voiceTrans;
		}
	}

	public bool isObjectDelete = true;

	private Queue<VoiceData> connectQueue = new Queue<VoiceData>();

	public void Set(Queue<VoiceData> voiceDatas)
	{
		connectQueue = voiceDatas;
	}

	private void Update()
	{
		bool flag = true;
		if (connectQueue.Count != 0)
		{
			flag = false;
		}
		if (flag)
		{
			if (isObjectDelete)
			{
				Object.Destroy(base.gameObject);
			}
			else
			{
				Object.Destroy(this);
			}
		}
	}
}
