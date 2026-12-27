public class CharMaleFile : CharFile
{
	public CharFileInfoCustomMale maleCustomInfo { get; private set; }

	public CharFileInfoClothesMale maleClothesInfo { get; private set; }

	public CharFileInfoStatusMale maleStatusInfo { get; private set; }

	public CharMaleFile()
		: base("【VRkanojoCharaMale】", "chara/male/")
	{
		maleCustomInfo = new CharFileInfoCustomMale();
		maleClothesInfo = new CharFileInfoClothesMale();
		maleStatusInfo = new CharFileInfoStatusMale();
	}
}
