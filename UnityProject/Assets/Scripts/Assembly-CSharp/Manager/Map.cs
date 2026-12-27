using System;
using System.Collections.Generic;
using UnityEngine;

namespace Manager
{
	public sealed class Map : Singleton<Map>
	{
		[Serializable]
		public class MapInfo
		{
			public int id = -1;

			public string sceneName = string.Empty;

			public string name = string.Empty;

			public string assetPath = string.Empty;

			public string file = string.Empty;

			public string light = string.Empty;

			public string lightADV = string.Empty;

			public string assetPath_lightmap = string.Empty;

			public string lightmap = string.Empty;
		}

		public GameObject objMap;

		public string MapName = string.Empty;

		public Dictionary<string, Transform> mapTransInfo_ = new Dictionary<string, Transform>();

		public Dictionary<int, MapInfo> MapInfoDic { get; private set; }

		public int MapNo { get; set; }

		public HitCollision TouchHitCollision_ { get; private set; }

		public GameObject LoadMap(string asset_, string file_)
		{
			if (MapName.Equals(file_))
			{
				return null;
			}
			ReleaseMap();
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<GameObject>(asset_, file_, string.Empty);
			if (assetBundleLoadAssetOperation != null && !assetBundleLoadAssetOperation.IsEmpty())
			{
				objMap = UnityEngine.Object.Instantiate(assetBundleLoadAssetOperation.GetAsset<GameObject>());
				if (objMap == null)
				{
					Debug.LogWarning("無いよ");
				}
				objMap.transform.SetParent(null, false);
			}
			AssetBundleManager.UnloadAssetBundle(asset_);
			MapNo = 0;
			MapName = file_;
			if (null != objMap)
			{
				mapTransInfo_.Clear();
				Transform[] componentsInChildren = objMap.GetComponentsInChildren<Transform>();
				for (int i = 1; i < componentsInChildren.Length; i++)
				{
					mapTransInfo_[componentsInChildren[i].name] = componentsInChildren[i];
				}
			}
			Transform transform = objMap.transform.FindChild("Map_TouchCollisionCtr");
			if (null != transform)
			{
				TouchHitCollision_ = transform.GetComponent<HitCollision>();
			}
			return objMap;
		}

		public GameObject LoadMap(int _no, bool _isH = true)
		{
			if (MapNo == _no)
			{
				return objMap;
			}
			ReleaseMap();
			MapInfo value = null;
			if (MapInfoDic.TryGetValue(_no, out value))
			{
				if (value.lightmap != null)
				{
					LoadLightmapData(value.assetPath_lightmap, value.lightmap);
				}
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<GameObject>(value.assetPath, value.file, string.Empty);
				if (assetBundleLoadAssetOperation != null && !assetBundleLoadAssetOperation.IsEmpty())
				{
					objMap = UnityEngine.Object.Instantiate(assetBundleLoadAssetOperation.GetAsset<GameObject>());
					if (objMap == null)
					{
						Debug.LogWarning("無いよ");
					}
					objMap.transform.SetParent(Singleton<Scene>.Instance.commonSpace.transform, false);
				}
				AssetBundleManager.UnloadAssetBundle(value.assetPath);
				Transform transform = objMap.transform.FindChild("Map_TouchCollisionCtr");
				if (null != transform)
				{
					TouchHitCollision_ = transform.GetComponent<HitCollision>();
				}
			}
			MapNo = _no;
			return objMap;
		}

		public void ReleaseMap()
		{
			if ((bool)objMap)
			{
				UnityEngine.Object.DestroyImmediate(objMap);
			}
			objMap = null;
			MapNo = -1;
			MapName = string.Empty;
		}

		public void ReflectConfig(bool _isH = true)
		{
		}

		private void LoadLightmapData(string _asset, string _file, bool _close = true)
		{
			if (!_file.IsNullOrEmpty())
			{
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<LightMapDataObject>(_asset, _file, string.Empty);
				if (assetBundleLoadAssetOperation != null && !assetBundleLoadAssetOperation.IsEmpty())
				{
					assetBundleLoadAssetOperation.GetAsset<LightMapDataObject>().Change();
				}
				if (_close)
				{
					AssetBundleManager.UnloadAssetBundle(_asset);
				}
			}
		}

		protected override void Awake()
		{
			if (CheckInstance())
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				vLoadMapList();
				MapNo = -1;
			}
		}

		private void vLoadMapList()
		{
			if (MapInfoDic != null)
			{
				return;
			}
			MapInfoDic = new Dictionary<int, MapInfo>();
			string text = "list/vk/00.unity3d";
			string text2 = "MapListInfo";
			if (!AssetBundleCheck.IsFile(text, text2))
			{
				string message = "読み込みエラー\r\nassetBundleName：" + text + "\tassetName：" + text2;
				Debug.LogError(message);
				return;
			}
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAsset(text, text2, typeof(TextAsset));
			if (assetBundleLoadAssetOperation == null)
			{
				string message2 = "読み込みエラー\r\nassetName：" + text2;
				Debug.LogError(message2);
				return;
			}
			TextAsset asset = assetBundleLoadAssetOperation.GetAsset<TextAsset>();
			if (null == asset)
			{
				Debug.LogError("ありえない");
				return;
			}
			string[,] data;
			GlobalMethod.GetListString(asset.text, out data);
			int num = data.Length / 9;
			for (int i = 1; i < num; i++)
			{
				int num2 = int.Parse(data[i, 0]);
				MapInfoDic[num2] = new MapInfo();
				MapInfoDic[num2].id = num2;
				MapInfoDic[num2].sceneName = data[i, 1];
				MapInfoDic[num2].name = data[i, 2];
				MapInfoDic[num2].assetPath = data[i, 3];
				MapInfoDic[num2].file = data[i, 4];
				MapInfoDic[num2].light = data[i, 5];
				MapInfoDic[num2].lightADV = data[i, 6];
				MapInfoDic[num2].assetPath_lightmap = data[i, 7];
				MapInfoDic[num2].lightmap = data[i, 8];
			}
			AssetBundleManager.UnloadAssetBundle(text);
		}
	}
}
