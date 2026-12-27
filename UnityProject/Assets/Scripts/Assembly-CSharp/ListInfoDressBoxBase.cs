using System;

[Serializable]
public abstract class ListInfoDressBoxBase
{
	public int No_;

	public string Name = string.Empty;

	public abstract void Set(string[] data);
}
