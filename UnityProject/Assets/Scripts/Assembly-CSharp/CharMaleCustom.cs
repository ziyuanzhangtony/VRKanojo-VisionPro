using System;
using UnityEngine;

public class CharMaleCustom : CharCustom
{
	public enum CM_FaceTexKind
	{
		inpBase = 0,
		inpTatoo = 1
	}

	public enum CM_BodyTexKind
	{
		inpBase = 0,
		inpTatoo = 1
	}

	private CharMaleFile maleFile;

	private CharFileInfoCustomMale maleCustomInfo;

	public bool[] updateCMFaceTex = new bool[Enum.GetNames(typeof(CM_FaceTexKind)).Length];

	public bool[] updateCMFaceColor = new bool[Enum.GetNames(typeof(CM_FaceTexKind)).Length];

	public bool[] updateCMBodyTex = new bool[Enum.GetNames(typeof(CM_BodyTexKind)).Length];

	public bool[] updateCMBodyColor = new bool[Enum.GetNames(typeof(CM_BodyTexKind)).Length];

	public CharMaleCustom(CharInfo info)
		: base(info, CharDefine.cm_headshapename.Length, CharDefine.cm_bodyshapename.Length)
	{
		sibBody = new ShapeBodyInfoMale();
		maleFile = chaFile as CharMaleFile;
		maleCustomInfo = customInfo as CharFileInfoCustomMale;
	}

	public void AddUpdateCMFaceTexFlags(bool inpBase, bool inpTatoo)
	{
		if (inpBase)
		{
			updateCMFaceTex[0] = inpBase;
		}
		if (inpTatoo)
		{
			updateCMFaceTex[1] = inpTatoo;
		}
	}

	public void AddUpdateCMFaceColorFlags(bool inpBase, bool inpTatoo)
	{
		if (inpBase)
		{
			updateCMFaceColor[0] = inpBase;
		}
		if (inpTatoo)
		{
			updateCMFaceColor[1] = inpTatoo;
		}
	}

	public void AddUpdateCMBodyTexFlags(bool inpBase, bool inpTatoo)
	{
		if (inpBase)
		{
			updateCMBodyTex[0] = inpBase;
		}
		if (inpTatoo)
		{
			updateCMBodyTex[1] = inpTatoo;
		}
	}

	public void AddUpdateCMBodyColorFlags(bool inpBase, bool inpTatoo)
	{
		if (inpBase)
		{
			updateCMBodyColor[0] = inpBase;
		}
		if (inpTatoo)
		{
			updateCMBodyColor[1] = inpTatoo;
		}
	}

	public override bool InitShapeBody(Transform trfBone)
	{
		if (sibBody == null)
		{
			return false;
		}
		if (null == trfBone)
		{
			return false;
		}
		string anmKeyInfoName = "cm_anmShapeBody";
		string cateInfoName = "cm_custombody";
		sibBody.InitShapeInfo("list/customshape.unity3d", "list/customshape.unity3d", anmKeyInfoName, cateInfoName, trfBone);
		for (int i = 0; i < ShapeBodyNum; i++)
		{
			sibBody.ChangeValue(i, customInfo.shapeValueBody[i]);
		}
		chaInfo.chaBody.updateShapeBody = true;
		return true;
	}

	public override bool SetShapeBodyValue(int index, float value)
	{
		if (index >= ShapeBodyNum)
		{
			return false;
		}
		customInfo.shapeValueBody[index] = value;
		if (sibBody != null && sibBody.InitEnd)
		{
			sibBody.ChangeValue(index, value);
		}
		chaInfo.chaBody.updateShapeBody = true;
		return true;
	}

	public override float GetShapeBodyValue(int index)
	{
		if (index >= ShapeBodyNum)
		{
			return 0f;
		}
		return customInfo.shapeValueBody[index];
	}

	public override void UpdateShapeBody()
	{
		if (sibBody != null && sibBody.InitEnd)
		{
			sibBody.Update();
		}
	}

	public override void UpdateAllCustom()
	{
	}
}
