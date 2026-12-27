using Manager;
using UnityEngine;
using UnityStandardAssets.CinematicEffects;
using UnityStandardAssets.ImageEffects;

namespace VRKanojo
{
	[DisallowMultipleComponent]
	public class ConfigEffector : MonoBehaviour
	{
		public SSAOPro SSAOPro_;

		public Bloom Bloom_;

		public LensAberrations LensAberrations_;

		public TonemappingColorGrading TonemappingColorGrading_;

		public AntiAliasing AntiAliasing_;

		public ColorSuite ColorSuite_;

		public SunShafts SunShafts_;

		public AlloyDeferredRendererPlus AlloyDeferredRendererPlus_;

		private TonemappingColorGrading.TonemappingSettings TonemappingSettings_;

		private bool[] DefaultEnables = new bool[8];

		private bool powerDisableFlag;

		public void Load(string fileName)
		{
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<CameraEffectInfoData>("camera/00.unity3d", fileName, string.Empty);
			if (assetBundleLoadAssetOperation != null && !assetBundleLoadAssetOperation.IsEmpty())
			{
				CameraEffectInfoData asset = assetBundleLoadAssetOperation.GetAsset<CameraEffectInfoData>();
				if (null != asset)
				{
					SetTransforms(asset);
				}
				else
				{
					Debug.Log("False Load Pose : camera/00.unity3d:" + fileName);
				}
			}
			AssetBundleManager.UnloadAssetBundle("camera/00.unity3d");
		}

		private void SetTransforms(CameraEffectInfoData data)
		{
			data.GetColorSuite(ColorSuite_);
			Manager.Config.ImageEffectData.IsColorSuite_ = ColorSuite_.enabled;
			Manager.Config.ImageEffectData.ColorSuitetoneMapping = ColorSuite_.toneMapping;
			Manager.Config.ImageEffectData.colorTemp = ColorSuite_.colorTemp;
			Manager.Config.ImageEffectData.colorTint = ColorSuite_.colorTint;
			Manager.Config.ImageEffectData.saturation = ColorSuite_.saturation;
			Manager.Config.ImageEffectData.fadeColor = ColorSuite_.fadeColor;
			Manager.Config.ImageEffectData.ditherMode = (int)ColorSuite_.ditherMode;
			data.GetSunShats(SunShafts_);
			Manager.Config.ImageEffectData.IsSunShafts = SunShafts_.enabled;
			Manager.Config.ImageEffectData.resolution = (int)SunShafts_.resolution;
			Manager.Config.ImageEffectData.screenBlendMode = (int)SunShafts_.screenBlendMode;
			Manager.Config.ImageEffectData.radialBlurIterations = SunShafts_.radialBlurIterations;
			Manager.Config.ImageEffectData.sunColor = SunShafts_.sunColor;
			Manager.Config.ImageEffectData.sunThreshold = SunShafts_.sunThreshold;
			Manager.Config.ImageEffectData.sunShaftBlurRadius = SunShafts_.sunShaftBlurRadius;
			Manager.Config.ImageEffectData.sunShaftIntensity = SunShafts_.sunShaftIntensity;
			data.GetAntiAliasing(AntiAliasing_);
			Manager.Config.ImageEffectData.IsSMAA = AntiAliasing_.enabled;
			Manager.Config.ImageEffectData.AntiMethod = AntiAliasing_.method;
			data.GetSSAOPro(SSAOPro_);
			Manager.Config.ImageEffectData.IsSSAO = SSAOPro_.enabled;
			Manager.Config.ImageEffectData.SSAOSampleCount_ = (int)SSAOPro_.Samples;
			Manager.Config.ImageEffectData.Downsampling = SSAOPro_.Downsampling;
			Manager.Config.ImageEffectData.Radius = SSAOPro_.Radius;
			Manager.Config.ImageEffectData.Intensity = SSAOPro_.Intensity;
			Manager.Config.ImageEffectData.Distance = SSAOPro_.Distance;
			Manager.Config.ImageEffectData.Bias = SSAOPro_.Bias;
			Manager.Config.ImageEffectData.LumContribution = SSAOPro_.LumContribution;
			Manager.Config.ImageEffectData.OcclusionColor = SSAOPro_.OcclusionColor;
			data.GetBloom(Bloom_);
			Manager.Config.ImageEffectData.IsBloom = Bloom_.enabled;
			Manager.Config.ImageEffectData.threshold = Bloom_.settings.threshold;
			Manager.Config.ImageEffectData.softKnee = Bloom_.settings.softKnee;
			Manager.Config.ImageEffectData.radius = Bloom_.settings.radius;
			Manager.Config.ImageEffectData.intensity = Bloom_.settings.intensity;
			Manager.Config.ImageEffectData.highQuality = Bloom_.settings.highQuality;
			Manager.Config.ImageEffectData.antiFlicker = Bloom_.settings.antiFlicker;
			data.GetTonemappingColorGrading(TonemappingColorGrading_);
			Manager.Config.ImageEffectData.IsTonemapping = TonemappingColorGrading_.tonemapping.enabled;
			Manager.Config.ImageEffectData.exposure = TonemappingColorGrading_.tonemapping.exposure;
			Manager.Config.ImageEffectData.Tonemappingtonemapper = (int)TonemappingColorGrading_.tonemapping.tonemapper;
			data.GetLensAberrations(LensAberrations_);
			Manager.Config.ImageEffectData.IsDistortion = LensAberrations_.distortion.enabled;
			Manager.Config.ImageEffectData.IsVignette = LensAberrations_.vignette.enabled;
			Manager.Config.ImageEffectData.VignetteIntensity = LensAberrations_.vignette.intensity;
			Manager.Config.ImageEffectData.smoothness = LensAberrations_.vignette.smoothness;
			Manager.Config.ImageEffectData.roundness = LensAberrations_.vignette.roundness;
			Manager.Config.ImageEffectData.blur = LensAberrations_.vignette.blur;
			Manager.Config.ImageEffectData.desaturate = LensAberrations_.vignette.desaturate;
			Manager.Config.ImageEffectData.IsChromaticAberration = LensAberrations_.chromaticAberration.enabled;
			Manager.Config.ImageEffectData.amount = LensAberrations_.chromaticAberration.amount;
			data.GetAlloyDeferredRendererPlus(AlloyDeferredRendererPlus_);
		}

		private void SetEffectFromCustom()
		{
			if ((bool)SSAOPro_)
			{
				if (Manager.Config.ImageEffectData.IsSSAO != SSAOPro_.enabled)
				{
					SSAOPro_.enabled = Manager.Config.ImageEffectData.IsSSAO;
				}
				SSAOPro_.Samples = (SSAOPro.SampleCount)Manager.Config.ImageEffectData.SSAOSampleCount_;
				SSAOPro_.Downsampling = Manager.Config.ImageEffectData.Downsampling;
				SSAOPro_.Intensity = Manager.Config.ImageEffectData.Intensity;
				SSAOPro_.Radius = Manager.Config.ImageEffectData.Radius;
				SSAOPro_.Distance = Manager.Config.ImageEffectData.Distance;
				SSAOPro_.Bias = Manager.Config.ImageEffectData.Bias;
				SSAOPro_.LumContribution = Manager.Config.ImageEffectData.LumContribution;
			}
			if ((bool)Bloom_)
			{
				if ((bool)Bloom_ && Manager.Config.ImageEffectData.IsBloom != Bloom_.enabled)
				{
					Bloom_.enabled = Manager.Config.ImageEffectData.IsBloom;
				}
				Bloom_.settings.threshold = Manager.Config.ImageEffectData.threshold;
				Bloom_.settings.softKnee = Manager.Config.ImageEffectData.softKnee;
				Bloom_.settings.radius = Manager.Config.ImageEffectData.radius;
				Bloom_.settings.intensity = Manager.Config.ImageEffectData.intensity;
				Bloom_.settings.highQuality = Manager.Config.ImageEffectData.highQuality;
				Bloom_.settings.antiFlicker = Manager.Config.ImageEffectData.antiFlicker;
			}
			if ((bool)LensAberrations_)
			{
				if (Manager.Config.ImageEffectData.IsDistortion != LensAberrations_.distortion.enabled)
				{
					LensAberrations_.distortion.enabled = Manager.Config.ImageEffectData.IsDistortion;
				}
				if (Manager.Config.ImageEffectData.IsVignette != LensAberrations_.vignette.enabled)
				{
					LensAberrations_.vignette.enabled = Manager.Config.ImageEffectData.IsVignette;
				}
				LensAberrations_.vignette.intensity = Manager.Config.ImageEffectData.VignetteIntensity;
				LensAberrations_.vignette.smoothness = Manager.Config.ImageEffectData.smoothness;
				LensAberrations_.vignette.roundness = Manager.Config.ImageEffectData.roundness;
				LensAberrations_.vignette.blur = Manager.Config.ImageEffectData.blur;
				LensAberrations_.vignette.desaturate = Manager.Config.ImageEffectData.desaturate;
				if (Manager.Config.ImageEffectData.IsChromaticAberration != LensAberrations_.chromaticAberration.enabled)
				{
					LensAberrations_.chromaticAberration.enabled = Manager.Config.ImageEffectData.IsChromaticAberration;
				}
				LensAberrations_.chromaticAberration.amount = Manager.Config.ImageEffectData.amount;
			}
			if ((bool)TonemappingColorGrading_)
			{
				if (Manager.Config.ImageEffectData.IsTonemapping != TonemappingSettings_.enabled)
				{
					TonemappingSettings_.enabled = Manager.Config.ImageEffectData.IsTonemapping;
				}
				TonemappingSettings_.tonemapper = (TonemappingColorGrading.Tonemapper)Manager.Config.ImageEffectData.Tonemappingtonemapper;
				TonemappingSettings_.exposure = Manager.Config.ImageEffectData.exposure;
				TonemappingColorGrading_.tonemapping = TonemappingSettings_;
			}
			if ((bool)AntiAliasing_)
			{
				if (Manager.Config.ImageEffectData.IsSMAA != AntiAliasing_.enabled)
				{
					AntiAliasing_.enabled = Manager.Config.ImageEffectData.IsSMAA;
				}
				AntiAliasing_.method = Manager.Config.ImageEffectData.AntiMethod;
			}
			if ((bool)ColorSuite_ && Manager.Config.ImageEffectData.IsColorSuite_ != ColorSuite_.enabled)
			{
				ColorSuite_.enabled = Manager.Config.ImageEffectData.IsColorSuite_;
			}
			if ((bool)SunShafts_ && Manager.Config.ImageEffectData.IsSunShafts != SunShafts_.enabled)
			{
				SunShafts_.enabled = Manager.Config.ImageEffectData.IsSunShafts;
			}
		}

		private void Refresh()
		{
			Set_Quality();
		}

		public void Set_Quality()
		{
			Manager.Config.ImageEffectData.SetQuality(Manager.Config.ImageEffectData.Quality_);
			if (!Manager.Config.ImageEffectData.CustomEffectEnable)
			{
				Load("Setting_" + Manager.Config.ImageEffectData.Quality_);
			}
			else
			{
				SetEffectFromCustom();
			}
			if (Singleton<Scene>.IsInstance())
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.inspectorOBJ_.NodeEffect_.SetParam();
			}
		}

		private void Reset()
		{
			if (null == SSAOPro_)
			{
				SSAOPro_ = GetComponent<SSAOPro>();
			}
			if (null == Bloom_)
			{
				Bloom_ = GetComponent<Bloom>();
			}
			if (null == LensAberrations_)
			{
				LensAberrations_ = GetComponent<LensAberrations>();
			}
			if (null == TonemappingColorGrading_)
			{
				TonemappingColorGrading_ = GetComponent<TonemappingColorGrading>();
			}
			if (null == AntiAliasing_)
			{
				AntiAliasing_ = GetComponent<AntiAliasing>();
			}
			if (null == ColorSuite_)
			{
				ColorSuite_ = GetComponent<ColorSuite>();
			}
			if (null == SunShafts_)
			{
				SunShafts_ = GetComponent<SunShafts>();
			}
		}

		private void Awake()
		{
			if (null == ColorSuite_)
			{
				ColorSuite_ = base.gameObject.AddComponent<ColorSuite>();
			}
			if (null == TonemappingColorGrading_)
			{
				TonemappingColorGrading_ = base.gameObject.AddComponent<TonemappingColorGrading>();
			}
			if (null == Bloom_)
			{
				Bloom_ = base.gameObject.AddComponent<Bloom>();
			}
			if (null == LensAberrations_)
			{
				LensAberrations_ = base.gameObject.AddComponent<LensAberrations>();
			}
			if (null == AntiAliasing_)
			{
				AntiAliasing_ = base.gameObject.AddComponent<AntiAliasing>();
			}
			if (null == SSAOPro_)
			{
				SSAOPro_ = base.gameObject.AddComponent<SSAOPro>();
			}
			if (null == SunShafts_)
			{
				SunShafts_ = base.gameObject.AddComponent<SunShafts>();
				GameObject gameObject = GameObject.FindGameObjectWithTag("SunShaftLight");
				if (null != gameObject)
				{
					SunShafts_.sunTransform = gameObject.transform;
				}
			}
			if (null == AlloyDeferredRendererPlus_)
			{
				AlloyDeferredRendererPlus_ = base.gameObject.AddComponent<AlloyDeferredRendererPlus>();
				AlloyDeferredRendererPlus_.SkinLut = (Texture2D)Resources.Load("AlloyShader/DiffuseScatteringOnRing", typeof(Texture2D));
			}
		}

		private void Start()
		{
			if ((bool)TonemappingColorGrading_)
			{
				TonemappingSettings_ = TonemappingColorGrading_.tonemapping;
			}
			if (!powerDisableFlag)
			{
				Refresh();
			}
		}

		private void Update()
		{
			if (Singleton<Manager.Config>.IsInstance() && !powerDisableFlag && GlobalVRKanojo.UpdateEffectEnable_)
			{
				GlobalVRKanojo.UpdateEffectEnable_ = false;
				Refresh();
			}
		}

		public void SetPowerDisableFlag(bool flag_)
		{
			powerDisableFlag = flag_;
		}

		public void EffectAllDisable()
		{
			if (!powerDisableFlag)
			{
				if ((bool)SSAOPro_)
				{
					DefaultEnables[0] = SSAOPro_.enabled;
					SSAOPro_.enabled = false;
				}
				if ((bool)Bloom_)
				{
					DefaultEnables[1] = Bloom_.enabled;
					Bloom_.enabled = false;
				}
				if ((bool)LensAberrations_)
				{
					DefaultEnables[2] = LensAberrations_.distortion.enabled;
					LensAberrations_.distortion.enabled = false;
					DefaultEnables[3] = LensAberrations_.vignette.enabled;
					LensAberrations_.vignette.enabled = false;
					DefaultEnables[4] = LensAberrations_.chromaticAberration.enabled;
					LensAberrations_.chromaticAberration.enabled = false;
				}
				if ((bool)AntiAliasing_)
				{
					DefaultEnables[5] = AntiAliasing_.enabled;
					AntiAliasing_.enabled = false;
				}
				if ((bool)ColorSuite_)
				{
					DefaultEnables[6] = ColorSuite_.enabled;
					ColorSuite_.enabled = false;
				}
				if ((bool)SunShafts_)
				{
					DefaultEnables[0] = SunShafts_.enabled;
					SunShafts_.enabled = false;
				}
				powerDisableFlag = true;
			}
		}

		public void EffectAllReset()
		{
			powerDisableFlag = false;
			if ((bool)SSAOPro_)
			{
				SSAOPro_.enabled = DefaultEnables[0];
			}
			if ((bool)Bloom_)
			{
				Bloom_.enabled = DefaultEnables[1];
			}
			if ((bool)LensAberrations_)
			{
				LensAberrations_.distortion.enabled = DefaultEnables[2];
				LensAberrations_.vignette.enabled = DefaultEnables[3];
				LensAberrations_.chromaticAberration.enabled = DefaultEnables[4];
			}
			if ((bool)AntiAliasing_)
			{
				AntiAliasing_.enabled = DefaultEnables[5];
			}
			if ((bool)ColorSuite_)
			{
				ColorSuite_.enabled = DefaultEnables[6];
			}
			if ((bool)SunShafts_)
			{
				SunShafts_.enabled = DefaultEnables[0];
			}
		}
	}
}
