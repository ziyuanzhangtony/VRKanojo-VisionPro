using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace NodeConfig
{
	public class NodeDebug : NodeBase
	{
		private Camera camera_;

		[SerializeField]
		private Switch FPSSwitch_;

		[SerializeField]
		private Switch ThrowSwitch_;

		[SerializeField]
		private Slider Throw_;

		[SerializeField]
		private Spinner ThrowInput_;

		[SerializeField]
		private Switch CameraParseSwitch_;

		[SerializeField]
		private Slider CameraParse_;

		[SerializeField]
		private Spinner CameraParseInput_;

		[SerializeField]
		private Switch CameraScaleSwitch_;

		[SerializeField]
		private Slider CameraScale_;

		[SerializeField]
		private Spinner CameraScaleInput_;

		[SerializeField]
		private float beforefieldOfViwe_ = 96f;

		[SerializeField]
		private Vector3 beforeScale_ = new Vector3(1f, 1f, 1f);

		private bool ChangeSlider { get; set; }

		private void OnThrowFlagChanged(bool value_)
		{
			Manager.Config.DebugStatus.ThrowFlag_ = value_;
		}

		private void OnValueChangeDebug(bool value_)
		{
			if (!ChangeSlider)
			{
				ChangeSlider = true;
			}
		}

		private void OnValueChangeFPS(bool value_)
		{
			if (!ChangeSlider)
			{
				ChangeSlider = true;
			}
			else
			{
				Manager.Config.DebugStatus.FPSFlag = value_;
			}
		}

		private void OnParseFlagChanged(bool value_)
		{
			CameraInit();
			camera_.fieldOfView = (value_ ? ((float)Manager.Config.DebugStatus.CameraParse) : beforefieldOfViwe_);
			Manager.Config.DebugStatus.CameraParseFlag = value_;
		}

		private void OnScaleFlagChanged(bool value_)
		{
			CameraInit();
			if (!value_)
			{
				camera_.transform.parent.parent.localScale = beforeScale_;
			}
			else
			{
				camera_.transform.parent.parent.localScale = new Vector3(Manager.Config.DebugStatus.CameraScale, Manager.Config.DebugStatus.CameraScale, Manager.Config.DebugStatus.CameraScale);
			}
			Manager.Config.DebugStatus.CameraScaleFlag = value_;
		}

		private void ChangeThrowTimeSlider(float value_)
		{
			Manager.Config.DebugStatus.ThrowTime_ = value_;
			ThrowInput_.Value = (int)value_;
		}

		private void ChangeThrowTimeInput(int value_)
		{
			Manager.Config.DebugStatus.ThrowTime_ = value_;
			Throw_.value = value_;
		}

		private void ChnageParseSlider(float value_)
		{
			Manager.Config.DebugStatus.CameraParse = (int)value_;
			CameraParseInput_.Value = (int)value_;
			if (Manager.Config.DebugStatus.CameraParseFlag)
			{
				camera_.fieldOfView = Manager.Config.DebugStatus.CameraParse;
			}
		}

		private void ChnageScaleSlider(float value_)
		{
			Manager.Config.DebugStatus.CameraScale = value_ * 0.1f;
			CameraScaleInput_.Value = (int)value_;
			float cameraScale = Manager.Config.DebugStatus.CameraScale;
			if (Manager.Config.DebugStatus.CameraScaleFlag)
			{
				camera_.transform.parent.parent.localScale = new Vector3(cameraScale, cameraScale, cameraScale);
			}
		}

		private void ChnageParseInput(int value_)
		{
			Manager.Config.DebugStatus.CameraParse = value_;
			CameraParse_.value = value_;
			if (Manager.Config.DebugStatus.CameraParseFlag)
			{
				camera_.fieldOfView = Manager.Config.DebugStatus.CameraParse;
			}
		}

		private void ChnageScaleInput(int value_)
		{
			Manager.Config.DebugStatus.CameraScale = (float)value_ * 0.1f;
			CameraScale_.value = value_;
			if (Manager.Config.DebugStatus.CameraScaleFlag)
			{
				camera_.transform.parent.parent.localScale = new Vector3(Manager.Config.DebugStatus.CameraScale, Manager.Config.DebugStatus.CameraScale, Manager.Config.DebugStatus.CameraScale);
			}
		}

		private void CameraInit()
		{
			if (null == camera_)
			{
				camera_ = Camera.main;
				beforefieldOfViwe_ = camera_.fieldOfView;
				beforeScale_ = camera_.transform.parent.parent.localScale;
			}
		}

		public override void Init()
		{
			CameraInit();
			if (VR_Manager.Platform != VR_Manager.PLATFORM.OculusRift)
			{
				CameraParseSwitch_.transform.parent.gameObject.SetActive(false);
				CameraScaleSwitch_.transform.parent.gameObject.SetActive(false);
			}
			SetParam();
			FPSSwitch_.OnValueChanged.AddListener(OnValueChangeFPS);
			ThrowSwitch_.OnValueChanged.AddListener(OnThrowFlagChanged);
			ThrowInput_.onValueChangeInt.AddListener(ChangeThrowTimeInput);
			Throw_.onValueChanged.AddListener(ChangeThrowTimeSlider);
			CameraParseSwitch_.OnValueChanged.AddListener(OnParseFlagChanged);
			CameraParse_.onValueChanged.AddListener(ChnageParseSlider);
			CameraParseInput_.onValueChangeInt.AddListener(ChnageParseInput);
			CameraScaleSwitch_.OnValueChanged.AddListener(OnScaleFlagChanged);
			CameraScale_.onValueChanged.AddListener(ChnageScaleSlider);
			CameraScaleInput_.onValueChangeInt.AddListener(ChnageScaleInput);
			ChangeSlider = true;
		}

		public override void SetParam()
		{
			FPSSwitch_.IsOn = Manager.Config.DebugStatus.FPSFlag;
			ThrowSwitch_.IsOn = Manager.Config.DebugStatus.ThrowFlag_;
			Throw_.value = Manager.Config.DebugStatus.ThrowTime_;
			ThrowInput_.Value = (int)Manager.Config.DebugStatus.ThrowTime_;
			CameraParseSwitch_.IsOn = Manager.Config.DebugStatus.CameraParseFlag;
			CameraParse_.value = Manager.Config.DebugStatus.CameraParse;
			CameraParseInput_.Value = Manager.Config.DebugStatus.CameraParse;
			if (Manager.Config.DebugStatus.CameraParseFlag)
			{
				camera_.fieldOfView = Manager.Config.DebugStatus.CameraParse;
			}
			CameraScaleSwitch_.IsOn = Manager.Config.DebugStatus.CameraScaleFlag;
			CameraScale_.value = Manager.Config.DebugStatus.CameraScale * 10f;
			CameraScaleInput_.Value = (int)(Manager.Config.DebugStatus.CameraScale * 10f);
			if (Manager.Config.DebugStatus.CameraScaleFlag)
			{
				float cameraScale = Manager.Config.DebugStatus.CameraScale;
				camera_.transform.parent.parent.localScale = new Vector3(cameraScale, cameraScale, cameraScale);
			}
		}

		public void InitButton()
		{
			Manager.Config.DebugStatus.SetDefault();
			SetParam();
		}
	}
}
