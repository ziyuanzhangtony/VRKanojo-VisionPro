using System;
using System.IO;

[Serializable]
public class CharFileInfoCustomMale : CharFileInfoCustom
{
	public int matBeardId;

	public CharFileInfoCustomMale()
		: base(0)
	{
		sex = 0;
		shapeValueBody = new float[CharDefine.cm_bodyshapename.Length];
		MemberInitialize();
	}

	private new void MemberInitialize()
	{
		base.MemberInitialize();
		matBeardId = 0;
	}

	protected override bool SaveSub(BinaryWriter bw)
	{
		bw.Write(matBeardId);
		return true;
	}

	protected override bool LoadSub(BinaryReader br, int customVer, int colorVer)
	{
		matBeardId = br.ReadInt32();
		return true;
	}
}
