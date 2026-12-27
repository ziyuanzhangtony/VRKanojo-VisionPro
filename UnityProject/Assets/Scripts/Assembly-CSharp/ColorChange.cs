using System.Collections.Generic;
using Manager;
using UnityEngine;

public class ColorChange
{
	public static void SetHSColor(List<GameObject> lstTarget, HSColorSet color, bool chgDif = true, bool chgSpe = true)
	{
		if (lstTarget.Count == 0)
		{
			return;
		}
		for (int i = 0; i < lstTarget.Count; i++)
		{
			if (!(null == lstTarget[i].GetComponent<Renderer>()))
			{
				Material material = lstTarget[i].GetComponent<Renderer>().material;
				if (chgDif)
				{
					material.SetColor(Singleton<Character>.Instance._Color, color.rgbaDiffuse);
				}
				if (chgSpe)
				{
					material.SetColor(Singleton<Character>.Instance._SpecColor, color.rgbSpecular);
					material.SetFloat(Singleton<Character>.Instance._Metallic, color.specularIntensity);
					material.SetFloat(Singleton<Character>.Instance._Smoothness, color.specularSharpness);
				}
			}
		}
	}

	public static void SetHSColor(Material mat, HSColorSet color, bool chgDif = true, bool chgSpe = true)
	{
		if (!(null == mat))
		{
			if (chgDif)
			{
				mat.SetColor(Singleton<Character>.Instance._Color, color.rgbaDiffuse);
			}
			if (chgSpe)
			{
				mat.SetColor(Singleton<Character>.Instance._SpecColor, color.rgbSpecular);
				mat.SetFloat(Singleton<Character>.Instance._Metallic, color.specularIntensity);
				mat.SetFloat(Singleton<Character>.Instance._Smoothness, color.specularSharpness);
			}
		}
	}
}
