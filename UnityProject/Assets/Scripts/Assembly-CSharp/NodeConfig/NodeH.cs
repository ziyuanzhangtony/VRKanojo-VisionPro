using Manager;
using UIWidgets;
using UnityEngine;

namespace NodeConfig
{
	public class NodeH : NodeBase
	{
		[SerializeField]
		private Switch NightRoomSwitch_;

		private bool ChangeSlider { get; set; }

		private void OnValueChangeNightRoom(bool _flag)
		{
			Manager.Config.EtcData.NightRoom = _flag;
		}

		public override void Init()
		{
			SetParam();
			NightRoomSwitch_.OnValueChanged.AddListener(OnValueChangeNightRoom);
		}

		public override void SetParam()
		{
			NightRoomSwitch_.IsOn = Manager.Config.EtcData.NightRoom;
		}

		public void InitButton()
		{
			Manager.Config.EtcData.SetDefault(6);
			SetParam();
		}
	}
}
