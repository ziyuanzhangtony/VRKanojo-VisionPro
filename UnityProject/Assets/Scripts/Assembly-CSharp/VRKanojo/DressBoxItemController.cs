using System;
using Manager;
using UnityEngine;
using UnityEngine.Events;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class DressBoxItemController : MonoBehaviour
	{
		[Serializable]
		public class LeverClickedEvent : UnityEvent<int>
		{
		}

		public DressFbxTypeInfo ftinfo;

		public MeshRenderer checkMeshRenderer_;

		[SerializeField]
		public LeverClickedEvent onClick = new LeverClickedEvent();

		[SerializeField]
		private AudioSource AudioSource_;

		[SerializeField]
		private VRInteractiveItem m_InteractiveItem;

		public VRInteractiveItem M_InteractiveItem
		{
			get
			{
				return m_InteractiveItem;
			}
		}

		public event Action<DressBoxItemController> OnButtonSelected;

		private void Update()
		{
			if (!(null != ftinfo))
			{
				return;
			}
			int id = ftinfo.info.Id;
			switch (ftinfo.TypeCate_)
			{
			case 2:
				if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(ftinfo.id_) && id == Singleton<Dress>.Instance.clothIDInfo[ftinfo.id_])
				{
					checkMeshRenderer_.enabled = true;
				}
				else
				{
					checkMeshRenderer_.enabled = false;
				}
				break;
			case 3:
				if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(ftinfo.id_) && Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] == id)
				{
					checkMeshRenderer_.enabled = true;
				}
				else
				{
					checkMeshRenderer_.enabled = false;
				}
				break;
			}
		}

		private void OnEnable()
		{
			if (null == m_InteractiveItem)
			{
				m_InteractiveItem = GetComponent<VRInteractiveItem>();
			}
			m_InteractiveItem.OnClick += HandleSelectionComplete;
			m_InteractiveItem.OnOver += HandleOver;
			m_InteractiveItem.OnOut += HandleOut;
		}

		private void OnDisable()
		{
			m_InteractiveItem.OnClick -= HandleSelectionComplete;
			m_InteractiveItem.OnOver -= HandleOver;
			m_InteractiveItem.OnOut -= HandleOut;
		}

		private void HandleOver()
		{
		}

		private void HandleOut()
		{
		}

		private void HandleSelectionComplete()
		{
			if (null != ftinfo && (bool)Singleton<Dress>.Instance)
			{
				SetClothOnClick();
			}
		}

		private void SetClothOnClickCalc(int Category_, int Id_, int key_)
		{
			if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(key_))
			{
				if (Id_ == Singleton<Dress>.Instance.clothIDInfo[key_])
				{
					Singleton<Dress>.Instance.clothIDInfo[key_] = 0;
				}
				else
				{
					Singleton<Dress>.Instance.clothIDInfo[key_] = Id_;
				}
			}
			else
			{
				Singleton<Dress>.Instance.clothIDInfo[key_] = Id_;
			}
		}

		private void SetClothOnClick()
		{
			int category = ftinfo.info.Category;
			int id = ftinfo.info.Id;
			string parent = ftinfo.info.Parent;
			int typeCate_ = ftinfo.TypeCate_;
			int typeFbx_ = ftinfo.TypeFbx_;
			switch (typeCate_)
			{
			case 2:
				switch (typeFbx_)
				{
				case 5:
					if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(0))
					{
						if (id != Singleton<Dress>.Instance.clothIDInfo[0])
						{
							Singleton<Dress>.Instance.clothIDInfo[0] = id;
							Singleton<Dress>.Instance.clothIDInfo[1] = id;
						}
					}
					else
					{
						Singleton<Dress>.Instance.clothIDInfo[0] = id;
						Singleton<Dress>.Instance.clothIDInfo[1] = id;
					}
					break;
				case 6:
					SetClothOnClickCalc(category, id, 1);
					break;
				case 7:
					SetClothOnClickCalc(category, id, 2);
					break;
				case 8:
					if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(3))
					{
						if (id == Singleton<Dress>.Instance.clothIDInfo[3])
						{
							if (GlobalVRKanojo.isEnableSexMode)
							{
								Singleton<Dress>.Instance.clothIDInfo[3] = 0;
								Singleton<Dress>.Instance.clothIDInfo[2] = 0;
							}
						}
						else
						{
							Singleton<Dress>.Instance.clothIDInfo[3] = id;
							Singleton<Dress>.Instance.clothIDInfo[2] = id;
						}
					}
					else
					{
						Singleton<Dress>.Instance.clothIDInfo[3] = id;
						Singleton<Dress>.Instance.clothIDInfo[2] = id;
					}
					break;
				case 9:
					SetClothOnClickCalc(category, id, 4);
					break;
				case 10:
					SetClothOnClickCalc(category, id, 5);
					break;
				case 11:
					SetClothOnClickCalc(category, id, 6);
					break;
				case 12:
					SetClothOnClickCalc(category, id, 7);
					break;
				case 13:
					SetClothOnClickCalc(category, id, 8);
					break;
				case 14:
					SetClothOnClickCalc(category, id, 9);
					break;
				case 15:
					SetClothOnClickCalc(category, id, 10);
					break;
				}
				break;
			case 3:
				if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(ftinfo.id_) && Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] == id)
				{
					Singleton<Dress>.Instance.accIDInfo.Remove(ftinfo.id_);
					Singleton<Dress>.Instance.accParentKeyInfo.Remove(ftinfo.id_);
				}
				else
				{
					Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] = id;
					Singleton<Dress>.Instance.accParentKeyInfo[ftinfo.id_] = parent;
				}
				break;
			}
		}

		public void TImeIconCountEnd()
		{
			AudioSource_.Stop();
			m_InteractiveItem.Click();
			base.gameObject.SetActive(false);
		}

		public void TImeIconCountEndAudioOncePlay()
		{
		}

		public void AudioOncePlay()
		{
			AudioSource_.Stop();
			AudioSource_.Play();
		}
	}
}
