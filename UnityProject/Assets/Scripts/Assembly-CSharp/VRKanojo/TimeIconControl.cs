using System;
using ADVSystem;
using Manager;
using UnityEngine;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class TimeIconControl : MonoBehaviour
	{
		[SerializeField]
		private Animator RootAnimator_;

		[SerializeField]
		private Animator IconAnimator_;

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

		public event Action<TimeIconControl> OnButtonSelected;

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
			if ((bool)RootAnimator_)
			{
				RootAnimator_.Play("LookIdle");
			}
		}

		private void HandleOut()
		{
			if ((bool)IconAnimator_)
			{
				IconAnimator_.Play("Idle");
			}
			if ((bool)RootAnimator_)
			{
				RootAnimator_.Play("Idle");
			}
		}

		public void TImeIconCountEnd()
		{
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/systemse.unity3d", "MenuLoad", 0f, base.transform);
			Singleton<CommandController>.Instance.LookSelectJumpToTag(JumpTag_);
			m_InteractiveItem.Click();
		}

		public void TImeIconCountEndAudioOncePlay()
		{
		}

		public void AudioOncePlay()
		{
		}
	}
}
