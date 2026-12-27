using Manager;
using UnityEngine;
using VRKanojo;

public class VK_H_Houshi : VK_H_ProcBase
{
	private float timeMotion;

	private bool enableMotion;

	private bool allowMotion = true;

	private Vector2 lerpMotion = Vector2.zero;

	private float lerpTime;

	private int finishMotino;

	private int nextPlay;

	private bool isFirst;

	public VK_H_Houshi(VK_H_Houshi_Sonyu.DeliveryMember _delivery)
		: base(_delivery)
	{
	}

	public override bool SetStartMotion(bool _isFirst)
	{
		ctrlFlag.speed_W = 0f;
		ctrlFlag.speed_S = 0f;
		ctrlFlag.motion = 0f;
		ctrlFlag.nowSpeedStateFast = false;
		ctrlFlag.isGaugeHit = false;
		ctrlFlag.isNotCtrl = false;
		nextPlay = 0;
		isFirst = _isFirst;
		setPlay("Idle", false);
		return true;
	}

	public override bool Proc(int _modeCtrl, VK_H_Houshi_Sonyu.AnimationListInfo _infoAnimList)
	{
		if (chaMale.chaBody.objTop == null || chaFemale.chaBody.objTop == null)
		{
			return false;
		}
		AnimatorStateInfo animatorStateInfo = chaFemale.getAnimatorStateInfo(0);
		Manual(animatorStateInfo, _modeCtrl, _infoAnimList);
		if (enableMotion)
		{
			timeMotion = Mathf.Clamp(timeMotion + Time.deltaTime, 0f, lerpTime);
			float time = Mathf.Clamp01(timeMotion / lerpTime);
			time = ctrlFlag.changeMotionCurve.Evaluate(time);
			ctrlFlag.motion = Mathf.Lerp(lerpMotion.x, lerpMotion.y, time);
			if (time >= 1f)
			{
				enableMotion = false;
			}
		}
		setAnimationParamater();
		return true;
	}

	private bool Manual(AnimatorStateInfo _ai, int _modeCtrl, VK_H_Houshi_Sonyu.AnimationListInfo _infoAnimList)
	{
		if (chaFemale.animBody.IsInTransition(0))
		{
			return false;
		}
		float wheel = VK_Input.H_SpeedChange(ctrlFlag.wheelActionCount);
		float wheel2 = ((!VK_Input.H_ActStart()) ? 0f : 1f);
		if (chaFemale.nowMotionName.Equals("Idle"))
		{
			StartProcTrigger(wheel2);
			StartProc(0, false, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("Idle_WLoop"))
		{
			StartProcTrigger(wheel2);
			StartProc(0, false, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("WLoop"))
		{
			LoopProc(0, 0, wheel, _modeCtrl, _infoAnimList);
		}
		else if (chaFemale.nowMotionName.Equals("SLoop"))
		{
			LoopProc(1, 0, wheel, _modeCtrl, _infoAnimList);
		}
		else if (chaFemale.nowMotionName.Equals("OLoop"))
		{
			OLoopProc(0, wheel, _modeCtrl, _infoAnimList);
		}
		else if (chaFemale.nowMotionName.Equals("Orgasm_OUT"))
		{
			SetNextFinishAnimation(_ai.normalizedTime, "Orgasm_OUT_A");
		}
		else if (chaFemale.nowMotionName.Equals("Orgasm_IN"))
		{
			SetAfterInsideFinishAnimation(0, _ai.normalizedTime);
		}
		else if (chaFemale.nowMotionName.Equals("Drink"))
		{
			SetNextFinishAnimation(_ai.normalizedTime, "Drink_A");
		}
		else if (chaFemale.nowMotionName.Equals("Vomit_IN"))
		{
			SetNextFinishAnimation(_ai.normalizedTime, "Vomit_OUT", false, false);
		}
		else if (chaFemale.nowMotionName.Equals("Vomit_OUT"))
		{
			SetNextFinishAnimation(_ai.normalizedTime, "Vomit_A");
		}
		else if (chaFemale.nowMotionName.Equals("Choke"))
		{
			SetNextFinishAnimation(_ai.normalizedTime, "Choke_A");
		}
		else if (chaFemale.nowMotionName.Equals("Orgasm_OUT_A"))
		{
			StartProcTrigger(wheel2);
			StartProc(0, true, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("Drink_A"))
		{
			StartProcTrigger(wheel2);
			StartProc(0, true, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("Vomit_A"))
		{
			VoiceVomitCtrl();
			StartProcTrigger(wheel2);
			StartProc(0, true, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("Choke_A"))
		{
			StartProcTrigger(wheel2);
			StartProc(0, true, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("BukkakeWait"))
		{
			BukkakeWaitProc();
		}
		return true;
	}

	public override void setAnimationParamater()
	{
		float fValue = (ctrlFlag.speed_W - 0.5f) * 2f;
		float fValue2 = (ctrlFlag.speed_S - 0.5f) * 2f;
		float fValue3 = (ctrlFlag.motion - 0.5f) * 2f;
		chaMale.setAnimatorParamFloat("speed_W", fValue);
		chaMale.setAnimatorParamFloat("speed_S", fValue2);
		chaMale.setAnimatorParamFloat("motion", fValue3);
		chaFemale.setAnimatorParamFloat("speed_W", fValue);
		chaFemale.setAnimatorParamFloat("speed_S", fValue2);
		chaFemale.setAnimatorParamFloat("motion", fValue3);
		item.setAnimatorParamFloat("speed_W", fValue);
		item.setAnimatorParamFloat("speed_S", fValue2);
		item.setAnimatorParamFloat("motion", fValue3);
	}

	private void setPlay(string _playAnimation, bool _fade = true)
	{
		chaFemale.setPlay(_playAnimation, 0, _fade);
		chaMale.setPlay(_playAnimation, 0, _fade);
		item.setPlay(_playAnimation, _fade);
		if (_playAnimation.Equals("WLoop") || _playAnimation.Equals("SLoop") || _playAnimation.Equals("OLoop"))
		{
			chaFemale.animFace.SetLayerWeight(2, 1f);
		}
		else
		{
			chaFemale.animFace.SetLayerWeight(2, 0f);
		}
		float transitionDuration = 0.5f;
		chaFemale.animFace.CrossFadeInFixedTime(_playAnimation, transitionDuration, 2);
		if (_playAnimation.Equals("WLoop"))
		{
			chaFemale.animFace.CrossFadeInFixedTime("HMayuW", 0.5f, 3);
		}
		else if (_playAnimation.Equals("SLoop"))
		{
			chaFemale.animFace.CrossFadeInFixedTime("HMayuS", 0.5f, 3);
		}
	}

	private bool LoopProc(int _loop, int _state, float _wheel, int _modeCtrl, VK_H_Houshi_Sonyu.AnimationListInfo _infoAnimList)
	{
		if (_loop == 0)
		{
			ctrlFlag.speed_W += _wheel;
			ctrlFlag.nowSpeedStateFast = ctrlFlag.speed_W >= 0.5f;
		}
		else
		{
			ctrlFlag.speed_S += _wheel;
			ctrlFlag.nowSpeedStateFast = ctrlFlag.speed_S >= 0.5f;
		}
		timeChangeMotionDeltaTime += Time.deltaTime;
		if (timeChangeMotion <= timeChangeMotionDeltaTime && !enableMotion)
		{
			timeChangeMotion = Random.Range(ctrlFlag.changeAutoMotionTimeMin, ctrlFlag.changeAutoMotionTimeMax);
			timeChangeMotionDeltaTime = 0f;
			enableMotion = true;
			timeMotion = 0f;
			float num = 0f;
			if (allowMotion)
			{
				num = 1f - ctrlFlag.motion;
				num = ((!(num <= ctrlFlag.changeMotionMinRate)) ? (ctrlFlag.motion + Random.Range(ctrlFlag.changeMotionMinRate, num)) : 1f);
				if (num >= 1f)
				{
					allowMotion = false;
				}
			}
			else
			{
				num = ctrlFlag.motion;
				num = ((!(num <= ctrlFlag.changeMotionMinRate)) ? (ctrlFlag.motion - Random.Range(ctrlFlag.changeMotionMinRate, num)) : 0f);
				if (num <= 0f)
				{
					allowMotion = true;
				}
			}
			lerpMotion = new Vector2(ctrlFlag.motion, num);
			lerpTime = Random.Range(ctrlFlag.changeMotionTimeMin, ctrlFlag.changeMotionTimeMax);
		}
		if (_loop == 0)
		{
			if (ctrlFlag.speed_W > 1f)
			{
				setPlay((_state != 0) ? "D_SLoop" : "SLoop");
				ctrlFlag.nowSpeedStateFast = false;
				ctrlFlag.speed_S = 0f;
				GlobalVRKanojo.poseValue_ = 0.5f;
			}
			ctrlFlag.speed_W = Mathf.Clamp01(ctrlFlag.speed_W);
		}
		else
		{
			if (ctrlFlag.speed_S > 1f)
			{
				setPlay((_state != 0) ? "D_OLoop" : "OLoop");
				ctrlFlag.speed_W = 0f;
				ctrlFlag.nowSpeedStateFast = false;
				GlobalVRKanojo.poseValue_ = 0.5f;
			}
			else if (ctrlFlag.speed_S < 0f)
			{
				setPlay((_state != 0) ? "D_WLoop" : "WLoop");
				ctrlFlag.speed_W = 1f;
				ctrlFlag.nowSpeedStateFast = false;
				GlobalVRKanojo.poseValue_ = 0.5f;
			}
			ctrlFlag.speed_S = Mathf.Clamp01(ctrlFlag.speed_S);
		}
		return true;
	}

	private bool OLoopProc(int _state, float _wheel, int _modeCtrl, VK_H_Houshi_Sonyu.AnimationListInfo _infoAnimList)
	{
		ctrlFlag.speed_W = _wheel;
		if (ctrlFlag.speed_W < 0f)
		{
			setPlay((_state != 0) ? "D_SLoop" : "SLoop");
			ctrlFlag.nowSpeedStateFast = true;
			ctrlFlag.speed_S = 1f;
			return true;
		}
		ctrlFlag.speed_W = Mathf.Clamp01(ctrlFlag.speed_W);
		ctrlFlag.nowSpeedStateFast = ctrlFlag.speed_W >= 0.5f;
		if (VK_Input.H_OutEjaculation())
		{
			if (!ctrlFlag.isAchieveRequest)
			{
				ctrlFlag.isAchieveRequest = ctrlFlag.request == 1;
			}
			ctrlFlag.numOutSide = Mathf.Clamp(ctrlFlag.numOutSide + 1, 0, 999999);
			ctrlFlag.voice.oldFinish = 2;
			ctrlFlag.voice.oldFinishBreath = 2;
			if (false)
			{
				setPlay("BukkakeWait");
				houshiSonyu.EjaculationFree.enabled = true;
			}
			else
			{
				setPlay((_state != 0) ? "D_Orgasm_OUT" : "Orgasm_OUT");
				OutEjaculation_Start();
			}
		}
		else if (VK_Input.H_InEjaculation() && _modeCtrl != 0 && !isFirst)
		{
			setPlay((_state != 0) ? "D_Orgasm_IN" : "Orgasm_IN");
			if ((!ctrlFlag.isAchieveRequest && ctrlFlag.request != 1) || (ctrlFlag.isAchieveRequest && Random.Range(0, 2) == 0))
			{
				finishMotino = 0;
			}
			else
			{
				finishMotino = 1;
			}
			if (!ctrlFlag.isAchieveRequest)
			{
				ctrlFlag.isAchieveRequest = ctrlFlag.request == 0;
			}
			ctrlFlag.voice.oldFinish = 1;
			ctrlFlag.voice.oldFinishBreath = 1;
		}
		return true;
	}

	private bool SetNextFinishAnimation(float _normalizedTime, string _nextAnimation, bool _isSpriteSet = true, bool _isFade = true)
	{
		if (_normalizedTime < 1f)
		{
			return false;
		}
		GlobalVRKanojo.poseValue_ = 0f;
		if (_nextAnimation == "Orgasm_OUT_A" && isFirst)
		{
			ctrlFlag.evaluate = 0;
		}
		else
		{
			setPlay(_nextAnimation, _isFade);
		}
		houshiSonyu.CtrlLookAt.enabled = true;
		return true;
	}

	private bool SetAfterInsideFinishAnimation(int _state, float _normalizedTime)
	{
		if (_normalizedTime < 1f)
		{
			return false;
		}
		if (finishMotino == 0)
		{
			ctrlFlag.numDrink = Mathf.Clamp(ctrlFlag.numDrink + 1, 0, 999999);
			setPlay((_state != 0) ? "D_Drink" : "Drink");
		}
		else if (finishMotino == 1)
		{
			ctrlFlag.numVomit = Mathf.Clamp(ctrlFlag.numVomit + 1, 0, 999999);
			setPlay((_state != 0) ? "D_Vomit_IN" : "Vomit_IN");
			houshiSonyu.VomitLiquid(2.5f);
		}
		else
		{
			setPlay((_state != 0) ? "D_Choke" : "Choke");
		}
		return true;
	}

	private bool StartProcTrigger(float _wheel)
	{
		if (_wheel == 0f || nextPlay != 0)
		{
			return false;
		}
		if (voice.nowVoice.state_ == VK_HVoiceCtrl.VoiceKind.voice || voice.nowVoice.state_ == VK_HVoiceCtrl.VoiceKind.startvoice)
		{
			return false;
		}
		nextPlay = 1;
		return true;
	}

	private bool StartProc(int _state, bool _restart, int _modeCtrl)
	{
		if (nextPlay == 0)
		{
			return false;
		}
		if (nextPlay == 1)
		{
			if (!_restart)
			{
				nextPlay = 3;
			}
			else
			{
				nextPlay = 2;
			}
			return false;
		}
		if (nextPlay == 2 && (voice.nowVoice.state_ == VK_HVoiceCtrl.VoiceKind.voice || voice.nowVoice.state_ == VK_HVoiceCtrl.VoiceKind.startvoice))
		{
			return false;
		}
		setPlay((_state != 0) ? "D_WLoop" : "WLoop");
		nextPlay = 0;
		ctrlFlag.speed_S = 0f;
		ctrlFlag.speed_W = 0f;
		ctrlFlag.motion = 0f;
		ctrlFlag.nowSpeedStateFast = false;
		timeMotion = 0f;
		timeChangeMotion = Random.Range(ctrlFlag.changeAutoMotionTimeMin, ctrlFlag.changeAutoMotionTimeMax);
		timeChangeMotionDeltaTime = 0f;
		GlobalVRKanojo.poseValue_ = 0.5f;
		houshiSonyu.DeleteVomitLiquid();
		return true;
	}

	private bool GoToIdleProc(int _state, bool _restart, int _modeCtrl)
	{
		if (nextPlay == 0)
		{
			return false;
		}
		nextPlay = 0;
		setPlay("Idle");
		ctrlFlag.speed_S = 0f;
		ctrlFlag.speed_W = 0f;
		ctrlFlag.motion = 0f;
		ctrlFlag.nowSpeedStateFast = false;
		timeMotion = 0f;
		timeChangeMotion = Random.Range(ctrlFlag.changeAutoMotionTimeMin, ctrlFlag.changeAutoMotionTimeMax);
		timeChangeMotionDeltaTime = 0f;
		GlobalVRKanojo.poseValue_ = 0f;
		return true;
	}

	private bool VoiceVomitCtrl()
	{
		return true;
	}

	private void BukkakeWaitProc()
	{
		if (VK_Input.H_EndFreeEjaculation())
		{
			houshiSonyu.EjaculationFree.enabled = false;
			setPlay("Orgasm_OUT_A");
		}
	}
}
