public class CaressVoiceData
{
	public int ID;

	public CaressVoice.TYPE type;

	public int terms;

	public string assetbundle;

	public string file;

	public string expression;

	public bool lipSync;

	public CaressVoiceData(int ID, string typeStr, string termsStr, string assetbundle, string file, string expression, string lipSyncStr)
	{
		this.ID = ID;
		type = CaressVoice.CheckTYPE(typeStr);
		terms = CaressVoice.CheckTERMS(termsStr);
		this.assetbundle = assetbundle;
		this.file = file;
		this.expression = expression;
		lipSync = lipSyncStr != "0";
	}
}
