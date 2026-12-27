using System;
using UnityEngine;
using UnityStandardAssets.CinematicEffects;
using UnityStandardAssets.ImageEffects;

public class CameraEffectInfoData : ScriptableObject
{
	[Serializable]
	public struct SaveInfoData
	{
		public string transName;

		public bool ColorSuiteEnable;

		public float colorTemp;

		public float colorTint;

		public bool toneMapping;

		public float exposure;

		public float saturation;

		public AnimationCurve redCurve;

		public AnimationCurve greenCurve;

		public AnimationCurve blueCurve;

		public AnimationCurve rgbCurve;

		public Color fadeColor;

		public float forceFade;

		public ColorSuite.DitherMode ditherMode;

		public bool SunShaftsEnable;

		public SunShafts.SunShaftsResolution resolution;

		public SunShafts.ShaftsScreenBlendMode screenBlendMode;

		public int radialBlurIterations;

		public Color sunColor;

		public Color sunThreshold;

		public float sunShaftBlurRadius;

		public float sunShaftIntensity;

		public bool AntiAliasingEnable;

		public int method;

		public bool SSAOProEnable;

		public Texture2D NoiseTexture_;

		public bool UseHighPrecisionDepthMap_;

		public SSAOPro.SampleCount Samples_;

		public int Downsampling_;

		public float Radius_;

		public float Intensity_;

		public float Distance_;

		public float Bias_;

		public float LumContribution_;

		public Color OcclusionColor_;

		public float CutoffDistance_;

		public float CutoffFalloff_;

		public SSAOPro.BlurMode Blur_;

		public bool BlurDownsampling_;

		public int BlurPasses_;

		public float BlurBilateralThreshold_;

		public bool DebugAO_;

		public bool BloomEnable;

		public Bloom.Settings settings;

		public bool TonemappingColorGradingEnable;

		public bool histogramRefreshOnPlay;

		public TonemappingColorGrading.EyeAdaptationSettings EyeAdaptationSettings_;

		public TonemappingColorGrading.TonemappingSettings TonemappingSettings_;

		public TonemappingColorGrading.ColorGradingSettings ColorGradingSettings_;

		public bool LensAberrationsEnable;

		public LensAberrations.DistortionSettings DistortionSettings;

		public LensAberrations.VignetteSettings VignetteSettings_;

		public LensAberrations.ChromaticAberrationSettings ChromaticAberrationSettings_;

		public bool AlloyDeferredRendererPlusEnable;

		public AlloyDeferredRendererPlus.SkinSettingsData SkinSettingsData_;

		public AlloyDeferredRendererPlus.TransmissionSettingsData TransmissionSettingsData_;

		public bool SelfShadowEnable;

		public int ShadowQuality;
	}

	public SaveInfoData SaveInfoData_;

	public void SetColorSuite(ColorSuite val)
	{
		SaveInfoData_.ColorSuiteEnable = val.enabled;
		SaveInfoData_.colorTemp = val.colorTemp;
		SaveInfoData_.colorTint = val.colorTint;
		SaveInfoData_.toneMapping = val.toneMapping;
		SaveInfoData_.exposure = val.exposure;
		SaveInfoData_.saturation = val.saturation;
		SaveInfoData_.redCurve = val.redCurve;
		SaveInfoData_.greenCurve = val.greenCurve;
		SaveInfoData_.blueCurve = val.blueCurve;
		SaveInfoData_.rgbCurve = val.rgbCurve;
		SaveInfoData_.fadeColor = val.fadeColor;
		SaveInfoData_.forceFade = val.forceFade;
		SaveInfoData_.ditherMode = val.ditherMode;
	}

	public void GetColorSuite(ColorSuite val)
	{
		val.enabled = SaveInfoData_.ColorSuiteEnable;
		val.colorTemp = SaveInfoData_.colorTemp;
		val.colorTint = SaveInfoData_.colorTint;
		val.toneMapping = SaveInfoData_.toneMapping;
		val.exposure = SaveInfoData_.exposure;
		val.saturation = SaveInfoData_.saturation;
		val.redCurve = SaveInfoData_.redCurve;
		val.greenCurve = SaveInfoData_.greenCurve;
		val.blueCurve = SaveInfoData_.blueCurve;
		val.rgbCurve = SaveInfoData_.rgbCurve;
		val.fadeColor = SaveInfoData_.fadeColor;
		val.forceFade = SaveInfoData_.forceFade;
		val.ditherMode = SaveInfoData_.ditherMode;
	}

	public void SetAntiAliasing(AntiAliasing val)
	{
		SaveInfoData_.AntiAliasingEnable = val.enabled;
		SaveInfoData_.method = val.method;
	}

	public void GetAntiAliasing(AntiAliasing val)
	{
		val.enabled = SaveInfoData_.AntiAliasingEnable;
		val.method = SaveInfoData_.method;
	}

	public void SetSSAOPro(SSAOPro val)
	{
		SaveInfoData_.SSAOProEnable = val.enabled;
		SaveInfoData_.NoiseTexture_ = val.NoiseTexture;
		SaveInfoData_.UseHighPrecisionDepthMap_ = val.UseHighPrecisionDepthMap;
		SaveInfoData_.Samples_ = val.Samples;
		SaveInfoData_.Downsampling_ = val.Downsampling;
		SaveInfoData_.Radius_ = val.Radius;
		SaveInfoData_.Intensity_ = val.Intensity;
		SaveInfoData_.Distance_ = val.Distance;
		SaveInfoData_.Bias_ = val.Bias;
		SaveInfoData_.LumContribution_ = val.LumContribution;
		SaveInfoData_.OcclusionColor_ = val.OcclusionColor;
		SaveInfoData_.CutoffDistance_ = val.CutoffDistance;
		SaveInfoData_.CutoffFalloff_ = val.CutoffFalloff;
		SaveInfoData_.Blur_ = val.Blur;
		SaveInfoData_.BlurDownsampling_ = val.BlurDownsampling;
		SaveInfoData_.BlurPasses_ = val.BlurPasses;
		SaveInfoData_.BlurBilateralThreshold_ = val.BlurBilateralThreshold;
		SaveInfoData_.DebugAO_ = val.DebugAO;
	}

	public void GetSSAOPro(SSAOPro val)
	{
		val.enabled = SaveInfoData_.SSAOProEnable;
		val.NoiseTexture = SaveInfoData_.NoiseTexture_;
		val.UseHighPrecisionDepthMap = SaveInfoData_.UseHighPrecisionDepthMap_;
		val.Samples = SaveInfoData_.Samples_;
		val.Downsampling = SaveInfoData_.Downsampling_;
		val.Radius = SaveInfoData_.Radius_;
		val.Intensity = SaveInfoData_.Intensity_;
		val.Distance = SaveInfoData_.Distance_;
		val.Bias = SaveInfoData_.Bias_;
		val.LumContribution = SaveInfoData_.LumContribution_;
		val.OcclusionColor = SaveInfoData_.OcclusionColor_;
		val.CutoffDistance = SaveInfoData_.CutoffDistance_;
		val.CutoffFalloff = SaveInfoData_.CutoffFalloff_;
		val.Blur = SaveInfoData_.Blur_;
		val.BlurDownsampling = SaveInfoData_.BlurDownsampling_;
		val.BlurPasses = SaveInfoData_.BlurPasses_;
		val.BlurBilateralThreshold = SaveInfoData_.BlurBilateralThreshold_;
		val.DebugAO = SaveInfoData_.DebugAO_;
	}

	public void SetBloom(Bloom val)
	{
		SaveInfoData_.BloomEnable = val.enabled;
		SaveInfoData_.settings = val.settings;
	}

	public void GetBloom(Bloom val)
	{
		val.enabled = SaveInfoData_.BloomEnable;
		val.settings = SaveInfoData_.settings;
	}

	public void SetTonemappingColorGrading(TonemappingColorGrading val)
	{
		SaveInfoData_.TonemappingColorGradingEnable = val.enabled;
		SaveInfoData_.EyeAdaptationSettings_ = val.eyeAdaptation;
		SaveInfoData_.TonemappingSettings_ = val.tonemapping;
		SaveInfoData_.ColorGradingSettings_ = val.colorGrading;
	}

	public void GetTonemappingColorGrading(TonemappingColorGrading val)
	{
		val.enabled = SaveInfoData_.TonemappingColorGradingEnable;
		val.eyeAdaptation = SaveInfoData_.EyeAdaptationSettings_;
		val.tonemapping = SaveInfoData_.TonemappingSettings_;
		val.colorGrading = SaveInfoData_.ColorGradingSettings_;
	}

	public void SetSelfShadow(bool flag, int sq_)
	{
		SaveInfoData_.SelfShadowEnable = flag;
		SaveInfoData_.ShadowQuality = sq_;
	}

	public bool GetSelfShadow()
	{
		return SaveInfoData_.SelfShadowEnable;
	}

	public int GetSelfShadowQuality()
	{
		return SaveInfoData_.ShadowQuality;
	}

	public void SetAlloyDeferredRendererPlus(AlloyDeferredRendererPlus val)
	{
		SaveInfoData_.AlloyDeferredRendererPlusEnable = val.enabled;
		SaveInfoData_.SkinSettingsData_ = val.SkinSettings;
		SaveInfoData_.TransmissionSettingsData_ = val.TransmissionSettings;
	}

	public void GetAlloyDeferredRendererPlus(AlloyDeferredRendererPlus val)
	{
		val.enabled = SaveInfoData_.AlloyDeferredRendererPlusEnable;
		val.SkinSettings = SaveInfoData_.SkinSettingsData_;
		val.TransmissionSettings = SaveInfoData_.TransmissionSettingsData_;
	}

	public void SetLensAberrations(LensAberrations val)
	{
		SaveInfoData_.LensAberrationsEnable = val.enabled;
		SaveInfoData_.DistortionSettings = val.distortion;
		SaveInfoData_.VignetteSettings_ = val.vignette;
		SaveInfoData_.ChromaticAberrationSettings_ = val.chromaticAberration;
	}

	public void GetLensAberrations(LensAberrations val)
	{
		val.enabled = SaveInfoData_.LensAberrationsEnable;
		val.distortion = SaveInfoData_.DistortionSettings;
		val.vignette = SaveInfoData_.VignetteSettings_;
		val.chromaticAberration = SaveInfoData_.ChromaticAberrationSettings_;
	}

	public void SetSunShats(SunShafts val)
	{
		SaveInfoData_.SunShaftsEnable = val.enabled;
		SaveInfoData_.resolution = val.resolution;
		SaveInfoData_.screenBlendMode = val.screenBlendMode;
		SaveInfoData_.radialBlurIterations = val.radialBlurIterations;
		SaveInfoData_.sunColor = val.sunColor;
		SaveInfoData_.sunThreshold = val.sunThreshold;
		SaveInfoData_.sunShaftBlurRadius = val.sunShaftBlurRadius;
		SaveInfoData_.sunShaftIntensity = val.sunShaftIntensity;
	}

	public void GetSunShats(SunShafts val)
	{
		val.enabled = SaveInfoData_.SunShaftsEnable;
		val.resolution = SaveInfoData_.resolution;
		val.screenBlendMode = SaveInfoData_.screenBlendMode;
		val.radialBlurIterations = SaveInfoData_.radialBlurIterations;
		val.sunColor = SaveInfoData_.sunColor;
		val.sunThreshold = SaveInfoData_.sunThreshold;
		val.sunShaftBlurRadius = SaveInfoData_.sunShaftBlurRadius;
		val.sunShaftIntensity = SaveInfoData_.sunShaftIntensity;
	}
}
