using Manager;
using UIWidgets;
using UnityEngine;
using VRKanojo;

namespace NodeConfig
{
	public class NodeGame : NodeBase
	{
		[SerializeField]
		private Switch MainGuideSwitch_;

		[SerializeField]
		private Switch InteractiveGuideSwitch_;

		[SerializeField]
		private Switch HGuideSwitch_;

		[SerializeField]
		private Switch DressBoxGuideSwitch_;

		private void OnValueChangeMainGuide(bool value_)
		{
			Manager.Config.EtcData.MainGuide = value_;
		}

		private void OnValueChangeInteractiveGuide(bool value_)
		{
			Manager.Config.EtcData.InteractiveGuide = value_;
		}

		private void OnValueChangeHGuide(bool value_)
		{
			Manager.Config.EtcData.HGuide = value_;
		}

		private void OnValueChangeDressBoxGuide(bool value_)
		{
			Manager.Config.EtcData.DressBoxGuide = value_;
		}

		public override void Init()
		{
			SetParam();
			MainGuideSwitch_.OnValueChanged.AddListener(OnValueChangeMainGuide);
			InteractiveGuideSwitch_.OnValueChanged.AddListener(OnValueChangeInteractiveGuide);
			HGuideSwitch_.OnValueChanged.AddListener(OnValueChangeHGuide);
			DressBoxGuideSwitch_.OnValueChanged.AddListener(OnValueChangeDressBoxGuide);
			if (HGuideSwitch_ != null)
			{
				HGuideSwitch_.transform.parent.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
			}
		}

		public override void SetParam()
		{
			MainGuideSwitch_.IsOn = Manager.Config.EtcData.MainGuide;
			InteractiveGuideSwitch_.IsOn = Manager.Config.EtcData.InteractiveGuide;
			HGuideSwitch_.IsOn = Manager.Config.EtcData.HGuide;
			DressBoxGuideSwitch_.IsOn = Manager.Config.EtcData.DressBoxGuide;
		}

		public void InitButton()
		{
			Manager.Config.EtcData.SetDefault(5);
			SetParam();
		}

		public void HGuideSwitchReActive()
		{
			if (HGuideSwitch_ != null)
			{
				HGuideSwitch_.transform.parent.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
			}
		}
	}
}
