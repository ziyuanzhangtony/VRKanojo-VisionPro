using System;

[Serializable]
public abstract class ListInfoBase
{
	public int Category;

	public int Id;

	public int Type_;

	public string Name = string.Empty;

	public int IsGet;

	public abstract void Set(string[] data);
}
