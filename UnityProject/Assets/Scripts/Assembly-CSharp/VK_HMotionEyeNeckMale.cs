using System;
using System.Collections.Generic;
using IllusionUtility.GetUtility;
using UnityEngine;

public class VK_HMotionEyeNeckMale : MonoBehaviour
{
	[Serializable]
	public class EyeNeck
	{
		[Label("アニメーション名")]
		public string anim = string.Empty;

		[Label("目の開き")]
		public int openEye;

		[Label("口の開き")]
		public int openMouth;

		[Label("目")]
		public int eye;

		[Label("口")]
		public int mouth;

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

	[DisabledGroup("男クラス")]
	[SerializeField]
	private CharMale chaMale;

	[SerializeField]
	[DisabledGroup("相手顔オブジェクト")]
	private GameObject objHead;

	[SerializeField]
	[DisabledGroup("相手性器オブジェクト")]
	private GameObject objGenital;

	public bool Init(CharMale _male)
	{
		Release();
		chaMale = _male;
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
				eyeNeck.openEye = int.Parse(data[i, 1]);
				eyeNeck.openMouth = int.Parse(data[i, 2]);
				eyeNeck.eye = int.Parse(data[i, 3]);
				eyeNeck.mouth = int.Parse(data[i, 4]);
				eyeNeck.behaviour = int.Parse(data[i, 5]);
				eyeNeck.targetNeck = int.Parse(data[i, 6]);
				eyeNeck.targetEye = int.Parse(data[i, 7]);
				lstEyeNeck.Add(eyeNeck);
			}
		}
		return true;
	}

	public bool SetPartner(GameObject _objPartnerBone)
	{
		objHead = null;
		objGenital = null;
		if (_objPartnerBone == null)
		{
			return false;
		}
		if (strHead != string.Empty)
		{
			objHead = _objPartnerBone.transform.FindLoop(strHead);
		}
		if (strGenital != string.Empty)
		{
			objGenital = _objPartnerBone.transform.FindLoop(strGenital);
		}
		return true;
	}

	public bool Proc(AnimatorStateInfo _ai, CharFemale _female)
	{
		for (int i = 0; i < lstEyeNeck.Count; i++)
		{
			EyeNeck eyeNeck = lstEyeNeck[i];
			if (_female.nowMotionName.Equals(eyeNeck.anim))
			{
				chaMale.ChangeEyesOpen((float)eyeNeck.openEye * 0.1f);
				chaMale.ChangeEyesPtn(eyeNeck.eye);
				chaMale.ChangeMouthPtn(eyeNeck.mouth);
				SetEyesTarget(eyeNeck.targetEye);
				SetNeckTarget(eyeNeck.targetNeck);
				SetBehaviour(eyeNeck.behaviour);
				return true;
			}
		}
		return true;
	}

	private bool SetEyesTarget(int _tag)
	{
		switch (_tag)
		{
		case 1:
			chaMale.ChangeLookEyesTarget(1, (!objHead) ? null : objHead.transform);
			break;
		case 2:
			chaMale.ChangeLookEyesTarget(1, (!objGenital) ? null : objGenital.transform);
			break;
		default:
			chaMale.ChangeLookEyesTarget(0);
			break;
		}
		return true;
	}

	private bool SetNeckTarget(int _tag)
	{
		switch (_tag)
		{
		case 1:
			chaMale.ChangeLookNeckTarget(1, (!objHead) ? null : objHead.transform);
			break;
		case 2:
			chaMale.ChangeLookNeckTarget(1, (!objGenital) ? null : objGenital.transform);
			break;
		default:
			chaMale.ChangeLookNeckTarget(0);
			break;
		}
		return true;
	}

	private bool SetBehaviour(int _behaviour)
	{
		switch (_behaviour)
		{
		case 1:
			chaMale.ChangeLookEyesPtn(1);
			chaMale.ChangeLookNeckPtn(3);
			break;
		case 2:
			chaMale.ChangeLookEyesPtn(1);
			chaMale.ChangeLookNeckPtn(1);
			break;
		case 3:
			chaMale.ChangeLookEyesPtn(2);
			chaMale.ChangeLookNeckPtn(3);
			break;
		case 4:
			chaMale.ChangeLookEyesPtn(2);
			chaMale.ChangeLookNeckPtn(2);
			break;
		case 5:
			chaMale.ChangeLookEyesPtn(2);
			chaMale.ChangeLookNeckPtn(1);
			break;
		case 6:
			chaMale.ChangeLookEyesPtn(1);
			chaMale.ChangeLookNeckPtn(2);
			break;
		default:
			chaMale.ChangeLookEyesPtn(0);
			chaMale.ChangeLookNeckPtn(3);
			break;
		}
		return true;
	}
}
