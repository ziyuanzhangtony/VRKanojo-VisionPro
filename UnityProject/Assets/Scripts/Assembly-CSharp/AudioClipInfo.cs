using UnityEngine;

public class AudioClipInfo
{
	public AudioClip clip;

	public string assetName;

	public string resourceName;

	public string type;

	public string category;

	public bool main;

	public bool loop;

	public int cnt;

	public AudioClipInfo(string assetName, string resourceName, string type, string category, bool isMain, bool isLoop, int cnt)
	{
		this.assetName = assetName;
		this.resourceName = resourceName;
		this.type = type;
		this.category = category;
		main = isMain;
		loop = isLoop;
		this.cnt = cnt;
	}
}
