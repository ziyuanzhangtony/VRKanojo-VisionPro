using System;
using System.Linq;

public class ShuffleRand
{
	private int[] no;

	private int cnt;

	public void Init(int num)
	{
		no = new int[num];
		Shuffle();
	}

	private void Shuffle()
	{
		if (no.Length != 0)
		{
			int[] array = new int[no.Length];
			for (int i = 0; i < no.Length; i++)
			{
				array[i] = i;
			}
			no = array.OrderBy((int num) => Guid.NewGuid()).ToArray();
			cnt = 0;
		}
	}

	public int Get()
	{
		if (no.Length == 0)
		{
			return -1;
		}
		if (cnt >= no.Length)
		{
			Shuffle();
		}
		return no[cnt++];
	}
}
