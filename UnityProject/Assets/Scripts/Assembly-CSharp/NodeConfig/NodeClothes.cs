using Manager;
using UIWidgets;
using UnityEngine;

namespace NodeConfig
{
	public class NodeClothes : NodeBase
	{
		[SerializeField]
		private Switch[] TopSwitch_;

		[SerializeField]
		private Switch[] BotSwitch_;

		[SerializeField]
		private Switch[] BraSwitch_;

		[SerializeField]
		private Switch[] ShortsSwitch_;

		[SerializeField]
		private Switch[] SoxSwitch_;

		[SerializeField]
		private Switch[] PanstSwitch_;

		private bool ChangeSlider { get; set; }

		private void OnValueChangeTOP_ALL(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(0, 0);
			}
		}

		private void OnValueChangeTOP_HARF(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(0, 1);
			}
		}

		private void OnValueChangeTOP_NONE(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(0, 2);
			}
		}

		private void OnValueChangeTOP_AUTO(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(0, 3);
			}
		}

		private void OnValueChangeBOT_ALL(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(1, 0);
			}
		}

		private void OnValueChangeBOT_HARF(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(1, 1);
			}
		}

		private void OnValueChangeBOT_NONE(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(1, 2);
			}
		}

		private void OnValueChangeBOT_AUTO(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(1, 3);
			}
		}

		private void OnValueChangeBRA_ALL(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(2, 0);
			}
		}

		private void OnValueChangeBRA_HARF(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(2, 1);
			}
		}

		private void OnValueChangeBRA_NONE(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(2, 2);
			}
		}

		private void OnValueChangeBRA_AUTO(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(2, 3);
			}
		}

		private void OnValueChangeSHORTS_ALL(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(3, 0);
			}
		}

		private void OnValueChangeSHORTS_HARF(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(3, 1);
			}
		}

		private void OnValueChangeSHORTS_NONE(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(3, 2);
			}
		}

		private void OnValueChangeSHORTS_AUTO(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(3, 3);
			}
		}

		private void OnValueChangeSOX_ALL(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(10, 0);
			}
		}

		private void OnValueChangeSOX_NONE(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(10, 2);
			}
		}

		private void OnValueChangeSOX_AUTO(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(10, 3);
			}
		}

		private void OnValueChangePANST_ALL(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(9, 0);
			}
		}

		private void OnValueChangePANST_HARF(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(9, 1);
			}
		}

		private void OnValueChangePANST_NONE(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(9, 2);
			}
		}

		private void OnValueChangePANST_AUTO(bool value_)
		{
			if (value_)
			{
				SetClothStateInfo(9, 3);
			}
		}

		private void SetClothStateInfo(int no_, byte state_)
		{
			Manager.Config.EtcData.FemaleClothesState[no_] = state_;
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (null != female)
			{
				if (state_ == 3)
				{
					female.femaleClothes.SetClothesState(no_, state_);
				}
				else
				{
					female.femaleClothes.SetClothesState(no_, state_);
				}
			}
		}

		public override void Init()
		{
			SetParam();
			TopSwitch_[0].OnValueChanged.AddListener(OnValueChangeTOP_ALL);
			TopSwitch_[1].OnValueChanged.AddListener(OnValueChangeTOP_HARF);
			TopSwitch_[2].OnValueChanged.AddListener(OnValueChangeTOP_NONE);
			TopSwitch_[3].OnValueChanged.AddListener(OnValueChangeTOP_AUTO);
			BotSwitch_[0].OnValueChanged.AddListener(OnValueChangeBOT_ALL);
			BotSwitch_[1].OnValueChanged.AddListener(OnValueChangeBOT_HARF);
			BotSwitch_[2].OnValueChanged.AddListener(OnValueChangeBOT_NONE);
			BotSwitch_[3].OnValueChanged.AddListener(OnValueChangeBOT_AUTO);
			BraSwitch_[0].OnValueChanged.AddListener(OnValueChangeBRA_ALL);
			BraSwitch_[1].OnValueChanged.AddListener(OnValueChangeBRA_HARF);
			BraSwitch_[2].OnValueChanged.AddListener(OnValueChangeBRA_NONE);
			BraSwitch_[3].OnValueChanged.AddListener(OnValueChangeBRA_AUTO);
			ShortsSwitch_[0].OnValueChanged.AddListener(OnValueChangeSHORTS_ALL);
			ShortsSwitch_[1].OnValueChanged.AddListener(OnValueChangeSHORTS_HARF);
			ShortsSwitch_[2].OnValueChanged.AddListener(OnValueChangeSHORTS_NONE);
			ShortsSwitch_[3].OnValueChanged.AddListener(OnValueChangeSHORTS_AUTO);
			SoxSwitch_[0].OnValueChanged.AddListener(OnValueChangeSOX_ALL);
			SoxSwitch_[1].OnValueChanged.AddListener(OnValueChangeSOX_NONE);
			SoxSwitch_[2].OnValueChanged.AddListener(OnValueChangeSOX_AUTO);
			PanstSwitch_[0].OnValueChanged.AddListener(OnValueChangePANST_ALL);
			PanstSwitch_[1].OnValueChanged.AddListener(OnValueChangePANST_HARF);
			PanstSwitch_[2].OnValueChanged.AddListener(OnValueChangePANST_NONE);
			PanstSwitch_[3].OnValueChanged.AddListener(OnValueChangePANST_AUTO);
		}

		public override void SetParam()
		{
			TopSwitch_[Manager.Config.EtcData.FemaleClothesState[0]].IsOn = true;
			BotSwitch_[Manager.Config.EtcData.FemaleClothesState[1]].IsOn = true;
			BraSwitch_[Manager.Config.EtcData.FemaleClothesState[2]].IsOn = true;
			ShortsSwitch_[Manager.Config.EtcData.FemaleClothesState[3]].IsOn = true;
			int num = Manager.Config.EtcData.FemaleClothesState[10];
			if (1 < num)
			{
				num--;
			}
			SoxSwitch_[num].IsOn = true;
			PanstSwitch_[Manager.Config.EtcData.FemaleClothesState[9]].IsOn = true;
		}

		public void InitButton()
		{
			Manager.Config.EtcData.SetDefault(2);
			SetParam();
		}
	}
}
