using UnityEngine;
using UnityEngine.Events;
using net.krej.FPSCounter;
using net.krej.Singleton;

namespace net.krej.AutoQualityChooser
{
	[RequireComponent(typeof(FramerateCounter))]
	public class AutoQualityChooser : net.krej.Singleton.Singleton<AutoQualityChooser>
	{
		public UnityEvent onQualityChange;

		public AutoQualityChooserSettings settings = new AutoQualityChooserSettings();

		private FramerateCounter framerateCounter;

		public int secondsBeforeDecreasingQuality = 5;

		private readonly QualityChanger qualityChanger = new QualityChanger();

		private void Awake()
		{
			if (net.krej.Singleton.Singleton<AutoQualityChooser>.AreTooManyOnScene())
			{
				Object.Destroy(base.gameObject);
			}
		}

		private void Start()
		{
			framerateCounter = GetComponent<FramerateCounter>();
			SetProperStartQuality();
			framerateCounter.ResetTimeLeft();
			framerateCounter.onFramerateCalculated.AddListener(OnFramerateUpdated);
			ResetQualityDowngradeTimer();
		}

		private void SetProperStartQuality()
		{
			int num = settings.startQuality;
			if (num == -1)
			{
				num = QualitySettings.names.Length - 1;
			}
			qualityChanger.SetQuality(num);
		}

		private void ResetQualityDowngradeTimer()
		{
			secondsBeforeDecreasingQuality = settings.timeBeforeQualityDowngrade;
		}

		private void OnFramerateUpdated()
		{
			if (base.enabled)
			{
				if (IsFramerateTooLow())
				{
					secondsBeforeDecreasingQuality--;
				}
				else
				{
					ResetQualityDowngradeTimer();
				}
				if (secondsBeforeDecreasingQuality < 0)
				{
					DecreaseQuality();
				}
			}
		}

		private bool IsFramerateTooLow()
		{
			return framerateCounter.currentFrameRate < settings.minAcceptableFramerate;
		}

		private void DecreaseQuality()
		{
			qualityChanger.DecreaseQuality();
			ResetQualityDowngradeTimer();
		}
	}
}
