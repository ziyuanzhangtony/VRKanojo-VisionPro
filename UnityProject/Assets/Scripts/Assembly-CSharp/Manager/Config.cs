using System.Collections.Generic;
using System.IO;
using Config;
using UnityEngine;
using Utility.Xml;
using VRKanojo;

namespace Manager
{
	public sealed class Config : Singleton<Config>
	{
		private const string UserPath = "Config";

		private const string FileName = "Config.xml";

		private const string RootName = "Config";

		private Control xmlCtrl;

		public static SoundSystem SoundData { get; private set; }

		public static TextSystem TextData { get; private set; }

		public static LanguageSystem LanguageData { get; private set; }

		public static EtceteraSystem EtcData { get; private set; }

		public static ImageEffectSystem ImageEffectData { get; private set; }

		public static DebugSystem DebugStatus { get; private set; }

		public static LightSystem LightData { get; private set; }

		public static InputSystem IntputData { get; private set; }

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

		protected override void Awake()
		{
			if (!CheckInstance())
			{
				return;
			}
			GlobalVRKanojo.isEnableSexMode = File.Exists(AssetBundleManager.BaseDownloadingURL + "h/anim/female/01.unity3d");
			Object.DontDestroyOnLoad(base.gameObject);
			SoundData = new SoundSystem("Sound");
			TextData = new TextSystem("Text");
			LanguageData = new LanguageSystem("Language");
			EtcData = new EtceteraSystem("Etc");
			ImageEffectData = new ImageEffectSystem("ImageEffect");
			DebugStatus = new DebugSystem("Debug");
			LightData = new LightSystem("Light");
			IntputData = new InputSystem("Input");
			List<Data> list = new List<Data>();
			list.Add(SoundData);
			list.Add(TextData);
			list.Add(LanguageData);
			list.Add(EtcData);
			list.Add(ImageEffectData);
			list.Add(DebugStatus);
			list.Add(LightData);
			list.Add(IntputData);
			xmlCtrl = new Control("Config", "Config.xml", "Config", list);
			Load();
			if (!GlobalVRKanojo.isEnableSexMode && EtcData != null)
			{
				for (int i = 0; i < EtcData.FemaleClothesState.Length; i++)
				{
					EtcData.FemaleClothesState[i] = 0;
				}
			}
		}
	}
}
