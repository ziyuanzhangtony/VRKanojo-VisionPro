using Manager;
using UnityEngine;
using UnityEngine.UI;
using VRKanojo;

namespace NodeConfig
{
	public class NodeVRHelp : NodeBase
	{
		[SerializeField]
		private Button VRPhoneButton_;

		[SerializeField]
		private Image lockImage_;

		private void OnValueChangePhone()
		{
			GlobalVRKanojo.phoneFlagFromCommand_ = true;
		}

		public override void Init()
		{
			SetParam();
			VRPhoneButton_.onClick.AddListener(OnValueChangePhone);
		}

		public override void SetParam()
		{
		}

		private void Update()
		{
			VRPhoneButton_.interactable = Singleton<Game>.Instance.isEnding;
			lockImage_.enabled = !Singleton<Game>.Instance.isEnding;
		}
	}
}
