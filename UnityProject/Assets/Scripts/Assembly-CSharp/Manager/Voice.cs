using System.Collections.Generic;
using System.Linq;
using Config;
using UnityEngine;
using UnityEngine.Audio;
using Utility;
using Utility.Xml;

namespace Manager
{
	public sealed class Voice : Singleton<Voice>
	{
		public enum Type
		{
			PCM = 0
		}

		private const string UserPath = "Config";

		private const string File_Name = "VoiceVolume.xml";

		private const string RootName = "Voice";

		private const string ElementName = "Volume";

		private const float configRate = 0.01f;

		public GameObject[] settingObject;

		private GameObject rootSetting;

		private GameObject rootPlay;

		private Dictionary<int, GameObject> voiceDic = new Dictionary<int, GameObject>();

		private Control xmlCtrl;

		public bool isPreLoad;

		public static AudioMixer Mixer_
		{
			get
			{
				return Sound.Mixer_;
			}
		}

		public VoiceSystem _Config { get; private set; }

		protected override void Awake()
		{
			if (CheckInstance())
			{
				Object.DontDestroyOnLoad(base.gameObject);
				rootSetting = new GameObject("SettingObjectPCM");
				rootSetting.transform.SetParent(base.transform, false);
				rootPlay = new GameObject("PlayObjectPCM");
				rootPlay.transform.SetParent(base.transform, false);
				settingObject = new GameObject[Enum<Type>.Length()];
				for (int i = 0; i < settingObject.Length; i++)
				{
					LoadSetting((Type)i);
				}
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				dictionary[0] = "PCM";
				GameObject gameObject = new GameObject("PCM");
				gameObject.transform.SetParent(rootPlay.transform, false);
				voiceDic.Add(0, gameObject);
				_Config = new VoiceSystem("Volume", dictionary);
				List<Data> list = new List<Data>();
				list.Add(_Config);
				xmlCtrl = new Control("Config", "VoiceVolume.xml", "Voice", list);
				Load();
			}
		}

		private void Start()
		{
			_Config.PCM.Refresh();
		}

		private void OnDestroy()
		{
			Object.Destroy(rootSetting);
			Object.Destroy(rootPlay);
			voiceDic.Clear();
		}

		public void LoadSetting(Type type, int settingNo = -1)
		{
			string text = type.ToString();
			string assetBundleName = "sound/setting/object.unity3d";
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAsset(assetBundleName, text.ToLower(), typeof(GameObject));
			if (assetBundleLoadAssetOperation != null)
			{
				GameObject gameObject = Object.Instantiate(assetBundleLoadAssetOperation.GetAsset<GameObject>());
				AudioSource component = gameObject.GetComponent<AudioSource>();
				Singleton<Sound>.Instance.AudioSettingData(component, settingNo);
				gameObject.name = text + "_Setting";
				gameObject.transform.SetParent(rootSetting.transform, false);
				component.outputAudioMixerGroup = Mixer_.FindMatchingGroups(text)[0];
				Object.Destroy(settingObject[(int)type]);
				settingObject[(int)type] = gameObject;
			}
			AssetBundleManager.UnloadAssetBundle(assetBundleName);
		}

		public AudioSource Create(LoadVoice script)
		{
			Transform transform = null;
			if (Singleton<Sound>.Instance.IsCheckParentCreated(script.transform))
			{
				transform = script.transform.parent;
			}
			else
			{
				GameObject value;
				if (!voiceDic.TryGetValue(script.no_, out value))
				{
					Debug.Log("ねーです : " + script.no_);
					return null;
				}
				transform = Singleton<Sound>.Instance.SetParent(value.transform, script.transform, settingObject[(int)script.type]);
			}
			AudioSource component = transform.GetComponent<AudioSource>();
			component.clip = script.clip;
			Singleton<Sound>.Instance.Register(script.clip);
			transform.name = component.clip.name;
			Sound.OutputSettingData outputSettingData = Singleton<Sound>.Instance.AudioSettingData(component, script.settingNo);
			if (outputSettingData != null)
			{
				script.delayTime = outputSettingData.delayTime;
			}
			return component;
		}

		public List<AudioSource> GetPlayingList(int no)
		{
			List<AudioSource> list = new List<AudioSource>();
			GameObject value;
			if (!voiceDic.TryGetValue(no, out value))
			{
				return list;
			}
			Transform transform = value.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				list.Add(transform.GetChild(i).GetComponent<AudioSource>());
			}
			return list;
		}

		public bool IsVoiceCheck(int no)
		{
			GameObject value;
			if (!voiceDic.TryGetValue(no, out value))
			{
				return false;
			}
			return value.transform.childCount != 0;
		}

		public bool IsVoiceCheck(Transform voiceTrans)
		{
			foreach (Transform item in voiceDic.Values.Select((GameObject v) => v.transform))
			{
				for (int num = 0; num < item.childCount; num++)
				{
					LoadVoice componentInChildren = item.GetChild(num).GetComponentInChildren<LoadVoice>();
					if (componentInChildren.voiceTrans_ == voiceTrans)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool IsVoiceCheck(int no, Transform voiceTrans)
		{
			GameObject value;
			if (!voiceDic.TryGetValue(no, out value))
			{
				return false;
			}
			Transform transform = value.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				LoadVoice componentInChildren = transform.GetChild(i).GetComponentInChildren<LoadVoice>();
				if (componentInChildren.voiceTrans_ == voiceTrans)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsVoiceCheck()
		{
			return voiceDic.Values.Any((GameObject v) => v.transform.childCount != 0);
		}

		public void PreLoad(int no, string assetBundleName, string assetName, float pitch = 1f, float delayTime = 0f, bool isAsync = true, Transform voiceTrans = null, Type type = Type.PCM, int settingNo = -1, bool isPlayEndDelete = true, bool isBundleUnload = true, bool isDestoryNext = false, string manifestFileName = "abdata")
		{
			isPreLoad = true;
			GameObject gameObject = new GameObject();
			LoadVoice loadVoice = gameObject.AddComponent<LoadVoice>();
			loadVoice.no_ = no;
			loadVoice.assetBundleName = assetBundleName;
			loadVoice.assetName = assetName;
			loadVoice.delayTime = delayTime;
			loadVoice.isAsync = isAsync;
			loadVoice.voiceTrans_ = voiceTrans;
			loadVoice.type = type;
			loadVoice.settingNo = settingNo;
			loadVoice.isPlayEndDelete = isPlayEndDelete;
			loadVoice.pitch = pitch;
			loadVoice.isBundleUnload = isBundleUnload;
			loadVoice.destroyNextCommand = isDestoryNext;
			loadVoice.manifestFileName = manifestFileName;
		}

		public Transform Play(int no, string assetBundleName, string assetName, float pitch = 1f, float delayTime = 0f, bool isAsync = true, Transform voiceTrans = null, Type type = Type.PCM, int settingNo = -1, bool isPlayEndDelete = true, bool isBundleUnload = true, bool isDestoryNext = false, string manifestFileName = "abdata")
		{
			GameObject gameObject = new GameObject();
			LoadVoice loadVoice = gameObject.AddComponent<LoadVoice>();
			loadVoice.no_ = no;
			loadVoice.assetBundleName = assetBundleName;
			loadVoice.assetName = assetName;
			loadVoice.delayTime = delayTime;
			loadVoice.isAsync = isAsync;
			loadVoice.voiceTrans_ = voiceTrans;
			loadVoice.type = type;
			loadVoice.settingNo = settingNo;
			loadVoice.isPlayEndDelete = isPlayEndDelete;
			loadVoice.pitch = pitch;
			loadVoice.isBundleUnload = isBundleUnload;
			loadVoice.destroyNextCommand = isDestoryNext;
			loadVoice.manifestFileName = manifestFileName;
			GameObject value;
			if (!voiceDic.TryGetValue(no, out value))
			{
				return null;
			}
			return Singleton<Sound>.Instance.SetParent(value.transform, loadVoice.transform, settingObject[(int)type]);
		}

		public Transform OnecePlay(int no, string assetBundleName, string assetName, float pitch = 1f, float delayTime = 0f, bool isAsync = true, Transform voiceTrans = null, Type type = Type.PCM, int settingNo = -1, bool isPlayEndDelete = true, bool isBundleUnload = true, bool isDestoryNext = false, string manifestFileName = "abdata")
		{
			StopAll();
			return Play(no, assetBundleName, assetName, pitch, delayTime, isAsync, voiceTrans, type, settingNo, isPlayEndDelete, isBundleUnload, isDestoryNext, manifestFileName);
		}

		public Transform LoopPlay(int no, string assetBundleName, string assetName, float pitch = 1f, float delayTime = 0f, bool isAsync = true, Transform voiceTrans = null, Type type = Type.PCM, int settingNo = -1, bool isPlayEndDelete = false, bool isBundleUnload = true, bool isDestoryNext = false, string manifestFileName = "abdata")
		{
			StopAll();
			return Play(no, assetBundleName, assetName, pitch, delayTime, isAsync, voiceTrans, type, settingNo, isPlayEndDelete, isBundleUnload, isDestoryNext, manifestFileName);
		}

		public Transform OnecePlayChara(int no, string assetBundleName, string assetName, float pitch = 1f, float delayTime = 0f, bool isAsync = true, Transform voiceTrans = null, Type type = Type.PCM, int settingNo = -1, bool isPlayEndDelete = true, bool isBundleUnload = true, bool isDestoryNext = false, string manifestFileName = "abdata")
		{
			if (voiceTrans != null)
			{
				Stop(no, voiceTrans);
			}
			else
			{
				Stop(no);
			}
			return Play(no, assetBundleName, assetName, pitch, delayTime, isAsync, voiceTrans, type, settingNo, isPlayEndDelete, isBundleUnload, isDestoryNext, manifestFileName);
		}

		public void StopAll()
		{
			List<GameObject> list = new List<GameObject>();
			foreach (Transform item in voiceDic.Values.Select((GameObject v) => v.transform))
			{
				for (int num = 0; num < item.childCount; num++)
				{
					Transform child = item.GetChild(num);
					list.Add(child.gameObject);
				}
			}
			list.ForEach((GameObject p) =>
			{
				Object.Destroy(p);
			});
		}

		public void Stop(int no)
		{
			GameObject value;
			if (voiceDic.TryGetValue(no, out value))
			{
				List<GameObject> list = new List<GameObject>();
				Transform transform = value.transform;
				for (int i = 0; i < transform.childCount; i++)
				{
					list.Add(transform.GetChild(i).gameObject);
				}
				list.ForEach((GameObject p) =>
				{
					Object.Destroy(p);
				});
			}
		}

		public void Stop(Transform voiceTrans)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (Transform item in voiceDic.Values.Select((GameObject v) => v.transform))
			{
				for (int num = 0; num < item.childCount; num++)
				{
					Transform child = item.GetChild(num);
					LoadVoice componentInChildren = child.GetComponentInChildren<LoadVoice>();
					if (componentInChildren.voiceTrans_ == voiceTrans)
					{
						list.Add(child.gameObject);
					}
				}
			}
			list.ForEach((GameObject p) =>
			{
				Object.Destroy(p);
			});
		}

		public void Stop(int no, Transform voiceTrans)
		{
			GameObject value;
			if (!voiceDic.TryGetValue(no, out value))
			{
				return;
			}
			List<GameObject> list = new List<GameObject>();
			Transform transform = value.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				LoadVoice componentInChildren = child.GetComponentInChildren<LoadVoice>();
				if (componentInChildren != null && componentInChildren.voiceTrans_ == voiceTrans)
				{
					list.Add(child.gameObject);
				}
			}
			list.ForEach((GameObject p) =>
			{
				Object.Destroy(p);
			});
		}

		public float GetVolume(int charaNo)
		{
			VoiceSystem.Voice voice = new VoiceSystem.Voice("PCM", _Config.PCM);
			return voice.sound.GetVolume();
		}

		public void Reset()
		{
			if (xmlCtrl != null)
			{
				xmlCtrl.Init();
			}
		}

		public void Load()
		{
			xmlCtrl.Read();
		}

		public void Save()
		{
			xmlCtrl.Write();
		}
	}
}
