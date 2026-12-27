using UnityEngine;

public abstract class CharCustom
{
	protected CharInfo chaInfo;

	protected CharFile chaFile;

	protected CharFileInfoCustom customInfo;

	protected ShapeInfoBase sibBody;

	protected readonly int ShapeBodyNum;

	public bool releaseCustomInputTexture = true;

	public CharCustom(CharInfo info, int sfnum, int sbnum)
	{
		chaInfo = info;
		chaFile = chaInfo.chaFile;
		customInfo = chaInfo.customInfo;
		ShapeBodyNum = sbnum;
	}

	public abstract bool InitShapeBody(Transform trfBone);

	public void ReleaseShapeBody()
	{
		if (sibBody != null)
		{
			sibBody.ReleaseShapeInfo();
		}
	}

	public abstract bool SetShapeBodyValue(int index, float value);

	public bool UpdateShapeBodyValueFromCustomInfo()
	{
		Debug.Log("___UpdateShapeBodyValueFromCustomInfo");
		if (sibBody == null || !sibBody.InitEnd)
		{
			return false;
		}
		for (int i = 0; i < customInfo.shapeValueBody.Length; i++)
		{
			sibBody.ChangeValue(i, customInfo.shapeValueBody[i]);
		}
		chaInfo.chaBody.updateShapeBody = true;
		return true;
	}

	public abstract float GetShapeBodyValue(int index);

	public abstract void UpdateShapeBody();

	public void DisableShapeMouth()
	{
		chaInfo.statusInfo.disableShapeMouth = true;
	}

	public void EnableShapeMouth()
	{
		chaInfo.statusInfo.disableShapeMouth = false;
	}

	public abstract void UpdateAllCustom();
}
