using Manager;
using UIWidgets;
using UnityEngine;

namespace NodeConfig
{
	public class NodeDraw : NodeBase
	{
		[SerializeField]
		private Switch MaleSwitch_;

		[SerializeField]
		private Switch SonSwitch_;

		[SerializeField]
		private Switch SemenSwitch_;

		private bool ChangeSlider { get; set; }

		private void OnValueChangeMale(bool _flag)
		{
			Manager.Config.EtcData.MaleType = (byte)(_flag ? 1u : 0u);
		}

		private void OnValueChangeSon(bool _flag)
		{
			Manager.Config.EtcData.IsSon = _flag;
		}

		private void OnValueChangeSemenType(bool _flag)
		{
			Manager.Config.EtcData.SemenType = (byte)(_flag ? 1 : 0);
		}

		public override void Init()
		{
			SetParam();
			MaleSwitch_.OnValueChanged.AddListener(OnValueChangeMale);
			SonSwitch_.OnValueChanged.AddListener(OnValueChangeSon);
			SemenSwitch_.OnValueChanged.AddListener(OnValueChangeSemenType);
		}

		public override void SetParam()
		{
			MaleSwitch_.IsOn = Manager.Config.EtcData.MaleType == 1;
			SonSwitch_.IsOn = Manager.Config.EtcData.IsSon;
			SemenSwitch_.IsOn = ((Manager.Config.EtcData.SemenType != 0) ? true : false);
		}

		public void InitButton()
		{
			Manager.Config.EtcData.SetDefault(4);
			SetParam();
		}
	}
}
