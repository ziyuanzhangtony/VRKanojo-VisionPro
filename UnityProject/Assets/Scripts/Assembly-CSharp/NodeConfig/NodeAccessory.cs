using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NodeConfig
{
	public class NodeAccessory : NodeBase
	{
		[SerializeField]
		private Switch[] HeadSwitch_;

		[SerializeField]
		private Switch[] MeganeSwitch_;

		[SerializeField]
		private Switch[] NeckSwitch_;

		[SerializeField]
		private Switch[] HandSwitch_;

		private void OnValueChangeHEAD_ON(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(0, 0);
			}
		}

		private void OnValueChangeHEAD_OFF(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(0, 1);
			}
		}

		private void OnValueChangeHEAD_AUTO(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(0, 2);
			}
		}

		private void OnValueChangeMEGANE_ON(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(2, 0);
			}
		}

		private void OnValueChangeMEGANE_OFF(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(2, 1);
			}
		}

		private void OnValueChangeMEGANE_AUTO(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(2, 2);
			}
		}

		private void OnValueChangeNECK_ON(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(4, 0);
			}
		}

		private void OnValueChangeNECK_OFF(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(4, 1);
			}
		}

		private void OnValueChangeNECK_AUTO(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(4, 2);
			}
		}

		private void OnValueChangeHAND_ON(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(10, 0);
			}
		}

		private void OnValueChangeHAND_OFF(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(10, 1);
			}
		}

		private void OnValueChangeHAND_AUTO(bool value_)
		{
			if (value_)
			{
				SetAccessoryStateInfo(10, 2);
			}
		}

		private void SetAccessoryStateInfo(int no_, byte state_)
		{
			Manager.Config.EtcData.FemaleAccessoryState[no_] = state_;
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (!(null != female))
			{
				return;
			}
			if (state_ == 2)
			{
				switch (SceneManager.GetActiveScene().name)
				{
				case "VK_Adv":
					female.statusInfo.showAccessory[no_] = true;
					break;
				case "VR_Houshi":
					female.statusInfo.showAccessory[no_] = false;
					break;
				case "VR_Sonyu":
					female.statusInfo.showAccessory[no_] = false;
					break;
				case "aibu":
					female.statusInfo.showAccessory[no_] = false;
					break;
				case "kiss":
					female.statusInfo.showAccessory[no_] = true;
					break;
				default:
					female.statusInfo.showAccessory[no_] = true;
					break;
				}
			}
			else
			{
				female.statusInfo.showAccessory[no_] = Manager.Config.EtcData.FemaleAccessoryState[no_] == 0;
			}
		}

		public override void Init()
		{
			SetParam();
			HeadSwitch_[0].OnValueChanged.AddListener(OnValueChangeHEAD_ON);
			HeadSwitch_[1].OnValueChanged.AddListener(OnValueChangeHEAD_OFF);
			HeadSwitch_[2].OnValueChanged.AddListener(OnValueChangeHEAD_AUTO);
			MeganeSwitch_[0].OnValueChanged.AddListener(OnValueChangeMEGANE_ON);
			MeganeSwitch_[1].OnValueChanged.AddListener(OnValueChangeMEGANE_OFF);
			MeganeSwitch_[2].OnValueChanged.AddListener(OnValueChangeMEGANE_AUTO);
			NeckSwitch_[0].OnValueChanged.AddListener(OnValueChangeNECK_ON);
			NeckSwitch_[1].OnValueChanged.AddListener(OnValueChangeNECK_OFF);
			NeckSwitch_[2].OnValueChanged.AddListener(OnValueChangeNECK_AUTO);
			HandSwitch_[0].OnValueChanged.AddListener(OnValueChangeHAND_ON);
			HandSwitch_[1].OnValueChanged.AddListener(OnValueChangeHAND_OFF);
			HandSwitch_[2].OnValueChanged.AddListener(OnValueChangeHAND_AUTO);
		}

		public override void SetParam()
		{
			HeadSwitch_[Manager.Config.EtcData.FemaleAccessoryState[0]].IsOn = true;
			MeganeSwitch_[Manager.Config.EtcData.FemaleAccessoryState[2]].IsOn = true;
			NeckSwitch_[Manager.Config.EtcData.FemaleAccessoryState[4]].IsOn = true;
			HandSwitch_[Manager.Config.EtcData.FemaleAccessoryState[10]].IsOn = true;
		}

		public void InitButton()
		{
			Manager.Config.EtcData.SetDefault(3);
			SetParam();
		}
	}
}
