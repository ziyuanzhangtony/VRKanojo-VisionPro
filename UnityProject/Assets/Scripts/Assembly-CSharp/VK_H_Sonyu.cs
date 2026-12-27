using Manager;
using UnityEngine;

public class VK_H_Sonyu : VK_H_ProcBase
{
	private float timeMotion;

	private bool enableMotion;

	private bool allowMotion = true;

	private Vector2 lerpMotion = Vector2.zero;

	private float lerpTime;

	private int nextPlay;

	private bool isFirst;

	private bool isForceSP;

	public VK_H_Sonyu(VK_H_Houshi_Sonyu.DeliveryMember _delivery)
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
		ctrlFlag.isOrgasmBefore = false;
		ctrlFlag.isNotCtrl = false;
		nextPlay = 0;
		isForceSP = false;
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
			StartProc(false, 0, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("Insert"))
		{
			InsertProc(_ai.normalizedTime, 0, _modeCtrl);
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
		else if (chaFemale.nowMotionName.Equals("OrgasmF_IN"))
		{
			if (!AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 0, _modeCtrl, 0))
			{
			}
		}
		else if (chaFemale.nowMotionName.Equals("OrgasmM_IN"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 0, _modeCtrl, 1);
		}
		else if (chaFemale.nowMotionName.Equals("OrgasmS_IN"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 0, _modeCtrl, 0);
		}
		else if (chaFemale.nowMotionName.Equals("Orgasm_IN_A"))
		{
			AfterTheInsideWaitingProc(0, wheel, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("Pull"))
		{
			PullProc(_ai.normalizedTime, 0);
		}
		else if (chaFemale.nowMotionName.Equals("Drop"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 4f, 0, _modeCtrl, 2);
		}
		else if (chaFemale.nowMotionName.Equals("OrgasmM_OUT"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 0, _modeCtrl, 2);
		}
		else if (chaFemale.nowMotionName.Equals("OrgasmM_OUT_A"))
		{
			StartProcTrigger(wheel2);
			StartProc(true, 0, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("D_Idle"))
		{
			StartProcTrigger(wheel2);
			StartProc(false, 1, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("D_Insert"))
		{
			InsertProc(_ai.normalizedTime, 1, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("D_WLoop"))
		{
			LoopProc(0, 1, wheel, _modeCtrl, _infoAnimList);
		}
		else if (chaFemale.nowMotionName.Equals("D_SLoop"))
		{
			LoopProc(1, 1, wheel, _modeCtrl, _infoAnimList);
		}
		else if (chaFemale.nowMotionName.Equals("D_OLoop"))
		{
			OLoopProc(1, wheel, _modeCtrl, _infoAnimList);
		}
		else if (chaFemale.nowMotionName.Equals("D_OrgasmF_IN"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 1, _modeCtrl, 0);
		}
		else if (chaFemale.nowMotionName.Equals("D_OrgasmM_IN"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 1, _modeCtrl, 1);
		}
		else if (chaFemale.nowMotionName.Equals("D_OrgasmS_IN"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 1, _modeCtrl, 0);
		}
		else if (chaFemale.nowMotionName.Equals("D_Orgasm_IN_A"))
		{
			AfterTheInsideWaitingProc(1, wheel, _modeCtrl);
		}
		else if (chaFemale.nowMotionName.Equals("D_Pull"))
		{
			PullProc(_ai.normalizedTime, 1);
		}
		else if (chaFemale.nowMotionName.Equals("D_Drop"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 4f, 1, _modeCtrl, 2);
		}
		else if (chaFemale.nowMotionName.Equals("D_OrgasmM_OUT"))
		{
			AfterTheNextWaitingAnimation(_ai.normalizedTime, 1f, 1, _modeCtrl, 2);
		}
		else if (chaFemale.nowMotionName.Equals("D_OrgasmM_OUT_A"))
		{
			StartProcTrigger(wheel2);
			StartProc(true, 1, _modeCtrl);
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
		if (ctrlFlag.lstSyncAnimLayer.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ctrlFlag.lstSyncAnimLayer.Count; i++)
		{
			int num = ctrlFlag.lstSyncAnimLayer[i];
			if (chaFemale.animBody.layerCount > num)
			{
				chaFemale.setPlay(_playAnimation, num, _fade);
			}
			if (chaMale.animBody.layerCount > num)
			{
				chaMale.setPlay(_playAnimation, num, _fade);
			}
		}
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

	private bool StartProc(bool _restart, int _state, int _modeCtrl)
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
				if (Singleton<HSceneManager>.Instance.numEvent != 8)
				{
					ctrlFlag.voice.playStart = ((_state == 0) ? 1 : 2);
				}
			}
			return false;
		}
		if (nextPlay == 2 && (voice.nowVoice.state_ == VK_HVoiceCtrl.VoiceKind.voice || voice.nowVoice.state_ == VK_HVoiceCtrl.VoiceKind.startvoice))
		{
			return false;
		}
		if (_modeCtrl == 0 || _modeCtrl == 3)
		{
			setPlay((_state != 0) ? "D_Insert" : "Insert");
		}
		else
		{
			setPlay((_state != 0) ? "D_WLoop" : "WLoop");
		}
		nextPlay = 0;
		ctrlFlag.speed_S = 0f;
		ctrlFlag.speed_W = 0f;
		ctrlFlag.motion = 0f;
		ctrlFlag.nowSpeedStateFast = false;
		ctrlFlag.isOrgasmBefore = false;
		timeMotion = 0f;
		if (_state == 0)
		{
			timeChangeMotion = Random.Range(ctrlFlag.changeAutoMotionTimeMin, ctrlFlag.changeAutoMotionTimeMax);
			timeChangeMotionDeltaTime = 0f;
		}
		return true;
	}

	private bool InsertProc(float _normalizedTime, int _state, int _modeCtrl)
	{
		if (_normalizedTime < 1f)
		{
			return false;
		}
		setPlay((_state != 0) ? "D_WLoop" : "WLoop");
		return true;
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
		if (timeChangeMotion <= timeChangeMotionDeltaTime && !enableMotion && _state == 0)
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
			}
			else if (ctrlFlag.speed_S < 0f)
			{
				setPlay((_state != 0) ? "D_WLoop" : "WLoop");
				ctrlFlag.speed_W = 1f;
				ctrlFlag.nowSpeedStateFast = false;
			}
			ctrlFlag.speed_S = Mathf.Clamp01(ctrlFlag.speed_S);
		}
		if (!isFirst)
		{
			bool flag = (_loop == 0 && ctrlFlag.feel_f < 0.3f) || (_loop == 1 && ctrlFlag.feel_f >= 0.3f && ctrlFlag.feel_f < 0.7f);
			ctrlFlag.isGaugeHit = flag || ctrlFlag.feel_f >= 0.7f;
			if (flag)
			{
				ctrlFlag.feel_f = Mathf.Clamp01(ctrlFlag.feel_f + Time.deltaTime * ctrlFlag.speedGuageRate);
			}
		}
		if (!isForceSP && ctrlFlag.feel_f >= 0.7f)
		{
			setPlay((_state != 0) ? "D_OLoop" : "OLoop");
			ctrlFlag.speed_W = 0f;
			ctrlFlag.nowSpeedStateFast = false;
			isForceSP = true;
			ctrlFlag.voice.playVoice = true;
			ctrlFlag.isOrgasmBefore = true;
		}
		return true;
	}

	private bool OLoopProc(int _state, float _wheel, int _modeCtrl, VK_H_Houshi_Sonyu.AnimationListInfo _infoAnimList)
	{
		ctrlFlag.speed_W += _wheel;
		if (ctrlFlag.speed_W < 0f)
		{
			setPlay((_state != 0) ? "D_SLoop" : "SLoop");
			ctrlFlag.nowSpeedStateFast = true;
			ctrlFlag.speed_W = 0f;
			return true;
		}
		ctrlFlag.speed_W = Mathf.Clamp01(ctrlFlag.speed_W);
		ctrlFlag.nowSpeedStateFast = ctrlFlag.speed_W >= 0.5f;
		if (!isFirst)
		{
			ctrlFlag.isGaugeHit = ctrlFlag.feel_f >= 0.7f;
			if (ctrlFlag.isGaugeHit)
			{
				ctrlFlag.feel_f = Mathf.Clamp01(ctrlFlag.feel_f + Time.deltaTime * ctrlFlag.speedGuageRate);
			}
		}
		if (ctrlFlag.feel_f >= 1f && !isFirst)
		{
			setPlay((_state != 0) ? "D_OrgasmF_IN" : "OrgasmF_IN");
			ctrlFlag.feel_f = 0f;
			ctrlFlag.isGaugeHit = true;
			ctrlFlag.numOrgasm = Mathf.Clamp(ctrlFlag.numOrgasm + 1, 0, 10);
			ctrlFlag.voice.oldFinish = 0;
			ctrlFlag.voice.oldFinishBreath = 0;
			ctrlFlag.isOrgasmBefore = false;
			isForceSP = false;
			ctrlFlag.rateNip = 1f;
		}
		else if (ctrlFlag.feel_f >= 0.7f && VK_Input.H_InEjaculation() && (_modeCtrl != 2 || (_modeCtrl == 2 && _state == 0)))
		{
			setPlay((_state != 0) ? "D_OrgasmS_IN" : "OrgasmS_IN");
			ctrlFlag.feel_m = 0f;
			ctrlFlag.feel_f = 0f;
			ctrlFlag.isInsert = true;
			ctrlFlag.isGaugeHit = true;
			ctrlFlag.isOrgasmBefore = false;
			ctrlFlag.numOrgasm = Mathf.Clamp(ctrlFlag.numOrgasm + 1, 0, 10);
			ctrlFlag.numSameOrgasm = Mathf.Clamp(ctrlFlag.numSameOrgasm + 1, 0, 999999);
			if (_modeCtrl == 0 || _modeCtrl == 3)
			{
				ctrlFlag.numInside = Mathf.Clamp(ctrlFlag.numInside + 1, 0, 999999);
			}
			else
			{
				ctrlFlag.numOutSide = Mathf.Clamp(ctrlFlag.numOutSide + 1, 0, 999999);
			}
			ctrlFlag.voice.oldFinish = 3;
			ctrlFlag.voice.oldFinishBreath = 3;
			if (!ctrlFlag.isAchieveRequest)
			{
				ctrlFlag.isAchieveRequest = ctrlFlag.request == 0;
			}
			isForceSP = false;
		}
		else if (VK_Input.H_InEjaculation() && (_modeCtrl == 0 || _modeCtrl == 3))
		{
			setPlay((_state != 0) ? "D_OrgasmM_IN" : "OrgasmM_IN");
			ctrlFlag.feel_m = 0f;
			if (ctrlFlag.feel_f > 0.5f)
			{
				ctrlFlag.feel_f = 0.5f;
			}
			ctrlFlag.isInsert = true;
			ctrlFlag.isGaugeHit = true;
			ctrlFlag.numInside = Mathf.Clamp(ctrlFlag.numInside + 1, 0, 999999);
			ctrlFlag.voice.oldFinish = 1;
			ctrlFlag.voice.oldFinishBreath = 1;
			if (!ctrlFlag.isAchieveRequest)
			{
				ctrlFlag.isAchieveRequest = ctrlFlag.request == 0;
			}
			isForceSP = false;
		}
		else if (VK_Input.H_OutEjaculation() && (_modeCtrl != 2 || (_modeCtrl == 2 && _state == 0)) && !Singleton<Game>.Instance.isFirst)
		{
			ctrlFlag.feel_m = 0f;
			if (ctrlFlag.feel_f > 0.5f)
			{
				ctrlFlag.feel_f = 0.5f;
			}
			ctrlFlag.isGaugeHit = true;
			ctrlFlag.numOutSide = Mathf.Clamp(ctrlFlag.numOutSide + 1, 0, 999999);
			ctrlFlag.voice.oldFinish = 2;
			ctrlFlag.voice.oldFinishBreath = 2;
			if (!ctrlFlag.isAchieveRequest)
			{
				ctrlFlag.isAchieveRequest = ctrlFlag.request == 1;
			}
			isForceSP = false;
			if (ctrlFlag.isInsert)
			{
				ctrlFlag.numDrop = Mathf.Clamp(ctrlFlag.numDrop + 1, 0, 999999);
				houshiSonyu.DropLiquid();
			}
			if (false)
			{
				setPlay("BukkakeWait");
				houshiSonyu.EjaculationFree.enabled = true;
			}
			else
			{
				setPlay((_state != 0) ? "D_OrgasmM_OUT" : "OrgasmM_OUT");
				OutEjaculation_Start();
			}
		}
		return true;
	}

	private bool GotoFaintness(int _state, int _modeCtrl, int _nextAfter)
	{
		setPlay((_state == 0) ? ((_nextAfter != 0) ? "OrgasmM_OUT_A" : "Orgasm_IN_A") : ((_nextAfter != 0) ? "D_OrgasmM_OUT_A" : "D_Orgasm_IN_A"));
		if (isFirst)
		{
			ctrlFlag.evaluate = 0;
		}
		return true;
	}

	private bool AfterTheNextWaitingAnimation(float _normalizedTime, float _loopCount, int _state, int _modeCtrl, int _nextAfter)
	{
		if (_normalizedTime < _loopCount)
		{
			return false;
		}
		switch (_nextAfter)
		{
		case 0:
			GotoFaintness(_state, _modeCtrl, (_modeCtrl != 0 && _modeCtrl != 3) ? 1 : 0);
			break;
		case 1:
			setPlay((_state != 0) ? "D_Orgasm_IN_A" : "Orgasm_IN_A");
			if (isFirst)
			{
				ctrlFlag.evaluate = 0;
			}
			break;
		case 2:
			setPlay((_state != 0) ? "D_OrgasmM_OUT_A" : "OrgasmM_OUT_A");
			if (ctrlFlag.isInsert)
			{
				ctrlFlag.numDrop = Mathf.Clamp(ctrlFlag.numDrop + 1, 0, 999999);
				houshiSonyu.DropLiquid();
			}
			else
			{
				houshiSonyu.CtrlLookAt.enabled = true;
				if (null != tinposi)
				{
					tinposi.enabled = false;
				}
			}
			ctrlFlag.isInsert = false;
			break;
		}
		return true;
	}

	private bool PullProc(float _normalizedTime, int _state)
	{
		if (_normalizedTime < 1f)
		{
			return false;
		}
		if (ctrlFlag.isInsert)
		{
			setPlay((_state != 0) ? "D_Drop" : "Drop");
		}
		else
		{
			setPlay((_state != 0) ? "D_OrgasmM_OUT_A" : "OrgasmM_OUT_A");
		}
		return true;
	}

	private bool AfterTheInsideWaitingProc(int _state, float _wheel, int _modeCtrl)
	{
		if (_wheel < 0f)
		{
			setPlay((_state != 0) ? "D_Pull" : "Pull");
			ctrlFlag.speed_S = 0f;
			ctrlFlag.speed_W = 0f;
			ctrlFlag.motion = 0f;
			timeMotion = 0f;
			ctrlFlag.voice.oldFinishBreath = 4;
		}
		else if (_wheel > 0f)
		{
			setPlay((_state != 0) ? "D_WLoop" : "WLoop");
			ctrlFlag.speed_S = 0f;
			ctrlFlag.speed_W = 0f;
			ctrlFlag.motion = 0f;
			ctrlFlag.nowSpeedStateFast = false;
			ctrlFlag.isOrgasmBefore = false;
			timeMotion = 0f;
			if (_state == 0)
			{
				timeChangeMotion = Random.Range(ctrlFlag.changeAutoMotionTimeMin, ctrlFlag.changeAutoMotionTimeMax);
				timeChangeMotionDeltaTime = 0f;
			}
			ctrlFlag.voice.playStart = ((_state == 0) ? 1 : 2);
		}
		return true;
	}

	private void BukkakeWaitProc()
	{
		if (VK_Input.H_EndFreeEjaculation())
		{
			houshiSonyu.EjaculationFree.enabled = false;
			setPlay("OrgasmM_OUT_A");
			houshiSonyu.CtrlLookAt.enabled = true;
			if (null != houshiSonyu.Tinposi)
			{
				houshiSonyu.Tinposi.enabled = false;
			}
			if (isFirst)
			{
				ctrlFlag.evaluate = 0;
			}
		}
	}
}
