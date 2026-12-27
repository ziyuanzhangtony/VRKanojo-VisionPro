using Manager;
using UnityEngine;

namespace ADVSystem
{
	public class InteractiveMassageController : MonoBehaviour
	{
		public LayerMask mask;

		[SerializeField]
		private OVRInput.Controller controller;

		[SerializeField]
		private Animator anim_;

		public AudioClip m_clipA;

		private OVRHapticsClip m_hapticsClipA;

		private OVRHaptics.OVRHapticsChannel m_hapticsChannel;

		private bool isMassageOnBody;

		public int PleasureCount;

		public bool PleasureMassage;

		private string BeforeMassageVoiveName = string.Empty;

		[SerializeField]
		private int EventCase;

		private void Awake()
		{
		}

		private void Start()
		{
			if (m_clipA != null)
			{
				m_hapticsClipA = new OVRHapticsClip(m_clipA);
			}
		}

		public bool GetMassageOnBody()
		{
			return isMassageOnBody;
		}

		public void SetMassageOnBody(bool flag_)
		{
			if (flag_)
			{
				isMassageOnBody = true;
				return;
			}
			isMassageOnBody = false;
			if (null != anim_)
			{
				anim_.Play("Null");
			}
			if (m_hapticsChannel != null)
			{
				m_hapticsChannel.Clear();
			}
		}

		public int GetEventCase()
		{
			return EventCase;
		}

		public void SetStart(Vector3 pos_, Vector3 rot_, Vector3 scale_, Transform parent_)
		{
			PleasureCount = 0;
			PleasureMassage = false;
		}

		private void Update()
		{
			switch (GetEventCase())
			{
			}
			if (isMassageOnBody)
			{
				if (null != anim_)
				{
					anim_.Play("MassageAnim");
				}
				if (m_hapticsChannel != null)
				{
					m_hapticsChannel.Queue(m_hapticsClipA);
				}
			}
			if (!PleasureMassage && 10 < PleasureCount)
			{
				NonPreaure(9);
				PleasureMassage = true;
			}
		}

		private void MassageVoive(string[] VoiceList_, Transform trans_, CharFemale female_)
		{
			if (Singleton<Voice>.Instance.IsVoiceCheck() || 5 < Random.Range(0, 10))
			{
				return;
			}
			string assetBundleName = "sound/data/pcm/vm/00.unity3d";
			int max = VoiceList_.Length;
			int num = Random.Range(0, max);
			if (1 < VoiceList_.Length && BeforeMassageVoiveName.Equals(VoiceList_[num]))
			{
				do
				{
					num = Random.Range(0, max);
				}
				while (BeforeMassageVoiveName.Equals(VoiceList_[num]));
			}
			BeforeMassageVoiveName = VoiceList_[num];
			Singleton<Voice>.Instance.OnecePlay(0, assetBundleName, VoiceList_[num], 1f, 0f, true, trans_);
		}

		private void NonPreaure(int case_)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			switch (case_)
			{
			case 0:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_002_01", 0.4f, 0);
				string[] voiceList_6 = new string[3] { "vm_00_001_00", "vm_00_001_01", "vm_00_001_02" };
				MassageVoive(voiceList_6, female.chaBody.objHeadBone.transform, female);
				PleasureCount++;
				break;
			}
			case 1:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_002_00", 0.4f, 0);
				string[] voiceList_2 = new string[3] { "vm_00_001_00", "vm_00_001_01", "vm_00_001_02" };
				MassageVoive(voiceList_2, female.chaBody.objHeadBone.transform, female);
				PleasureCount++;
				break;
			}
			case 2:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_003_01", 0.4f, 0);
				string[] voiceList_11 = new string[3] { "vm_00_003_00", "vm_00_003_01", "vm_00_003_02" };
				MassageVoive(voiceList_11, female.chaBody.objHeadBone.transform, female);
				PleasureCount++;
				break;
			}
			case 3:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_003_00", 0.4f, 0);
				string[] voiceList_9 = new string[3] { "vm_00_003_00", "vm_00_003_01", "vm_00_003_02" };
				MassageVoive(voiceList_9, female.chaBody.objHeadBone.transform, female);
				PleasureCount++;
				break;
			}
			case 4:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_004_02", 0.2f, 0);
				string[] voiceList_4 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_4, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 5:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_004_00", 0.2f, 0);
				string[] voiceList_12 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_12, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 6:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_005_01", 0.2f, 0);
				string[] voiceList_10 = new string[4] { "vm_00_006_00", "vm_00_006_01", "vm_00_006_02", "vm_00_006_03" };
				MassageVoive(voiceList_10, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 7:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_005_00", 0.2f, 0);
				string[] voiceList_8 = new string[4] { "vm_00_006_00", "vm_00_006_01", "vm_00_006_02", "vm_00_006_03" };
				MassageVoive(voiceList_8, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 8:
				female.animBody.CrossFadeInFixedTime("vm_00_005_02", 0.2f, 0);
				break;
			case 9:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_006_00", 0.5f, 0);
				string[] voiceList_7 = new string[1] { "vm_00_007_01" };
				MassageVoive(voiceList_7, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 100:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_004_03", 0.2f, 0);
				string[] voiceList_5 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_5, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 101:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_004_01", 0.2f, 0);
				string[] voiceList_3 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_3, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 102:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_005_02", 0.1f, 0);
				string[] voiceList_ = new string[2] { "vm_00_006_04", "vm_00_007_02" };
				MassageVoive(voiceList_, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			}
		}

		private void Preaure(int case_)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			switch (case_)
			{
			case 0:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_007_01", 0.4f, 0);
				string[] voiceList_6 = new string[3] { "vm_00_001_00", "vm_00_001_01", "vm_00_001_02" };
				MassageVoive(voiceList_6, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 1:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_007_00", 0.4f, 0);
				string[] voiceList_4 = new string[3] { "vm_00_001_00", "vm_00_001_01", "vm_00_001_02" };
				MassageVoive(voiceList_4, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 2:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_008_01", 0.4f, 0);
				string[] voiceList_2 = new string[3] { "vm_00_003_00", "vm_00_003_01", "vm_00_003_02" };
				MassageVoive(voiceList_2, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 3:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_008_00", 0.4f, 0);
				string[] voiceList_12 = new string[3] { "vm_00_003_00", "vm_00_003_01", "vm_00_003_02" };
				MassageVoive(voiceList_12, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 4:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_009_02", 0.2f, 0);
				string[] voiceList_11 = new string[4] { "vm_00_006_00", "vm_00_006_01", "vm_00_006_02", "vm_00_006_03" };
				MassageVoive(voiceList_11, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 5:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_009_00", 0.2f, 0);
				string[] voiceList_10 = new string[4] { "vm_00_006_00", "vm_00_006_01", "vm_00_006_02", "vm_00_006_03" };
				MassageVoive(voiceList_10, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 6:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_010_01", 0.2f, 0);
				string[] voiceList_9 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_9, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 7:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_010_00", 0.2f, 0);
				string[] voiceList_8 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_8, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 8:
				female.animBody.CrossFadeInFixedTime("vm_00_005_02", 0.2f, 0);
				break;
			case 9:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_011_00", 0.2f, 0);
				string[] voiceList_7 = new string[1] { "vm_00_007_01" };
				MassageVoive(voiceList_7, female.chaBody.objHeadBone.transform, female);
				break;
			}
			case 100:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_009_03", 0.2f, 0);
				string[] voiceList_5 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_5, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 101:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_009_01", 0.2f, 0);
				string[] voiceList_3 = new string[4] { "vm_00_008_00", "vm_00_008_01", "vm_00_008_02", "vm_00_008_03" };
				MassageVoive(voiceList_3, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			case 102:
			{
				female.animBody.CrossFadeInFixedTime("vm_00_011_00", 0.1f, 0);
				string[] voiceList_ = new string[2] { "vm_00_006_04", "vm_00_007_02" };
				MassageVoive(voiceList_, female.chaBody.objHeadBone.transform, female);
				PleasureCount--;
				if (PleasureCount < 0)
				{
					PleasureCount = 0;
				}
				break;
			}
			}
		}

		public void MassageReAction(int case_)
		{
			if (!PleasureMassage)
			{
				NonPreaure(case_);
			}
			else
			{
				Preaure(case_);
			}
		}

		public void MassagePlayStop(bool flag_, OVRInput.Controller hand_)
		{
			Debug.Log("MassagePlayStop:" + flag_);
			if (flag_)
			{
				Debug.Log("GetEventCase:" + GetEventCase());
				switch (GetEventCase())
				{
				}
				isMassageOnBody = false;
				controller = hand_;
				m_hapticsChannel = ((controller != OVRInput.Controller.LTouch) ? OVRHaptics.RightChannel : OVRHaptics.LeftChannel);
				return;
			}
			if (null != anim_)
			{
				anim_.Play("Null");
			}
			if (m_hapticsChannel != null)
			{
				m_hapticsChannel.Clear();
			}
			isMassageOnBody = false;
			controller = OVRInput.Controller.None;
		}

		public void SetDefaultPosRot()
		{
		}
	}
}
