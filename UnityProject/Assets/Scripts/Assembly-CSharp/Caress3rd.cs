using Manager;
using UnityEngine;
using Utility;
using VRKanojo;

public class Caress3rd : CaressBase
{
	private enum STATE
	{
		WAIT = 0,
		LOOP = 1,
		SP = 2,
		XTC = 3,
		AFTER = 4
	}

	[SerializeField]
	[Header("---HFinishIconControl--------------")]
	protected HFinishIconControl HFinishIconControl_;

	private CharMale chaMale;

	private Animator maleAnimator;

	[SerializeField]
	private FBIK_Manager maleFBIK;

	private STATE state;

	private int actNo;

	private int varNo;

	private float timer;

	private float loopSpeed = 1f;

	[SerializeField]
	private float loopSpeedMin = 0.5f;

	[SerializeField]
	private float loopSpeedMax = 2f;

	[SerializeField]
	private float spSpeed = 3f;

	[SerializeField]
	private float xtcSpeed = 0.7f;

	private float inputSpeed = 0.2f;

	[SerializeField]
	private float reactionChangeSpeed = 0.25f;

	[SerializeField]
	private TextAsset setupXML;

	private CaressData caressData;

	private AibuScene3rd aibuScene;

	public float xtcValMin = 0.1f;

	public float xtcValMax = 0.2f;

	protected float se_value;

	[SerializeField]
	protected float se_threshold = 0.25f;

	public void Setup(AibuScene3rd aibuScene, CharFemale chaFemale, CharMale chaMale)
	{
		this.aibuScene = aibuScene;
		maleAnimator = chaMale.animBody;
		maleFBIK.fbik = chaMale.chaBody.animIKCtrl.IK;
		Setup_Base();
		Setup_Female(chaFemale);
		chaFemale.chaBody.neckLookCtrl.enabled = false;
		chaFemale.chaBody.neckLookCtrl.neckLookScript.enabled = false;
		chaFemale.chaBody.neckLookCtrl.neckLookScript.setEnable(false);
		chaFemale.ChangeLookEyesTarget(0);
		chaFemale.ChangeLookNeckPtn(0);
		string assetBundleName = "h/anim/female/01.unity3d";
		string assetName = "vk_aibu_f_00_000_00_motion";
		chaFemale.LoadAnimation(assetBundleName, assetName);
		assetBundleName = "animator/female/face/00.unity3d";
		assetName = "vk_aibu_00_000_00_face";
		chaFemale.chaBody.LoadFaceAnimation(assetBundleName, assetName);
		assetBundleName = "animator/male/h/01.unity3d";
		assetName = "vk_aibu_m_00_000_00_motion";
		chaMale.LoadAnimation(assetBundleName, assetName);
		caressData = new CaressData(setupXML);
		caressData.Setup(femaleAnimator.transform, maleAnimator.transform);
		PlayVoice(CaressVoice.TYPE.START);
		actNo = 0;
		ChangeAct(0);
		ChangeState(STATE.WAIT);
		HFinishIconControl_.OnClick += ToEnd;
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
		HFinishIconControl_.OnClick -= ToEnd;
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
			{
				ToEnd();
			});
		}
	}

	private void Update()
	{
		lipSync.audio = chaFemale.chaBody.asVoice;
		if (sceneOut)
		{
			if (!Singleton<Voice>.Instance.IsVoiceCheck())
			{
				aibuScene.ChangeScene("TrueLesson");
			}
			return;
		}
		timer += Time.deltaTime;
		Update_State();
		float value = 0.5f / femaleAnimator.speed;
		femaleAnimator.SetFloat("ReactionSpeed", value);
		bool addXTC = CalcXTC();
		CalcVoice(addXTC);
		CalcSE();
		Update_LeavTimer(addXTC);
	}

	private void Update_State()
	{
		if (sceneOut)
		{
			return;
		}
		if (state == STATE.WAIT)
		{
			if (VK_Input.H_ChangeNext())
			{
				ChangeAct(1);
				ChangeAnime();
			}
			else if (VK_Input.H_ChangePrev())
			{
				ChangeAct(-1);
				ChangeAnime();
			}
			else if (VK_Input.H_ActStart())
			{
				doEnything = true;
				ChangeState(STATE.LOOP);
				ChangeAnime();
				PlayVoice(CaressVoice.TYPE.FEEL_VOICE);
			}
		}
		else if (state == STATE.LOOP)
		{
			loopSpeed += VK_Input.H_SpeedChange(inputSpeed);
			loopSpeed = Mathf.Clamp(loopSpeed, loopSpeedMin, loopSpeedMax);
			femaleAnimator.speed = loopSpeed;
			maleAnimator.speed = loopSpeed;
			if (VK_Input.H_ChangeNext())
			{
				varNo = (varNo + 1) % 2;
				ChangeAnime();
			}
			else if (VK_Input.H_ChangePrev())
			{
				varNo = (varNo + 2 - 1) % 2;
				ChangeAnime();
			}
			else if (VK_Input.H_ActEnd())
			{
				ChangeState(STATE.WAIT);
				ChangeAnime();
			}
		}
		else if (state == STATE.SP)
		{
			femaleAnimator.speed = spSpeed;
			maleAnimator.speed = spSpeed;
			if (!Singleton<Voice>.Instance.IsVoiceCheck())
			{
				xtcNum++;
				ChangeState(STATE.XTC);
				ChangeAnime();
				PlayVoice(CaressVoice.TYPE.XTC);
			}
		}
		else if (state == STATE.XTC)
		{
			femaleAnimator.speed = xtcSpeed;
			maleAnimator.speed = xtcSpeed;
			if (femaleAnimator.GetCurrentAnimatorStateInfo(0).IsName("After_00") || femaleAnimator.GetCurrentAnimatorStateInfo(0).IsName("After_01") || femaleAnimator.GetCurrentAnimatorStateInfo(0).IsName("After_02"))
			{
				base.XTC_Value = 0f;
				ChangeState(STATE.AFTER);
				PlayVoice(CaressVoice.TYPE.XTC_AFTER);
				ResetleaveTimer();
			}
		}
		else
		{
			if (state != STATE.AFTER)
			{
				return;
			}
			if (isFirst)
			{
				if (!Singleton<Voice>.Instance.IsVoiceCheck())
				{
					ToEnd();
				}
			}
			else if (VK_Input.H_ChangeNext())
			{
				ChangeAct(1);
				ChangeAnime();
			}
			else if (VK_Input.H_ChangePrev())
			{
				ChangeAct(-1);
				ChangeAnime();
			}
			else if (VK_Input.H_ActStart())
			{
				ChangeState(STATE.LOOP);
				ChangeAnime();
				PlayVoice(CaressVoice.TYPE.FEEL_VOICE);
			}
		}
	}

	private void ChangeState(STATE newState)
	{
		state = newState;
		timer = 0f;
		femaleAnimator.speed = 1f;
		maleAnimator.speed = 1f;
	}

	private void ChangeAnime()
	{
		string[] array = new string[5] { "Wait", "Loop", "Loop", "Xtc", "After" };
		string text = array[(int)state];
		if (state == STATE.LOOP || state == STATE.SP || state == STATE.XTC)
		{
			string[] array2 = new string[2] { "A", "B" };
			text += array2[varNo];
		}
		text = text + "_" + actNo.ToString("00");
		femaleAnimator.CrossFadeInFixedTime(text, animeChangeSpeed);
		maleAnimator.CrossFadeInFixedTime(text, animeChangeSpeed);
	}

	private void ChangeAct(int act)
	{
		int prev = actNo;
		int actNum = caressData.GetActNum();
		actNo = (actNo + actNum + act) % actNum;
		caressData.ChangeAct(femaleFBIK, maleFBIK, prev, actNo);
	}

	private bool CalcXTC()
	{
		float t = Mathf.InverseLerp(loopSpeedMin, loopSpeedMax, loopSpeed);
		float num = Mathf.Lerp(xtcValMin, xtcValMax, t) * Time.deltaTime;
		float num2 = ((state != STATE.LOOP) ? 0f : num);
		if (base.XTC_Value >= 1f)
		{
			return false;
		}
		if (num2 > 0f)
		{
			base.XTC_Value += num2;
			if (base.XTC_Value >= 1f)
			{
				ChangeState(STATE.SP);
				PlayVoice(CaressVoice.TYPE.FEEL_SERIF, 16);
			}
			else
			{
				feelAnimeTimer -= Time.deltaTime;
				if (feelAnimeTimer <= 0f)
				{
					FeelAnime();
				}
			}
		}
		else
		{
			base.XTC_Value = Tween.Spring(base.XTC_Value, 0f, xtcDown, Time.deltaTime);
		}
		base.XTC_Value = Mathf.Clamp01(base.XTC_Value);
		Update_XTC_Gage();
		return num2 > 0f;
	}

	private void CalcVoice(bool addXTC)
	{
		if (Singleton<Voice>.Instance.IsVoiceCheck())
		{
			return;
		}
		if (addXTC)
		{
			switch (Random.Range(0, 4))
			{
			case 0:
				PlayVoice(CaressVoice.TYPE.FEEL_SERIF);
				break;
			case 1:
				PlayVoice(CaressVoice.TYPE.FEEL_LOOP);
				break;
			default:
				PlayVoice(CaressVoice.TYPE.FEEL_VOICE);
				break;
			}
		}
		else if (lastVoice == CaressVoice.TYPE.XTC)
		{
			PlayVoice(CaressVoice.TYPE.XTC_AFTER);
		}
		else if (lastVoice == CaressVoice.TYPE.XTC_AFTER)
		{
			PlayVoice(CaressVoice.TYPE.BREATH);
		}
		else
		{
			PlayVoice(CaressVoice.TYPE.BREATH);
		}
	}

	private void FeelAnime()
	{
		switch (Random.Range(0, 4))
		{
		case 0:
			if (base.XTC_Value < 0.5f)
			{
				femaleAnimator.CrossFadeInFixedTime("Lo", reactionChangeSpeed, bikuLayer, 0f);
			}
			else
			{
				femaleAnimator.CrossFadeInFixedTime("Hi", reactionChangeSpeed, bikuLayer, 0f);
			}
			break;
		case 1:
			femaleAnimator.CrossFadeInFixedTime("HipR", reactionChangeSpeed, bikuLayer, 0f);
			break;
		case 2:
			femaleAnimator.CrossFadeInFixedTime("HipL", reactionChangeSpeed, bikuLayer, 0f);
			break;
		case 3:
			femaleAnimator.CrossFadeInFixedTime("HipW", reactionChangeSpeed, bikuLayer, 0f);
			break;
		}
		feelAnimeTimer = NextFeelAnimeTime();
	}

	private void CalcSE()
	{
		SE_TYPE sE_TYPE = SE_TYPE.NONE;
		if (state == STATE.LOOP || state == STATE.SP)
		{
			SE_TYPE[] array = new SE_TYPE[3]
			{
				SE_TYPE.HAND,
				SE_TYPE.LICK,
				SE_TYPE.VIBRATOR
			};
			sE_TYPE = array[actNo];
			if (se_value < se_threshold)
			{
				if (state == STATE.SP)
				{
					se_value += se_threshold;
				}
				else
				{
					se_value += loopSpeed * Time.deltaTime;
				}
			}
		}
		if (se_type != sE_TYPE)
		{
			se_type = sE_TYPE;
			se_audio.Stop();
			if (se_type != SE_TYPE.NONE)
			{
				bool loop = false;
				if (se_type == SE_TYPE.HAND)
				{
					se_audio.clip = se_hand;
				}
				else if (se_type == SE_TYPE.VIBRATOR)
				{
					se_audio.clip = se_vibrator;
					loop = true;
				}
				else if (se_type == SE_TYPE.LICK)
				{
					se_audio.clip = se_lick;
				}
				se_audio.loop = loop;
				se_audio.Play();
			}
			se_value = 0f;
		}
		else if (se_type != SE_TYPE.NONE && !se_audio.loop && !se_audio.isPlaying && se_value >= se_threshold)
		{
			se_audio.Play();
			se_value = 0f;
		}
		se_audio.volume = Manager.Config.SoundData.Master.GetVolume() * Manager.Config.SoundData.GameSE.GetVolume();
	}

	private void ToEnd()
	{
		OVRInspector.instance.Hide();
		Singleton<Game>.Instance.PlusSetHFlag();
		if (state == STATE.SP)
		{
			xtcCancel = true;
		}
		base.XTC_Value = 0f;
		ChangeState(STATE.WAIT);
		ChangeAnime();
		PlayVoice(CaressVoice.TYPE.END);
		sceneOut = true;
	}
}
