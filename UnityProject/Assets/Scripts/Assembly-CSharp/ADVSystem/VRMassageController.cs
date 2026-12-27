using Manager;
using UnityEngine;
using VRKanojoTouch;

namespace ADVSystem
{
	public class VRMassageController : MonoBehaviour
	{
		public LayerMask mask;

		[SerializeField]
		private Animator anim_;

		[SerializeField]
		private Vector3 defaultPos_;

		[SerializeField]
		private Quaternion defaultRot_;

		[SerializeField]
		private Vector3 setPos = Vector3.zero;

		[SerializeField]
		private Vector3 setRot = Vector3.zero;

		public AudioClip m_clipA;

		private byte[] m_vibrationData;

		private Transform StartParent_;

		private bool isMassageOnBody;

		public int PleasureCount;

		public bool PleasureMassage;

		private string BeforeMassageVoiveName = string.Empty;

		[SerializeField]
		private Transform massage_;

		[SerializeField]
		private int EventCase;

		private TrackedController trackedController;

		private void Awake()
		{
			defaultPos_ = massage_.localPosition;
			defaultRot_ = massage_.localRotation;
		}

		private void Start()
		{
			if (m_clipA != null)
			{
				m_vibrationData = TrackedController.AudioClipToVibrationData(m_clipA);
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
			if (null != trackedController)
			{
				trackedController.VibrationStop();
			}
		}

		public void SetEventCase(int case_)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			string assetBundleName = "sound/data/pcm/vm/00.unity3d";
			Debug.Log("___SetEventCase:" + case_);
			EventCase = case_;
			switch (EventCase)
			{
			case 0:
				break;
			case 1:
			{
				Voice instance = Singleton<Voice>.Instance;
				Transform voiceTrans = female.chaBody.objHeadBone.transform;
				instance.OnecePlay(0, assetBundleName, "vm_00_000_03", 1f, 0f, true, voiceTrans);
				Singleton<CommandController>.Instance.IsCommandEnd = true;
				break;
			}
			case 2:
				break;
			case 3:
				break;
			case 4:
				EventCase = 5;
				Singleton<CommandController>.Instance.IsCommandEnd = true;
				break;
			}
		}

		public int GetEventCase()
		{
			return EventCase;
		}

		public void SetStart(Vector3 pos_, Vector3 rot_, Vector3 scale_, Transform parent_)
		{
			if (null != massage_)
			{
				massage_.GetComponent<Rigidbody>().isKinematic = true;
				StartParent_ = parent_;
			}
			PleasureCount = 0;
			PleasureMassage = false;
		}

		private void Update()
		{
			if (!Singleton<CommandController>.Instance)
			{
				return;
			}
			if ((bool)Singleton<CommandController>.Instance)
			{
				switch (GetEventCase())
				{
				case 0:
					if (null != massage_)
					{
						if (null != StartParent_)
						{
							massage_.transform.position = StartParent_.position;
							massage_.transform.rotation = StartParent_.rotation;
						}
						massage_.transform.localPosition = new Vector3(massage_.transform.localPosition.x + setPos.x, massage_.transform.localPosition.y + setPos.y, massage_.transform.localPosition.z + setPos.z);
						massage_.transform.localEulerAngles = new Vector3(massage_.transform.localEulerAngles.x + setRot.x, massage_.transform.localEulerAngles.y + setRot.y, massage_.transform.localEulerAngles.z + setRot.z);
					}
					break;
				}
			}
			if (isMassageOnBody)
			{
				if (null != anim_)
				{
					anim_.Play("MassageAnim");
				}
				if (null != trackedController)
				{
					trackedController.Vibration(m_vibrationData);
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

		public void MassagePlayStop(bool flag_, Hand.HANDEDNESS handeddness)
		{
			Debug.Log("MassagePlayStop:" + flag_);
			if (flag_)
			{
				if ((bool)Singleton<CommandController>.Instance)
				{
					Debug.Log("GetEventCase:" + GetEventCase());
					switch (GetEventCase())
					{
					case 0:
						SetEventCase(1);
						break;
					}
				}
				isMassageOnBody = false;
				trackedController = TrackedController.GetController(handeddness);
			}
			else
			{
				if (null != anim_)
				{
					anim_.Play("Null");
				}
				if (null != trackedController)
				{
					trackedController.VibrationStop();
				}
				isMassageOnBody = false;
				trackedController = null;
			}
		}

		public void SetDefaultPosRot()
		{
			massage_.localPosition = new Vector3(defaultPos_.x, defaultPos_.y, defaultPos_.z);
			massage_.localRotation = new Quaternion(defaultRot_.x, defaultRot_.y, defaultRot_.z, defaultRot_.w);
			massage_.GetComponent<Rigidbody>().isKinematic = false;
			massage_.GetComponent<Rigidbody>().ResetCenterOfMass();
			massage_.GetComponent<Rigidbody>().ResetInertiaTensor();
			massage_.GetComponent<Rigidbody>().isKinematic = true;
		}
	}
}
