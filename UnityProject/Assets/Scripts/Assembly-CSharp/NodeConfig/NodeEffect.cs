using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.CinematicEffects;
using VRKanojo;

namespace NodeConfig
{
	public class NodeEffect : NodeBase
	{
		[SerializeField]
		[Header("SSAO-----------------------------------------")]
		private Switch SSAOSwitch;

		[SerializeField]
		private Text SSAOQualityText_;

		[SerializeField]
		private Button SSAOVeryLowButton_;

		[SerializeField]
		private Button SSAOLowButton_;

		[SerializeField]
		private Button SSAOMediumButton_;

		[SerializeField]
		private Button SSAOHighButton_;

		[SerializeField]
		private Button SSAOUltraButton_;

		[SerializeField]
		private Slider SSAODownsamplingSlider_;

		[SerializeField]
		private Text SSAODownsamplingText_;

		[SerializeField]
		private Slider SSAOIntensitySlider_;

		[SerializeField]
		private Text SSAOIntensityText_;

		[SerializeField]
		private Slider SSAORadiusSlider_;

		[SerializeField]
		private Text SSAORadiusText_;

		[SerializeField]
		private Slider SSAODistanceSlider_;

		[SerializeField]
		private Text SSAODistanceText_;

		[SerializeField]
		private Slider SSAOBiasSlider_;

		[SerializeField]
		private Text SSAOBiasText_;

		[SerializeField]
		private Slider SSAOLumContributionSlider_;

		[SerializeField]
		private Text SSAOLumContributionText_;

		[Header("Bloom-----------------------------------------")]
		[SerializeField]
		[Space(20f)]
		[Space(20f)]
		private Switch BloomSwitch;

		[SerializeField]
		private Slider BloomthresholdSlider_;

		[SerializeField]
		private Text BloomthresholdText_;

		[SerializeField]
		private Slider BloomsoftKneeSlider_;

		[SerializeField]
		private Text BloomsoftKneeText_;

		[SerializeField]
		private Slider BloomradiusSlider_;

		[SerializeField]
		private Text BloomradiusText_;

		[SerializeField]
		private Slider BloomintensitySlider_;

		[SerializeField]
		private Text BloomintensityText_;

		[SerializeField]
		private Switch BloomhighQualitySwitch;

		[SerializeField]
		private Switch BloomantiFlickerSwitch;

		[SerializeField]
		[Header("Vignette-----------------------------------------")]
		[Space(20f)]
		private Switch VignetteSwitch;

		[SerializeField]
		private Slider VignetteIntensitySlider_;

		[SerializeField]
		private Text VignetteIntensityText_;

		[SerializeField]
		private Slider VignettesmoothnessSlider_;

		[SerializeField]
		private Text VignettesmoothnessText_;

		[SerializeField]
		private Slider VignetteroundnessSlider_;

		[SerializeField]
		private Text VignetteroundnessText_;

		[SerializeField]
		private Slider VignetteblurSlider_;

		[SerializeField]
		private Text VignetteblurText_;

		[SerializeField]
		private Slider VignettedesaturateSlider_;

		[SerializeField]
		private Text VignettedesaturateText_;

		[SerializeField]
		[Header("ChromaticAberration-----------------------------------------")]
		[Space(20f)]
		private Switch ChromaticAberrationSwitch;

		[SerializeField]
		private Slider ChromaticAberrationAmountSlider_;

		[SerializeField]
		private Text ChromaticAberrationAmountText_;

		[SerializeField]
		[Space(20f)]
		[Header("Tonemapping-----------------------------------------")]
		private Switch TonemappingSwitch;

		[SerializeField]
		private Text TonemappingQualityText_;

		[SerializeField]
		private Slider TonemappingExposureSlider_;

		[SerializeField]
		private Text TonemappingExposureText_;

		[SerializeField]
		private Button TonemappingACESButton_;

		[SerializeField]
		private Button TonemappingHableButton_;

		[SerializeField]
		private Button TonemappingHejDawsonButton_;

		[SerializeField]
		private Button TonemappingPhotographicButton_;

		[SerializeField]
		private Button TonemappingReinhardButton_;

		[Space(20f)]
		[SerializeField]
		[Header("AntiAliasing-----------------------------------------")]
		private Switch AntiAliasingSwitch;

		[SerializeField]
		private Text AntiAliasingQualityText_;

		[SerializeField]
		private Button AntiAliasingSmaaButton_;

		[SerializeField]
		private Button AntiAliasingFxaaButton_;

		[Header("ColorSuite_-----------------------------------------")]
		[SerializeField]
		[Space(20f)]
		private Switch ColorSuiteSwitch;

		[Header("SunShafts-----------------------------------------")]
		[Space(20f)]
		[SerializeField]
		private Switch SunShaftsSwitch;

		private void OnValueChangeSSAO(bool value_)
		{
			Manager.Config.ImageEffectData.IsSSAO = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
			Debug.Log("___UpdateEffectEnable:true");
		}

		private void OnClickSSAOVeryLow()
		{
			Manager.Config.ImageEffectData.SSAOSampleCount_ = 0;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickSSAOLow()
		{
			Manager.Config.ImageEffectData.SSAOSampleCount_ = 1;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickSSAOMedium()
		{
			Manager.Config.ImageEffectData.SSAOSampleCount_ = 2;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickSSAOHigh()
		{
			Manager.Config.ImageEffectData.SSAOSampleCount_ = 3;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickSSAOUltra()
		{
			Manager.Config.ImageEffectData.SSAOSampleCount_ = 4;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeDownsampling(float value_)
		{
			Manager.Config.ImageEffectData.Downsampling = (int)value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeIntensity(float value_)
		{
			Manager.Config.ImageEffectData.Intensity = value_ * 0.1f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeRadius(float value_)
		{
			Manager.Config.ImageEffectData.Radius = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeDistance(float value_)
		{
			Manager.Config.ImageEffectData.Distance = value_ * 0.1f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeBias(float value_)
		{
			Manager.Config.ImageEffectData.Bias = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeLumContribution(float value_)
		{
			Manager.Config.ImageEffectData.LumContribution = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeBloom(bool value_)
		{
			Manager.Config.ImageEffectData.IsBloom = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangethreshold(float value_)
		{
			Manager.Config.ImageEffectData.threshold = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangesoftKnee(float value_)
		{
			Manager.Config.ImageEffectData.softKnee = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeradius(float value_)
		{
			Manager.Config.ImageEffectData.radius = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeintensity(float value_)
		{
			Manager.Config.ImageEffectData.intensity = value_ * 0.1f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangehighQuality(bool value_)
		{
			Manager.Config.ImageEffectData.highQuality = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeantiFlicker(bool value_)
		{
			Manager.Config.ImageEffectData.antiFlicker = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeVignette(bool value_)
		{
			Manager.Config.ImageEffectData.IsVignette = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeVignetteIntensity(float value_)
		{
			Manager.Config.ImageEffectData.VignetteIntensity = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangesmoothness(float value_)
		{
			Manager.Config.ImageEffectData.smoothness = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeroundness(float value_)
		{
			Manager.Config.ImageEffectData.roundness = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeblur(float value_)
		{
			Manager.Config.ImageEffectData.blur = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangedesaturate(float value_)
		{
			Manager.Config.ImageEffectData.desaturate = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeChromaticAberration(bool value_)
		{
			Manager.Config.ImageEffectData.IsChromaticAberration = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeAmount(float value_)
		{
			Manager.Config.ImageEffectData.amount = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeTonemapping(bool value_)
		{
			Manager.Config.ImageEffectData.IsTonemapping = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeExposure(float value_)
		{
			Manager.Config.ImageEffectData.exposure = value_ * 0.01f;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickTonemappingACES()
		{
			Manager.Config.ImageEffectData.Tonemappingtonemapper = 0;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickTonemappingHable()
		{
			Manager.Config.ImageEffectData.Tonemappingtonemapper = 2;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickTonemappingHejDawson()
		{
			Manager.Config.ImageEffectData.Tonemappingtonemapper = 3;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickTonemappingPhotograhic()
		{
			Manager.Config.ImageEffectData.Tonemappingtonemapper = 4;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickTonemappingReinhard()
		{
			Manager.Config.ImageEffectData.Tonemappingtonemapper = 5;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeAntiAliasing(bool value_)
		{
			Manager.Config.ImageEffectData.IsSMAA = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickAntiAliasingSmaa()
		{
			Manager.Config.ImageEffectData.AntiMethod = 0;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnClickAntiAliasingFxaa()
		{
			Manager.Config.ImageEffectData.AntiMethod = 1;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeColorSuite(bool value_)
		{
			Manager.Config.ImageEffectData.IsColorSuite_ = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		private void OnValueChangeSunShafts(bool value_)
		{
			Debug.Log("OnValueChangeSunShafts:" + value_);
			Manager.Config.ImageEffectData.IsSunShafts = value_;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = true;
		}

		public override void Init()
		{
			SetParam();
			SSAOSwitch.OnValueChanged.AddListener(OnValueChangeSSAO);
			SSAOVeryLowButton_.onClick.AddListener(OnClickSSAOVeryLow);
			SSAOLowButton_.onClick.AddListener(OnClickSSAOLow);
			SSAOMediumButton_.onClick.AddListener(OnClickSSAOMedium);
			SSAOHighButton_.onClick.AddListener(OnClickSSAOHigh);
			SSAOUltraButton_.onClick.AddListener(OnClickSSAOUltra);
			SSAODownsamplingSlider_.onValueChanged.AddListener(OnValueChangeDownsampling);
			SSAOIntensitySlider_.onValueChanged.AddListener(OnValueChangeIntensity);
			SSAORadiusSlider_.onValueChanged.AddListener(OnValueChangeRadius);
			SSAODistanceSlider_.onValueChanged.AddListener(OnValueChangeDistance);
			SSAOBiasSlider_.onValueChanged.AddListener(OnValueChangeBias);
			SSAOLumContributionSlider_.onValueChanged.AddListener(OnValueChangeLumContribution);
			BloomSwitch.OnValueChanged.AddListener(OnValueChangeBloom);
			BloomthresholdSlider_.onValueChanged.AddListener(OnValueChangethreshold);
			BloomsoftKneeSlider_.onValueChanged.AddListener(OnValueChangesoftKnee);
			BloomradiusSlider_.onValueChanged.AddListener(OnValueChangeradius);
			BloomintensitySlider_.onValueChanged.AddListener(OnValueChangeintensity);
			BloomhighQualitySwitch.OnValueChanged.AddListener(OnValueChangehighQuality);
			BloomantiFlickerSwitch.OnValueChanged.AddListener(OnValueChangeantiFlicker);
			VignetteSwitch.OnValueChanged.AddListener(OnValueChangeVignette);
			VignetteIntensitySlider_.onValueChanged.AddListener(OnValueChangeVignetteIntensity);
			VignettesmoothnessSlider_.onValueChanged.AddListener(OnValueChangesmoothness);
			VignetteroundnessSlider_.onValueChanged.AddListener(OnValueChangeroundness);
			VignetteblurSlider_.onValueChanged.AddListener(OnValueChangeblur);
			VignettedesaturateSlider_.onValueChanged.AddListener(OnValueChangedesaturate);
			ChromaticAberrationSwitch.OnValueChanged.AddListener(OnValueChangeChromaticAberration);
			ChromaticAberrationAmountSlider_.onValueChanged.AddListener(OnValueChangeAmount);
			TonemappingSwitch.OnValueChanged.AddListener(OnValueChangeTonemapping);
			TonemappingExposureSlider_.onValueChanged.AddListener(OnValueChangeExposure);
			TonemappingACESButton_.onClick.AddListener(OnClickTonemappingACES);
			TonemappingHableButton_.onClick.AddListener(OnClickTonemappingHable);
			TonemappingHejDawsonButton_.onClick.AddListener(OnClickTonemappingHejDawson);
			TonemappingPhotographicButton_.onClick.AddListener(OnClickTonemappingPhotograhic);
			TonemappingReinhardButton_.onClick.AddListener(OnClickTonemappingReinhard);
			AntiAliasingSwitch.OnValueChanged.AddListener(OnValueChangeAntiAliasing);
			AntiAliasingSmaaButton_.onClick.AddListener(OnClickAntiAliasingSmaa);
			AntiAliasingFxaaButton_.onClick.AddListener(OnClickAntiAliasingFxaa);
			ColorSuiteSwitch.OnValueChanged.AddListener(OnValueChangeColorSuite);
			SunShaftsSwitch.OnValueChanged.AddListener(OnValueChangeSunShafts);
		}

		public override void SetParam()
		{
			SSAOSwitch.IsOn = Manager.Config.ImageEffectData.IsSSAO;
			SSAOQualityText_.text = ((SSAOPro.SampleCount)Manager.Config.ImageEffectData.SSAOSampleCount_).ToString();
			SSAODownsamplingSlider_.value = Manager.Config.ImageEffectData.Downsampling;
			SSAODownsamplingText_.text = SSAODownsamplingSlider_.value.ToString();
			SSAOIntensitySlider_.value = Manager.Config.ImageEffectData.Intensity * 10f;
			SSAOIntensityText_.text = SSAOIntensitySlider_.value.ToString();
			SSAORadiusSlider_.value = Manager.Config.ImageEffectData.Radius * 100f;
			SSAORadiusText_.text = SSAORadiusSlider_.value.ToString();
			SSAODistanceSlider_.value = Manager.Config.ImageEffectData.Distance * 10f;
			SSAODistanceText_.text = SSAODistanceSlider_.value.ToString();
			SSAOBiasSlider_.value = Manager.Config.ImageEffectData.Bias * 100f;
			SSAOBiasText_.text = SSAOBiasSlider_.value.ToString();
			SSAOLumContributionSlider_.value = Manager.Config.ImageEffectData.LumContribution * 100f;
			SSAOLumContributionText_.text = SSAOLumContributionSlider_.value.ToString();
			BloomSwitch.IsOn = Manager.Config.ImageEffectData.IsBloom;
			BloomthresholdSlider_.value = Manager.Config.ImageEffectData.threshold * 100f;
			BloomthresholdText_.text = BloomthresholdSlider_.value.ToString();
			BloomsoftKneeSlider_.value = Manager.Config.ImageEffectData.softKnee * 100f;
			BloomsoftKneeText_.text = BloomsoftKneeSlider_.value.ToString();
			BloomradiusSlider_.value = Manager.Config.ImageEffectData.radius * 100f;
			BloomradiusText_.text = BloomradiusSlider_.value.ToString();
			BloomintensitySlider_.value = Manager.Config.ImageEffectData.intensity * 10f;
			BloomintensityText_.text = BloomintensitySlider_.value.ToString();
			BloomhighQualitySwitch.IsOn = Manager.Config.ImageEffectData.highQuality;
			BloomantiFlickerSwitch.IsOn = Manager.Config.ImageEffectData.antiFlicker;
			VignetteSwitch.IsOn = Manager.Config.ImageEffectData.IsVignette;
			VignetteIntensitySlider_.value = Manager.Config.ImageEffectData.VignetteIntensity * 100f;
			VignetteIntensityText_.text = VignetteIntensitySlider_.value.ToString();
			VignettesmoothnessSlider_.value = Manager.Config.ImageEffectData.smoothness * 100f;
			VignettesmoothnessText_.text = VignettesmoothnessSlider_.value.ToString();
			VignetteroundnessSlider_.value = Manager.Config.ImageEffectData.roundness * 100f;
			VignetteroundnessText_.text = VignetteroundnessSlider_.value.ToString();
			VignetteblurSlider_.value = Manager.Config.ImageEffectData.blur * 100f;
			VignetteblurText_.text = VignetteblurSlider_.value.ToString();
			VignettedesaturateSlider_.value = Manager.Config.ImageEffectData.desaturate * 100f;
			VignettedesaturateText_.text = VignettedesaturateSlider_.value.ToString();
			ChromaticAberrationSwitch.IsOn = Manager.Config.ImageEffectData.IsChromaticAberration;
			ChromaticAberrationAmountSlider_.value = Manager.Config.ImageEffectData.amount * 100f;
			ChromaticAberrationAmountText_.text = ChromaticAberrationAmountSlider_.value.ToString();
			TonemappingSwitch.IsOn = Manager.Config.ImageEffectData.IsTonemapping;
			TonemappingQualityText_.text = ((TonemappingColorGrading.Tonemapper)Manager.Config.ImageEffectData.Tonemappingtonemapper).ToString();
			TonemappingExposureSlider_.value = Manager.Config.ImageEffectData.exposure * 100f;
			TonemappingExposureText_.text = TonemappingExposureSlider_.value.ToString();
			AntiAliasingSwitch.IsOn = Manager.Config.ImageEffectData.IsSMAA;
			AntiAliasingQualityText_.text = ((AntiAliasing.Method)Manager.Config.ImageEffectData.AntiMethod).ToString();
			ColorSuiteSwitch.IsOn = Manager.Config.ImageEffectData.IsColorSuite_;
			SunShaftsSwitch.IsOn = Manager.Config.ImageEffectData.IsSunShafts;
		}

		public void InitButton()
		{
			Manager.Config.ImageEffectData.SetDefault();
			SetParam();
		}
	}
}
