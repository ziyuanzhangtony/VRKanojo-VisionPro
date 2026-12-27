using Manager;
using UnityEngine;

namespace Config
{
	public class ImageEffectSystem : BaseSystem
	{
		public enum EffectKind
		{
			SSAO = 0,
			Bloom = 1,
			DepthOfField = 2,
			Distortion = 3,
			Vignette = 4,
			ChromaticAberration = 5,
			EyeAdaptation = 6,
			Tonemapping = 7,
			Lut = 8,
			ColorGrading = 9,
			SMAA = 10,
			ColorSuite_ = 11,
			SunShafts = 12,
			MAX = 13
		}

		public int Quality_ = 2;

		public bool CustomEffectEnable;

		public bool[] imageEffect_ = new bool[13];

		public int SSAOSampleCount_;

		public int Downsampling = 1;

		public float Radius = 0.12f;

		public float Intensity = 2.5f;

		public float Distance = 1f;

		public float Bias = 0.1f;

		public float LumContribution = 0.5f;

		public Color OcclusionColor = Color.black;

		public float threshold = 1f;

		public float softKnee = 0.15f;

		public float radius = 7f;

		public float intensity = 2f;

		public bool highQuality;

		public bool antiFlicker;

		public float VignetteIntensity = 1f;

		public float smoothness = 1f;

		public float roundness = 1f;

		public float blur = 0.4f;

		public float desaturate;

		public float amount = -1f;

		public float exposure = 1f;

		public int Tonemappingtonemapper;

		public int AntiMethod = 1;

		public bool ColorSuitetoneMapping;

		public float colorTemp = -0.056f;

		public float colorTint = 0.008f;

		public float saturation = 1.332f;

		public string redCurve;

		public string greenCurve;

		public string blueCurve;

		public string rgbCurve;

		public Color fadeColor = new Color(0f, 0f, 0f, 0f);

		public int ditherMode;

		public int resolution;

		public int screenBlendMode;

		public int radialBlurIterations = 2;

		public Color sunColor = Color.white;

		public Color sunThreshold = new Color(0.87f, 0.74f, 0.65f);

		public float sunShaftBlurRadius = 2.5f;

		public float sunShaftIntensity = 1.15f;

		public bool IsSSAO
		{
			get
			{
				return imageEffect_[0];
			}
			set
			{
				imageEffect_[0] = value;
			}
		}

		public bool IsBloom
		{
			get
			{
				return imageEffect_[1];
			}
			set
			{
				imageEffect_[1] = value;
			}
		}

		public bool IsDepthOfField
		{
			get
			{
				return imageEffect_[2];
			}
			set
			{
				imageEffect_[2] = value;
			}
		}

		public bool IsDistortion
		{
			get
			{
				return imageEffect_[3];
			}
			set
			{
				imageEffect_[3] = value;
			}
		}

		public bool IsVignette
		{
			get
			{
				return imageEffect_[4];
			}
			set
			{
				imageEffect_[4] = value;
			}
		}

		public bool IsChromaticAberration
		{
			get
			{
				return imageEffect_[5];
			}
			set
			{
				imageEffect_[5] = value;
			}
		}

		public bool IsEyeAdaptation
		{
			get
			{
				return imageEffect_[6];
			}
			set
			{
				imageEffect_[6] = value;
			}
		}

		public bool IsTonemapping
		{
			get
			{
				return imageEffect_[7];
			}
			set
			{
				imageEffect_[7] = value;
			}
		}

		public bool IsLut
		{
			get
			{
				return imageEffect_[8];
			}
			set
			{
				imageEffect_[8] = value;
			}
		}

		public bool IsColorGrading
		{
			get
			{
				return imageEffect_[9];
			}
			set
			{
				imageEffect_[9] = value;
			}
		}

		public bool IsSMAA
		{
			get
			{
				return imageEffect_[10];
			}
			set
			{
				imageEffect_[10] = value;
			}
		}

		public bool IsColorSuite_
		{
			get
			{
				return imageEffect_[11];
			}
			set
			{
				imageEffect_[11] = value;
			}
		}

		public bool IsSunShafts
		{
			get
			{
				return imageEffect_[12];
			}
			set
			{
				imageEffect_[12] = value;
			}
		}

		public ImageEffectSystem(string elementName)
			: base(elementName)
		{
		}

		public override void Init()
		{
			SetDefault();
		}

		public void SetDefault()
		{
			Quality_ = 2;
			CustomEffectEnable = false;
			IsSSAO = false;
			IsBloom = false;
			IsDepthOfField = false;
			IsDistortion = true;
			IsVignette = true;
			IsChromaticAberration = false;
			IsEyeAdaptation = true;
			IsTonemapping = true;
			IsLut = true;
			IsColorGrading = true;
			IsSMAA = false;
			IsColorSuite_ = true;
			IsSunShafts = true;
			SSAOSampleCount_ = 0;
			Downsampling = 1;
			Radius = 0.12f;
			Intensity = 2.5f;
			Distance = 1f;
			Bias = 0.1f;
			LumContribution = 0.5f;
			OcclusionColor = Color.black;
			threshold = 1f;
			softKnee = 0.15f;
			radius = 7f;
			intensity = 2f;
			highQuality = false;
			antiFlicker = false;
			VignetteIntensity = 1f;
			smoothness = 1f;
			roundness = 1f;
			blur = 0.4f;
			desaturate = 0f;
			amount = -1f;
			exposure = 1f;
			Tonemappingtonemapper = 0;
			AntiMethod = 1;
			ColorSuitetoneMapping = false;
			colorTemp = -0.056f;
			colorTint = 0.008f;
			saturation = 1.332f;
			redCurve = string.Empty;
			greenCurve = string.Empty;
			blueCurve = string.Empty;
			rgbCurve = string.Empty;
			fadeColor = new Color(0f, 0f, 0f, 0f);
			ditherMode = 0;
			resolution = 0;
			screenBlendMode = 0;
			radialBlurIterations = 2;
			sunColor = Color.white;
			sunThreshold = new Color(0.87f, 0.74f, 0.65f);
			sunShaftBlurRadius = 2.5f;
			sunShaftIntensity = 1.15f;
		}

		public void SetQuality(int quality_)
		{
			Manager.Config.ImageEffectData.Quality_ = quality_;
			QualitySettings.SetQualityLevel(quality_);
		}
	}
}
