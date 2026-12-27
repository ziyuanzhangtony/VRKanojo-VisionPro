using System;
using System.IO;
using UnityEngine;

[Serializable]
public class CharFileInfoStatusMale : CharFileInfoStatus
{
	public bool visibleSon = true;

	public bool visibleSonAlways = true;

	public byte visibleBodyAlways = 1;

	public bool visibleSimple;

	public Color simpleColor = new Color(0.188f, 0.286f, 0.8f, 0.5f);

	public CharFileInfoStatusMale()
	{
		clothesState_ = new byte[Enum.GetNames(typeof(CharDefine.ClothesStateKindMale)).Length];
		MemberInitialize();
	}

	private new void MemberInitialize()
	{
		base.MemberInitialize();
	}

	protected override bool SaveSub(BinaryWriter bw)
	{
		bw.Write(visibleSon);
		bw.Write(visibleSonAlways);
		bw.Write(visibleBodyAlways);
		bw.Write(visibleSimple);
		bw.Write(simpleColor.r);
		bw.Write(simpleColor.g);
		bw.Write(simpleColor.b);
		bw.Write(simpleColor.a);
		bw.Write(clothesState_.Length);
		for (int i = 0; i < clothesState_.Length; i++)
		{
			bw.Write(clothesState_[i]);
		}
		return true;
	}

	protected override bool LoadSub(BinaryReader br, int statusVer)
	{
		visibleSon = br.ReadBoolean();
		visibleSonAlways = br.ReadBoolean();
		visibleBodyAlways = br.ReadByte();
		if (2 <= statusVer)
		{
			visibleSimple = br.ReadBoolean();
			simpleColor.r = br.ReadSingle();
			simpleColor.g = br.ReadSingle();
			simpleColor.b = br.ReadSingle();
			simpleColor.a = br.ReadSingle();
		}
		int num = br.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			clothesState_[i] = br.ReadByte();
		}
		return true;
	}
}
