using Config;
using Manager;
using UIWidgets;
using UnityEngine;

namespace NodeConfig
{
	public class NodeText : NodeBase
	{
		[SerializeField]
		private Switch TextSwitch_;

		[SerializeField]
		private Config.ColorPicker cpWindow;

		private void OnChangeValueTextSwitch(bool value_)
		{
			Manager.Config.TextData.TextFlag = value_;
		}

		private void OnValueChangeColor(Color _color)
		{
			Manager.Config.TextData.WindowColor = _color;
		}

		public override void Init()
		{
			SetParam();
			TextSwitch_.OnValueChanged.AddListener(OnChangeValueTextSwitch);
			cpWindow.updateColorFunc = OnValueChangeColor;
		}

		public override void SetParam()
		{
			TextSwitch_.IsOn = Manager.Config.TextData.TextFlag;
			cpWindow.SetColor(Manager.Config.TextData.WindowColor);
			cpWindow.imgColorSample.color = Manager.Config.TextData.WindowColor;
		}

		public void InitButton()
		{
			Manager.Config.TextData.SetDefault();
			SetParam();
		}
	}
}
