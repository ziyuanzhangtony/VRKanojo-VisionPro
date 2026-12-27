using Manager;
using UnityEngine;

public class SceneLoader : BaseLoader
{
	public string assetBundleName;

	public string levelName;

	public bool isLoad = true;

	public bool isAsync = true;

	public bool isFade = true;

	public bool isOverlap;

	public bool isLoadingImageDraw = true;

	public string manifestFileName = "abdata";

	protected virtual void Start()
	{
		Singleton<Scene>.Instance.LoadReserv(assetBundleName, levelName, isLoad, isAsync, isFade, isOverlap, isLoadingImageDraw, manifestFileName);
		Object.Destroy(base.gameObject);
	}
}
