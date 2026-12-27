using System;
using System.Collections.Generic;

[Serializable]
public class ListTypeDressBoxFbx : ListInfoDressBoxBase
{
	private const int min = 6;

	public string ABPath = string.Empty;

	public string Prefab = string.Empty;

	public int Pos_;

	public int LayerNo_;

	public List<string> Etc = new List<string>();

	public override void Set(string[] data)
	{
		int num = data.Length;
		if (num >= 6)
		{
			No_ = int.Parse(data[0]);
			Name = data[1];
			ABPath = data[2];
			Prefab = data[3];
			Pos_ = int.Parse(data[4]);
			LayerNo_ = int.Parse(data[5]);
			Etc.Clear();
			for (int i = 6; i < num; i++)
			{
				Etc.Add(data[i]);
			}
		}
	}

	public ListTypeDressBoxFbx Clone()
	{
		ListTypeDressBoxFbx listTypeDressBoxFbx = (ListTypeDressBoxFbx)MemberwiseClone();
		listTypeDressBoxFbx.Etc = new List<string>(Etc);
		return listTypeDressBoxFbx;
	}
}
