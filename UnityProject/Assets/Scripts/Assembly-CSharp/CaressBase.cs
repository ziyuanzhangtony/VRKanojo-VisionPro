using ASA;
using Manager;
using RootMotion.FinalIK;
using UnityEngine;
using VRKanojo;

public class CaressBase : MonoBehaviour
{
	public enum SE_TYPE
	{
		NONE = -1,
		HAND = 0,
		VIBRATOR = 1,
		LICK = 2,
		NUM = 3
	}

	protected const string REACTION_No = "No";

	protected const string REACTION_Lo = "Lo";

	protected const string REACTION_Hi = "Hi";

	protected const string REACTION_BustL = "BustL";

	protected const string REACTION_BustR = "BustR";

	protected const string REACTION_BustW = "BustW";

	protected const string REACTION_HipL = "HipR";

	protected const string REACTION_HipR = "HipL";

	protected const string REACTION_HipW = "HipW";

	protected CharFemale chaFemale;

	protected Animator femaleFace;

	protected Animator femaleAnimator;

	public FBIK_Manager femaleFBIK;

	[SerializeField]
	protected AnimeBlink blink;

	[SerializeField]
	protected AnimeLipSync lipSync;

	[SerializeField]
	protected float animeChangeSpeed = 0.25f;

	[SerializeField]
	protected float expressionChangeSpeed = 0.5f;

	[SerializeField]
	protected TextAsset voiceList;

	protected CaressVoice voice;

	protected CaressVoice.TYPE lastVoice;

	[SerializeField]
	protected HeartMarkController HeartMarkController_;

	[SerializeField]
	protected float xtcDown = 0.05f;

	protected bool sceneOut;

	protected bool doEnything;

	protected int xtcNum;

	protected bool xtcCancel;

	protected bool isFirst;

	protected float leaveTimer;

	protected int bikuLayer;

	protected float feelAnimeTimer;

	[SerializeField]
	protected float feelMinTime = 1f;

	[SerializeField]
	protected float feelMaxTime = 3f;

	[SerializeField]
	protected AudioSource se_audio;

	[SerializeField]
	protected AudioClip se_hand;

	[SerializeField]
	protected AudioClip se_vibrator;

	[SerializeField]
	protected AudioClip se_lick;

	protected SE_TYPE se_type = SE_TYPE.NONE;

	[SerializeField]
	[Header("---LocalizeController--------------")]
	protected LocalizeController LocalizeController_;

	public float XTC_Value { get; set; }

	protected void Setup_Base()
	{
		string assetBundleName = "list/h/00.unity3d";
		TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(assetBundleName, "voice_01_00", false, string.Empty);
		if ((bool)textAsset)
		{
			voiceList = textAsset;
		}
		AssetBundleManager.UnloadAssetBundle(assetBundleName);
		voice = new CaressVoice(voiceList);
		feelAnimeTimer = 0f;
		isFirst = !Singleton<Game>.Instance.isAibu;
	}

	protected void Setup_Female(CharFemale chaFemale)
	{
		this.chaFemale = chaFemale;
		femaleAnimator = chaFemale.animBody;
		femaleFace = chaFemale.femaleBody.animFace;
		femaleFBIK.fbik = chaFemale.chaBody.animIKCtrl.IK;
		SetupFemaleIK(femaleFBIK);
		blink.Setup(femaleFace, "J_mayu_L_mabataki", new string[2] { "N_eye_hi_L", "N_eye_hi_R" });
		lipSync.animator = femaleFace;
		chaFemale.femaleBody.fbsCtrl_.enabled = false;
		Transform parent = ASA_Utility.FindTransform(chaFemale.animBody.transform, "cf_J_Kokan");
		se_audio.transform.SetParent(parent, false);
		bikuLayer = femaleAnimator.GetLayerIndex("Biku");
	}

	private void OnDestroy()
	{
		if (se_audio != null)
		{
			Object.Destroy(se_audio.gameObject);
		}
	}

	private void SetupFemaleIK(FBIK_Manager fbikMgr)
	{
		Transform transform = chaFemale.transform;
		Transform poleVector = ASA_Utility.FindTransform(transform.transform, "f_pv_elbo_L");
		Transform poleVector2 = ASA_Utility.FindTransform(transform.transform, "f_pv_elbo_R");
		Transform poleVector3 = ASA_Utility.FindTransform(transform.transform, "f_pv_knee_L");
		Transform poleVector4 = ASA_Utility.FindTransform(transform.transform, "f_pv_knee_R");
		Transform target = ASA_Utility.FindTransform(transform.transform, "k_f_spine01_00");
		Transform target2 = ASA_Utility.FindTransform(transform.transform, "k_f_kosi01_00");
		Transform target3 = ASA_Utility.FindTransform(transform.transform, "f_k_leg_L");
		Transform target4 = ASA_Utility.FindTransform(transform.transform, "f_k_leg_R");
		fbikMgr.SetChain(FullBodyBipedChain.LeftArm, target, poleVector, 1f, 10f);
		fbikMgr.SetChain(FullBodyBipedChain.RightArm, target2, poleVector2, 1f, 10f);
		fbikMgr.SetChain(FullBodyBipedChain.LeftLeg, target3, poleVector3, 1f, 10f);
		fbikMgr.SetChain(FullBodyBipedChain.RightLeg, target4, poleVector4, 1f, 10f);
	}

	protected void LoadFaceAnimation(Animator animator, string assetBundleName, string assetName)
	{
		RuntimeAnimatorController runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(assetBundleName, assetName, false, string.Empty);
		if (!(null == runtimeAnimatorController))
		{
			animator.runtimeAnimatorController = runtimeAnimatorController;
			AssetBundleManager.UnloadAssetBundle(assetBundleName);
		}
	}

	public void DisableXTCGage(bool flag_)
	{
		HeartMarkController_.SetActiveMode(flag_);
	}

	protected void Update_XTC_Gage()
	{
		HeartMarkController_.ChangeValue(XTC_Value);
	}

	protected void Update_LeavTimer(bool addXTC)
	{
		if (addXTC)
		{
			leaveTimer = 0f;
			return;
		}
		leaveTimer += Time.deltaTime;
		if (leaveTimer >= 20f && lastVoice == CaressVoice.TYPE.BREATH)
		{
			PlayVoice(CaressVoice.TYPE.LEAVING);
			leaveTimer = 0f;
		}
	}

	protected void ResetleaveTimer()
	{
		leaveTimer = 0f;
	}

	protected void PlayVoice(CaressVoice.TYPE type)
	{
		PlayVoice(voice.SerchVoice(type, CheckVoiceTerms(type)));
	}

	protected void PlayVoice(CaressVoice.TYPE type, int terms)
	{
		PlayVoice(voice.SerchVoice(type, terms));
	}

	protected void PlayVoice(CaressVoiceData loadData)
	{
		if (loadData == null)
		{
			return;
		}
		Transform transform = Singleton<Voice>.Instance.OnecePlayChara(0, loadData.assetbundle, loadData.file, 1f, 0f, false, chaFemale.chaBody.objHeadBone.transform);
		chaFemale.SetVoice(transform);
		if (loadData.file.Contains("h_a_"))
		{
			LocalizeController_.SetActive_(false);
		}
		else
		{
			LocalizeController_.SetLocalizeText(loadData.file);
		}
		if (loadData.expression != "-")
		{
			if (loadData.lipSync)
			{
				femaleFace.CrossFadeInFixedTime(loadData.expression, expressionChangeSpeed);
			}
			else
			{
				string file = loadData.file;
				chaFemale.animFace.SetLayerWeight(0, 1f);
				femaleFace.CrossFadeInFixedTime(file, expressionChangeSpeed, 0);
			}
		}
		lipSync.enabled = loadData.lipSync;
		lastVoice = loadData.type;
	}

	protected int CheckVoiceTerms(CaressVoice.TYPE type)
	{
		int num = 0;
		if (type == CaressVoice.TYPE.START)
		{
			num = ((!isFirst) ? (num | 2) : (num | 1));
		}
		if (type == CaressVoice.TYPE.BREATHE_HARD)
		{
			num |= 8;
		}
		if (type == CaressVoice.TYPE.FEEL_LOOP)
		{
			num |= 4;
		}
		if (type == CaressVoice.TYPE.FEEL_SERIF)
		{
			num |= 4;
		}
		if (type == CaressVoice.TYPE.FEEL_VOICE)
		{
			num |= 4;
		}
		if (type == CaressVoice.TYPE.END)
		{
			if (!doEnything)
			{
				num |= 0x20;
			}
			else if (!isFirst)
			{
				num = (xtcCancel ? (num | 0x80) : ((xtcNum == 0) ? (num | 0x40) : ((xtcNum < 3) ? (num | 0x100) : (num | 0x200))));
			}
			else
			{
				num |= 1;
				Singleton<Game>.Instance.isAibu = true;
			}
		}
		return num;
	}

	protected float NextFeelAnimeTime()
	{
		return Mathf.Lerp(feelMaxTime, feelMinTime, XTC_Value);
	}
}
