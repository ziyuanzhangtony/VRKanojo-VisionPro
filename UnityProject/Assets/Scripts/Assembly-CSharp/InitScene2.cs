using System.Collections.Generic;
using System.IO;
using System.Text;
using I2.Loc;
using Manager;
using UnityEngine;
using UnityEngine.XR;

public class InitScene2 : MonoBehaviour
{
	private void Start()
	{
		InitSetting();
	}

	private bool CheckHMD()
	{
		bool result = false;
		if (XRSettings.isDeviceActive)
		{
			Singleton<Game>.Instance.playCount++;
			result = true;
		}
		return result;
	}

	private void InitSetting()
	{
		bool flag = CheckHMD();
		UserData.Create("PhotoPictures");
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Manager.Config>();
		Object.Destroy(gameObject);
		if (SystemInfo.graphicsShaderLevel < 30)
		{
			MonoBehaviour.print("shaders Non support");
		}
		if (!flag)
		{
			Singleton<Scene>.Instance.LoadReserv("CheckHMD", true, true, false, false, false);
		}
		else
		{
			Singleton<Scene>.Instance.LoadReserv("Logo", true, true, false, false, false);
		}
		Object.Destroy(base.gameObject);
		XRSettings.eyeTextureResolutionScale = 1f;
		XRSettings.showDeviceView = true;
		SetSubtitles(Manager.Config.LanguageData.language);
	}

	private void SetSubtitles(int language_no)
	{
		bool flag = false;
		int custom = Manager.Config.LanguageData.custom;
		if (custom != 0 && custom == 1)
		{
			string path = Application.dataPath + "/../Localization/CustomLocalization.csv";
			if (!File.Exists(path))
			{
				TextAsset textAsset = (TextAsset)Resources.Load("Localization", typeof(TextAsset));
				foreach (LanguageSource source in LocalizationManager.Sources)
				{
					char separator = ',';
					string value = source.Import_CSV(string.Empty, textAsset.text, eSpreadsheetUpdateMode.Replace, separator);
					if (string.IsNullOrEmpty(value))
					{
					}
				}
				LocalizationManager.UpdateSources();
				Manager.Config.LanguageData.custom = 0;
			}
		}
		switch (Manager.Config.LanguageData.custom)
		{
		case 0:
			switch (language_no)
			{
			case 22:
				LocalizationManager.CurrentLanguage = "Japanese";
				break;
			case 10:
				LocalizationManager.CurrentLanguage = "English";
				break;
			case 40:
				LocalizationManager.CurrentLanguage = "Chinese (Simplified)";
				break;
			case 41:
				LocalizationManager.CurrentLanguage = "Chinese (Traditional)";
				break;
			}
			break;
		case 1:
		{
			string path2 = Application.dataPath + "/../Localization/CustomLocalization.csv";
			if (File.Exists(path2))
			{
				string cSVstring = LocalizationReader.ReadCSVfile(path2, Encoding.UTF8);
				foreach (LanguageSource source2 in LocalizationManager.Sources)
				{
					char separator2 = ',';
					string value2 = source2.Import_CSV(string.Empty, cSVstring, eSpreadsheetUpdateMode.Replace, separator2);
					if (string.IsNullOrEmpty(value2))
					{
					}
				}
				if (!LocalizationManager.UpdateSources())
				{
					break;
				}
				List<string> allLanguages = LocalizationManager.GetAllLanguages();
				{
					foreach (string item in allLanguages)
					{
						LocalizationManager.CurrentLanguage = item;
					}
					break;
				}
			}
			switch (language_no)
			{
			case 22:
				LocalizationManager.CurrentLanguage = "Japanese";
				break;
			case 10:
				LocalizationManager.CurrentLanguage = "English";
				break;
			case 40:
				LocalizationManager.CurrentLanguage = "Chinese (Simplified)";
				break;
			case 41:
				LocalizationManager.CurrentLanguage = "Chinese (Traditional)";
				break;
			}
			break;
		}
		}
	}
}
