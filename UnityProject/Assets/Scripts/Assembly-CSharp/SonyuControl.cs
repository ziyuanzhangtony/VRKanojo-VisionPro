using UnityEngine;

public class SonyuControl : AnimeBase
{
	public int motionNo;

	public int motionMax;

	private void Start()
	{
		motionMax = GetCFAnimeCount();
	}

	public int GetCFAnimeCount()
	{
		return _cf_AnimeController.Length;
	}

	public int GetCMAnimeCount()
	{
		return _cm_AnimeController.Length;
	}

	public RuntimeAnimatorController GetCFAnimeController()
	{
		return _cf_AnimeController[motionNo];
	}

	public RuntimeAnimatorController GetCMAnimeController()
	{
		return _cm_AnimeController[motionNo];
	}
}
