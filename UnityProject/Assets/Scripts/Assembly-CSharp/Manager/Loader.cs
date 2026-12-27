using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Manager
{
	public class Loader : Singleton<Loader>
	{
		public class AssetBundleRef
		{
			public AssetBundle assetBundle;

			public string url;

			public AssetBundleRef(string url)
			{
				this.url = url;
			}
		}

		private const string DATA_PATH = "/../abdata/";

		public readonly string LocalPath = "file://";

		public readonly string NetWorkPath = "http://";

		public List<AssetBundleRequest> requestList = new List<AssetBundleRequest>();

		private Dictionary<string, float> loadingTask = new Dictionary<string, float>();

		private Dictionary<string, AssetBundleRef> assetBundleRefs = new Dictionary<string, AssetBundleRef>();

		public static string AssetPath
		{
			get
			{
				return Application.dataPath + "/../abdata/";
			}
		}

		public Dictionary<string, float> LoadingTask
		{
			get
			{
				return loadingTask;
			}
		}

		public Dictionary<string, AssetBundleRef> AssetBundleRefs
		{
			get
			{
				return assetBundleRefs;
			}
		}

		public List<string> GetDirectoryFiles(string localPath)
		{
			List<string> list = new List<string>();
			string path = AssetPath + localPath;
			if (Directory.Exists(path))
			{
				list.AddRange(Directory.GetFiles(path, "*.unity3d"));
			}
			return list;
		}

		protected new void Awake()
		{
			if (CheckInstance())
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public AssetBundle GetAssetBundle(string url)
		{
			AssetBundleRef value;
			if (assetBundleRefs.TryGetValue(url, out value))
			{
				return value.assetBundle;
			}
			return null;
		}

		public void DownloadAssetBundle(string url, int version)
		{
			if (assetBundleRefs.ContainsKey(url))
			{
				return;
			}
			using (WWW wWW = WWW.LoadFromCacheOrDownload(url, version))
			{
				if (wWW.error != null)
				{
					throw new Exception("WWW Download Error:" + wWW.error);
				}
				AssetBundleRef assetBundleRef = new AssetBundleRef(url);
				assetBundleRef.assetBundle = wWW.assetBundle;
				if (!assetBundleRef.assetBundle)
				{
					Debug.LogError("AssetBundle None..." + url);
					return;
				}
				assetBundleRefs.Add(url, assetBundleRef);
				loadingTask.Add(url, 1f);
			}
		}

		public IEnumerator DownloadAssetBundle_Coroutine(string url, int version)
		{
			if (assetBundleRefs.ContainsKey(url))
			{
				yield break;
			}
			using (WWW www = WWW.LoadFromCacheOrDownload(url, version))
			{
				loadingTask.Add(url, 0f);
				while (!www.isDone)
				{
					loadingTask[url] = www.progress;
					yield return new WaitForSeconds(0f);
				}
				yield return www;
				if (www.error != null)
				{
					throw new Exception("WWW Download Error:" + www.error);
				}
				AssetBundleRef abRef = new AssetBundleRef(url)
				{
					assetBundle = www.assetBundle
				};
				assetBundleRefs.Add(url, abRef);
			}
		}

		public void Unload(string url, bool isClear)
		{
			AssetBundleRef value;
			if (assetBundleRefs.TryGetValue(url, out value))
			{
				value.assetBundle.Unload(isClear);
				value.assetBundle = null;
				assetBundleRefs.Remove(url);
				loadingTask.Remove(url);
			}
		}

		public void Load(string url)
		{
			Debug.Log("LoadLoadLoad");
			if (assetBundleRefs.ContainsKey(url))
			{
				return;
			}
			using (WWW wWW = new WWW(url))
			{
				if (wWW.error != null)
				{
					throw new Exception("WWW Download Error:" + wWW.error);
				}
				AssetBundleRef assetBundleRef = new AssetBundleRef(url);
				assetBundleRef.assetBundle = wWW.assetBundle;
				assetBundleRefs.Add(url, assetBundleRef);
				loadingTask.Add(url, 1f);
			}
		}

		public IEnumerator Load_Coroutine(string url)
		{
			if (assetBundleRefs.ContainsKey(url))
			{
				yield break;
			}
			using (WWW www = new WWW(url))
			{
				loadingTask.Add(url, 0f);
				while (!www.isDone)
				{
					loadingTask[url] = www.progress;
					yield return new WaitForSeconds(0f);
				}
				yield return www;
				if (www.error != null)
				{
					throw new Exception("WWW Download Error:" + www.error);
				}
				AssetBundleRef abRef = new AssetBundleRef(url)
				{
					assetBundle = www.assetBundle
				};
				assetBundleRefs.Add(url, abRef);
			}
		}

		public bool CreateFromFile(string url)
		{
			Debug.Log("CreateFromFile");
			if (assetBundleRefs.ContainsKey(url))
			{
				return true;
			}
			AssetBundle assetBundle = AssetBundle.LoadFromFile(url);
			if (!assetBundle)
			{
				return false;
			}
			AssetBundleRef assetBundleRef = new AssetBundleRef(url);
			assetBundleRef.assetBundle = assetBundle;
			assetBundleRefs.Add(url, assetBundleRef);
			loadingTask.Add(url, 1f);
			return true;
		}

		public bool CreateFromFileReload(string url)
		{
			Debug.Log("CreateFromFile");
			if (assetBundleRefs.ContainsKey(url))
			{
				Unload(url, true);
			}
			return CreateFromFile(url);
		}

		public void ReleaseMemmory(bool isClear)
		{
			foreach (AssetBundleRef value in assetBundleRefs.Values)
			{
				value.assetBundle.Unload(isClear);
				value.assetBundle = null;
			}
			assetBundleRefs.Clear();
			loadingTask.Clear();
			Resources.UnloadUnusedAssets();
			GC.Collect();
		}

		public IEnumerator LoadAsync_AssetBundle(string url, string objName, Type type)
		{
			AssetBundleRef abRef;
			if (assetBundleRefs.TryGetValue(url, out abRef))
			{
				AssetBundleRequest request = abRef.assetBundle.LoadAssetAsync(objName, type);
				requestList.Add(request);
				while (!request.isDone)
				{
					yield return new WaitForSeconds(0f);
				}
				yield return request;
			}
		}
	}
}
