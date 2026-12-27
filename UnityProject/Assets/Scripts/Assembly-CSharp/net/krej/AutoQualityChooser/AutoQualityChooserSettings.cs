using System;

namespace net.krej.AutoQualityChooser
{
	[Serializable]
	public class AutoQualityChooserSettings
	{
		public bool disableAfterManualQualityChange = true;

		public int startQuality = -1;

		public int startQualityInUnityEditor = -1;

		public float minAcceptableFramerate = 20f;

		public int timeBeforeQualityDowngrade = 5;
	}
}
