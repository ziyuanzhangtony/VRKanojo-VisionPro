public class KissVoiceData
{
	public int ID;

	public KissVoice.TYPE type;

	public int terms;

	public string assetbundle;

	public string file;

	public string expression;

	public bool lipSync;

	public KissVoiceData(int ID, string typeStr, string termsStr, string assetbundle, string file, string expression, string lipSyncStr)
	{
		this.ID = ID;
		type = KissVoice.CheckTYPE(typeStr);
		terms = KissVoice.CheckTERMS(termsStr);
		this.assetbundle = assetbundle;
		this.file = file;
		this.expression = expression;
		lipSync = lipSyncStr != "0";
	}
}
