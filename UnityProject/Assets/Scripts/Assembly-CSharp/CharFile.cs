public abstract class CharFile
{
	public const int CharaFileVersion = 1;

	public readonly string CharaFileMark = string.Empty;

	public readonly string CharaFileDirectory = string.Empty;

	public byte[] charaFilePNG;

	public string charaFileName = string.Empty;

	public int charaLoadFileVersion;

	public string blockFileName = string.Empty;

	public CharFileInfoStatus statusInfo { get; protected set; }

	public CharFile(string fileMarkName, string fileDirectory)
	{
		CharaFileMark = fileMarkName;
		CharaFileDirectory = fileDirectory;
		statusInfo = null;
	}
}
