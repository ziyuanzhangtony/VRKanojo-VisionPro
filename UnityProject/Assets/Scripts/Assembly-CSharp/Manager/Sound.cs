using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Config;
using Sound;
using UnityEngine;
using UnityEngine.Audio;
using Utility;

namespace Manager
{
	public sealed class Sound : Singleton<Sound>
	{
		public enum Type
		{
			BGM = 0,
			ENV = 1,
			SystemSE = 2,
			GameSE2D = 3,
			GameSE3D = 4
		}

		public class OutputSettingData
		{
			public float delayTime;
		}

		private const string MixierPath = "sound/mixer/master";

		private const string NotComplete = "notComp";

		public const string setting3DDataPath = "sound/setting/sound3dsettingdata.unity3d";

		public Transform _Listener;

		public GameObject[] settingObject;

		private Transform listener;

		private Transform rootSetting;

		private Transform rootPlay;

		private Transform[] typeObjects;

		public List<AudioClip> useAudioClips = new List<AudioClip>();

		public static AudioMixer Mixer_ { get; private set; }

		public FadePlayer currentBGM { get; private set; }

		public FadePlayer fadeOutBGM { get; private set; }

		public List<Sound3DSettingData.Param> setting3DDataList { get; private set; }

		public void Register(AudioClip clip)
		{
			useAudioClips.Add(clip);
		}

		public void Remove(AudioClip clip)
		{
			if (!useAudioClips.Remove(clip) || useAudioClips.Count((AudioClip p) => p == clip) == 0)
			{
				Resources.UnloadAsset(clip);
			}
		}

		private void LoadSettingData()
		{
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset("sound/setting/sound3dsettingdata.unity3d", typeof(Sound3DSettingData));
			setting3DDataList = new List<Sound3DSettingData.Param>();
			foreach (List<Sound3DSettingData.Param> item in from p in assetBundleLoadAssetOperation.GetAllAssets<Sound3DSettingData>()
				select p.param)
			{
				setting3DDataList.AddRange(item);
			}
			setting3DDataList.Sort((Sound3DSettingData.Param a, Sound3DSettingData.Param b) => a.No.CompareTo(b.No));
			AssetBundleManager.UnloadAssetBundle("sound/setting/sound3dsettingdata.unity3d");
		}

		public OutputSettingData AudioSettingData(AudioSource audio, int settingNo)
		{
			OutputSettingData result = null;
			if (settingNo < 0)
			{
				return result;
			}
			Sound3DSettingData.Param param = null;
			result = new OutputSettingData();
			audio.volume = 1f;
			audio.pitch = 1f;
			audio.panStereo = 0f;
			audio.spatialBlend = 1f;
			audio.priority = 128;
			audio.playOnAwake = false;
			audio.loop = true;
			result.delayTime = 0f;
			if (0 < setting3DDataList.Count)
			{
				param = setting3DDataList[0];
				if (param != null)
				{
					audio.dopplerLevel = param.DopplerLevel;
					audio.spread = param.Spread;
					audio.minDistance = param.MinDistance;
					audio.maxDistance = param.MaxDistance;
					audio.rolloffMode = (AudioRolloffMode)param.AudioRolloffMode;
				}
			}
			return result;
		}

		protected override void Awake()
		{
			if (CheckInstance())
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				Mixer_ = Resources.Load<AudioMixer>("sound/mixer/master");
				GameObject gameObject = new GameObject("SettingObject");
				rootSetting = gameObject.transform;
				rootSetting.SetParent(base.transform, false);
				gameObject = new GameObject("PlayObject");
				rootPlay = gameObject.transform;
				rootPlay.SetParent(base.transform, false);
				LoadSettingData();
				settingObject = new GameObject[Enum<Type>.Length()];
				typeObjects = new Transform[settingObject.Length];
				for (int i = 0; i < settingObject.Length; i++)
				{
					Type type = (Type)i;
					LoadSetting(type);
					GameObject gameObject2 = new GameObject(type.ToString());
					typeObjects[i] = gameObject2.transform;
					typeObjects[i].SetParent(rootPlay, false);
				}
			}
		}

		private void Start()
		{
			Config.SoundData.Sounds.ToList().ForEach((global::Config.SoundData p) =>
			{
				p.Refresh();
			});
			GameObject gameObject = new GameObject("Listener");
			gameObject.AddComponent<AudioListener>();
			listener = gameObject.transform;
			listener.SetParent(base.transform, false);
			if (Camera.main != null)
			{
				_Listener = Camera.main.transform;
			}
			StartCoroutine(BGMLoop());
		}

		private IEnumerator BGMLoop()
		{
			while (true)
			{
				yield return null;
				if (BGM(fadeOutBGM, (FadePlayer bgm) =>
				{
					bgm.Update();
				}) && fadeOutBGM.NowState.GetType() == typeof(FadePlayer.Wait))
				{
					fadeOutBGM.Destory();
					fadeOutBGM = null;
				}
				BGM(currentBGM, (FadePlayer bgm) =>
				{
					bgm.Update();
				});
			}
		}

		private void Update()
		{
			if (_Listener != null)
			{
				listener.position = _Listener.position;
				listener.rotation = _Listener.rotation;
			}
			else
			{
				listener.position = Vector3.zero;
				listener.rotation = Quaternion.identity;
			}
		}

		public void LoadSetting(Type type, int settingNo = -1)
		{
			string text = type.ToString();
			string assetBundleName = "sound/setting/object.unity3d";
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAsset(assetBundleName, text.ToLower(), typeof(GameObject));
			if (assetBundleLoadAssetOperation != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(assetBundleLoadAssetOperation.GetAsset<GameObject>());
				AudioSource component = gameObject.GetComponent<AudioSource>();
				AudioSettingData(component, settingNo);
				gameObject.name = text + "_Setting";
				gameObject.transform.SetParent(rootSetting, false);
				if (text.CompareParts("gamese", true))
				{
					text = "GameSE";
				}
				component.outputAudioMixerGroup = Mixer_.FindMatchingGroups(text)[0];
				UnityEngine.Object.Destroy(settingObject[(int)type]);
				settingObject[(int)type] = gameObject;
				AssetBundleManager.UnloadAssetBundle(assetBundleName);
			}
		}

		public Transform SetParent(Transform parent, Transform script, GameObject settingObject)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(settingObject);
			gameObject.SetActive(true);
			script.SetParent(gameObject.transform, false);
			gameObject.transform.SetParent(parent, false);
			gameObject.name = "notComp";
			return gameObject.transform;
		}

		public bool IsCheckParentCreated(Transform script)
		{
			return script.transform.parent != null && script.transform.parent.name == "notComp";
		}

		public AudioSource Create(LoadSound script)
		{
			Transform transform = null;
			if (IsCheckParentCreated(script.transform))
			{
				transform = script.transform.parent;
			}
			else
			{
				int type = (int)script.type;
				transform = SetParent(typeObjects[type], script.transform, settingObject[type]);
			}
			AudioSource component = transform.GetComponent<AudioSource>();
			component.clip = script.clip;
			Register(script.clip);
			transform.name = script.clip.name;
			OutputSettingData outputSettingData = AudioSettingData(component, script.settingNo);
			if (outputSettingData != null)
			{
				script.delayTime = outputSettingData.delayTime;
			}
			return component;
		}

		public List<AudioSource> GetPlayingList(Type type)
		{
			List<AudioSource> list = new List<AudioSource>();
			Transform transform = typeObjects[(int)type];
			for (int i = 0; i < transform.childCount; i++)
			{
				list.Add(transform.GetChild(i).GetComponent<AudioSource>());
			}
			return list;
		}

		public bool IsPlay(Type type, string playName = null)
		{
			Transform transform = typeObjects[(int)type];
			for (int i = 0; i < transform.childCount; i++)
			{
				if (playName.IsNullOrEmpty() || !(playName != transform.GetChild(i).name))
				{
					return true;
				}
			}
			return false;
		}

		public bool IsPlay(Transform trans)
		{
			for (int i = 0; i < typeObjects.Length; i++)
			{
				Transform transform = typeObjects[i];
				for (int j = 0; j < transform.childCount; j++)
				{
					Transform child = transform.GetChild(j);
					if (child == trans)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool IsPlay(Type type, Transform trans)
		{
			Transform transform = typeObjects[(int)type];
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child == trans)
				{
					return true;
				}
			}
			return false;
		}

		public Transform Play(Type type, string assetBundleName, string assetName, float fadeOrdelayTime, Transform targetTrans_ = null, bool isAsync = true, int settingNo = -1, bool isBundleUnload = true, string manifestFileName = "abdata")
		{
			GameObject gameObject = new GameObject();
			LoadSound loadSound = gameObject.AddComponent<LoadSound>();
			loadSound.assetBundleName = assetBundleName;
			loadSound.assetName = assetName;
			loadSound.type = type;
			if (type == Type.BGM)
			{
				loadSound.fadeTime = fadeOrdelayTime;
			}
			else
			{
				loadSound.delayTime = fadeOrdelayTime;
			}
			if (null != targetTrans_)
			{
				loadSound.seTrans_ = targetTrans_;
			}
			loadSound.isAsync = isAsync;
			loadSound.settingNo = settingNo;
			loadSound.isBundleUnload = isBundleUnload;
			loadSound.manifestFileName = manifestFileName;
			return SetParent(typeObjects[(int)type], loadSound.transform, settingObject[(int)type]);
		}

		public Transform PreLoad(Type type, string assetBundleName, string assetName, Transform targetTrans_ = null, bool isAsync = true, int settingNo = -1, bool isBundleUnload = true, string manifestFileName = "abdata")
		{
			GameObject gameObject = new GameObject();
			LoadSound loadSound = gameObject.AddComponent<LoadSound>();
			loadSound.preLoad = true;
			loadSound.assetBundleName = assetBundleName;
			loadSound.assetName = assetName;
			loadSound.type = type;
			if (null != targetTrans_)
			{
				loadSound.seTrans_ = targetTrans_;
			}
			loadSound.isAsync = isAsync;
			loadSound.settingNo = settingNo;
			loadSound.isBundleUnload = isBundleUnload;
			loadSound.manifestFileName = manifestFileName;
			return SetParent(typeObjects[(int)type], loadSound.transform, settingObject[(int)type]);
		}

		public void PlayByTrans(Type type, Transform trans_, float fadeOrdelayTime, Transform targetTrans_ = null)
		{
			LoadSound component = trans_.FindChild("LoadAssetsAudio").gameObject.GetComponent<LoadSound>();
			if (type == Type.BGM)
			{
				component.fadeTime = fadeOrdelayTime;
			}
			else
			{
				component.delayTime = fadeOrdelayTime;
			}
			if (null != targetTrans_)
			{
				component.seTrans_ = targetTrans_;
			}
			component.audio_Source.PlayDelayed(fadeOrdelayTime);
		}

		public void PlayByTransLoop(Type type, Transform trans_, float fadeOrdelayTime, Transform targetTrans_ = null)
		{
			LoadSound component = trans_.FindChild("LoadAssetsAudio").gameObject.GetComponent<LoadSound>();
			if (type == Type.BGM)
			{
				component.fadeTime = fadeOrdelayTime;
			}
			else
			{
				component.delayTime = fadeOrdelayTime;
			}
			if (null != targetTrans_)
			{
				component.seTrans_ = targetTrans_;
			}
			component.audio_Source.loop = true;
			component.audio_Source.PlayDelayed(fadeOrdelayTime);
		}

		public void Stop(Type type)
		{
			if (type == Type.BGM)
			{
				BGM(fadeOutBGM, (FadePlayer bgm) =>
				{
					bgm.Destory();
				});
				BGM(currentBGM, (FadePlayer bgm) =>
				{
					bgm.Destory();
				});
				fadeOutBGM = null;
				currentBGM = null;
				return;
			}
			List<GameObject> list = new List<GameObject>();
			Transform transform = typeObjects[(int)type];
			for (int num = 0; num < transform.childCount; num++)
			{
				list.Add(transform.GetChild(num).gameObject);
			}
			list.ForEach((GameObject p) =>
			{
				UnityEngine.Object.Destroy(p);
			});
		}

		public void Stop(Type type, Transform trans)
		{
			if (type == Type.BGM)
			{
				Stop(type);
				return;
			}
			Transform transform = typeObjects[(int)type];
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child == trans)
				{
					UnityEngine.Object.Destroy(child.gameObject);
					break;
				}
			}
		}

		public void Pause(Type type, Transform trans)
		{
			if (type == Type.BGM)
			{
				Stop(type);
				return;
			}
			Transform transform = typeObjects[(int)type];
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child == trans)
				{
					child.GetComponent<AudioSource>().Stop();
					break;
				}
			}
		}

		public void Stop(Transform trans)
		{
			for (int i = 0; i < typeObjects.Length; i++)
			{
				Transform transform = typeObjects[i];
				for (int j = 0; j < transform.childCount; j++)
				{
					Transform child = transform.GetChild(j);
					if (child == trans)
					{
						if (i == 0)
						{
							Stop(Type.BGM);
						}
						else
						{
							UnityEngine.Object.Destroy(child.gameObject);
						}
						return;
					}
				}
			}
		}

		public void LoadBGM(AudioSource audio)
		{
			BGM(fadeOutBGM, (FadePlayer bgm) =>
			{
				bgm.Destory();
			});
			fadeOutBGM = null;
			currentBGM = new FadePlayer(1f, audio.gameObject);
		}

		public void PlayBGM(AudioSource audio, float fadeTime = 0f)
		{
			BGM(fadeOutBGM, (FadePlayer bgm) =>
			{
				bgm.Destory();
			});
			fadeOutBGM = null;
			if (BGM(currentBGM, null))
			{
				fadeOutBGM = currentBGM;
				fadeOutBGM.Stop(fadeTime);
			}
			currentBGM = new FadePlayer(1f, audio.gameObject);
			currentBGM.Play(fadeTime);
		}

		public void PlayBGMWithVolume(float fadeTime = 0f, float volume_ = 1f)
		{
			currentBGM.currentVolume = volume_;
			BGM(fadeOutBGM, (FadePlayer bgm) =>
			{
				bgm.Destory();
			});
			fadeOutBGM = null;
			BGM(currentBGM, (FadePlayer bgm) =>
			{
				bgm.Play(fadeTime);
			});
		}

		public void PlayBGM(float fadeTime = 0f)
		{
			BGM(fadeOutBGM, (FadePlayer bgm) =>
			{
				bgm.Destory();
			});
			fadeOutBGM = null;
			BGM(currentBGM, (FadePlayer bgm) =>
			{
				bgm.Play(fadeTime);
			});
		}

		public void PauseBGM()
		{
			BGM(fadeOutBGM, (FadePlayer bgm) =>
			{
				bgm.Destory();
			});
			fadeOutBGM = null;
			BGM(currentBGM, (FadePlayer bgm) =>
			{
				bgm.Pause();
			});
		}

		public void StopBGM(float fadeTime = 0f)
		{
			BGM(fadeOutBGM, (FadePlayer bgm) =>
			{
				bgm.Destory();
			});
			fadeOutBGM = null;
			BGM(currentBGM, (FadePlayer bgm) =>
			{
				bgm.Stop(fadeTime);
			});
		}

		private bool BGM(FadePlayer player, Action<FadePlayer> act)
		{
			if (player != null)
			{
				act.Call(player);
				return true;
			}
			return false;
		}

		public void StopENV(float fadeTime = 0f)
		{
			Stop(Type.ENV);
		}
	}
}
