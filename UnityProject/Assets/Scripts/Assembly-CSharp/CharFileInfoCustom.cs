using System;
using System.IO;

[Serializable]
public abstract class CharFileInfoCustom : BlockControlBase
{
	public byte sex;

	public int customLoadVersion;

	public float[] shapeValueBody;

	public int[] hairId;

	public int headId;

	public CharFileInfoCustom(int hknum)
		: base("カスタム情報", 4)
	{
	}

	protected void MemberInitialize()
	{
		if (shapeValueBody != null)
		{
			for (int i = 0; i < shapeValueBody.Length; i++)
			{
				shapeValueBody[i] = 0.5f;
			}
		}
		headId = 0;
	}

	public override byte[] SaveBytes()
	{
		return null;
	}

	public override bool LoadBytes(byte[] data, int customVer)
	{
		Debug.Log("____LoadBytes Custom");
		return false;
	}

	protected abstract bool SaveSub(BinaryWriter bw);

	protected abstract bool LoadSub(BinaryReader br, int customVer, int colorVer);
}
