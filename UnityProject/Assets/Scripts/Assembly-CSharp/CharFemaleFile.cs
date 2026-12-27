public class CharFemaleFile : CharFile
{
	public CharFileInfoCustomFemale femaleCustomInfo { get; private set; }

	public CharFileInfoClothesFemale femaleClothesInfo { get; private set; }

	public CharFileInfoStatusFemale femaleStatusInfo { get; private set; }

	public CharFemaleFile()
		: base("【VRkanojoCharaFemale】", "chara/female/")
	{
		femaleCustomInfo = new CharFileInfoCustomFemale();
		femaleClothesInfo = new CharFileInfoClothesFemale();
		femaleStatusInfo = new CharFileInfoStatusFemale();
	}
}
