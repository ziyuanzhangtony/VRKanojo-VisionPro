using System.Collections.Generic;

internal class KissVoiceLogManager
{
	private KissVoiceLog[] logs = new KissVoiceLog[13];

	public KissVoiceLogManager(int max)
	{
		for (int i = 0; i < logs.Length; i++)
		{
			logs[i] = new KissVoiceLog(max);
		}
	}

	public void AddLog(KissVoiceData data)
	{
		int type = (int)data.type;
		logs[type].AddLog(data.ID);
	}

	public void CheckList(KissVoice.TYPE type, List<KissVoiceData> datas)
	{
		logs[(int)type].CheckList(datas);
	}
}
