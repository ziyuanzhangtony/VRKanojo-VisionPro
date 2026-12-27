using System;
using UnityEngine;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class DressBoxIconControl : MonoBehaviour
	{
		private enum DRESSBOXTYPE
		{
			L = 0,
			R = 1,
			D00 = 2,
			D01 = 3,
			D02 = 4,
			D03 = 5,
			TOP = 6,
			TORSO = 7,
			MAX = 8
		}

		[SerializeField]
		private DRESSBOXTYPE DressBoxType_ = DRESSBOXTYPE.TOP;

		[SerializeField]
		private DressRoom DressRoom_;

		[SerializeField]
		private DressMoveGlobal DressMoveGlobal_;

		[SerializeField]
		private MeshRenderer Mesh_;

		[SerializeField]
		private AudioSource TimeCountEndAudio_;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		[SerializeField]
		private VRInteractiveItem m_ChangePrev;

		[SerializeField]
		private VRInteractiveItem m_ChangeNext;

		public VRInteractiveItem M_InteractiveItem
		{
			get
			{
				return m_InteractiveItem;
			}
		}

		public VRInteractiveItem M_ChangePrev
		{
			get
			{
				return m_ChangePrev;
			}
		}

		public VRInteractiveItem M_ChangeNext
		{
			get
			{
				return m_ChangeNext;
			}
		}

		public event Action<DressBoxIconControl> OnButtonSelected;

		private void Start()
		{
			switch (DressBoxType_)
			{
			case DRESSBOXTYPE.D00:
				break;
			case DRESSBOXTYPE.D01:
				break;
			case DRESSBOXTYPE.D02:
				break;
			case DRESSBOXTYPE.TORSO:
				break;
			case DRESSBOXTYPE.D03:
			case DRESSBOXTYPE.TOP:
				break;
			}
		}

		private void Update()
		{
			if (!(DressMoveGlobal_ != null))
			{
				return;
			}
			if (DressMoveGlobal_.DressBoxState_ == DressMoveGlobal.DRESSBOXSTATE.OpenNow)
			{
				DressMoveGlobal_.DressBoxMove_ += Time.deltaTime * 2f;
				if (1f < DressMoveGlobal_.DressBoxMove_)
				{
					DressMoveGlobal_.DressBoxMove_ = 1f;
					DressMoveGlobal_.DressBoxState_ = DressMoveGlobal.DRESSBOXSTATE.Open;
				}
			}
			else if (DressMoveGlobal_.DressBoxState_ == DressMoveGlobal.DRESSBOXSTATE.CloseNow)
			{
				DressMoveGlobal_.DressBoxMove_ -= Time.deltaTime * 2f;
				if (DressMoveGlobal_.DressBoxMove_ < 0f)
				{
					DressMoveGlobal_.DressBoxMove_ = 0f;
					DressMoveGlobal_.DressBoxState_ = DressMoveGlobal.DRESSBOXSTATE.Close;
				}
			}
		}

		private void OnEnable()
		{
			Color white = Color.white;
			white.r = 0f;
			white.g = 0.79f;
			white.b = 1f;
			white.a = 0f;
			if (null != Mesh_)
			{
				Mesh_.material.SetColor("_Color", white);
			}
			m_InteractiveItem.OnOver += HandleOver;
			m_InteractiveItem.OnOut += HandleOut;
			m_InteractiveItem.OnClick += HandleClick;
			if (null != m_ChangePrev)
			{
				m_ChangePrev.OnClick += PrevClick;
			}
			if (null != m_ChangeNext)
			{
				m_ChangeNext.OnClick += NextClick;
			}
		}

		private void OnDisable()
		{
			m_InteractiveItem.OnOver -= HandleOver;
			m_InteractiveItem.OnOut -= HandleOut;
			m_InteractiveItem.OnClick -= HandleClick;
			if (null != m_ChangePrev)
			{
				m_ChangePrev.OnClick += PrevClick;
			}
			if (null != m_ChangeNext)
			{
				m_ChangeNext.OnClick += NextClick;
			}
		}

		private void HandleClick()
		{
			if (DressMoveGlobal_ != null)
			{
				if (DressMoveGlobal_.DressBoxState_ == DressMoveGlobal.DRESSBOXSTATE.Open)
				{
					DressMoveGlobal_.DressBoxState_ = DressMoveGlobal.DRESSBOXSTATE.CloseNow;
				}
				else if (DressMoveGlobal_.DressBoxState_ == DressMoveGlobal.DRESSBOXSTATE.Close)
				{
					DressMoveGlobal_.DressBoxState_ = DressMoveGlobal.DRESSBOXSTATE.OpenNow;
				}
			}
			TimeCountEndAudio_.Play();
		}

		private void HandleOver()
		{
			Color white = Color.white;
			white.r = 0f;
			white.g = 0.79f;
			white.b = 1f;
			white.a = 0.15f;
			if (null != Mesh_)
			{
				Mesh_.material.SetColor("_Color", white);
			}
		}

		private void HandleOut()
		{
			Color white = Color.white;
			white.r = 0f;
			white.g = 0.79f;
			white.b = 1f;
			white.a = 0f;
			if (null != Mesh_)
			{
				Mesh_.material.SetColor("_Color", white);
			}
		}

		private void PrevClick()
		{
			if (DressBoxType_ == DRESSBOXTYPE.TORSO)
			{
				DressRoom_.ChangeBox((int)DressBoxType_, -1);
			}
			else
			{
				DressRoom_.ChangeBox((int)DressBoxType_, 0);
			}
			TimeCountEndAudio_.Play();
		}

		private void NextClick()
		{
			if (DressBoxType_ == DRESSBOXTYPE.TORSO)
			{
				DressRoom_.ChangeBox((int)DressBoxType_, 1);
			}
			else
			{
				DressRoom_.ChangeBox((int)DressBoxType_, 1);
			}
			TimeCountEndAudio_.Play();
		}
	}
}
