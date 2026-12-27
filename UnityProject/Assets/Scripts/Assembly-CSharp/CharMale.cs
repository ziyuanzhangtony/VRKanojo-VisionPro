using System;
using System.Collections;
using Manager;
using UnityEngine;

[Serializable]
public class CharMale : CharInfo
{
	public CharMaleBody maleBody { get; private set; }

	public CharMaleCustom maleCustom { get; private set; }

	public CharMaleClothes maleClothes { get; private set; }

	public CharMaleFile maleFile { get; private set; }

	public CharFileInfoCustomMale maleCustomInfo { get; private set; }

	public CharFileInfoClothesMale maleClothesInfo { get; private set; }

	public CharFileInfoStatusMale maleStatusInfo { get; private set; }

	public override bool Load(bool changeStatus = false)
	{
		return maleBody.Load(changeStatus);
	}

	public override void Reload(bool noChangeClothes = false, bool noChangeHead = false, bool noChangeHair = false)
	{
		maleBody.Reload(noChangeClothes, noChangeHead, noChangeHair);
	}

	public override IEnumerator LoadAsync(bool changeStatus = false)
	{
		yield return StartCoroutine(maleBody.LoadAsync(changeStatus));
	}

	public void Initialize(GameObject _objRoot, int id, int no)
	{
		MemberInitialize();
		base.ListInfo = Singleton<Character>.Instance.charaListInfo;
		base.objRoot = _objRoot;
		base.CharID = id;
		base.LoadNo = no;
		base.Sex = 0;
		CharMaleFile charMaleFile = (maleFile = new CharMaleFile());
		base.chaFile = charMaleFile;
		if (maleFile != null)
		{
			CharFileInfoCustomMale charFileInfoCustomMale = (maleCustomInfo = maleFile.maleCustomInfo);
			base.customInfo = charFileInfoCustomMale;
			CharFileInfoClothesMale charFileInfoClothesMale = (maleClothesInfo = maleFile.maleClothesInfo);
			base.clothesInfo = charFileInfoClothesMale;
			CharFileInfoStatusMale charFileInfoStatusMale = (maleStatusInfo = maleFile.maleStatusInfo);
			base.statusInfo = charFileInfoStatusMale;
		}
		CharMaleBody charMaleBody = (maleBody = _objRoot.AddComponent<CharMaleBody>());
		base.chaBody = charMaleBody;
		if ((bool)base.chaBody)
		{
			maleBody.Initialize(this);
			CharMaleCustom charMaleCustom = (maleCustom = maleBody.maleCustom);
			base.chaCustom = charMaleCustom;
			CharMaleClothes charMaleClothes = (maleClothes = maleBody.maleClothes);
			base.chaClothes = charMaleClothes;
		}
	}

	protected override void ChangeMouthPtnSub(int ptn, bool blend)
	{
		if (ptn == 10)
		{
			ChangeTongueState(1);
		}
		else
		{
			ChangeTongueState(0);
		}
	}

	public bool LookAt(Transform _transLook, bool _bPositon)
	{
		GameObject referenceInfo = GetReferenceInfo(RefObjKey.H_Kokan);
		if (referenceInfo == null)
		{
			return false;
		}
		if (_transLook == null)
		{
			return false;
		}
		referenceInfo.transform.LookAt(_transLook);
		if (_bPositon)
		{
		}
		return true;
	}

	public bool setLerpBackParam(float _fTime)
	{
		maleBody.sonRotDeltaTime = 0f;
		maleBody.sonRotTime = _fTime;
		return true;
	}

	public bool LookAtLerpBack(Quaternion _qLook, float _fDelta)
	{
		GameObject referenceInfo = GetReferenceInfo(RefObjKey.H_Kokan);
		if (referenceInfo == null)
		{
			return false;
		}
		maleBody.sonRotDeltaTime += _fDelta;
		if (maleBody.sonRotDeltaTime >= maleBody.sonRotTime)
		{
			maleBody.sonRotDeltaTime = maleBody.sonRotTime;
		}
		float t = 1f;
		if (maleBody.sonRotTime != 0f)
		{
			t = maleBody.sonRotDeltaTime / maleBody.sonRotTime;
		}
		referenceInfo.transform.rotation = Quaternion.Slerp(referenceInfo.transform.rotation, _qLook, t);
		return true;
	}

	public void ChangeSimpleBodyDraw(bool drawSimple)
	{
		maleStatusInfo.visibleSimple = drawSimple;
	}

	public void ChangeSimpleBodyColor(Color color)
	{
		maleStatusInfo.simpleColor = color;
		if ((bool)maleBody.smrSimpleBody)
		{
			Material material = maleBody.smrSimpleBody.material;
			if ((bool)material)
			{
				material.SetColor(Singleton<Character>.Instance._Color, color);
			}
		}
		if ((bool)maleBody.smrSimpleHand)
		{
			Material material2 = maleBody.smrSimpleHand.material;
			if ((bool)material2)
			{
				material2.SetColor(Singleton<Character>.Instance._Color, color);
			}
		}
		if ((bool)maleBody.smrSimpleTongue)
		{
			Material material3 = maleBody.smrSimpleTongue.material;
			if ((bool)material3)
			{
				material3.SetColor(Singleton<Character>.Instance._Color, color);
			}
		}
	}
}
