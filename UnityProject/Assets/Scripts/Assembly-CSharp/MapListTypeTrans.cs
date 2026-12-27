using System;
using System.Collections.Generic;

[Serializable]
public class MapListTypeTrans : MapListInfoBase
{
	private const int min = 11;

	public List<string> Etc = new List<string>();

	public override void Set(string[] data)
	{
		int num = data.Length;
		if (num >= 11)
		{
			TransName = data[0];
			posX = float.Parse(data[1]);
			posY = float.Parse(data[2]);
			posZ = float.Parse(data[3]);
			rotX = float.Parse(data[4]);
			rotY = float.Parse(data[5]);
			rotZ = float.Parse(data[6]);
			rotW = float.Parse(data[7]);
			scaleX = float.Parse(data[8]);
			scaleY = float.Parse(data[9]);
			scaleZ = float.Parse(data[10]);
			Etc.Clear();
			for (int i = 11; i < num; i++)
			{
				Etc.Add(data[i]);
			}
		}
	}

	public MapListTypeTrans Clone()
	{
		MapListTypeTrans mapListTypeTrans = (MapListTypeTrans)MemberwiseClone();
		mapListTypeTrans.Etc = new List<string>(Etc);
		return mapListTypeTrans;
	}
}
