using System;
using System.Collections;
using IllusionUtility.SetUtility;
using Manager;
using UnityEngine;

public abstract class CharInfo : CharReference
{
	public bool visibleAll = true;

	public string nowMotionName = string.Empty;

	public CharBody chaBody { get; protected set; }

	public CharCustom chaCustom { get; protected set; }

	public CharClothes chaClothes { get; protected set; }

	public CharFile chaFile { get; protected set; }

	public CharFileInfoCustom customInfo { get; protected set; }

	public CharFileInfoStatus statusInfo { get; protected set; }

	public CharFileInfoClothes clothesInfo { get; protected set; }

	public GameObject objRoot { get; protected set; }

	public byte Sex { get; protected set; }

	public CharaListInfo ListInfo { get; protected set; }

	public int CharID { get; protected set; }

	public int LoadNo { get; protected set; }

	public bool LoadEnd
	{
		get
		{
			return chaBody.LoadEnd;
		}
	}

	public bool updateShapeBody
	{
		set
		{
			chaBody.updateShapeBody = value;
		}
	}

	public bool updateShape
	{
		set
		{
			chaBody.updateShapeBody = value;
		}
	}

	public bool resetDynamicBone
	{
		set
		{
			chaBody.resetDynamicBone = value;
		}
	}

	public Animator animBody
	{
		get
		{
			return chaBody.animBody;
		}
	}

	public Animator animFace
	{
		get
		{
			return chaBody.animFace;
		}
	}

	public GameObject objCollider
	{
		get
		{
			return chaBody.objCollider;
		}
	}

	public abstract bool Load(bool changeStatus = false);

	public abstract IEnumerator LoadAsync(bool changeStatus = false);

	public abstract void Reload(bool noChangeClothes = false, bool noChangeHead = false, bool noChangeHair = false);

	public void ResetDynamicBone()
	{
		chaBody.ResetDynamicBone();
	}

	public RuntimeAnimatorController LoadAnimation(string assetBundleName, string assetName)
	{
		return chaBody.LoadAnimation(assetBundleName, assetName);
	}

	public bool loadAnimeIKCtrlList(string _strAssetPath, string _strResourcePath, bool _bSetIK = true, bool _direct = false)
	{
		return chaBody.loadAnimeIKCtrlList(_strAssetPath, _strResourcePath, _bSetIK, _direct);
	}

	public bool SetVoice(Transform trfVoice)
	{
		return chaBody.SetVoice(trfVoice);
	}

	public void MemberInitialize()
	{
		visibleAll = true;
	}

	public void SetActiveTop(bool active)
	{
		if (null != chaBody)
		{
			GameObject objTop = chaBody.objTop;
			if ((bool)objTop)
			{
				objTop.SetActive(active);
			}
		}
	}

	public bool GetActiveTop()
	{
		if (null != chaBody)
		{
			GameObject objTop = chaBody.objTop;
			if ((bool)objTop)
			{
				return objTop.activeSelf;
			}
		}
		return false;
	}

	public void AnimPlay(string stateName)
	{
		if (!(null == animBody))
		{
			animBody.Play(stateName);
		}
	}

	public AnimatorStateInfo getAnimatorStateInfo(int _nLayer)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return default(AnimatorStateInfo);
		}
		return animBody.GetCurrentAnimatorStateInfo(_nLayer);
	}

	public bool syncPlay(AnimatorStateInfo _syncState, int _nLayer)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		animBody.PlayInFixedTime(_syncState.shortNameHash, _nLayer, _syncState.normalizedTime);
		return true;
	}

	public bool syncPlay(int _nameHash, int _nLayer, float _fnormalizedTime)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		animBody.PlayInFixedTime(_nameHash, _nLayer, _fnormalizedTime);
		return true;
	}

	public bool syncPlay(string _strameHash, int _nLayer, float _fnormalizedTime)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		animBody.Play(_strameHash, _nLayer, _fnormalizedTime);
		return true;
	}

	public bool setLayerWeight(float _fWeight, int _nLayer)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		animBody.SetLayerWeight(_nLayer, _fWeight);
		return true;
	}

	public bool setAllLayerWeight(float _fWeight)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		for (int i = 1; i < animBody.layerCount; i++)
		{
			animBody.SetLayerWeight(i, _fWeight);
		}
		return true;
	}

	public float getLayerWeight(int _nLayer)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return 0f;
		}
		return animBody.GetLayerWeight(_nLayer);
	}

	public bool setPlay(string _strAnmName, int _nLayer, bool cross = true)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		nowMotionName = _strAnmName;
		if (cross)
		{
			animBody.CrossFadeInFixedTime(_strAnmName, 0.3f, _nLayer, 0f);
		}
		else
		{
			animBody.Play(_strAnmName, _nLayer);
			if ((bool)chaBody.animIKCtrl && _nLayer == 0)
			{
				chaBody.animIKCtrl.SetAnimeIK(_strAnmName);
			}
		}
		return true;
	}

	public void setAnimatorParamTrigger(string _strAnmName)
	{
		if (!(null == animBody) && !(null == animBody.runtimeAnimatorController))
		{
			animBody.SetTrigger(_strAnmName);
		}
	}

	public void setAnimatorParamResetTrigger(string _strAnmName)
	{
		if (!(null == animBody) && !(null == animBody.runtimeAnimatorController))
		{
			animBody.ResetTrigger(_strAnmName);
		}
	}

	public void setAnimatorParamBool(string _strAnmName, bool _bFlag)
	{
		if (!(null == animBody) && !(null == animBody.runtimeAnimatorController))
		{
			animBody.SetBool(_strAnmName, _bFlag);
		}
	}

	public bool getAnimatorParamBool(string _strAnmName)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		return animBody.GetBool(_strAnmName);
	}

	public void setAnimatorParamFloat(string _strAnmName, float _fValue)
	{
		if (!(null == animBody) && !(null == animBody.runtimeAnimatorController))
		{
			animBody.SetFloat(_strAnmName, _fValue);
		}
	}

	public void setAnimPtnCrossFade(string _strAnmName, float _fBlendTime, int _nLayer, float _fCrossStateTime)
	{
		if (!(null == animBody) && !(null == animBody.runtimeAnimatorController))
		{
			animBody.CrossFadeInFixedTime(_strAnmName, _fBlendTime, _nLayer, _fCrossStateTime);
		}
	}

	public bool isBlend(int _nLayer)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		return animBody.IsInTransition(_nLayer);
	}

	public bool IsNextHash(int _nLayer, string _nameHash)
	{
		if (null == animBody || null == animBody.runtimeAnimatorController)
		{
			return false;
		}
		return animBody.GetNextAnimatorStateInfo(_nLayer).IsName(_nameHash);
	}

	public bool setItemObjectForAnimeIK(GameObject _objItem)
	{
		if (chaBody.animIKCtrl == null)
		{
			return false;
		}
		chaBody.animIKCtrl._itemObj = _objItem;
		return true;
	}

	public bool setcharCustomPartnerForAnimeIK(CharCustom _charCustom)
	{
		if (chaBody.animIKCtrl == null)
		{
			return false;
		}
		return true;
	}

	public bool setAnimeIKCtrlPartnerObject(GameObject _objPartner)
	{
		if (chaBody.animIKCtrl == null)
		{
			return false;
		}
		chaBody.animIKCtrl._partnerObj = _objPartner;
		return true;
	}

	public AnimationClip GetClipFromAnimator(string clipname)
	{
		if (animBody != null)
		{
			RuntimeAnimatorController runtimeAnimatorController = animBody.runtimeAnimatorController;
			AnimationClip animationClip = Array.Find(runtimeAnimatorController.animationClips, (AnimationClip AnimationClip) => AnimationClip.name.Equals(clipname));
			if (animationClip != null)
			{
				return animationClip;
			}
		}
		return null;
	}

	public void ChangeEyesPtn(int ptn, bool blend = true)
	{
		FBSCtrlEyes eyesCtrl = chaBody.eyesCtrl;
		if (eyesCtrl != null)
		{
			statusInfo.eyesPtn = ptn;
			eyesCtrl.ChangePtn(ptn, blend);
		}
	}

	public int GetEyesPtn()
	{
		return statusInfo.eyesPtn;
	}

	public void ChangeEyesOpen(float value, bool fixedValue = false)
	{
		FBSCtrlEyes eyesCtrl = chaBody.eyesCtrl;
		if (eyesCtrl != null)
		{
			float num = Mathf.Clamp(value, 0f, 1f);
			if (fixedValue)
			{
				statusInfo.eyesFixed = num;
				eyesCtrl.FixedRate = num;
				return;
			}
			statusInfo.eyesFixed = -1f;
			eyesCtrl.FixedRate = -1f;
			statusInfo.eyesOpen = num;
			eyesCtrl.OpenMax = num;
		}
	}

	public void ChangeBlinkFlag(bool blink)
	{
		FaceBlendShape fbsCtrl_ = chaBody.fbsCtrl_;
		if (!(null == fbsCtrl_) && fbsCtrl_.BlinkCtrl != null)
		{
			statusInfo.eyesBlink = blink;
			fbsCtrl_.BlinkCtrl.SetFixedFlags((!blink) ? ((byte)1) : ((byte)0));
		}
	}

	public bool GetBlinkFlag()
	{
		return statusInfo.eyesBlink;
	}

	protected abstract void ChangeMouthPtnSub(int ptn, bool blend);

	public void ChangeMouthPtn(int ptn, bool blend = true)
	{
		statusInfo.mouthPtn = ptn;
		ChangeMouthPtnSub(ptn, blend);
	}

	public int GetMouthPtn()
	{
		return statusInfo.mouthPtn;
	}

	public void ChangeMouthOpen(float value, bool fixedValue = false)
	{
	}

	public void ChangeTongueState(byte state)
	{
		statusInfo.tongueState = state;
	}

	public void ChangeLookEyesTarget(int targetNo, Transform trfTarg = null, float rate = 1f)
	{
		if (null == chaBody.eyeLookCtrl)
		{
			return;
		}
		chaBody.eyeLookCtrl.ptnNo = (statusInfo.eyesTargetNo = targetNo);
		statusInfo.eyesTargetRate = rate;
		chaBody.eyeLookCtrl.target = null;
		if (targetNo == 0)
		{
			chaBody.eyeLookCtrl.target = VR_Manager.CenterEye;
			if (null == chaBody.eyeLookCtrl.target && (bool)Camera.main)
			{
				chaBody.eyeLookCtrl.target = Camera.main.transform;
			}
		}
		else if ((bool)trfTarg)
		{
			chaBody.eyeLookCtrl.target = trfTarg;
		}
	}

	public void ChangeLookEyesPtn(int ptn)
	{
		if (!(null == chaBody.eyeLookCtrl))
		{
			chaBody.eyeLookCtrl.ptnNo = (statusInfo.eyesLookPtn = ptn);
		}
	}

	public int GetLookEyesPtn()
	{
		return statusInfo.eyesLookPtn;
	}

	public void ChangeLookNeckTarget(int targetNo, Transform trfTarg = null, float rate = 1f)
	{
		if (null == chaBody.neckLookCtrl)
		{
			return;
		}
		chaBody.neckLookCtrl.ptnNo = (statusInfo.neckTargetNo = targetNo);
		chaBody.neckLookCtrl.rate = (statusInfo.neckTargetRate = rate);
		chaBody.neckLookCtrl.target = null;
		if (targetNo == 0)
		{
			chaBody.neckLookCtrl.target = VR_Manager.CenterEye;
			if (null == chaBody.neckLookCtrl.target && (bool)Camera.main)
			{
				chaBody.neckLookCtrl.target = Camera.main.transform;
			}
		}
		else if ((bool)trfTarg)
		{
			chaBody.neckLookCtrl.target = trfTarg;
		}
	}

	public void ChangeLookNeckPtn(int ptn, Transform target_ = null)
	{
		if (ptn == 2 && null == target_)
		{
			ptn = 1;
		}
		statusInfo.neckLookPtn = ptn;
		if (!(null == chaBody.neckLookCtrl))
		{
			chaBody.neckLookCtrl.ptnNo = (statusInfo.neckLookPtn = ptn);
		}
	}

	public int GetLookNeckPtn()
	{
		return statusInfo.neckLookPtn;
	}

	public void ChangeLookTarget(Transform trfTarg = null, float duration_ = -1f, float rate_ = 0.075f)
	{
		if (!(null == trfTarg))
		{
			statusInfo.neckLookPtn = 2;
		}
	}

	public void SetPosition(float x, float y, float z)
	{
		if (!(null == chaBody.objTop))
		{
			chaBody.objTop.transform.SetLocalPosition(x, y, z);
		}
	}

	public void SetPosition(Vector3 pos)
	{
		if (!(null == chaBody.objTop))
		{
			chaBody.objTop.transform.SetLocalPosition(pos.x, pos.y, pos.z);
		}
	}

	public Vector3 GetPosition()
	{
		return (!(null == chaBody.objTop)) ? chaBody.objTop.transform.localPosition : Vector3.zero;
	}

	public void SetRotation(float x, float y, float z)
	{
		if (!(null == chaBody.objTop))
		{
			chaBody.objTop.transform.SetLocalRotation(x, y, z);
		}
	}

	public void SetRotation(Vector3 rot)
	{
		if (!(null == chaBody.objTop))
		{
			chaBody.objTop.transform.SetLocalRotation(rot.x, rot.y, rot.z);
		}
	}

	public Vector3 GetRotation()
	{
		return (!(null == chaBody.objTop)) ? chaBody.objTop.transform.localRotation.eulerAngles : Vector3.zero;
	}

	public void SetTransform(Transform trf)
	{
		if (!(null == chaBody.objTop))
		{
			chaBody.objTop.transform.CopyPosRotScl(trf);
		}
	}
}
