using System;
using Manager;
using UnityEngine;
using UnityEngine.Events;
using VRKanojo.Utils;

namespace VRKanojo
{
	public class HeadPhoneController : MonoBehaviour
	{
		[Serializable]
		public class LeverClickedEvent : UnityEvent<int>
		{
		}

		[SerializeField]
		private MeshRenderer mesh_;

		[SerializeField]
		private Material mate_;

		public HeadPhoneFbxTypeInfo ftinfo;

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

		public event Action<HeadPhoneController> OnButtonSelected;

		private void Start()
		{
			string s = base.gameObject.name;
			int num = int.Parse(s) / 1000;
			int num2 = int.Parse(s) % 1000;
			int typeCate_ = num / 100;
			int typeFbx_ = num % 100;
			ftinfo = base.gameObject.AddComponent<HeadPhoneFbxTypeInfo>();
			ftinfo.info = new ListTypeFbx();
			ftinfo.info.Category = num;
			ftinfo.info.Id = num2;
			ftinfo.TypeCate_ = typeCate_;
			ftinfo.TypeFbx_ = typeFbx_;
			if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(ftinfo.id_) && Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] == num2)
			{
				mesh_.material = mate_;
			}
		}

		private void Update()
		{
			if (!(null != ftinfo))
			{
				return;
			}
			int id = ftinfo.info.Id;
			int typeCate_ = ftinfo.TypeCate_;
			if (typeCate_ == 3)
			{
				if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(ftinfo.id_) && Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] == id)
				{
					checkMeshRenderer_.enabled = true;
				}
				else
				{
					checkMeshRenderer_.enabled = false;
				}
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

		private void SetClothOnClick()
		{
			int id = ftinfo.info.Id;
			string parent = ftinfo.info.Parent;
			int typeCate_ = ftinfo.TypeCate_;
			if (typeCate_ == 3)
			{
				if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(ftinfo.id_) && Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] == id)
				{
					Singleton<Dress>.Instance.accIDInfo.Remove(ftinfo.id_);
					Singleton<Dress>.Instance.accParentKeyInfo.Remove(ftinfo.id_);
				}
				else
				{
					Singleton<Dress>.Instance.accIDInfo[ftinfo.id_] = id;
					Singleton<Dress>.Instance.accParentKeyInfo[ftinfo.id_] = parent;
					mesh_.material = mate_;
				}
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
