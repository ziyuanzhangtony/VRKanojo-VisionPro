using System.Collections.Generic;

public class CaressVoiceLog
{
	private int max;

	private int[] log;

	private int use;

	public CaressVoiceLog(int max)
	{
		this.max = max;
		log = new int[max];
		for (int i = 0; i < max; i++)
		{
			log[i] = -1;
		}
		use = 0;
	}

	public void AddLog(int ID)
	{
		if (use >= max)
		{
			for (int i = 0; i < max - 1; i++)
			{
				log[i] = log[i + 1];
			}
			log[max - 1] = ID;
		}
		else
		{
			log[use] = ID;
			use++;
		}
	}

	public void CheckList(List<CaressVoiceData> datas)
	{
		if (datas.Count <= 1)
		{
			return;
		}
		int num = use - 1;
		while (datas.Count > 1 && num >= 0)
		{
			for (int i = 0; i < datas.Count; i++)
			{
				if (datas[i].ID == log[num])
				{
					datas.RemoveAt(i);
					i--;
				}
			}
			num--;
		}
	}
}
