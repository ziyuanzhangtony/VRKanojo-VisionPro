using System;
using System.IO;

[Serializable]
public class CharFileInfoStatusFemale : CharFileInfoStatus
{
	private byte[] _siruLv;

	public float nipStand;

	public float hohoAkaRate;

	public bool disableShapeBustL;

	public bool disableShapeBustR;

	public bool disableShapeNipL;

	public bool disableShapeNipR;

	public byte tearsLv;

	public bool hideEyesHighlight;

	public byte[] siruLv
	{
		get
		{
			return _siruLv;
		}
		private set
		{
			_siruLv = value;
		}
	}

	public CharFileInfoStatusFemale()
	{
		siruLv = new byte[Enum.GetValues(typeof(CharDefine.SiruParts)).Length];
		clothesState_ = new byte[Enum.GetNames(typeof(CharDefine.ClothesStateKindFemale)).Length];
		MemberInitialize();
	}

	private new void MemberInitialize()
	{
		base.MemberInitialize();
		for (int i = 0; i < siruLv.Length; i++)
		{
			siruLv[i] = 0;
		}
		nipStand = 0f;
		hohoAkaRate = 0f;
		tearsLv = 0;
		hideEyesHighlight = false;
		disableShapeBustL = false;
		disableShapeBustR = false;
		disableShapeNipL = false;
		disableShapeNipR = false;
	}

	protected override bool SaveSub(BinaryWriter bw)
	{
		Debug.Log("___SaveSub____");
		bw.Write(clothesState_.Length);
		for (int i = 0; i < clothesState_.Length; i++)
		{
			bw.Write(clothesState_[i]);
		}
		bw.Write(siruLv.Length);
		for (int j = 0; j < siruLv.Length; j++)
		{
			bw.Write(siruLv[j]);
		}
		bw.Write(nipStand);
		bw.Write(hohoAkaRate);
		bw.Write(tearsLv);
		bw.Write(disableShapeBustL);
		bw.Write(disableShapeBustR);
		bw.Write(disableShapeNipL);
		bw.Write(disableShapeNipR);
		bw.Write(hideEyesHighlight);
		return true;
	}

	protected override bool LoadSub(BinaryReader br, int statusVer)
	{
		Debug.Log("___LoadSub____");
		int num = br.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			clothesState_[i] = br.ReadByte();
		}
		num = br.ReadInt32();
		for (int j = 0; j < num; j++)
		{
			siruLv[j] = br.ReadByte();
		}
		nipStand = br.ReadSingle();
		hohoAkaRate = br.ReadSingle();
		tearsLv = br.ReadByte();
		disableShapeBustL = br.ReadBoolean();
		if (3 <= statusVer)
		{
			disableShapeBustR = br.ReadBoolean();
			disableShapeNipL = br.ReadBoolean();
			disableShapeNipR = br.ReadBoolean();
		}
		hideEyesHighlight = br.ReadBoolean();
		return true;
	}
}
