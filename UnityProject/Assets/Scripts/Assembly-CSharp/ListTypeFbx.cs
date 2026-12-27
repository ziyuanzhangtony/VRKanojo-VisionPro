using System;
using System.Collections.Generic;

[Serializable]
public class ListTypeFbx : ListInfoBase
{
	private const int min = 11;

	public string ABPath = string.Empty;

	public string PrefabM = string.Empty;

	public string PrefabF = string.Empty;

	public string Parent = string.Empty;

	public string SiruABPath = string.Empty;

	public string SiruPrefab = string.Empty;

	public string BustNormal = string.Empty;

	public List<string> Etc = new List<string>();

	public string DefaultParent = string.Empty;

	public override void Set(string[] data)
	{
		int num = data.Length;
		if (num >= 11)
		{
			Category = int.Parse(data[0]) / 1000;
			Id = int.Parse(data[0]) % 1000;
			Type_ = int.Parse(data[1]);
			Name = data[2];
			ABPath = data[3];
			PrefabM = data[4];
			PrefabF = data[5];
			IsGet = int.Parse(data[6]);
			DefaultParent = (Parent = data[7]);
			SiruABPath = data[8];
			SiruPrefab = data[9];
			BustNormal = data[10];
			Etc.Clear();
			for (int i = 11; i < num; i++)
			{
				Etc.Add(data[i]);
			}
		}
	}

	public ListTypeFbx Clone()
	{
		ListTypeFbx listTypeFbx = (ListTypeFbx)MemberwiseClone();
		listTypeFbx.Etc = new List<string>(Etc);
		return listTypeFbx;
	}
}
