using System;
using System.Collections.Generic;
using IllusionUtility.GetUtility;
using UnityEngine;

public class VK_HMotionEyeNeckFemale : MonoBehaviour
{
	[Serializable]
	public class EyeNeck
	{
		[Label("アニメーション名")]
		public string anim = string.Empty;

		[Label("コンフィグ無視")]
		public bool isConfigDisregard;

		[Label("目首挙動")]
		public int behaviour;

		[Label("目ターゲット")]
		public int targetEye;

		[Label("首ターゲット")]
		public int targetNeck;
	}

	[Label("相手顔オブジェクト名")]
	public string strHead = string.Empty;

	[Label("相手性器オブジェクト名")]
	public string strGenital = string.Empty;

	[SerializeField]
	private List<EyeNeck> lstEyeNeck = new List<EyeNeck>();

	[DisabledGroup("女クラス")]
	[SerializeField]
	private CharFemale chaFemale;

	[DisabledGroup("相手性器オブジェクト")]
	[SerializeField]
	private GameObject objGenital;

	public bool isDebug;

	public bool Init(CharFemale _female)
	{
		Release();
		chaFemale = _female;
		return true;
	}

	public void Release()
	{
		lstEyeNeck.Clear();
	}

	public bool Load(string _assetpath, string _file)
	{
		lstEyeNeck.Clear();
		if (_file == string.Empty)
		{
			return false;
		}
		TextAsset textAsset = GlobalMethod.LoadAllFolderInOneFile<TextAsset>(_assetpath, _file);
		if (textAsset == null || textAsset.text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(textAsset.text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			EyeNeck eyeNeck = new EyeNeck();
			string text = data[i, 0];
			if (!(text == string.Empty))
			{
				eyeNeck.anim = text;
				eyeNeck.isConfigDisregard = data[i, 1] == "1";
				eyeNeck.behaviour = int.Parse(data[i, 2]);
				eyeNeck.targetNeck = int.Parse(data[i, 3]);
				eyeNeck.targetEye = int.Parse(data[i, 4]);
				lstEyeNeck.Add(eyeNeck);
			}
		}
		return true;
	}

	public bool SetPartner(GameObject _objPartnerBone)
	{
		objGenital = null;
		if (_objPartnerBone == null)
		{
			return false;
		}
		if (strGenital != string.Empty)
		{
			objGenital = _objPartnerBone.transform.FindLoop(strGenital);
		}
		return true;
	}

	public bool Proc(AnimatorStateInfo _ai, CharFemale _female, VK_HVoiceCtrl.FaceInfo _faceVoice)
	{
		if (isDebug)
		{
			return true;
		}
		for (int i = 0; i < lstEyeNeck.Count; i++)
		{
			EyeNeck eyeNeck = lstEyeNeck[i];
			if (_female.nowMotionName.Equals(eyeNeck.anim))
			{
				SetEyesTarget(eyeNeck.targetEye);
				SetNeckTarget(eyeNeck.targetNeck);
				SetBehaviourEyes(eyeNeck.behaviour);
				SetBehaviourNeck(eyeNeck.behaviour);
				return true;
			}
		}
		SetEyesTarget((_faceVoice != null) ? _faceVoice.targetEyeLine : 0);
		SetNeckTarget((_faceVoice != null) ? _faceVoice.targetNeckLine : 0);
		SetBehaviourEyes((_faceVoice != null) ? _faceVoice.behaviorNeckEyeLine : 0);
		SetBehaviourNeck((_faceVoice != null) ? _faceVoice.behaviorNeckEyeLine : 0);
		return true;
	}

	private bool SetEyesTarget(int _tag)
	{
		switch (_tag)
		{
		case 1:
			chaFemale.ChangeLookEyesTarget(0);
			break;
		case 2:
			chaFemale.ChangeLookEyesTarget(1, (!objGenital) ? null : objGenital.transform);
			break;
		default:
			chaFemale.ChangeLookEyesTarget(0);
			break;
		}
		return true;
	}

	private bool SetNeckTarget(int _tag)
	{
		switch (_tag)
		{
		case 1:
			chaFemale.ChangeLookNeckTarget(0);
			break;
		case 2:
			chaFemale.ChangeLookNeckTarget(1, (!objGenital) ? null : objGenital.transform);
			break;
		default:
			chaFemale.ChangeLookNeckTarget(0);
			break;
		}
		return true;
	}

	private bool SetBehaviourEyes(int _behaviour)
	{
		switch (_behaviour)
		{
		case 1:
			chaFemale.ChangeLookEyesPtn(1);
			break;
		case 2:
			chaFemale.ChangeLookEyesPtn(1);
			break;
		case 3:
			chaFemale.ChangeLookEyesPtn(2);
			break;
		case 4:
			chaFemale.ChangeLookEyesPtn(2);
			break;
		case 5:
			chaFemale.ChangeLookEyesPtn(2);
			break;
		case 6:
			chaFemale.ChangeLookEyesPtn(1);
			break;
		default:
			chaFemale.ChangeLookEyesPtn(0);
			break;
		}
		return true;
	}

	private bool SetBehaviourNeck(int _behaviour)
	{
		switch (_behaviour)
		{
		case 1:
			chaFemale.ChangeLookNeckPtn(3);
			break;
		case 2:
			chaFemale.ChangeLookNeckPtn(1);
			break;
		case 3:
			chaFemale.ChangeLookNeckPtn(3);
			break;
		case 4:
			chaFemale.ChangeLookNeckPtn(2);
			break;
		case 5:
			chaFemale.ChangeLookNeckPtn(1);
			break;
		case 6:
			chaFemale.ChangeLookNeckPtn(2);
			break;
		default:
			chaFemale.ChangeLookNeckPtn(1);
			break;
		}
		return true;
	}
}
