using System;
using System.IO;

[Serializable]
public class CharFileInfoCustomFemale : CharFileInfoCustom
{
	public float bustSoftness = 0.5f;

	public float bustWeight = 0.5f;

	public CharFileInfoCustomFemale()
		: base(0)
	{
		sex = 1;
		shapeValueBody = new float[CharDefine.cf_bodyshapename.Length - 1];
		MemberInitialize();
	}

	private new void MemberInitialize()
	{
		base.MemberInitialize();
		bustSoftness = 0.5f;
		bustWeight = 0.5f;
	}

	protected override bool SaveSub(BinaryWriter bw)
	{
		Debug.Log("SaveSub");
		return true;
	}

	protected override bool LoadSub(BinaryReader br, int customVer, int colorVer)
	{
		return true;
	}
}
