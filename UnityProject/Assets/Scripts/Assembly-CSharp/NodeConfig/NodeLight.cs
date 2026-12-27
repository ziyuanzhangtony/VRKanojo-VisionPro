using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace NodeConfig
{
	public class NodeLight : NodeBase
	{
		[SerializeField]
		private Switch RimLightSwitch_;

		[SerializeField]
		private Slider SkinLightPower_;

		[SerializeField]
		private Spinner SkinLightInput_;

		[SerializeField]
		private Switch[] SkinShadowSwitch_;

		private void OnValueChangeRimLight(bool _flag)
		{
			Manager.Config.LightData.rimLight = _flag;
			AlloyAreaLight component = Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_cameraLightBack_.GetComponent<AlloyAreaLight>();
			if (null != component)
			{
				component.HasSpecularHighlight = Manager.Config.LightData.rimLight;
				if (Manager.Config.LightData.rimLight)
				{
					component.Radius = 1f;
				}
			}
		}

		private void ChnageSkinPowerSlider(float value_)
		{
			Manager.Config.LightData.skinLightPower = (int)value_;
			SkinLightInput_.Value = (int)value_;
			SetSkinLightIntensity();
		}

		private void ChnageSkinPowerInput(int value_)
		{
			Manager.Config.LightData.skinLightPower = value_;
			SkinLightPower_.value = value_;
			SetSkinLightIntensity();
		}

		private void OnValueChangeSkinShadow_NONE(bool value_)
		{
			if (value_)
			{
				Manager.Config.LightData.SetSkinShadow(0);
			}
		}

		private void OnValueChangeSkinShadow_A(bool value_)
		{
			if (value_)
			{
				Manager.Config.LightData.SetSkinShadow(1);
			}
		}

		private void OnValueChangeSkinShadow_B(bool value_)
		{
			if (value_)
			{
				Manager.Config.LightData.SetSkinShadow(2);
			}
		}

		public override void Init()
		{
			SetParam();
			RimLightSwitch_.OnValueChanged.AddListener(OnValueChangeRimLight);
			SkinLightPower_.onValueChanged.AddListener(ChnageSkinPowerSlider);
			SkinLightInput_.onValueChangeInt.AddListener(ChnageSkinPowerInput);
			SkinShadowSwitch_[0].OnValueChanged.AddListener(OnValueChangeSkinShadow_NONE);
			SkinShadowSwitch_[1].OnValueChanged.AddListener(OnValueChangeSkinShadow_A);
			SkinShadowSwitch_[2].OnValueChanged.AddListener(OnValueChangeSkinShadow_B);
		}

		public override void SetParam()
		{
			RimLightSwitch_.IsOn = Manager.Config.LightData.rimLight;
			SkinLightPower_.value = Manager.Config.LightData.skinLightPower;
			SkinLightInput_.Value = Manager.Config.LightData.skinLightPower;
			SkinShadowSwitch_[Manager.Config.LightData.skinShadowType].IsOn = true;
			Manager.Config.LightData.SetSkinShadow(Manager.Config.LightData.skinShadowType);
		}

		private void SetSkinLightIntensity()
		{
			if (null != Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_cameraLightBack_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_cameraLightBack_.intensity = Mathf.Lerp(0f, 2.6f, (float)Manager.Config.LightData.skinLightPower * 0.01f);
			}
		}

		public void LightInitButton()
		{
			Manager.Config.LightData.SetDefault();
			SetParam();
		}
	}
}
