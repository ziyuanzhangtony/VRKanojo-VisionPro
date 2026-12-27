using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VRKanojo;
using VRKanojo.Utils;
using VRStandardAssets.Utils;
using Valve.VR;

namespace Manager
{
	public sealed class Scene : Singleton<Scene>
	{
		public class FogData
		{
			public FogMode mode = FogMode.Exponential;

			public bool use;

			public Color color = Color.clear;

			public float density = 0.01f;

			public float start;

			public float end = 1000f;

			public void Change()
			{
				RenderSettings.fog = use;
				RenderSettings.fogMode = mode;
				RenderSettings.fogColor = color;
				RenderSettings.fogDensity = density;
				RenderSettings.fogStartDistance = start;
				RenderSettings.fogEndDistance = end;
			}
		}

		public class SceneStack<T> : Stack<T> where T : Data
		{
			public SceneStack(T item)
			{
				base.Push(item);
			}

			public new void Push(T item)
			{
				base.Push(item);
				item.Load();
			}

			public new T Pop()
			{
				T val = base.Pop();
				AssetBundleManager.UnloadAssetBundle(val.assetBundleName, false, val.manifestFileName);
				return val;
			}
		}

		public class Data
		{
			public enum UnloadType
			{
				Success = 0,
				Fail = 1,
				Loaded = 2
			}

			public string assetBundleName = string.Empty;

			public string levelName = string.Empty;

			public bool isAdd;

			public bool isAsync;

			public int nFade;

			public float fadeInWaitFixedTime;

			public float fadeOutWaitFixedTime;

			public bool isOverlap;

			public string manifestFileName;

			public bool isFadeIn
			{
				get
				{
					return nFade == 1 || nFade == 2;
				}
			}

			public bool isFadeOut
			{
				get
				{
					return nFade == 1 || nFade == 3;
				}
			}

			public AsyncOperation operation { get; private set; }

			public AssetBundleLoadLevelOperation assetBundleOperation { get; private set; }

			public UnloadType Unload()
			{
				if (isAdd)
				{
					if (!assetBundleName.IsNullOrEmpty())
					{
						string error = string.Empty;
						LoadedAssetBundle loadedAssetBundle = AssetBundleManager.GetLoadedAssetBundle(assetBundleName, out error, manifestFileName);
						if (loadedAssetBundle == null)
						{
							return UnloadType.Fail;
						}
					}
					return (!SceneManager.UnloadScene(levelName)) ? UnloadType.Loaded : UnloadType.Success;
				}
				return UnloadType.Fail;
			}

			public void Load()
			{
				if (!assetBundleName.IsNullOrEmpty())
				{
					if (!isAsync)
					{
						AssetBundleManager.LoadLevel(assetBundleName, levelName, isAdd, manifestFileName);
					}
					else
					{
						assetBundleOperation = AssetBundleManager.LoadLevelAsync(assetBundleName, levelName, isAdd, manifestFileName) as AssetBundleLoadLevelOperation;
					}
				}
				else if (!isAsync)
				{
					SceneManager.LoadScene(levelName, isAdd ? LoadSceneMode.Additive : LoadSceneMode.Single);
				}
				else
				{
					operation = SceneManager.LoadSceneAsync(levelName, isAdd ? LoadSceneMode.Additive : LoadSceneMode.Single);
				}
			}
		}

		private const float FadeWaitFixedTime = 0.1f;

		private SceneStack<Data> sceneStack;

		private Stack<Data> loadStack;

		private int loadingCount;

		private Data lightMapScene;

		public VRCameraFade VRCameraFade_;

		public RectTransform VRKanojoCanvas_;

		public string NowTrackingType_ = "eye";

		private bool initSetLightBack;

		public bool IsOverlap
		{
			get
			{
				return sceneStack.Count > 0 && sceneStack.Peek().isOverlap;
			}
		}

		public bool IsExit
		{
			get
			{
				return AddSceneName == "Exit";
			}
		}

		public bool IsNowLoading
		{
			get
			{
				return false;
			}
		}

		public bool IsNowLoadingFade
		{
			get
			{
				return null != VRCameraFade_ && VRCameraFade_.IsFading;
			}
		}

		public bool IsFadeNow
		{
			get
			{
				return VRCameraFade_.IsFading;
			}
		}

		public UnityEngine.SceneManagement.Scene ActiveScene
		{
			get
			{
				return SceneManager.GetActiveScene();
			}
			set
			{
				SceneManager.SetActiveScene(value);
			}
		}

		public string LoadSceneName
		{
			get
			{
				if (sceneStack.Count > 0)
				{
					return sceneStack.FirstOrDefault((Data scene) => !scene.isAdd).levelName;
				}
				return string.Empty;
			}
		}

		public string AddSceneName
		{
			get
			{
				if (sceneStack.Count > 0)
				{
					Data data = sceneStack.Peek();
					if (data.isAdd)
					{
						return data.levelName;
					}
				}
				return string.Empty;
			}
		}

		public GameObject commonSpace { get; private set; }

		public GameObject CameraRig_ { get; private set; }

		public Camera MainCamera_ { get; private set; }

		public ConfigEffector ConfigEffector_ { get; private set; }

		public VRKanojoCommandControl VRKanojoCommandControl_ { get; private set; }

		public Vector3 DefPos_ { get; private set; }

		public Vector3 DefRot_ { get; private set; }

		public static void MapSettingChange(LightMapDataObject lightMap, FogData fog = null)
		{
			if (lightMap != null)
			{
				lightMap.Change();
			}
			if (fog != null)
			{
				fog.Change();
			}
		}

		private IEnumerator LoadMapScene(Data data)
		{
			data.Load();
			if (lightMapScene != null)
			{
				SceneManager.UnloadScene(lightMapScene.levelName);
				AssetBundleManager.UnloadAssetBundle(lightMapScene.assetBundleName);
			}
			UnityEngine.SceneManagement.Scene scene = GetScene(data.levelName);
			while (!scene.isLoaded)
			{
				yield return null;
			}
			ActiveScene = scene;
			lightMapScene = data;
			Resources.UnloadUnusedAssets();
		}

		public UnityEngine.SceneManagement.Scene GetScene(string levelName)
		{
			return SceneManager.GetSceneByName(levelName);
		}

		public GameObject[] GetRootGameObjects(string sceneName)
		{
			return GetScene(sceneName).GetRootGameObjects();
		}

		public void GameEnd(bool _isCheck = true)
		{
			Application.Quit();
		}

		public void LoadReserv(string levelName, int nFade = 1, bool isLoad = true, bool isAsync = true, bool isOverlap = false, bool isLoadingImageDraw = true, float _fadeInWaitFixedTime = 0f, float _fadeOutWaitFixedTime = 0f)
		{
			LoadReserv(string.Empty, levelName, nFade, isLoad, isAsync, isOverlap, isLoadingImageDraw, null, _fadeInWaitFixedTime, _fadeOutWaitFixedTime);
		}

		public void LoadReserv(string levelName, bool isLoad, bool isAsync = true, bool isFade = true, bool isOverlap = false, bool isLoadingImageDraw = true)
		{
			LoadReserv(string.Empty, levelName, isFade ? 1 : 0, isLoad, isAsync, isOverlap, isLoadingImageDraw);
		}

		public void LoadReserv(string assetBundleName, string levelName, int nFade = 0, bool isLoad = true, bool isAsync = false, bool isOverlap = false, bool isLoadingImageDraw = true, string manifestFileName = null, float _fadeInWaitFixedTime = 0f, float _fadeOutWaitFixedTime = 0f)
		{
			Data data = new Data();
			data.assetBundleName = assetBundleName;
			data.levelName = levelName;
			data.isAdd = !isLoad;
			data.isAsync = isAsync;
			data.nFade = nFade;
			data.isOverlap = isOverlap;
			data.manifestFileName = manifestFileName;
			data.fadeInWaitFixedTime = _fadeInWaitFixedTime;
			data.fadeOutWaitFixedTime = _fadeOutWaitFixedTime;
			Data data2 = data;
			StartCoroutine(LoadStart(data2, isLoadingImageDraw));
		}

		public void LoadReserv(string assetBundleName, string levelName, bool isLoad, bool isAsync = false, bool isFade = false, bool isOverlap = false, bool isLoadingImageDraw = true, string manifestFileName = null)
		{
			LoadReserv(assetBundleName, levelName, isFade ? 1 : 0, isLoad, isAsync, isOverlap, isLoadingImageDraw, manifestFileName);
		}

		public IEnumerator LoadSceneBack(bool isNowSceneRemove, bool isAddSceneLoad)
		{
			if (isNowSceneRemove && sceneStack.Count > 1)
			{
				sceneStack.Pop();
			}
			do
			{
				loadStack.Push(sceneStack.Pop());
			}
			while (loadStack.Peek().isAdd);
			loadingCount = loadStack.Count;
			while (loadStack.Count > 0)
			{
				Data data = loadStack.Pop();
				if (!isAddSceneLoad)
				{
					loadStack.Clear();
				}
				yield return StartCoroutine(LoadStart(data));
			}
			loadingCount = 0;
		}

		public void UnloadAddScene()
		{
			while (sceneStack.Peek().isAdd)
			{
				sceneStack.Pop().Unload();
			}
			Resources.UnloadUnusedAssets();
		}

		public IEnumerator UnloadAddScene(bool isFade, bool isLoadingImageDraw = false)
		{
			if (isFade)
			{
				yield return null;
				if (isLoadingImageDraw)
				{
				}
				UnloadAddScene();
				if (VRCameraFade_._Fade != VRCameraFade.Fade.In)
				{
				}
			}
			else
			{
				UnloadAddScene();
			}
		}

		public void Reload()
		{
			StartCoroutine(LoadSceneBack(false, true));
		}

		public IEnumerator UnLoad(bool isLoadBack)
		{
			if (sceneStack.Count <= 1)
			{
				yield break;
			}
			bool isLoadSceneBack = false;
			bool isNowSceneRemove = false;
			if (isLoadBack)
			{
				isLoadSceneBack = true;
				isNowSceneRemove = true;
			}
			else
			{
				Data.UnloadType type = sceneStack.Peek().Unload();
				sceneStack.Pop();
				if (type != Data.UnloadType.Success)
				{
					isLoadSceneBack = true;
				}
			}
			if (isLoadSceneBack)
			{
				yield return StartCoroutine(LoadSceneBack(isNowSceneRemove, true));
			}
		}

		public IEnumerator UnLoad(string levelName, Action<bool> act = null)
		{
			bool isFind = false;
			foreach (Data data in sceneStack)
			{
				if (data.levelName == levelName)
				{
					isFind = true;
					break;
				}
			}
			if (!act.IsNullOrEmpty())
			{
				act(isFind);
			}
			if (isFind)
			{
				while (sceneStack.Peek().levelName != levelName)
				{
					sceneStack.Pop();
				}
				yield return StartCoroutine(LoadSceneBack(false, true));
			}
		}

		public bool StartFade(int _fadeType, Color _color, float duration = 1f)
		{
			if (null == VRCameraFade_)
			{
				VRCameraFade_ = Camera.main.GetComponent<VRCameraFade>();
			}
			if (null == VRCameraFade_)
			{
				return false;
			}
			switch (_fadeType)
			{
			case 0:
				VRCameraFade_.FadeOut(false);
				break;
			case 1:
				VRCameraFade_.FadeIn(false);
				break;
			case 2:
				VRCameraFade_.FadeOut(false);
				VRCameraFade_.BeginFadeIn(false);
				break;
			}
			return true;
		}

		public void CreateSpace()
		{
			UnityEngine.Object.Destroy(commonSpace);
			commonSpace = new GameObject("CommonSpace");
			UnityEngine.Object.DontDestroyOnLoad(commonSpace);
		}

		public void SpaceRegister(Transform trans, bool worldPositionStays = false)
		{
			trans.SetParent(commonSpace.transform, worldPositionStays);
		}

		private void GameExit()
		{
			if (Singleton<Config>.IsInstance())
			{
				Singleton<Config>.Instance.Save();
			}
			if (Singleton<Voice>.IsInstance())
			{
				Singleton<Voice>.Instance.Save();
			}
		}

		private IEnumerator LoadStart(Data data, bool isLoadingImageDraw = true)
		{
			if ((bool)VRCameraFade_ && data.isFadeIn && !VRCameraFade_.IsFading)
			{
				yield return null;
				if (isLoadingImageDraw)
				{
				}
				float waitTime = Time.realtimeSinceStartup + 0.1f + data.fadeInWaitFixedTime;
				yield return new WaitWhile(() => Time.realtimeSinceStartup < waitTime);
			}
			yield return StartCoroutine(LoadSet(data));
			if (loadStack.Count != 0)
			{
				yield break;
			}
			Resources.UnloadUnusedAssets();
			if ((bool)VRCameraFade_ && data.isFadeOut && VRCameraFade_._Fade == VRCameraFade.Fade.In)
			{
				float waitTime2 = Time.realtimeSinceStartup + 0.1f + data.fadeOutWaitFixedTime;
				yield return new WaitWhile(() => Time.realtimeSinceStartup < waitTime2);
			}
		}

		private IEnumerator LoadSet(Data data)
		{
			sceneStack.Push(data);
			int count = 1;
			if (loadingCount != 0)
			{
				count = loadingCount;
			}
			if (data.assetBundleOperation != null)
			{
				count++;
				while (data.assetBundleOperation.Request == null)
				{
					yield return null;
				}
				while (!data.assetBundleOperation.Request.isDone)
				{
					yield return null;
				}
			}
			else if (data.operation != null)
			{
				while (!data.operation.isDone)
				{
					yield return null;
				}
			}
		}

		private void SetImageAlpha(Image image, float alpha)
		{
			if (!(image == null))
			{
				Color color = image.color;
				color.a = alpha;
				image.color = color;
			}
		}

		protected override void Awake()
		{
			if (!CheckInstance())
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			InitCameraRig();
			if (null == VRCameraFade_ && (bool)Camera.main && (bool)Camera.main.GetComponent<VRCameraFade>())
			{
				VRCameraFade_ = Camera.main.GetComponent<VRCameraFade>();
			}
			sceneStack = new SceneStack<Data>(new Data
			{
				levelName = ActiveScene.name,
				isAdd = false
			});
			loadStack = new Stack<Data>();
			CreateSpace();
		}

		public void InitCameraRig()
		{
			CameraRig_ = GameObject.Find("CameraRig");
			if (null == CameraRig_)
			{
				switch (SceneManager.GetActiveScene().name)
				{
				default:
				{
					GameObject gameObject = (GameObject)Resources.Load("Prefabs/VRKanojo_CameraRig", typeof(GameObject));
					if (!(null != gameObject))
					{
						break;
					}
					CameraRig_ = UnityEngine.Object.Instantiate(gameObject);
					CameraRig_.name = "CameraRig";
					if (null == MainCamera_)
					{
						MainCamera_ = Camera.main;
					}
					if (GlobalVRKanojo.ForceMouse_ && null != MainCamera_)
					{
						MainCamera_.gameObject.AddComponent<IllusionCamera>();
					}
					if ((bool)Singleton<Scene>.Instance && null != MainCamera_)
					{
						Singleton<Scene>.Instance.VRCameraFade_ = MainCamera_.GetComponent<VRCameraFade>();
						if (null == Singleton<Scene>.Instance.VRCameraFade_)
						{
							Singleton<Scene>.Instance.VRCameraFade_ = MainCamera_.gameObject.AddComponent<VRCameraFade>();
						}
						ConfigEffector_ = MainCamera_.GetComponent<ConfigEffector>();
						if (null == ConfigEffector_)
						{
							ConfigEffector_ = MainCamera_.gameObject.AddComponent<ConfigEffector>();
						}
					}
					if (null == VRKanojoCommandControl_)
					{
						VRKanojoCommandControl_ = CameraRig_.GetComponent<VRKanojoCommandControl>();
						if (null != VRKanojoCommandControl_)
						{
							VRCameraUI component = Singleton<Scene>.Instance.VRCameraFade_.GetComponent<VRCameraFade>().M_FadeImage.transform.parent.GetComponent<VRCameraUI>();
							if (null != component)
							{
								VRKanojoCommandControl_.Text_textText = component.Text_textText;
								VRKanojoCommandControl_.Text_Localize_ = component.Text_Localize_;
								VRKanojoCommandControl_.Text_typefaceAnimator = component.Text_typefaceAnimator;
							}
						}
					}
					VRKanojoCanvas_ = CameraRig_.transform.FindChild("VRKanojo_Canvas").GetComponent<RectTransform>();
					UnityEngine.Object.DontDestroyOnLoad(CameraRig_);
					if (!(null != CameraRig_))
					{
						break;
					}
					GameObject gameObject2 = UnityEngine.Object.Instantiate((GameObject)Resources.Load("Prefabs/VRKanojo_OVRInspectorLoader", typeof(GameObject)));
					if (null != gameObject2)
					{
						gameObject2.transform.parent = CameraRig_.transform;
					}
					GameObject gameObject3 = UnityEngine.Object.Instantiate((GameObject)Resources.Load("Prefabs/MainCameraLights", typeof(GameObject)));
					if (!(null != gameObject3))
					{
						break;
					}
					gameObject3.transform.parent = MainCamera_.transform;
					VRKanojoCommandControl_.lightObj_ = gameObject3.GetComponent<Lights_ADV>();
					VRKanojoCommandControl_.Event_cameraLightBack_ = gameObject3.transform.FindChild("DirectionalBack").GetComponent<Light>();
					VRKanojoCommandControl_.Event_cameraLightFront_ = gameObject3.transform.FindChild("DirectionalFront").GetComponent<Light>();
					AlloyAreaLight component2 = VRKanojoCommandControl_.Event_cameraLightBack_.GetComponent<AlloyAreaLight>();
					if (null != component2)
					{
						component2.HasSpecularHighlight = Config.LightData.rimLight;
						if (Config.LightData.rimLight)
						{
							component2.Radius = 1f;
						}
					}
					break;
				}
				case "Init":
					break;
				}
			}
			if (GlobalVRKanojo.ForceMouse_)
			{
				CameraRig_.AddComponent<IllusionCamera>();
			}
		}

		public void SetCameraRig()
		{
			CameraRig_ = GameObject.Find("CameraRig");
		}

		public void SetCameraRigPos(Vector3 pos_)
		{
			if (!(null != CameraRig_))
			{
				return;
			}
			switch (VR_Manager.Platform)
			{
			case VR_Manager.PLATFORM.OculusRift:
				if ((bool)OVRManager.instance)
				{
					if (OVRManager.instance.trackingOriginType == OVRManager.TrackingOrigin.FloorLevel)
					{
						DefPos_ = new Vector3(pos_.x, 0f, pos_.z);
					}
					else
					{
						DefPos_ = new Vector3(pos_.x, pos_.y, pos_.z);
					}
				}
				break;
			case VR_Manager.PLATFORM.OpenVR:
				if (SteamVR_Render.instance.trackingSpace == ETrackingUniverseOrigin.TrackingUniverseStanding)
				{
					DefPos_ = new Vector3(pos_.x, 0f, pos_.z);
				}
				else if (SteamVR_Render.instance.trackingSpace == ETrackingUniverseOrigin.TrackingUniverseSeated)
				{
					DefPos_ = new Vector3(pos_.x, pos_.y, pos_.z);
				}
				break;
			default:
				DefPos_ = new Vector3(pos_.x, pos_.y, pos_.z);
				break;
			}
			CameraRig_.transform.localPosition = DefPos_;
		}

		public void SetCameraRigRot(Vector3 crot_)
		{
			if (null != CameraRig_)
			{
				CameraRig_.transform.localEulerAngles = new Vector3(crot_.x, crot_.y, crot_.z);
				DefRot_ = CameraRig_.transform.localEulerAngles;
			}
		}

		public void SetCameraRigRot(Quaternion crot_)
		{
			if (null != CameraRig_)
			{
				CameraRig_.transform.localRotation = new Quaternion(crot_.x, crot_.y, crot_.z, crot_.w);
				DefRot_ = CameraRig_.transform.localEulerAngles;
			}
		}

		public void ReSetCameraRigPos()
		{
			CameraRig_.transform.localPosition = DefPos_;
		}

		public void ReSetCameraRigRot()
		{
			CameraRig_.transform.localEulerAngles = DefRot_;
		}

		public void DestroyCameraRig()
		{
			if (null != CameraRig_)
			{
				CameraRig_ = null;
			}
		}

		private void SetLightBack()
		{
			if (null != VRKanojoCommandControl_ && null != VRKanojoCommandControl_.Event_cameraLightBack_)
			{
				float num = Mathf.Lerp(0f, 2.6f, (float)Config.LightData.skinLightPower * 0.01f);
				if (VRKanojoCommandControl_.Event_cameraLightBack_.intensity != num)
				{
					VRKanojoCommandControl_.Event_cameraLightBack_.intensity = num;
				}
				else
				{
					initSetLightBack = true;
				}
			}
		}

		private void Update()
		{
			if (lightMapScene != null && lightMapScene.levelName != ActiveScene.name)
			{
				SceneManager.UnloadScene(lightMapScene.levelName);
				AssetBundleManager.UnloadAssetBundle(lightMapScene.assetBundleName);
				lightMapScene = null;
			}
			if (!initSetLightBack)
			{
				SetLightBack();
			}
		}

		private void OnApplicationQuit()
		{
			GameExit();
		}
	}
}
