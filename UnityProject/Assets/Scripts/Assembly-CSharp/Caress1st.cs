using System.Collections.Generic;
using Manager;
using NameSpace_Caress;
using UnityEngine;
using UnityEngine.UI;
using Utility;
using VRKanojo;

public class Caress1st : CaressBase
{
	protected const float XTC_TIME = 5f;

	[SerializeField]
	[Header("---HFinishIconControl--------------")]
	protected HFinishIconControl HFinishIconControl_;

	[SerializeField]
	private float disableXTCMax = 0.9f;

	[SerializeField]
	private float reactionChangeSpeed = 0.25f;

	private int caressType;

	private AibuScene aibuScene;

	protected float xtc_timer;

	[SerializeField]
	private float reactionThreshold = 0.1f;

	[SerializeField]
	private float reactionInterval = 0.25f;

	private float[] reactionTimer = new float[5];

	[SerializeField]
	private float reactChangeSpeed = 0.25f;

	private float setBlush;

	public BodyTouchManager bodyTouchMgr;

	public PlayerLookingCheck lookingCheck;

	protected float se_value;

	[SerializeField]
	protected float se_threshold = 0.25f;

	[SerializeField]
	protected GameObject noneHandUI;

	[SerializeField]
	protected Toggle[] toggleTechnique;

	public static bool HandTechniqueNow { get; set; }

	public static int NoneHandTechnique { get; set; }

	public void Setup(AibuScene aibuScene, CharFemale chaFemale)
	{
		this.aibuScene = aibuScene;
		Setup_Base();
		Setup_Female(chaFemale);
		chaFemale.chaBody.neckLookCtrl.enabled = true;
		chaFemale.chaBody.neckLookCtrl.neckLookScript.enabled = true;
		chaFemale.chaBody.neckLookCtrl.neckLookScript.setEnable(true);
		chaFemale.ChangeLookEyesTarget(1, Singleton<Scene>.Instance.MainCamera_.transform);
		chaFemale.ChangeLookNeckPtn(1, Singleton<Scene>.Instance.MainCamera_.transform);
		string assetBundleName = "h/anim/female/01.unity3d";
		string assetName = "vk_aibu_f_00_000_00_motion";
		chaFemale.LoadAnimation(assetBundleName, assetName);
		assetBundleName = "animator/female/face/00.unity3d";
		assetName = "vk_aibu_00_000_00_face";
		chaFemale.chaBody.LoadFaceAnimation(assetBundleName, assetName);
		bodyTouchMgr.Setup(chaFemale, Touch, Detach, HandHit);
		lookingCheck.Setup(chaFemale);
		PlayVoice(CaressVoice.TYPE.START);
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

	private void Update()
	{
		lipSync.audio = chaFemale.chaBody.asVoice;
		if (sceneOut && !Singleton<Voice>.Instance.IsVoiceCheck())
		{
			aibuScene.ChangeScene("TrueLesson");
			return;
		}
		for (int i = 0; i < reactionTimer.Length; i++)
		{
			if (reactionTimer[i] > 0f)
			{
				reactionTimer[i] -= Time.deltaTime;
			}
		}
		if (Manager.Config.IntputData.controlType == 0)
		{
			noneHandUI.SetActive(!HandTechniqueNow);
			for (int j = 0; j < toggleTechnique.Length; j++)
			{
				if (toggleTechnique[j].isOn)
				{
					NoneHandTechnique = j;
					break;
				}
			}
		}
		else
		{
			noneHandUI.SetActive(false);
		}
		bool addXTC = CalcXTC();
		CalcVoice(addXTC);
		CalcSE();
		if (!sceneOut)
		{
			Update_Looking(addXTC);
			Update_LeavTimer(addXTC);
		}
		chaFemale.hohoAkaRate = Tween.Spring(chaFemale.hohoAkaRate, setBlush, 2f, Time.deltaTime);
	}

	private void Update_Looking(bool addXTC)
	{
		if (addXTC || base.XTC_Value >= 1f || lastVoice == CaressVoice.TYPE.XTC || lastVoice == CaressVoice.TYPE.XTC_AFTER)
		{
			lookingCheck.ResetGaze();
		}
		else if (lastVoice == CaressVoice.TYPE.BREATH)
		{
			if (lookingCheck.Gaze == PlayerLookingCheck.LOOK_TYPE.GAZE_FACE)
			{
				PlayVoice(CaressVoice.TYPE.GAZE_FACE);
				lookingCheck.ResetGaze();
				leaveTimer = 0f;
			}
			else if (lookingCheck.Gaze == PlayerLookingCheck.LOOK_TYPE.GAZE_BUST)
			{
				PlayVoice(CaressVoice.TYPE.GAZE_BUST);
				lookingCheck.ResetGaze();
				leaveTimer = 0f;
			}
			else if (lookingCheck.Gaze == PlayerLookingCheck.LOOK_TYPE.GAZE_ASOKO)
			{
				PlayVoice(CaressVoice.TYPE.GAZE_ASOKO);
				lookingCheck.ResetGaze();
				leaveTimer = 0f;
			}
			else if (lookingCheck.Gaze == PlayerLookingCheck.LOOK_TYPE.LOOKING_AROUND)
			{
				PlayVoice(CaressVoice.TYPE.LOOKING_AROUND);
				lookingCheck.ResetLookingAround();
				leaveTimer = 0f;
			}
		}
	}

	private bool CalcXTC()
	{
		setBlush = 0.2f;
		float addXTC = 0f;
		bool xtcEnable = false;
		float asokoMove = 0f;
		bodyTouchMgr.UpdateGrabbed(ref addXTC, ref xtcEnable, ref asokoMove);
		se_value += asokoMove;
		if (sceneOut || base.XTC_Value >= 1f || lastVoice == CaressVoice.TYPE.XTC || lastVoice == CaressVoice.TYPE.XTC_AFTER)
		{
			addXTC = 0f;
			xtcEnable = false;
		}
		if (base.XTC_Value >= 1f)
		{
			xtc_timer += Time.deltaTime;
			if (xtc_timer >= 5f)
			{
				base.XTC_Value = 0f;
				DisableXTCGage(true);
			}
			return false;
		}
		if (addXTC > 0f)
		{
			base.XTC_Value += addXTC;
			if (base.XTC_Value >= 1f)
			{
				XTC_Anime();
			}
			else
			{
				feelAnimeTimer -= addXTC;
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
		if (!xtcEnable && base.XTC_Value > disableXTCMax)
		{
			base.XTC_Value = disableXTCMax;
		}
		base.XTC_Value = Mathf.Clamp01(base.XTC_Value);
		Update_XTC_Gage();
		return addXTC > 0f;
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
			if (isFirst)
			{
				ToEnd();
				return;
			}
			ResetleaveTimer();
			PlayVoice(CaressVoice.TYPE.BREATH);
		}
		else
		{
			PlayVoice(CaressVoice.TYPE.BREATH);
		}
	}

	private void Touch(TouchData useData)
	{
		if (!(base.XTC_Value >= 1f) && lastVoice != CaressVoice.TYPE.XTC_AFTER && !sceneOut)
		{
			if (useData.bodyType == BodyTouch.PART.ASOKO)
			{
				caressType = useData.technique;
			}
			doEnything = true;
			BaseAnime();
			Reaction(useData.bodyType, useData.bodySide);
			PlayVoice(CaressVoice.TYPE.FEEL_VOICE);
		}
	}

	private void Detach()
	{
		BaseAnime();
	}

	private void BaseAnime()
	{
		if (base.XTC_Value >= 1f)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		for (BodyTouch.USE uSE = BodyTouch.USE.HAND_L; uSE < BodyTouch.USE.NUM; uSE++)
		{
			TouchData grabbedData = bodyTouchMgr.GetGrabbedData(uSE);
			if (grabbedData != null)
			{
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
				if (grabbedData.bodyType == BodyTouch.PART.ASOKO)
				{
					flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
				}
			}
		}
		string text = "No";
		if (flag)
		{
			string text2 = ((!(base.XTC_Value < 0.5f)) ? "B" : "A");
			text = "Loop" + text2 + "_" + caressType.ToString("00");
		}
		else
		{
			text = "Wait_" + caressType.ToString("00");
		}
		femaleAnimator.CrossFadeInFixedTime(text, reactionChangeSpeed);
		femaleAnimator.speed = 1f;
	}

	private void XTC_Anime()
	{
		DisableXTCGage(false);
		string text = "No";
		text = "XtcB_" + caressType.ToString("00");
		femaleAnimator.CrossFadeInFixedTime(text, reactionChangeSpeed);
		femaleAnimator.speed = 0.75f;
		PlayVoice(CaressVoice.TYPE.XTC);
		xtcNum++;
		xtc_timer = 0f;
	}

	private void Reaction(BodyTouch.PART body, BodyTouch.SIDE side)
	{
		if (base.XTC_Value >= 1f)
		{
			return;
		}
		string stateName = "No";
		switch (body)
		{
		case BodyTouch.PART.BUST:
			switch (side)
			{
			case BodyTouch.SIDE.L:
				stateName = "BustL";
				break;
			case BodyTouch.SIDE.R:
				stateName = "BustR";
				break;
			default:
				stateName = "BustW";
				break;
			}
			break;
		case BodyTouch.PART.ASOKO:
		case BodyTouch.PART.HIP:
			switch (side)
			{
			case BodyTouch.SIDE.L:
				stateName = "HipR";
				break;
			case BodyTouch.SIDE.R:
				stateName = "HipL";
				break;
			default:
				stateName = "HipW";
				break;
			}
			break;
		}
		femaleAnimator.CrossFadeInFixedTime(stateName, reactionChangeSpeed, bikuLayer, 0f);
		feelAnimeTimer = NextFeelAnimeTime();
	}

	private void FeelAnime()
	{
		if (Random.Range(0, 2) == 0)
		{
			if (base.XTC_Value < 0.5f)
			{
				femaleAnimator.CrossFadeInFixedTime("Lo", reactionChangeSpeed, bikuLayer, 0f);
			}
			else
			{
				femaleAnimator.CrossFadeInFixedTime("Hi", reactionChangeSpeed, bikuLayer, 0f);
			}
		}
		else
		{
			BodyTouch.PART pART = BodyTouch.PART.ASOKO;
			BodyTouch.SIDE sIDE = BodyTouch.SIDE.NONE;
			TouchData grabbedData = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.HAND_L);
			TouchData grabbedData2 = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.HAND_R);
			if (grabbedData != null && grabbedData2 != null && grabbedData.bodyType == grabbedData2.bodyType)
			{
				pART = grabbedData.bodyType;
				sIDE = BodyTouch.SIDE.NONE;
			}
			else
			{
				List<BodyTouch.PART> list = new List<BodyTouch.PART>();
				List<BodyTouch.SIDE> list2 = new List<BodyTouch.SIDE>();
				for (BodyTouch.USE uSE = BodyTouch.USE.HAND_L; uSE < BodyTouch.USE.NUM; uSE++)
				{
					TouchData grabbedData3 = bodyTouchMgr.GetGrabbedData(uSE);
					if (grabbedData3 != null)
					{
						list.Add(grabbedData3.bodyType);
						list2.Add(grabbedData3.bodySide);
					}
				}
				int index = Random.Range(0, list.Count);
				pART = list[index];
				sIDE = list2[index];
			}
			Reaction(pART, sIDE);
		}
		feelAnimeTimer = NextFeelAnimeTime();
	}

	public void HandHit(BodyTouch.REACTION hitPos, Vector3 boneVec)
	{
		if (hitPos == BodyTouch.REACTION.NONE || reactionTimer[(int)hitPos] > 0f)
		{
			return;
		}
		reactionTimer[(int)hitPos] = reactionInterval;
		if (boneVec.magnitude >= reactionThreshold)
		{
			bodyTouchMgr.Reaction(hitPos, boneVec, reactChangeSpeed);
			if (lastVoice == CaressVoice.TYPE.BREATH || lastVoice == CaressVoice.TYPE.BREATHE_HARD)
			{
				PlayVoice(CaressVoice.TYPE.FEEL_VOICE);
			}
			ResetleaveTimer();
		}
	}

	private void ToEnd()
	{
		OVRInspector.instance.Hide();
		Singleton<Game>.Instance.PlusSetHFlag();
		if (base.XTC_Value >= 0.75f)
		{
			xtcCancel = true;
		}
		base.XTC_Value = 0f;
		BaseAnime();
		PlayVoice(CaressVoice.TYPE.END);
		sceneOut = true;
	}

	private void CalcSE()
	{
		SE_TYPE sE_TYPE = SE_TYPE.NONE;
		TouchData grabbedData = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.HAND_L);
		TouchData grabbedData2 = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.HAND_R);
		TouchData grabbedData3 = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.TOUNGUE);
		if (grabbedData3 != null && grabbedData3.bodyType == BodyTouch.PART.ASOKO)
		{
			sE_TYPE = CheckSE(grabbedData3);
		}
		else if (grabbedData != null && grabbedData.bodyType == BodyTouch.PART.ASOKO)
		{
			sE_TYPE = CheckSE(grabbedData);
		}
		else if (grabbedData2 != null && grabbedData2.bodyType == BodyTouch.PART.ASOKO)
		{
			sE_TYPE = CheckSE(grabbedData2);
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

	private SE_TYPE CheckSE(TouchData data)
	{
		if (data.technique == 2)
		{
			return SE_TYPE.VIBRATOR;
		}
		if (data.technique == 3)
		{
			return SE_TYPE.LICK;
		}
		return SE_TYPE.HAND;
	}
}
