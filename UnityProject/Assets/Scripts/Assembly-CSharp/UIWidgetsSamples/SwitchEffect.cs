using Config;
using Manager;
using UIWidgets;
using UnityEngine;
using VRKanojo;

namespace UIWidgetsSamples
{
	public class SwitchEffect : MonoBehaviour
	{
		[SerializeField]
		private Switch Switch;

		[SerializeField]
		private ImageEffectSystem.EffectKind effect_;

		private void Start()
		{
			Init();
			if (Switch != null)
			{
				Switch.OnValueChanged.AddListener(OnSwitchChanged);
			}
		}

		private void OnSwitchChanged(bool status)
		{
			SetValue(status);
		}

		private void OnDestroy()
		{
			if (Switch != null)
			{
				Switch.OnValueChanged.RemoveListener(OnSwitchChanged);
			}
		}

		private void Init()
		{
			switch (effect_)
			{
			case ImageEffectSystem.EffectKind.SSAO:
				Switch.IsOn = Manager.Config.ImageEffectData.IsSSAO;
				break;
			case ImageEffectSystem.EffectKind.Bloom:
				Switch.IsOn = Manager.Config.ImageEffectData.IsBloom;
				break;
			case ImageEffectSystem.EffectKind.Distortion:
				Switch.IsOn = Manager.Config.ImageEffectData.IsDistortion;
				break;
			case ImageEffectSystem.EffectKind.Vignette:
				Switch.IsOn = Manager.Config.ImageEffectData.IsVignette;
				break;
			case ImageEffectSystem.EffectKind.ChromaticAberration:
				Switch.IsOn = Manager.Config.ImageEffectData.IsChromaticAberration;
				break;
			case ImageEffectSystem.EffectKind.EyeAdaptation:
				Switch.IsOn = Manager.Config.ImageEffectData.IsEyeAdaptation;
				break;
			case ImageEffectSystem.EffectKind.Tonemapping:
				Switch.IsOn = Manager.Config.ImageEffectData.IsTonemapping;
				break;
			case ImageEffectSystem.EffectKind.Lut:
				Switch.IsOn = Manager.Config.ImageEffectData.IsLut;
				break;
			case ImageEffectSystem.EffectKind.ColorGrading:
				Switch.IsOn = Manager.Config.ImageEffectData.IsColorGrading;
				break;
			case ImageEffectSystem.EffectKind.SMAA:
				Switch.IsOn = Manager.Config.ImageEffectData.IsSMAA;
				break;
			case ImageEffectSystem.EffectKind.ColorSuite_:
				Switch.IsOn = Manager.Config.ImageEffectData.IsColorSuite_;
				break;
			case ImageEffectSystem.EffectKind.SunShafts:
				Switch.IsOn = Manager.Config.ImageEffectData.IsSunShafts;
				break;
			}
			Switch.OnValueChanged.Invoke(Switch.IsOn);
		}

		private void SetValue(bool flag)
		{
			switch (effect_)
			{
			case ImageEffectSystem.EffectKind.SSAO:
				Manager.Config.ImageEffectData.IsSSAO = flag;
				break;
			case ImageEffectSystem.EffectKind.Bloom:
				Manager.Config.ImageEffectData.IsBloom = flag;
				break;
			case ImageEffectSystem.EffectKind.Distortion:
				Manager.Config.ImageEffectData.IsDistortion = flag;
				break;
			case ImageEffectSystem.EffectKind.Vignette:
				Manager.Config.ImageEffectData.IsVignette = flag;
				break;
			case ImageEffectSystem.EffectKind.ChromaticAberration:
				Manager.Config.ImageEffectData.IsChromaticAberration = flag;
				break;
			case ImageEffectSystem.EffectKind.EyeAdaptation:
				Manager.Config.ImageEffectData.IsEyeAdaptation = flag;
				break;
			case ImageEffectSystem.EffectKind.Tonemapping:
				Manager.Config.ImageEffectData.IsTonemapping = flag;
				break;
			case ImageEffectSystem.EffectKind.Lut:
				Manager.Config.ImageEffectData.IsLut = flag;
				break;
			case ImageEffectSystem.EffectKind.ColorGrading:
				Manager.Config.ImageEffectData.IsColorGrading = flag;
				break;
			case ImageEffectSystem.EffectKind.SMAA:
				Manager.Config.ImageEffectData.IsSMAA = flag;
				break;
			case ImageEffectSystem.EffectKind.ColorSuite_:
				Manager.Config.ImageEffectData.IsColorSuite_ = flag;
				break;
			case ImageEffectSystem.EffectKind.SunShafts:
				Manager.Config.ImageEffectData.IsSunShafts = flag;
				break;
			}
			GlobalVRKanojo.UpdateEffectEnable_ = true;
		}

		public ImageEffectSystem.EffectKind GetEffectKind()
		{
			return effect_;
		}
	}
}
