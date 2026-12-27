using UnityEngine;

public class CharFemaleCustom : CharCustom
{
	private CharFemaleFile femaleFile;

	private CharFileInfoCustomFemale femaleCustomInfo;

	private CharFileInfoStatusFemale femaleStatusInfo;

	public CharFemaleCustom(CharInfo info)
		: base(info, CharDefine.cf_headshapename.Length, CharDefine.cf_bodyshapename.Length)
	{
		sibBody = new ShapeBodyInfoFemale();
		femaleFile = chaFile as CharFemaleFile;
		femaleCustomInfo = customInfo as CharFileInfoCustomFemale;
		femaleStatusInfo = femaleFile.femaleStatusInfo;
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
		string anmKeyInfoName = "cf_anmShapeBody";
		string cateInfoName = "cf_custombody";
		sibBody.InitShapeInfo("list/customshape.unity3d", "list/customshape.unity3d", anmKeyInfoName, cateInfoName, trfBone);
		for (int i = 0; i < ShapeBodyNum - 1; i++)
		{
			sibBody.ChangeValue(i, customInfo.shapeValueBody[i]);
		}
		sibBody.ChangeValue(ShapeBodyNum - 1, femaleStatusInfo.nipStand);
		chaInfo.chaBody.updateShapeBody = true;
		return true;
	}

	public override bool SetShapeBodyValue(int index, float value)
	{
		Debug.Log("___SetShapeBodyValue_:" + index + ":" + ShapeBodyNum + ":" + value);
		if (index >= ShapeBodyNum)
		{
			return false;
		}
		if (index == ShapeBodyNum - 1)
		{
			femaleStatusInfo.nipStand = value;
		}
		else
		{
			customInfo.shapeValueBody[index] = value;
		}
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
		if (index == ShapeBodyNum - 1)
		{
			return femaleStatusInfo.nipStand;
		}
		return customInfo.shapeValueBody[index];
	}

	public override void UpdateShapeBody()
	{
		if (sibBody == null || !sibBody.InitEnd)
		{
			return;
		}
		ShapeBodyInfoFemale shapeBodyInfoFemale = sibBody as ShapeBodyInfoFemale;
		if (shapeBodyInfoFemale == null)
		{
			return;
		}
		shapeBodyInfoFemale.updateMask = 31;
		sibBody.Update();
		if (femaleStatusInfo.disableShapeNipL)
		{
			sibBody.ChangeValue(ShapeBodyNum - 1, 0f);
			shapeBodyInfoFemale.updateMask = 4;
			sibBody.Update();
		}
		if (femaleStatusInfo.disableShapeNipR)
		{
			sibBody.ChangeValue(ShapeBodyNum - 1, 0f);
			shapeBodyInfoFemale.updateMask = 8;
			sibBody.Update();
		}
		int[] array = new int[7] { 2, 3, 4, 5, 6, 7, 8 };
		if (femaleStatusInfo.disableShapeBustL)
		{
			for (int i = 0; i < array.Length; i++)
			{
				sibBody.ChangeValue(array[i], 0.5f);
			}
			shapeBodyInfoFemale.updateMask = 1;
			sibBody.Update();
		}
		if (femaleStatusInfo.disableShapeBustR)
		{
			for (int j = 0; j < array.Length; j++)
			{
				sibBody.ChangeValue(array[j], 0.5f);
			}
			shapeBodyInfoFemale.updateMask = 2;
			sibBody.Update();
		}
	}

	public void DisableShapeBust(int LR)
	{
		if (sibBody != null && sibBody.InitEnd)
		{
			int[] array = new int[7] { 2, 3, 4, 5, 6, 7, 8 };
			for (int i = 0; i < array.Length; i++)
			{
				sibBody.ChangeValue(array[i], customInfo.shapeValueBody[array[i]]);
			}
			sibBody.ChangeValue(ShapeBodyNum - 1, femaleStatusInfo.nipStand);
			chaInfo.chaBody.updateShapeBody = true;
			switch (LR)
			{
			case 0:
				femaleStatusInfo.disableShapeBustL = true;
				break;
			case 1:
				femaleStatusInfo.disableShapeBustR = true;
				break;
			default:
				femaleStatusInfo.disableShapeBustL = true;
				femaleStatusInfo.disableShapeBustR = true;
				break;
			}
			CharFemaleBody charFemaleBody = chaInfo.chaBody as CharFemaleBody;
			charFemaleBody.resetupDynamicBoneBust = true;
		}
	}

	public void EnableShapeBust(int LR)
	{
		if (sibBody != null && sibBody.InitEnd)
		{
			int[] array = new int[7] { 2, 3, 4, 5, 6, 7, 8 };
			for (int i = 0; i < array.Length; i++)
			{
				sibBody.ChangeValue(array[i], customInfo.shapeValueBody[array[i]]);
			}
			sibBody.ChangeValue(ShapeBodyNum - 1, femaleStatusInfo.nipStand);
			chaInfo.chaBody.updateShapeBody = true;
			switch (LR)
			{
			case 0:
				femaleStatusInfo.disableShapeBustL = false;
				break;
			case 1:
				femaleStatusInfo.disableShapeBustR = false;
				break;
			default:
				femaleStatusInfo.disableShapeBustL = false;
				femaleStatusInfo.disableShapeBustR = false;
				break;
			}
			CharFemaleBody charFemaleBody = chaInfo.chaBody as CharFemaleBody;
			charFemaleBody.resetupDynamicBoneBust = true;
		}
	}

	public void DisableShapeNip(int LR)
	{
		if (sibBody != null && sibBody.InitEnd)
		{
			int[] array = new int[7] { 2, 3, 4, 5, 6, 7, 8 };
			for (int i = 0; i < array.Length; i++)
			{
				sibBody.ChangeValue(array[i], customInfo.shapeValueBody[array[i]]);
			}
			sibBody.ChangeValue(ShapeBodyNum - 1, femaleStatusInfo.nipStand);
			chaInfo.chaBody.updateShapeBody = true;
			switch (LR)
			{
			case 0:
				femaleStatusInfo.disableShapeNipL = true;
				break;
			case 1:
				femaleStatusInfo.disableShapeNipR = true;
				break;
			default:
				femaleStatusInfo.disableShapeNipL = true;
				femaleStatusInfo.disableShapeNipR = true;
				break;
			}
			CharFemaleBody charFemaleBody = chaInfo.chaBody as CharFemaleBody;
			charFemaleBody.resetupDynamicBoneBust = true;
		}
	}

	public void EnableShapeNip(int LR)
	{
		if (sibBody != null && sibBody.InitEnd)
		{
			int[] array = new int[7] { 2, 3, 4, 5, 6, 7, 8 };
			for (int i = 0; i < array.Length; i++)
			{
				sibBody.ChangeValue(array[i], customInfo.shapeValueBody[array[i]]);
			}
			sibBody.ChangeValue(ShapeBodyNum - 1, femaleStatusInfo.nipStand);
			chaInfo.chaBody.updateShapeBody = true;
			switch (LR)
			{
			case 0:
				femaleStatusInfo.disableShapeNipL = false;
				break;
			case 1:
				femaleStatusInfo.disableShapeNipR = false;
				break;
			default:
				femaleStatusInfo.disableShapeNipL = false;
				femaleStatusInfo.disableShapeNipR = false;
				break;
			}
			CharFemaleBody charFemaleBody = chaInfo.chaBody as CharFemaleBody;
			charFemaleBody.resetupDynamicBoneBust = true;
		}
	}

	public override void UpdateAllCustom()
	{
	}
}
