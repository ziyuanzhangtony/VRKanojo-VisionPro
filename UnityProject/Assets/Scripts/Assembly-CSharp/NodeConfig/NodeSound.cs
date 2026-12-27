using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace NodeConfig
{
	public class NodeSound : NodeBase
	{
		[SerializeField]
		private Switch MasterSwitch_;

		[SerializeField]
		private Switch BGMSwitch_;

		[SerializeField]
		private Switch GameSESwitch_;

		[SerializeField]
		private Switch SystemSESwitch_;

		[SerializeField]
		private Switch ENVSwitch_;

		[SerializeField]
		private Switch VoiveSwitch_;

		[SerializeField]
		private Slider[] slider;

		public override void Init()
		{
			SetParam();
			MasterSwitch_.OnValueChanged.AddListener((bool v) =>
			{
				Manager.Config.SoundData.Master.Switch = v;
			});
			BGMSwitch_.OnValueChanged.AddListener((bool v) =>
			{
				Manager.Config.SoundData.BGM.Switch = v;
			});
			GameSESwitch_.OnValueChanged.AddListener((bool v) =>
			{
				Manager.Config.SoundData.GameSE.Switch = v;
			});
			SystemSESwitch_.OnValueChanged.AddListener((bool v) =>
			{
				Manager.Config.SoundData.SystemSE.Switch = v;
			});
			ENVSwitch_.OnValueChanged.AddListener((bool v) =>
			{
				Manager.Config.SoundData.ENV.Switch = v;
			});
			VoiveSwitch_.OnValueChanged.AddListener((bool v) =>
			{
				Singleton<Voice>.Instance._Config.PCM.Switch = v;
			});
			slider[0].onValueChanged.AddListener((float v) =>
			{
				Manager.Config.SoundData.Master.Volume = Mathf.FloorToInt(v);
			});
			slider[1].onValueChanged.AddListener((float v) =>
			{
				Manager.Config.SoundData.BGM.Volume = Mathf.FloorToInt(v);
			});
			slider[2].onValueChanged.AddListener((float v) =>
			{
				Manager.Config.SoundData.GameSE.Volume = Mathf.FloorToInt(v);
			});
			slider[3].onValueChanged.AddListener((float v) =>
			{
				Manager.Config.SoundData.SystemSE.Volume = Mathf.FloorToInt(v);
			});
			slider[4].onValueChanged.AddListener((float v) =>
			{
				Manager.Config.SoundData.ENV.Volume = Mathf.FloorToInt(v);
			});
			slider[5].onValueChanged.AddListener((float v) =>
			{
				Singleton<Voice>.Instance._Config.PCM.Volume = Mathf.FloorToInt(v);
			});
		}

		public override void SetParam()
		{
			MasterSwitch_.IsOn = Manager.Config.SoundData.Master.Switch;
			BGMSwitch_.IsOn = Manager.Config.SoundData.BGM.Switch;
			GameSESwitch_.IsOn = Manager.Config.SoundData.GameSE.Switch;
			SystemSESwitch_.IsOn = Manager.Config.SoundData.SystemSE.Switch;
			ENVSwitch_.IsOn = Manager.Config.SoundData.ENV.Switch;
			VoiveSwitch_.IsOn = Singleton<Voice>.Instance._Config.PCM.Switch;
			slider[0].value = Manager.Config.SoundData.Master.Volume;
			slider[1].value = Manager.Config.SoundData.BGM.Volume;
			slider[2].value = Manager.Config.SoundData.GameSE.Volume;
			slider[3].value = Manager.Config.SoundData.SystemSE.Volume;
			slider[4].value = Manager.Config.SoundData.ENV.Volume;
			slider[5].value = Singleton<Voice>.Instance._Config.PCM.Volume;
		}

		public void InitButton()
		{
			Manager.Config.SoundData.SetDefault();
			Singleton<Voice>.Instance._Config.SetDefault();
			SetParam();
		}
	}
}
