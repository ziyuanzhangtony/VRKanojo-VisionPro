using Manager;
using UIWidgets;
using UnityEngine;
using VRKanojo;

namespace NodeConfig
{
	public class SubscriptionScene : NodeBase
	{
		[SerializeField]
		private Switch[] SSAOSwitch_;

		private void ScreenSettingChange(int no_)
		{
			Manager.Config.ImageEffectData.Quality_ = no_;
			Manager.Config.ImageEffectData.SetQuality(Manager.Config.ImageEffectData.Quality_);
			GlobalVRKanojo.UpdateEffectEnable_ = true;
			Manager.Config.ImageEffectData.CustomEffectEnable = false;
		}

		private void OnValueChange00Screen(bool value_)
		{
			if (value_ && Manager.Config.ImageEffectData.Quality_ != 0)
			{
				ScreenSettingChange(0);
			}
		}

		private void OnValueChange01Screen(bool value_)
		{
			if (value_ && Manager.Config.ImageEffectData.Quality_ != 1)
			{
				ScreenSettingChange(1);
			}
		}

		private void OnValueChange02Screen(bool value_)
		{
			if (value_ && Manager.Config.ImageEffectData.Quality_ != 2)
			{
				ScreenSettingChange(2);
			}
		}

		private void OnValueChange03Screen(bool value_)
		{
			if (value_ && Manager.Config.ImageEffectData.Quality_ != 3)
			{
				ScreenSettingChange(3);
			}
		}

		private void OnValueChange04Screen(bool value_)
		{
			if (value_ && Manager.Config.ImageEffectData.Quality_ != 4)
			{
				ScreenSettingChange(4);
			}
		}

		public override void Init()
		{
			SetParam();
			SSAOSwitch_[0].OnValueChanged.AddListener(OnValueChange00Screen);
			SSAOSwitch_[1].OnValueChanged.AddListener(OnValueChange01Screen);
			SSAOSwitch_[2].OnValueChanged.AddListener(OnValueChange02Screen);
			SSAOSwitch_[3].OnValueChanged.AddListener(OnValueChange03Screen);
			SSAOSwitch_[4].OnValueChanged.AddListener(OnValueChange04Screen);
		}

		public override void SetParam()
		{
			SSAOSwitch_[Manager.Config.ImageEffectData.Quality_].IsOn = true;
			Manager.Config.ImageEffectData.SetQuality(Manager.Config.ImageEffectData.Quality_);
			GlobalVRKanojo.UpdateEffectEnable_ = true;
		}

		public void InitButton()
		{
			Manager.Config.ImageEffectData.SetDefault();
			SetParam();
		}
	}
}
