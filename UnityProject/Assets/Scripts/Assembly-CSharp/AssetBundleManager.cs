using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AssetBundleManager : Singleton<AssetBundleManager>
{
	public class BundlePack
	{
		private string[] m_Variants = new string[0];

		private AssetBundleManifest m_AssetBundleManifest;

		private Dictionary<string, LoadedAssetBundle> m_LoadedAssetBundles = new Dictionary<string, LoadedAssetBundle>();

		private Dictionary<string, AssetBundleCreate> m_CreateAssetBundles = new Dictionary<string, AssetBundleCreate>();

		private Dictionary<string, string> m_DownloadingErrors = new Dictionary<string, string>();

		private List<AssetBundleLoadOperation> m_InProgressOperations = new List<AssetBundleLoadOperation>();

		private List<LoadedAssetBundleDependencies> m_Dependencies = new List<LoadedAssetBundleDependencies>();

		public string[] Variants
		{
			get
			{
				return m_Variants;
			}
			set
			{
				m_Variants = value;
			}
		}

		public AssetBundleManifest AssetBundleManifest
		{
			get
			{
				return m_AssetBundleManifest;
			}
			set
			{
				m_AssetBundleManifest = value;
			}
		}

		public Dictionary<string, LoadedAssetBundle> LoadedAssetBundles
		{
			get
			{
				return m_LoadedAssetBundles;
			}
			set
			{
				m_LoadedAssetBundles = value;
			}
		}

		public Dictionary<string, AssetBundleCreate> CreateAssetBundles
		{
			get
			{
				return m_CreateAssetBundles;
			}
			set
			{
				m_CreateAssetBundles = value;
			}
		}

		public Dictionary<string, string> DownloadingErrors
		{
			get
			{
				return m_DownloadingErrors;
			}
			set
			{
				m_DownloadingErrors = value;
			}
		}

		public List<AssetBundleLoadOperation> InProgressOperations
		{
			get
			{
				return m_InProgressOperations;
			}
			set
			{
				m_InProgressOperations = value;
			}
		}

		public List<LoadedAssetBundleDependencies> Dependencies
		{
			get
			{
				return m_Dependencies;
			}
			set
			{
				m_Dependencies = value;
			}
		}
	}

	private static string MainManifestAssetBundleName;

	private static BundlePack MainBundle = null;

	private static Dictionary<string, BundlePack> m_ManifestBundlePack = new Dictionary<string, BundlePack>();

	private static string m_BaseDownloadingURL = string.Empty;

	private static bool isInitialized = false;

	public static string BaseDownloadingURL
	{
		get
		{
			return m_BaseDownloadingURL;
		}
	}

	public static string[] Variants
	{
		get
		{
			return MainBundle.Variants;
		}
		set
		{
			MainBundle.Variants = value;
		}
	}

	public static Dictionary<string, BundlePack> ManifestBundlePack
	{
		get
		{
			return m_ManifestBundlePack;
		}
	}

	public static float Progress
	{
		get
		{
			int num = MainBundle.LoadedAssetBundles.Count;
			float num2 = num;
			foreach (AssetBundleCreate value in MainBundle.CreateAssetBundles.Values)
			{
				num++;
				num2 += value.m_CreateRequest.progress;
			}
			return (num != 0) ? (num2 / (float)num) : 1f;
		}
	}

	public static void ManifestAdd(string manifestAssetBundleName)
	{
		BundlePack bundlePack = new BundlePack();
		m_ManifestBundlePack.Add(manifestAssetBundleName, bundlePack);
		LoadedAssetBundle loadedAssetBundle = LoadAssetBundle(manifestAssetBundleName, false, manifestAssetBundleName);
		AssetBundleLoadAssetOperationSimulation assetBundleLoadAssetOperationSimulation = new AssetBundleLoadAssetOperationSimulation(loadedAssetBundle.m_AssetBundle.LoadAsset("AssetBundleManifest", typeof(AssetBundleManifest)));
		bundlePack.AssetBundleManifest = assetBundleLoadAssetOperationSimulation.GetAsset<AssetBundleManifest>();
	}

	public static LoadedAssetBundle GetLoadedAssetBundle(string assetBundleName, out string error, string manifestAssetBundleName = null)
	{
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName ?? MainManifestAssetBundleName];
		if (bundlePack.DownloadingErrors.TryGetValue(assetBundleName, out error))
		{
			return null;
		}
		LoadedAssetBundle value = null;
		bundlePack.LoadedAssetBundles.TryGetValue(assetBundleName, out value);
		if (value == null)
		{
			return null;
		}
		if (assetBundleName.Equals("animator/female/release/00.unity3d"))
		{
			Debug.Log("GetLoadedAssetBundle/" + assetBundleName);
		}
		LoadedAssetBundleDependencies loadedAssetBundleDependencies = bundlePack.Dependencies.FirstOrDefault((LoadedAssetBundleDependencies p) => p.m_Key == assetBundleName);
		if (loadedAssetBundleDependencies == null)
		{
			return value;
		}
		string[] bundleNames = loadedAssetBundleDependencies.m_BundleNames;
		foreach (string key in bundleNames)
		{
			if (bundlePack.DownloadingErrors.TryGetValue(assetBundleName, out error))
			{
				return value;
			}
			LoadedAssetBundle value2;
			bundlePack.LoadedAssetBundles.TryGetValue(key, out value2);
			if (value2 == null)
			{
				return null;
			}
		}
		return value;
	}

	public static AssetBundleLoadOperation Initialize(string manifestAssetBundleName, string basePath)
	{
		if (isInitialized)
		{
			return null;
		}
		m_BaseDownloadingURL = basePath;
		MainBundle = new BundlePack();
		MainManifestAssetBundleName = manifestAssetBundleName;
		m_ManifestBundlePack.Add(manifestAssetBundleName, MainBundle);
		string[] array = InitManifestAssetBundle.LoadManifestFiles();
		foreach (string manifestAssetBundleName2 in array)
		{
			ManifestAdd(manifestAssetBundleName2);
		}
		isInitialized = true;
		GameObject gameObject = new GameObject("AssetBundleManager", typeof(AssetBundleManager));
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		AssetBundleLoadAssetOperationSimulation assetBundleLoadAssetOperationSimulation = null;
		assetBundleLoadAssetOperationSimulation = LoadMainManifest(manifestAssetBundleName);
		InitAddComponent.AddComponents(gameObject);
		return assetBundleLoadAssetOperationSimulation;
	}

	private static AssetBundleLoadAssetOperationSimulation LoadMainManifest(string manifestAssetBundleName)
	{
		LoadedAssetBundle loadedAssetBundle = LoadAssetBundle(manifestAssetBundleName, false, manifestAssetBundleName);
		AssetBundleLoadAssetOperationSimulation assetBundleLoadAssetOperationSimulation = new AssetBundleLoadAssetOperationSimulation(loadedAssetBundle.m_AssetBundle.LoadAsset("AssetBundleManifest", typeof(AssetBundleManifest)));
		MainBundle.AssetBundleManifest = assetBundleLoadAssetOperationSimulation.GetAsset<AssetBundleManifest>();
		return assetBundleLoadAssetOperationSimulation;
	}

	protected static LoadedAssetBundle LoadAssetBundle(string assetBundleName, bool isAsync, string manifestAssetBundleName = null)
	{
		LoadedAssetBundle loadedAssetBundle = null;
		if (assetBundleName.Equals("animator/female/release/00.unity3d"))
		{
			Debug.Log("LoadAssetBundle/" + assetBundleName);
		}
		bool flag = assetBundleName == manifestAssetBundleName;
		if (!flag)
		{
			assetBundleName = RemapVariantName(assetBundleName, manifestAssetBundleName);
		}
		if (!LoadAssetBundleInternal(assetBundleName, isAsync, manifestAssetBundleName) && !flag)
		{
			LoadDependencies(assetBundleName, isAsync, manifestAssetBundleName);
		}
		string error;
		return GetLoadedAssetBundle(assetBundleName, out error, manifestAssetBundleName);
	}

	protected static string RemapVariantName(string assetBundleName, string manifestAssetBundleName = null)
	{
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName ?? MainManifestAssetBundleName];
		string[] allAssetBundlesWithVariant = bundlePack.AssetBundleManifest.GetAllAssetBundlesWithVariant();
		if (Array.IndexOf(allAssetBundlesWithVariant, assetBundleName) < 0)
		{
			return assetBundleName;
		}
		string[] array = assetBundleName.Split('.');
		int num = int.MaxValue;
		int num2 = -1;
		for (int i = 0; i < allAssetBundlesWithVariant.Length; i++)
		{
			string[] array2 = allAssetBundlesWithVariant[i].Split('.');
			if (!(array2[0] != array[0]))
			{
				int num3 = Array.IndexOf(bundlePack.Variants, array2[1]);
				if (num3 != -1 && num3 < num)
				{
					num = num3;
					num2 = i;
				}
			}
		}
		if (num2 != -1)
		{
			return allAssetBundlesWithVariant[num2];
		}
		return assetBundleName;
	}

	protected static bool LoadAssetBundleInternal(string assetBundleName, bool isAsync, string manifestAssetBundleName = null)
	{
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName ?? MainManifestAssetBundleName];
		LoadedAssetBundle value = null;
		bundlePack.LoadedAssetBundles.TryGetValue(assetBundleName, out value);
		if (value != null)
		{
			value.m_ReferencedCount++;
			return true;
		}
		AssetBundleCreate value2 = null;
		bundlePack.CreateAssetBundles.TryGetValue(assetBundleName, out value2);
		if (value2 != null)
		{
			value2.m_ReferencedCount++;
			return true;
		}
		string path = BaseDownloadingURL + assetBundleName;
		if (!isAsync)
		{
			bundlePack.LoadedAssetBundles.Add(assetBundleName, new LoadedAssetBundle(AssetBundle.LoadFromFile(path)));
		}
		else
		{
			bundlePack.CreateAssetBundles.Add(assetBundleName, new AssetBundleCreate(AssetBundle.LoadFromFileAsync(path)));
		}
		return false;
	}

	protected static void LoadDependencies(string assetBundleName, bool isAsync, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		if (object.ReferenceEquals(bundlePack.AssetBundleManifest, null))
		{
			Debug.LogError("Please initialize AssetBundleManifest by calling AssetBundleManager.Initialize()");
			return;
		}
		string[] allDependencies = bundlePack.AssetBundleManifest.GetAllDependencies(assetBundleName);
		if (allDependencies.Length != 0)
		{
			for (int i = 0; i < allDependencies.Length; i++)
			{
				allDependencies[i] = RemapVariantName(allDependencies[i], manifestAssetBundleName);
			}
			LoadedAssetBundleDependencies loadedAssetBundleDependencies = bundlePack.Dependencies.FirstOrDefault((LoadedAssetBundleDependencies p) => p.m_Key == assetBundleName);
			if (loadedAssetBundleDependencies != null)
			{
				loadedAssetBundleDependencies.m_ReferencedCount++;
			}
			else
			{
				bundlePack.Dependencies.Add(new LoadedAssetBundleDependencies(assetBundleName, allDependencies));
			}
			for (int num = 0; num < allDependencies.Length; num++)
			{
				LoadAssetBundleInternal(allDependencies[num], isAsync, manifestAssetBundleName);
			}
		}
	}

	public static void UnloadAssetBundle(string assetBundleName, bool isUnloadForce = true, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		bool flag = UnloadBundle(assetBundleName, isUnloadForce, manifestAssetBundleName);
		LoadedAssetBundleDependencies loadedAssetBundleDependencies = bundlePack.Dependencies.FirstOrDefault((LoadedAssetBundleDependencies p) => p.m_Key == assetBundleName);
		if (loadedAssetBundleDependencies != null)
		{
			string[] bundleNames = loadedAssetBundleDependencies.m_BundleNames;
			foreach (string assetBundleName2 in bundleNames)
			{
				UnloadBundle(assetBundleName2, false);
			}
			if (flag && --loadedAssetBundleDependencies.m_ReferencedCount == 0)
			{
				bundlePack.Dependencies.Remove(loadedAssetBundleDependencies);
			}
		}
	}

	public static bool UnloadBundle(string assetBundleName, bool isUnloadForce, string manifestAssetBundleName = null)
	{
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName ?? MainManifestAssetBundleName];
		string value;
		if (bundlePack.DownloadingErrors.TryGetValue(assetBundleName, out value))
		{
			return false;
		}
		LoadedAssetBundle value2 = null;
		bundlePack.LoadedAssetBundles.TryGetValue(assetBundleName, out value2);
		if (value2 == null)
		{
			return false;
		}
		if (--value2.m_ReferencedCount == 0 || isUnloadForce)
		{
			if ((bool)value2.m_AssetBundle)
			{
				value2.m_AssetBundle.Unload(false);
			}
			bundlePack.LoadedAssetBundles.Remove(assetBundleName);
			return true;
		}
		return false;
	}

	private void Update()
	{
		List<string> list = new List<string>();
		foreach (BundlePack value in m_ManifestBundlePack.Values)
		{
			foreach (KeyValuePair<string, AssetBundleCreate> createAssetBundle in value.CreateAssetBundles)
			{
				AssetBundleCreateRequest createRequest = createAssetBundle.Value.m_CreateRequest;
				if (createRequest.isDone)
				{
					LoadedAssetBundle loadedAssetBundle = new LoadedAssetBundle(createRequest.assetBundle);
					loadedAssetBundle.m_ReferencedCount = createAssetBundle.Value.m_ReferencedCount;
					value.LoadedAssetBundles.Add(createAssetBundle.Key, loadedAssetBundle);
					list.Add(createAssetBundle.Key);
				}
			}
			foreach (string item in list)
			{
				value.CreateAssetBundles.Remove(item);
			}
			int num = 0;
			while (num < value.InProgressOperations.Count)
			{
				if (!value.InProgressOperations[num].Update())
				{
					value.InProgressOperations.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}
	}

	public static AssetBundleLoadAssetOperation LoadAsset(string assetBundleName, string assetName, Type type, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = null;
		if (assetBundleName.Equals("animator/female/release/00.unity3d"))
		{
			Debug.Log("AssetBundleLoadAssetOperation/" + assetBundleName);
		}
		if (assetBundleLoadAssetOperation == null)
		{
			LoadAssetBundle(assetBundleName, false, manifestAssetBundleName);
			assetBundleLoadAssetOperation = new AssetBundleLoadAssetOperationSimulation(bundlePack.LoadedAssetBundles[assetBundleName].m_AssetBundle.LoadAsset(assetName, type));
		}
		return assetBundleLoadAssetOperation;
	}

	public static AssetBundleLoadAssetOperation LoadAssetAsync(string assetBundleName, string assetName, Type type, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = null;
		if (assetBundleLoadAssetOperation == null)
		{
			LoadAssetBundle(assetBundleName, true, manifestAssetBundleName);
			assetBundleLoadAssetOperation = new AssetBundleLoadAssetOperationFull(assetBundleName, assetName, type, manifestAssetBundleName);
			bundlePack.InProgressOperations.Add(assetBundleLoadAssetOperation);
		}
		return assetBundleLoadAssetOperation;
	}

	public static AssetBundleLoadAssetOperation LoadAllAsset(string assetBundleName, Type type, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = null;
		if (assetBundleLoadAssetOperation == null)
		{
			LoadAssetBundle(assetBundleName, false, manifestAssetBundleName);
			assetBundleLoadAssetOperation = new AssetBundleLoadAssetOperationSimulation(bundlePack.LoadedAssetBundles[assetBundleName].m_AssetBundle.LoadAllAssets(type));
		}
		return assetBundleLoadAssetOperation;
	}

	public static AssetBundleLoadAssetOperation LoadAllAssetAsync(string assetBundleName, Type type, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = null;
		if (assetBundleLoadAssetOperation == null)
		{
			LoadAssetBundle(assetBundleName, true, manifestAssetBundleName);
			assetBundleLoadAssetOperation = new AssetBundleLoadAssetOperationFull(assetBundleName, null, type, manifestAssetBundleName);
			bundlePack.InProgressOperations.Add(assetBundleLoadAssetOperation);
		}
		return assetBundleLoadAssetOperation;
	}

	public static AssetBundleLoadOperation LoadLevel(string assetBundleName, string levelName, bool isAdditive, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		AssetBundleLoadOperation assetBundleLoadOperation = null;
		if (assetBundleLoadOperation == null)
		{
			LoadAssetBundle(assetBundleName, false, manifestAssetBundleName);
			SceneManager.LoadScene(levelName, isAdditive ? LoadSceneMode.Additive : LoadSceneMode.Single);
			assetBundleLoadOperation = new AssetBundleLoadLevelSimulationOperation();
		}
		return assetBundleLoadOperation;
	}

	public static AssetBundleLoadOperation LoadLevelAsync(string assetBundleName, string levelName, bool isAdditive, string manifestAssetBundleName = null)
	{
		manifestAssetBundleName = manifestAssetBundleName ?? MainManifestAssetBundleName;
		BundlePack bundlePack = m_ManifestBundlePack[manifestAssetBundleName];
		AssetBundleLoadOperation assetBundleLoadOperation = null;
		if (assetBundleLoadOperation == null)
		{
			LoadAssetBundle(assetBundleName, true, manifestAssetBundleName);
			assetBundleLoadOperation = new AssetBundleLoadLevelOperation(assetBundleName, levelName, isAdditive, manifestAssetBundleName);
			bundlePack.InProgressOperations.Add(assetBundleLoadOperation);
		}
		return assetBundleLoadOperation;
	}
}
