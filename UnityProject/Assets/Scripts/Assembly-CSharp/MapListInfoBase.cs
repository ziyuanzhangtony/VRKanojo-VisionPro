using System;

[Serializable]
public abstract class MapListInfoBase
{
	public string TransName;

	public float posX;

	public float posY;

	public float posZ;

	public float rotX;

	public float rotY;

	public float rotZ;

	public float rotW;

	public float scaleX;

	public float scaleY;

	public float scaleZ;

	public abstract void Set(string[] data);
}
