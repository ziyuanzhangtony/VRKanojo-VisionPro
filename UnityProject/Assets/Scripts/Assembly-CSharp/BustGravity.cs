using UnityEngine;

public class BustGravity
{
	private CharFemale female;

	private CharFileInfoCustomFemale customInfo;

	private float[] range = new float[2] { 0f, -0.005f };

	public void Change(float gravity, int[] changePtn)
	{
		if (!(null == female) && customInfo != null)
		{
			customInfo.bustWeight = gravity;
			ReCalc(changePtn);
		}
	}

	public void ReCalc(int[] changePtn)
	{
		if (null == female || customInfo == null || changePtn.Length == 0)
		{
			return;
		}
		float num = customInfo.shapeValueBody[1] * customInfo.bustSoftness * 0.5f;
		float y = Mathf.Lerp(range[0], range[1], customInfo.bustWeight) * num;
		DynamicBone_Ver02[] array = new DynamicBone_Ver02[2]
		{
			female.getDynamicBone(CharFemaleBody.DynamicBoneKind.BreastL),
			female.getDynamicBone(CharFemaleBody.DynamicBoneKind.BreastR)
		};
		foreach (int ptn in changePtn)
		{
			DynamicBone_Ver02[] array2 = array;
			foreach (DynamicBone_Ver02 dynamicBone_Ver in array2)
			{
				if (dynamicBone_Ver != null)
				{
					dynamicBone_Ver.setGravity(ptn, new Vector3(0f, y, 0f));
				}
			}
		}
	}
}
