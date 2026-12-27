using System.Collections.Generic;

internal class CaressVoiceLogManager
{
	private CaressVoiceLog[] logs = new CaressVoiceLog[14];

	public CaressVoiceLogManager(int max)
	{
		for (int i = 0; i < logs.Length; i++)
		{
			logs[i] = new CaressVoiceLog(max);
		}
	}

	public void AddLog(CaressVoiceData data)
	{
		int type = (int)data.type;
		logs[type].AddLog(data.ID);
	}

	public void CheckList(CaressVoice.TYPE type, List<CaressVoiceData> datas)
	{
		logs[(int)type].CheckList(datas);
	}
}
