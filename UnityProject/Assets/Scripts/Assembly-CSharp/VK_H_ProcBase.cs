using ASA;
using UnityEngine;
using VRKanojo;

public class VK_H_ProcBase
{
	protected VK_H_Houshi_Sonyu houshiSonyu;

	protected VK_HSceneFlagCtrl ctrlFlag;

	protected CharFemale chaFemale;

	protected CharMale chaMale;

	protected VK_HVoiceCtrl voice;

	protected VK_ItemObject item;

	protected float timeChangeMotion;

	protected float timeChangeMotionDeltaTime;

	protected ShuffleRand randVoicePlay = new ShuffleRand();

	protected EjaculationEmitter ejaEmitter;

	protected TinPosi tinposi;

	public VK_H_ProcBase(VK_H_Houshi_Sonyu.DeliveryMember _delivery)
	{
		houshiSonyu = _delivery.houshiSonyu;
		ctrlFlag = _delivery.ctrlFlag;
		chaMale = _delivery.chaMale;
		chaFemale = _delivery.chaFemale;
		voice = _delivery.ctrlVoice;
		item = _delivery.ctrlItme;
		randVoicePlay.Init(3);
	}

	public virtual bool Init(int _modeCtrl)
	{
		return true;
	}

	public virtual bool SetStartMotion(bool _isFirst)
	{
		return true;
	}

	public virtual bool Proc(int _modeCtrl, VK_H_Houshi_Sonyu.AnimationListInfo _infoAnimList)
	{
		return true;
	}

	public virtual void setAnimationParamater()
	{
	}

	public void OutEjaculation_Start()
	{
		if (!GlobalVRKanojo.GomuSonFlag_)
		{
			houshiSonyu.CtrlLookAt.enabled = false;
			if (ejaEmitter == null)
			{
				ejaEmitter = Object.FindObjectOfType<EjaculationEmitter>();
				Transform parent = ASA_Utility.FindTransform(chaMale.transform, "cm_J_dan109_00");
				ejaEmitter.transform.SetParent(parent);
				ejaEmitter.transform.localPosition = Vector3.zero;
				ejaEmitter.transform.localRotation = Quaternion.identity;
				ejaEmitter.transform.localScale = Vector3.one;
			}
			Animator component = ejaEmitter.GetComponent<Animator>();
			component.Play("EjaculationAnime");
		}
	}
}
