using System;
using Manager;
using UnityEngine;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class HFinishIconControl : MonoBehaviour
	{
		[SerializeField]
		private Animator IconAnimator_;

		[SerializeField]
		private AudioSource AudioSource_;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		public string JumpTag_ = string.Empty;

		public VRInteractiveItem M_InteractiveItem
		{
			get
			{
				return m_InteractiveItem;
			}
		}

		public event Action OnClick;

		public event Action<HFinishIconControl> OnButtonSelected;

		private void OnEnable()
		{
			m_InteractiveItem.OnOver += HandleOver;
			m_InteractiveItem.OnOut += HandleOut;
		}

		private void OnDisable()
		{
			m_InteractiveItem.OnOver -= HandleOver;
			m_InteractiveItem.OnOut -= HandleOut;
		}

		private void HandleOver()
		{
			if ((bool)IconAnimator_)
			{
				IconAnimator_.Play("Count");
			}
		}

		private void HandleOut()
		{
			if ((bool)IconAnimator_)
			{
				IconAnimator_.Play("Idle");
			}
		}

		public void OnGoToFinish()
		{
			if (!Singleton<Scene>.Instance.VRCameraFade_.IsFading)
			{
				AudioSource_.Play();
				base.transform.parent.localScale = Vector3.zero;
				if (OnClick != null)
				{
					OnClick();
				}
				m_InteractiveItem.Click();
			}
		}

		private void OnDestroy()
		{
			OnClick = null;
			OnButtonSelected = null;
		}
	}
}
