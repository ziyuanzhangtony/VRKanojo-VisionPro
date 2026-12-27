using System;
using System.IO;

[Serializable]
public class CharFileInfoClothesFemale : CharFileInfoClothes
{
	public bool swimType;

	public bool hideSwimOptTop;

	public bool hideSwimOptBot;

	public CharFileInfoClothesFemale()
		: base("【VRkanojoClothesFemale】", "coordinate/female/", Enum.GetNames(typeof(CharDefine.ClothesKindFemale)).Length)
	{
		MemberInitialize();
	}

	private new void MemberInitialize()
	{
		base.MemberInitialize();
		clothesTypeSex = 1;
		int[] array = new int[11]
		{
			101, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0
		};
		for (int i = 0; i < clothesKindNum; i++)
		{
			clothesId[i] = array[i];
		}
		swimType = false;
		hideSwimOptTop = false;
		hideSwimOptBot = false;
	}

	public override bool Copy(CharFileInfoClothes srcData)
	{
		CharFileInfoClothesFemale charFileInfoClothesFemale = srcData as CharFileInfoClothesFemale;
		if (charFileInfoClothesFemale == null)
		{
			Debug.LogWarning("女の服装情報に男の服装情報を入れようとしてる？");
			return false;
		}
		for (int i = 0; i < clothesKindNum; i++)
		{
			clothesId[i] = charFileInfoClothesFemale.clothesId[i];
		}
		for (int j = 0; j < 12; j++)
		{
			base.accessory[j].Copy(srcData.accessory[j]);
		}
		swimType = charFileInfoClothesFemale.swimType;
		hideSwimOptTop = charFileInfoClothesFemale.hideSwimOptTop;
		hideSwimOptBot = charFileInfoClothesFemale.hideSwimOptBot;
		return true;
	}

	protected override bool SaveSub(BinaryWriter bw)
	{
		bw.Write(swimType);
		bw.Write(hideSwimOptTop);
		bw.Write(hideSwimOptBot);
		return true;
	}

	protected override bool LoadSub(BinaryReader br, int clothesVer, int colorVer)
	{
		swimType = br.ReadBoolean();
		hideSwimOptTop = br.ReadBoolean();
		hideSwimOptBot = br.ReadBoolean();
		return true;
	}
}
