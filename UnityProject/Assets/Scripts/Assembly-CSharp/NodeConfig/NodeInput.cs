using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;
using VRKanojo;
using VRKanojo.Utils;

namespace NodeConfig
{
	public class NodeInput : NodeBase
	{
		[SerializeField]
		private Switch VRControllerSwitch_;

		[SerializeField]
		private Switch RecenterSwitch_;

		[SerializeField]
		private Switch HInteractiveSwitch_;

		[SerializeField]
		private Switch[] CameraMoveSwitch_;

		[SerializeField]
		private Slider CameraMoveAmontSlider_;

		private void OnValueChangeInput(bool value_)
		{
			Manager.Config.IntputData.controlType = (byte)(value_ ? 1u : 0u);
			Singleton<Scene>.Instance.MainCamera_.gameObject.GetComponent<VREyeRaycaster>().SetVRControllerType();
		}

		private void OnValueChangeRecenter(bool value_)
		{
			Manager.Config.IntputData.recenterType = (byte)(value_ ? 1u : 0u);
		}

		private void OnValueChangeHInteractive(bool value_)
		{
			Manager.Config.IntputData.hInteracticeType = (byte)(value_ ? 1u : 0u);
		}

		private void OnValueChangeCameraMove_OFF(bool value_)
		{
			if (value_)
			{
				Manager.Config.IntputData.CameraRigMoveType_ = 0;
			}
		}

		private void OnValueChangeCameraMove_ON(bool value_)
		{
			if (value_)
			{
				Manager.Config.IntputData.CameraRigMoveType_ = 1;
			}
		}

		private void ChangeCameraMoveAmountSlider(float value_)
		{
			Manager.Config.IntputData.cameraMoveAmount = value_;
			CameraMoveAmontSlider_.value = value_;
		}

		public override void Init()
		{
			SetParam();
			VRControllerSwitch_.OnValueChanged.AddListener(OnValueChangeInput);
			RecenterSwitch_.OnValueChanged.AddListener(OnValueChangeRecenter);
			HInteractiveSwitch_.OnValueChanged.AddListener(OnValueChangeHInteractive);
			CameraMoveSwitch_[0].OnValueChanged.AddListener(OnValueChangeCameraMove_OFF);
			CameraMoveSwitch_[1].OnValueChanged.AddListener(OnValueChangeCameraMove_ON);
			CameraMoveAmontSlider_.onValueChanged.AddListener(ChangeCameraMoveAmountSlider);
			if (HInteractiveSwitch_ != null)
			{
				HInteractiveSwitch_.transform.parent.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
			}
		}

		public override void SetParam()
		{
			VRControllerSwitch_.IsOn = ((Manager.Config.IntputData.controlType != 0) ? true : false);
			RecenterSwitch_.IsOn = ((Manager.Config.IntputData.recenterType != 0) ? true : false);
			HInteractiveSwitch_.IsOn = ((Manager.Config.IntputData.hInteracticeType != 0) ? true : false);
			CameraMoveSwitch_[Manager.Config.IntputData.CameraRigMoveType_].IsOn = true;
			CameraMoveAmontSlider_.value = Manager.Config.IntputData.cameraMoveAmount;
		}

		public void InitButton()
		{
			Manager.Config.IntputData.SetDefault();
			SetParam();
		}

		public void SetCameraRigMoveType()
		{
			CameraMoveSwitch_[Manager.Config.IntputData.CameraRigMoveType_].IsOn = true;
		}

		public void HInteractiveSwitchReActive()
		{
			if (HInteractiveSwitch_ != null)
			{
				HInteractiveSwitch_.transform.parent.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
			}
		}
	}
}
