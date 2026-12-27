using UnityEngine;
using net.krej.Singleton;

namespace net.krej.AutoQualityChooser
{
	public class QualityChanger
	{
		private int currQuality = -1;

		public string currentQuality;

		public void IncreaseQuality()
		{
			AddToQuality(1);
		}

		public void DecreaseQuality()
		{
			AddToQuality(-1);
		}

		private void AddToQuality(int amount)
		{
			if (net.krej.Singleton.Singleton<AutoQualityChooser>.Instance.settings.disableAfterManualQualityChange && currQuality >= 0 && currQuality != QualitySettings.GetQualityLevel())
			{
				net.krej.Singleton.Singleton<AutoQualityChooser>.Instance.enabled = false;
				return;
			}
			currQuality = QualitySettings.GetQualityLevel();
			SetQuality(currQuality + amount);
		}

		public void SetQuality(int value)
		{
			if (value < 0)
			{
				return;
			}
			if (value >= QualitySettings.names.Length)
			{
				value = QualitySettings.names.Length - 1;
			}
			currQuality = QualitySettings.GetQualityLevel();
			if (value != currQuality)
			{
				QualitySettings.SetQualityLevel(value, false);
				currQuality = QualitySettings.GetQualityLevel();
				currentQuality = string.Empty + currQuality + " (" + QualitySettings.names[currQuality] + ")";
				if (net.krej.Singleton.Singleton<AutoQualityChooser>.Instance.onQualityChange != null)
				{
					net.krej.Singleton.Singleton<AutoQualityChooser>.Instance.onQualityChange.Invoke();
				}
			}
			else
			{
				currentQuality = string.Empty + currQuality + " (" + QualitySettings.names[currQuality] + ")";
			}
		}

		public static string GetCurrentQualityName()
		{
			int qualityLevel = QualitySettings.GetQualityLevel();
			return string.Format("{0}/{1}: {2}", qualityLevel + 1, QualitySettings.names.Length, QualitySettings.names[qualityLevel]);
		}
	}
}
