public class PersonalityIdInfo
{
	private const int min = 18;

	public int Id;

	public string Name = string.Empty;

	public int type;

	public float voiceCorrect;

	public string assetBundleName = string.Empty;

	public string samplVoice01 = string.Empty;

	public string samplVoice02 = string.Empty;

	public string randomVoice = string.Empty;

	public int s1EyesPtn;

	public int s1MouthPtn;

	public bool s1EyesHiLight = true;

	public int s2EyesPtn;

	public int s2MouthPtn;

	public bool s2EyesHiLight = true;

	public int randEyesPtn;

	public int randMouthPtn;

	public bool randEyesHiLight = true;

	public int[] randAnmPtn = new int[3];

	public void Set(string[] data)
	{
		int num = data.Length;
		if (num >= 18)
		{
			Id = int.Parse(data[0]);
			Name = data[1];
			type = int.Parse(data[2]);
			voiceCorrect = float.Parse(data[3]);
			assetBundleName = data[4];
			samplVoice01 = data[5];
			samplVoice02 = data[6];
			randomVoice = data[7];
			s1EyesPtn = int.Parse(data[8]);
			s1MouthPtn = int.Parse(data[9]);
			s1EyesHiLight = !("0" == data[10]);
			s2EyesPtn = int.Parse(data[11]);
			s2MouthPtn = int.Parse(data[12]);
			s2EyesHiLight = !("0" == data[13]);
			randEyesPtn = int.Parse(data[14]);
			randMouthPtn = int.Parse(data[15]);
			randEyesHiLight = !("0" == data[16]);
			string[] array = data[17].Split('/');
			for (int i = 0; i < randAnmPtn.Length; i++)
			{
				randAnmPtn[i] = int.Parse(array[i]);
			}
		}
	}

	public PersonalityIdInfo Clone()
	{
		return (PersonalityIdInfo)MemberwiseClone();
	}
}
