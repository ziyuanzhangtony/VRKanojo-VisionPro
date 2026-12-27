using UnityEngine;

public class TokusyuSoloControl : AnimeBase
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

	public RuntimeAnimatorController GetCFAnimeController()
	{
		return _cf_AnimeController[motionNo];
	}
}
