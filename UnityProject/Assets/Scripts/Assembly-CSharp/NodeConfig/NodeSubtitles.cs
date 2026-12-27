using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using I2.Loc;
using Manager;
using UIWidgets;
using UnityEngine;
using VRKanojo;

namespace NodeConfig
{
	public class NodeSubtitles : NodeBase
	{
		public enum Language
		{
			Japanese = 22,
			English = 10,
			ChineseSimplified = 40,
			ChineseTraditional = 41
		}

		[SerializeField]
		private Switch[] SubtitlesSwitch_;

		[SerializeField]
		private SystemLanguage[] SubtitlesLanguage_;

		[SerializeField]
		private Switch[] CustomSwitch_;

		[SerializeField]
		private GameObject CustomView_;

		private SystemLanguage[] systemLanguage = new SystemLanguage[4]
		{
			SystemLanguage.Japanese,
			SystemLanguage.English,
			SystemLanguage.ChineseSimplified,
			SystemLanguage.ChineseTraditional
		};

		private void OnValueChangeLanguage(int language_no, bool value_)
		{
			if (value_)
			{
				Manager.Config.LanguageData.language = (int)SubtitlesLanguage_[language_no];
				SetSubtitles(language_no);
			}
		}

		private void OnValueChangeCustomLanguage(int customNo, bool value_)
		{
			if (value_)
			{
				Manager.Config.LanguageData.custom = customNo;
				SetCustom(customNo);
			}
		}

		public override void Init()
		{
			SetParam();
			for (int i = 0; i < SubtitlesSwitch_.Length; i++)
			{
				int no = i;
				SubtitlesSwitch_[i].OnValueChanged.AddListener((bool value) =>
				{
					OnValueChangeLanguage(no, value);
				});
			}
			for (int num = 0; num < CustomSwitch_.Length; num++)
			{
				int no2 = num;
				CustomSwitch_[num].OnValueChanged.AddListener((bool value) =>
				{
					OnValueChangeCustomLanguage(no2, value);
				});
			}
			string path = Application.dataPath + "/../Localization/CustomLocalization.csv";
			if (null != CustomView_)
			{
				CustomView_.SetActive(File.Exists(path));
			}
		}

		public override void SetParam()
		{
			Array values = Enum.GetValues(typeof(Language));
			foreach (object item in values)
			{
				for (int i = 0; i < SubtitlesSwitch_.Length; i++)
				{
					if (Manager.Config.LanguageData.language == (int)item && systemLanguage[i] == (SystemLanguage)(int)item)
					{
						SubtitlesSwitch_[i].IsOn = true;
						SetSubtitles(i);
						break;
					}
				}
			}
			if (CustomSwitch_ != null)
			{
				if (Manager.Config.LanguageData.custom == 0)
				{
					CustomSwitch_[0].IsOn = true;
					CustomSwitch_[1].IsOn = false;
				}
				else
				{
					CustomSwitch_[0].IsOn = false;
					CustomSwitch_[1].IsOn = true;
				}
			}
			GlobalVRKanojo.UpdateEffectEnable_ = true;
		}

		public void InitButton()
		{
			Manager.Config.LanguageData.SetDefault();
			SetParam();
		}

		private void SetSubtitles(int language_no)
		{
			switch (SubtitlesLanguage_[language_no])
			{
			case SystemLanguage.Japanese:
				LocalizationManager.CurrentLanguage = "Japanese";
				break;
			case SystemLanguage.English:
				LocalizationManager.CurrentLanguage = "English";
				break;
			case SystemLanguage.ChineseSimplified:
				LocalizationManager.CurrentLanguage = "Chinese (Simplified)";
				break;
			case SystemLanguage.ChineseTraditional:
				LocalizationManager.CurrentLanguage = "Chinese (Traditional)";
				break;
			}
		}

		private void SetSubtitles(SystemLanguage language_no)
		{
			switch (language_no)
			{
			case SystemLanguage.Japanese:
				LocalizationManager.CurrentLanguage = "Japanese";
				break;
			case SystemLanguage.English:
				LocalizationManager.CurrentLanguage = "English";
				break;
			case SystemLanguage.ChineseSimplified:
				LocalizationManager.CurrentLanguage = "Chinese (Simplified)";
				break;
			case SystemLanguage.ChineseTraditional:
				LocalizationManager.CurrentLanguage = "Chinese (Traditional)";
				break;
			}
		}

		private void SetCustom(int customNo)
		{
			bool flag = false;
			switch (customNo)
			{
			case 0:
			{
				TextAsset textAsset = (TextAsset)Resources.Load("Localization", typeof(TextAsset));
				foreach (LanguageSource source in LocalizationManager.Sources)
				{
					char separator2 = ',';
					string value2 = source.Import_CSV(string.Empty, textAsset.text, eSpreadsheetUpdateMode.Replace, separator2);
					if (string.IsNullOrEmpty(value2))
					{
					}
				}
				if (LocalizationManager.UpdateSources())
				{
					SetSubtitles((SystemLanguage)Manager.Config.LanguageData.language);
				}
				break;
			}
			case 1:
			{
				string path = Application.dataPath + "/../Localization/CustomLocalization.csv";
				if (!File.Exists(path))
				{
					break;
				}
				string cSVstring = LocalizationReader.ReadCSVfile(path, Encoding.UTF8);
				foreach (LanguageSource source2 in LocalizationManager.Sources)
				{
					char separator = ',';
					string value = source2.Import_CSV(string.Empty, cSVstring, eSpreadsheetUpdateMode.Replace, separator);
					if (string.IsNullOrEmpty(value))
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
			}
		}
	}
}
