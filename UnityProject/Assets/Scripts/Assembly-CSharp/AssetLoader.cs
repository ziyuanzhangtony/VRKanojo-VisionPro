using System.Collections;
using UnityEngine;

public class AssetLoader : BaseLoader
{
	public string assetBundleName;

	public string assetName;

	public bool isAsync = true;

	public bool isBundleUnload = true;

	public bool isUnloadForce = true;

	public string manifestFileName = "abdata";

	public bool preLoad;

	public bool goPlay;

	[SerializeField]
	protected bool isLoad = true;

	[SerializeField]
	protected bool isClone;

	[SerializeField]
	protected bool isCloneRename;

	public Object loadObject { get; protected set; }

	protected virtual IEnumerator Start()
	{
		loadObject = null;
		if (!isLoad)
		{
			yield break;
		}
		if (isAsync)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName, assetName, (Object o) =>
			{
				loadObject = o;
			}, isClone, isCloneRename, manifestFileName));
		}
		else
		{
			loadObject = Load<Object>(assetBundleName, assetName, isClone, isCloneRename, manifestFileName);
		}
	}

	protected virtual void OnDestroy()
	{
		if (isBundleUnload && Singleton<AssetBundleManager>.IsInstance())
		{
			AssetBundleManager.UnloadAssetBundle(assetBundleName, isUnloadForce, manifestFileName);
		}
	}
}
