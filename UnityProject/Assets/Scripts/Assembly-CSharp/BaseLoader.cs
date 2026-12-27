using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public class BaseLoader : MonoBehaviour
{
	public const string BASE_BUNDLE_FOLDER = "abdata";

	public const string LocalPath = "file://";

	public const string NetWorkPath = "http://";

	[SerializeField]
	protected bool isErase;

	private static string DATA_PATH = "/../abdata" + '/';

	protected virtual void Awake()
	{
		Initialize();
		if (isErase)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	protected void Initialize()
	{
		if (!Singleton<AssetBundleManager>.IsInstance())
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Application.streamingAssetsPath);
			stringBuilder.Append("/abdata/");
			AssetBundleManager.Initialize("abdata", stringBuilder.ToString());
		}
	}

	public string GetRelativePath()
	{
		if (Application.isEditor)
		{
			return "file://" + Environment.CurrentDirectory.Replace("\\", "/");
		}
		if (false)
		{
			return Path.GetDirectoryName(Application.absoluteURL).Replace("\\", "/") + "/StreamingAssets";
		}
		if (Application.isMobilePlatform || Application.isConsolePlatform)
		{
			return Application.streamingAssetsPath;
		}
		return "file://" + Application.streamingAssetsPath;
	}

	private static string GetPlatformFolderForAssetBundles(RuntimePlatform platform)
	{
		switch (platform)
		{
		case RuntimePlatform.Android:
			return "Android";
		case RuntimePlatform.IPhonePlayer:
			return "iOS";
		case RuntimePlatform.WindowsPlayer:
			return "Windows";
		case RuntimePlatform.OSXPlayer:
			return "OSX";
		default:
			return null;
		}
	}

	protected T Load<T>(string assetBundleName, string assetName, bool isClone = false, bool isCloneRename = false, string manifestAssetBundleName = null) where T : UnityEngine.Object
	{
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAsset(assetBundleName, assetName, typeof(T), manifestAssetBundleName);
		T val = assetBundleLoadAssetOperation.GetAsset<T>();
		if (isClone)
		{
			T val2 = UnityEngine.Object.Instantiate(val);
			if (isCloneRename)
			{
				val2.name = val.name;
			}
			val = val2;
		}
		return val;
	}

	protected IEnumerator Load_Coroutine<T>(string assetBundleName, string assetName, Action<T> act = null, bool isClone = false, bool isCloneRename = false, string manifestAssetBundleName = null) where T : UnityEngine.Object
	{
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync(assetBundleName, assetName, typeof(T), manifestAssetBundleName);
		if (request == null)
		{
			yield break;
		}
		yield return StartCoroutine(request);
		T asset = request.GetAsset<T>();
		if (asset != null)
		{
		}
		if (isClone)
		{
			T clone = UnityEngine.Object.Instantiate(asset);
			if (isCloneRename)
			{
				clone.name = asset.name;
			}
			asset = clone;
		}
		if (!act.IsNullOrEmpty())
		{
			act(asset);
		}
	}

	protected T[] LoadAll<T>(string assetBundleName, bool isClone = false, bool isCloneRename = false, string manifestAssetBundleName = null) where T : UnityEngine.Object
	{
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset(assetBundleName, typeof(T), manifestAssetBundleName);
		T[] allAssets = assetBundleLoadAssetOperation.GetAllAssets<T>();
		if (allAssets != null)
		{
			Debug.Log(assetBundleName + " is loaded successfully at frame " + Time.frameCount);
		}
		else
		{
			Debug.LogError(assetBundleName + " isn't loaded successfully");
		}
		if (isClone)
		{
			for (int i = 0; i < allAssets.Length; i++)
			{
				T val = UnityEngine.Object.Instantiate(allAssets[i]);
				if (isCloneRename)
				{
					val.name = allAssets[i].name;
				}
				allAssets[i] = val;
			}
		}
		return allAssets;
	}

	protected IEnumerator LoadAll_Coroutine<T>(string assetBundleName, Action<T[]> act = null, bool isClone = false, bool isCloneRename = false, string manifestAssetBundleName = null) where T : UnityEngine.Object
	{
		Debug.Log("Start to load all" + assetBundleName + " at frame " + Time.frameCount);
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAllAssetAsync(assetBundleName, typeof(T), manifestAssetBundleName);
		if (request == null)
		{
			yield break;
		}
		yield return StartCoroutine(request);
		T[] asset = request.GetAllAssets<T>();
		if (asset != null)
		{
			Debug.Log(assetBundleName + " is loaded successfully at frame " + Time.frameCount);
		}
		else
		{
			Debug.LogError(assetBundleName + " isn't loaded successfully");
		}
		if (isClone)
		{
			for (int i = 0; i < asset.Length; i++)
			{
				T clone = UnityEngine.Object.Instantiate(asset[i]);
				if (isCloneRename)
				{
					clone.name = asset[i].name;
				}
				asset[i] = clone;
			}
		}
		if (!act.IsNullOrEmpty())
		{
			act(asset);
		}
	}

	protected void LoadLevel(string assetBundleName, string levelName, bool isAdditive, string manifestAssetBundleName = null)
	{
		AssetBundleManager.LoadLevel(assetBundleName, levelName, isAdditive, manifestAssetBundleName);
		Debug.Log("Finish loading scene " + levelName + " at frame " + Time.frameCount);
	}

	protected IEnumerator LoadLevel_Coroutine(string assetBundleName, string levelName, bool isAdditive, string manifestAssetBundleName = null)
	{
		Debug.Log("Start to load scene " + levelName + " at frame " + Time.frameCount);
		AssetBundleLoadOperation request = AssetBundleManager.LoadLevelAsync(assetBundleName, levelName, isAdditive, manifestAssetBundleName);
		if (request != null)
		{
			yield return StartCoroutine(request);
			Debug.Log("Finish loading scene " + levelName + " at frame " + Time.frameCount);
		}
	}

	protected virtual void Update()
	{
	}
}
