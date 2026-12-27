using ASA;
using Manager;
using RootMotion.FinalIK;
using UnityEngine;
using Utility;
using VRKanojo;

public class KissTest : MonoBehaviour
{
	public enum STATE
	{
		STAND = 0,
		PLEASE = 1,
		KISS_LIGHT = 2,
		KISS_DEEP = 3,
		KISS_OUT = 4,
		HIDE = 5,
		END = 6
	}

	[SerializeField]
	private const string shakeLayerName = "Biku";

	private const string shakeLayerAnime_Bust = "Bust";

	private const string shakeLayerAnime_Hip = "Hip";

	private const string shakeLayerAnime_L = "L";

	private const string shakeLayerAnime_R = "R";

	private const string shakeLayerAnime_W = "W";

	[SerializeField]
	[Header("---HFinishIconControl--------------")]
	protected HFinishIconControl HFinishIconControl_;

	[SerializeField]
	[Header("---LocalizeController--------------")]
	private LocalizeController LocalizeController_;

	private KissScene kissScene;

	private CharFemale chaFemale;

	private Animator bodyAnimator;

	private Animator faceAnimator;

	private Transform female_mouth;

	private Transform male_mouth;

	public float animeChangeTime = 0.5f;

	public float kissDis = 0.1f;

	public FBIK_Manager femaleFBIKMgr;

	public float IKSpeed = 5f;

	public TextAsset voiceList;

	private float timer;

	private STATE nowState;

	private KissVoice voice;

	private KissVoice.TYPE lastVoiceType;

	private string anime_body_Wait = "Wait";

	private string anime_body_KissLightIn = "Kiss Light In";

	private string anime_body_KissLightLoop = "Kiss Light Loop";

	private string anime_body_KissDeepLoop = "Kiss Deep Loop";

	private string anime_body_KissDeepOut = "Kiss Deep End In";

	private string anime_face_KissLightIn = "face_kiss_light";

	public AnimeBlink blink;

	public AnimeLipSync lipSync;

	[SerializeField]
	private float hideTime = 5f;

	private float hideTimer;

	[SerializeField]
	private string bustColBaseName = "cf_J_Mune00";

	private Transform bustColBase;

	[SerializeField]
	private string hipColBaseName = "cf_J_Kosi02";

	private Transform hipColBase;

	[SerializeField]
	private float hipColZ = 0.125f;

	[SerializeField]
	private float reactionInterval = 0.25f;

	private float[] reactionTimer = new float[5];

	[SerializeField]
	private float reactChangeSpeed = 0.25f;

	[SerializeField]
	private float shakeInterval = 0.25f;

	private float[] shakeTimer = new float[5];

	private int shakeAnimeLayer;

	private BodyTouch.PART hidePart = BodyTouch.PART.NONE;

	private bool kissed;

	private float setBlush;

	private float kissTimer;

	[SerializeField]
	private float kissDissatisfaction = 3f;

	[SerializeField]
	private float kissSatisfaction = 10f;

	private bool isFirst;

	public void Setup(KissScene kissScene, CharFemale chaFemale)
	{
		this.kissScene = kissScene;
		voice = new KissVoice(voiceList);
		this.chaFemale = chaFemale;
		bodyAnimator = chaFemale.animBody;
		faceAnimator = chaFemale.femaleBody.animFace;
		female_mouth = ASA_Utility.FindTransform(chaFemale.animBody.transform, "cf_J_MouthBase_tr");
		Transform transform = chaFemale.transform;
		Transform poleVector = ASA_Utility.FindTransform(transform.transform, "f_pv_knee_L");
		Transform poleVector2 = ASA_Utility.FindTransform(transform.transform, "f_pv_knee_R");
		Transform target = ASA_Utility.FindTransform(transform.transform, "f_k_leg_L");
		Transform target2 = ASA_Utility.FindTransform(transform.transform, "f_k_leg_R");
		femaleFBIKMgr.fbik = chaFemale.chaBody.animIKCtrl.IK;
		femaleFBIKMgr.SetChain(FullBodyBipedChain.LeftLeg, target, poleVector, 1f, 10f);
		femaleFBIKMgr.SetChain(FullBodyBipedChain.RightLeg, target2, poleVector2, 1f, 10f);
		GameObject gameObject = new GameObject("male_mouth");
		male_mouth = gameObject.transform;
		male_mouth.SetParent(Singleton<Scene>.Instance.MainCamera_.transform, false);
		male_mouth.localPosition = new Vector3(0f, -0.06f, 0.02f);
		male_mouth.localRotation = Quaternion.identity;
		chaFemale.LoadAnimation("kiss", "AC_kiss");
		LoadFaceAnimation(chaFemale, "kiss", "Face_Kiss");
		blink.Setup(faceAnimator, "J_mayu_L_mabataki", new string[2] { "N_eye_hi_L", "N_eye_hi_R" });
		lipSync.animator = faceAnimator;
		chaFemale.femaleBody.fbsCtrl_.enabled = false;
		chaFemale.chaBody.neckLookCtrl.enabled = true;
		chaFemale.chaBody.neckLookCtrl.neckLookScript.enabled = true;
		chaFemale.chaBody.neckLookCtrl.neckLookScript.setEnable(true);
		chaFemale.ChangeLookEyesTarget(1, Singleton<Scene>.Instance.MainCamera_.transform);
		chaFemale.ChangeLookNeckPtn(1, Singleton<Scene>.Instance.MainCamera_.transform);
		hipColBase = ASA_Utility.FindTransform(chaFemale.animBody.transform, hipColBaseName);
		bustColBase = ASA_Utility.FindTransform(chaFemale.animBody.transform, bustColBaseName);
		shakeAnimeLayer = chaFemale.animBody.GetLayerIndex("Biku");
		isFirst = !Singleton<Game>.Instance.isKiss;
		kissed = false;
		kissTimer = 0f;
		PlayVoice(KissVoice.TYPE.START);
		Change(STATE.STAND);
		if (null != HFinishIconControl_)
		{
			HFinishIconControl_.OnClick += ToEnd;
		}
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.AddListener(() =>
			{
				ToEnd();
			});
		}
	}

	private void OnDestroy()
	{
		if (male_mouth != null)
		{
			Object.Destroy(male_mouth.gameObject);
		}
		if (null != HFinishIconControl_)
		{
			HFinishIconControl_.OnClick -= ToEnd;
		}
		LocalizeController_.SetActive_(false);
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
			{
				ToEnd();
			});
		}
	}

	public void LoadFaceAnimation(CharFemale chaFemale, string assetBundleName, string assetName)
	{
		RuntimeAnimatorController runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(assetBundleName, assetName, false, string.Empty);
		if (!(null == runtimeAnimatorController))
		{
			chaFemale.femaleBody.animFace.runtimeAnimatorController = runtimeAnimatorController;
			AssetBundleManager.UnloadAssetBundle(assetBundleName);
		}
	}

	private void Update()
	{
		lipSync.audio = chaFemale.chaBody.asVoice;
		float num = timer;
		timer += Time.deltaTime;
		for (int i = 0; i < reactionTimer.Length; i++)
		{
			if (reactionTimer[i] > 0f)
			{
				reactionTimer[i] -= Time.deltaTime;
			}
		}
		for (int j = 0; j < shakeTimer.Length; j++)
		{
			if (shakeTimer[j] > 0f)
			{
				shakeTimer[j] -= Time.deltaTime;
			}
		}
		switch (nowState)
		{
		case STATE.STAND:
			if (!Singleton<Voice>.Instance.IsVoiceCheck() || lastVoiceType == KissVoice.TYPE.BREATH)
			{
				faceAnimator.CrossFadeInFixedTime(anime_face_KissLightIn, animeChangeTime);
				Change(STATE.PLEASE);
			}
			break;
		case STATE.PLEASE:
			if (KissInCheck())
			{
				Change(STATE.KISS_LIGHT);
			}
			if (num < 10f && timer >= 10f)
			{
				PlayVoice(KissVoice.TYPE.LEAVING);
				Change(STATE.PLEASE);
			}
			if (!Singleton<Voice>.Instance.IsVoiceCheck())
			{
				PlayVoice_Breath();
				faceAnimator.CrossFadeInFixedTime(anime_face_KissLightIn, animeChangeTime);
			}
			break;
		case STATE.KISS_LIGHT:
			kissTimer += Time.deltaTime;
			if (timer >= 1f)
			{
				Change(STATE.KISS_DEEP);
			}
			if (!KissOutCheck())
			{
				Change(STATE.KISS_OUT);
			}
			break;
		case STATE.KISS_DEEP:
			if (!Singleton<Voice>.Instance.IsVoiceCheck())
			{
				PlayVoice(KissVoice.TYPE.KISS_LOOP);
			}
			kissTimer += Time.deltaTime;
			if (!KissOutCheck())
			{
				Change(STATE.KISS_OUT);
			}
			break;
		case STATE.KISS_OUT:
			Update_KissOut();
			break;
		case STATE.HIDE:
			Update_Hide();
			break;
		case STATE.END:
			if (!Singleton<Voice>.Instance.IsVoiceCheck())
			{
				if (GlobalVRKanojo.isEnableSexMode)
				{
					kissScene.ChangeScene("TrueLesson");
				}
				else
				{
					kissScene.ChangeScene("Title");
				}
			}
			break;
		}
		chaFemale.hohoAkaRate = Tween.Spring(chaFemale.hohoAkaRate, setBlush, 2f, Time.deltaTime);
	}

	private void Update_Hide()
	{
		hideTimer -= Time.deltaTime;
		if (KissInCheck())
		{
			hideTimer = 0f;
			Change(STATE.KISS_LIGHT);
			hidePart = BodyTouch.PART.NONE;
		}
		else if (hideTimer <= 0f)
		{
			hidePart = BodyTouch.PART.NONE;
			if (kissed)
			{
				Change(STATE.KISS_OUT);
			}
			else
			{
				setBlush = 0.2f;
				Change(STATE.STAND);
			}
		}
		if (!Singleton<Voice>.Instance.IsVoiceCheck())
		{
			PlayVoice_Breath();
		}
	}

	private void Update_KissOut()
	{
		if (isFirst)
		{
			if (!Singleton<Voice>.Instance.IsVoiceCheck())
			{
				ToEnd();
			}
			return;
		}
		if (KissInCheck())
		{
			Change(STATE.KISS_LIGHT);
		}
		if (!Singleton<Voice>.Instance.IsVoiceCheck())
		{
			PlayVoice_Breath();
		}
	}

	private void ToEnd()
	{
		OVRInspector.instance.Hide();
		Change(STATE.END);
	}

	private void Change(STATE state)
	{
		STATE sTATE = nowState;
		nowState = state;
		switch (state)
		{
		case STATE.STAND:
			bodyAnimator.CrossFadeInFixedTime(anime_body_Wait, animeChangeTime);
			break;
		case STATE.PLEASE:
			bodyAnimator.CrossFadeInFixedTime(anime_body_KissLightIn, animeChangeTime);
			setBlush = 0.2f;
			break;
		case STATE.KISS_LIGHT:
		{
			kissed = true;
			Singleton<Game>.Instance.isKiss = true;
			string stateName = string.Empty;
			if (hidePart == BodyTouch.PART.NONE)
			{
				stateName = anime_body_KissLightLoop;
			}
			else if (hidePart == BodyTouch.PART.BUST)
			{
				stateName = "Kiss Light In From Bust";
			}
			else if (hidePart == BodyTouch.PART.ASOKO)
			{
				stateName = "Kiss Light In From Asoko";
			}
			else if (hidePart == BodyTouch.PART.HIP)
			{
				stateName = "Kiss Light In From Hip";
			}
			bodyAnimator.CrossFadeInFixedTime(stateName, animeChangeTime);
			PlayVoice(KissVoice.TYPE.KISS_LIGHT);
			setBlush = 0.4f;
			break;
		}
		case STATE.KISS_DEEP:
			bodyAnimator.CrossFadeInFixedTime(anime_body_KissDeepLoop, animeChangeTime);
			PlayVoice(KissVoice.TYPE.KISS_LOOP);
			setBlush = 0.5f;
			break;
		case STATE.KISS_OUT:
			switch (sTATE)
			{
			case STATE.KISS_DEEP:
				bodyAnimator.CrossFadeInFixedTime(anime_body_KissDeepOut, animeChangeTime);
				PlayVoice(KissVoice.TYPE.KISS_OUT, 16);
				break;
			case STATE.KISS_LIGHT:
				bodyAnimator.CrossFadeInFixedTime(anime_body_Wait, animeChangeTime);
				PlayVoice(KissVoice.TYPE.KISS_OUT, 4);
				break;
			}
			setBlush = 0.2f;
			break;
		case STATE.HIDE:
			hideTimer = hideTime;
			setBlush = 0.75f;
			break;
		case STATE.END:
			bodyAnimator.CrossFadeInFixedTime(anime_body_Wait, animeChangeTime);
			PlayVoice(KissVoice.TYPE.END);
			setBlush = 0.2f;
			Singleton<Game>.Instance.PlusSetHFlag();
			break;
		}
		timer = 0f;
	}

	public bool KissInCheck()
	{
		return Vector3.Distance(female_mouth.position, male_mouth.position) < kissDis;
	}

	public bool KissOutCheck()
	{
		return Vector3.Distance(female_mouth.position, male_mouth.position) < kissDis * 1.5f;
	}

	private void PlayVoice(KissVoice.TYPE type)
	{
		PlayVoice(voice.SerchVoice(type, CheckVoiceTerms(type)));
	}

	private void PlayVoice(KissVoice.TYPE type, int terms)
	{
		PlayVoice(voice.SerchVoice(type, terms));
	}

	private void PlayVoice(KissVoiceData loadData)
	{
		if (loadData != null)
		{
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
			lipSync.enabled = loadData.lipSync;
			if (loadData.expression != "-")
			{
				faceAnimator.CrossFadeInFixedTime(loadData.expression, animeChangeTime);
			}
			lastVoiceType = loadData.type;
		}
	}

	private void PlayVoice_Breath()
	{
		PlayVoice(KissVoice.TYPE.BREATH);
	}

	private int CheckVoiceTerms(KissVoice.TYPE type)
	{
		int num = 0;
		if (type == KissVoice.TYPE.START)
		{
			num = ((!isFirst) ? (num | 2) : (num | 1));
		}
		if (type == KissVoice.TYPE.BREATHE_HARD)
		{
			num |= 4;
		}
		if (type == KissVoice.TYPE.KISS_LOOP)
		{
			num |= 0x10;
		}
		if (type == KissVoice.TYPE.KISS_OUT)
		{
			num |= 4;
		}
		if (type == KissVoice.TYPE.END)
		{
			num = ((!kissed) ? (num | 0x20) : (isFirst ? (num | 1) : ((kissTimer <= kissDissatisfaction) ? (num | 0x40) : ((!(kissTimer >= kissSatisfaction)) ? (num | 0x80) : (num | 0x100)))));
		}
		return num;
	}

	private static string HideAnimeName(BodyTouch.PART prev, BodyTouch.PART next)
	{
		string text = "Hide ";
		switch (prev)
		{
		case BodyTouch.PART.NONE:
			text += "KissEnd ";
			break;
		case BodyTouch.PART.BUST:
			text += "Bust ";
			break;
		case BodyTouch.PART.ASOKO:
			text += "Asoko ";
			break;
		case BodyTouch.PART.HIP:
			text += "Hip ";
			break;
		}
		switch (next)
		{
		case BodyTouch.PART.BUST:
			text += "To Bust";
			break;
		case BodyTouch.PART.ASOKO:
			text += "To Asoko";
			break;
		case BodyTouch.PART.HIP:
			text += "To Hip";
			break;
		}
		return text;
	}

	public void HandHit(TouchShakeReaction.PART part, TouchShakeHand hand, Vector3 pos, Vector3 vec)
	{
		BodyTouch.REACTION rEACTION = BodyTouch.REACTION.NONE;
		Transform transform = null;
		DynamicBone_Ver02 dynamicBone_Ver = null;
		BodyTouch.PART pART = BodyTouch.PART.NONE;
		bool flag = nowState == STATE.STAND || nowState == STATE.PLEASE || nowState == STATE.HIDE || nowState == STATE.KISS_OUT;
		switch (part)
		{
		case TouchShakeReaction.PART.BUST_L:
			transform = bustColBase;
			rEACTION = BodyTouch.REACTION.BUST_L;
			dynamicBone_Ver = chaFemale.femaleBody.getDynamicBone(CharFemaleBody.DynamicBoneKind.BreastL);
			pART = BodyTouch.PART.BUST;
			break;
		case TouchShakeReaction.PART.BUST_R:
			transform = bustColBase;
			rEACTION = BodyTouch.REACTION.BUST_R;
			dynamicBone_Ver = chaFemale.femaleBody.getDynamicBone(CharFemaleBody.DynamicBoneKind.BreastR);
			pART = BodyTouch.PART.BUST;
			break;
		case TouchShakeReaction.PART.HIPS:
			transform = hipColBase;
			pos = hipColBase.InverseTransformPoint(pos);
			if (pos.z <= hipColZ)
			{
				if (pos.x < 0f)
				{
					rEACTION = BodyTouch.REACTION.HIP_L;
					dynamicBone_Ver = chaFemale.femaleBody.getDynamicBone(CharFemaleBody.DynamicBoneKind.HipL);
				}
				else
				{
					rEACTION = BodyTouch.REACTION.HIP_R;
					dynamicBone_Ver = chaFemale.femaleBody.getDynamicBone(CharFemaleBody.DynamicBoneKind.HipR);
				}
				pART = BodyTouch.PART.HIP;
			}
			else
			{
				rEACTION = BodyTouch.REACTION.ASOKO;
				pART = BodyTouch.PART.ASOKO;
			}
			break;
		}
		bool flag2 = IsEnableReaction(rEACTION);
		bool flag3 = dynamicBone_Ver != null && shakeTimer[(int)rEACTION] <= 0f;
		if (flag3)
		{
			DynamicBoneShake(dynamicBone_Ver, vec);
			shakeTimer[(int)rEACTION] = shakeInterval;
		}
		if (flag2)
		{
			reactionTimer[(int)rEACTION] = reactionInterval;
			bool flag4 = transform.InverseTransformVector(vec).x >= 0f;
			string stateName = string.Empty;
			switch (rEACTION)
			{
			case BodyTouch.REACTION.BUST_L:
			case BodyTouch.REACTION.BUST_R:
				stateName = "Bust" + ((!flag4) ? "L" : "R");
				break;
			case BodyTouch.REACTION.HIP_L:
			case BodyTouch.REACTION.HIP_R:
				stateName = "Hip" + ((!flag4) ? "L" : "R");
				break;
			case BodyTouch.REACTION.ASOKO:
				stateName = "HipW";
				break;
			}
			chaFemale.animBody.CrossFadeInFixedTime(stateName, reactChangeSpeed, shakeAnimeLayer);
			if (flag && pART != BodyTouch.PART.NONE)
			{
				if (nowState != STATE.HIDE || lastVoiceType != KissVoice.TYPE.REFUSE_TOUCH)
				{
					PlayVoice(KissVoice.TYPE.REFUSE_TOUCH);
				}
				if (pART != hidePart)
				{
					string stateName2 = HideAnimeName(hidePart, pART);
					chaFemale.animBody.CrossFadeInFixedTime(stateName2, reactChangeSpeed, 0);
					hidePart = pART;
					Change(STATE.HIDE);
				}
				else
				{
					hideTimer = hideTime;
				}
			}
		}
		if (flag2 || flag3)
		{
			hand.Vibration(vec.magnitude);
		}
	}

	private void DynamicBoneShake(DynamicBone_Ver02 dynamicBone, Vector3 v)
	{
		int particleCount = dynamicBone.getParticleCount();
		for (int i = 0; i < particleCount; i++)
		{
			DynamicBone_Ver02.Particle particle = dynamicBone.getParticle(i);
			particle.Position += v * Time.deltaTime;
		}
	}

	private bool IsEnableReaction(BodyTouch.REACTION hitPos)
	{
		if (isFirst && nowState == STATE.STAND)
		{
			return false;
		}
		if (IsEndFlow())
		{
			return false;
		}
		return hitPos != BodyTouch.REACTION.NONE && reactionTimer[(int)hitPos] <= 0f;
	}

	private bool IsEndFlow()
	{
		if (isFirst && nowState == STATE.KISS_OUT)
		{
			return true;
		}
		if (nowState == STATE.END)
		{
			return true;
		}
		return false;
	}
}
