using System;
using UnityEngine;

public static class AlloyUtils
{
	public static float IntensityToLumens(float intensity)
	{
		return Mathf.GammaToLinearSpace(intensity) * (float)Math.PI * 100f;
	}

	public static float LumensToIntensity(float lumens)
	{
		return Mathf.LinearToGammaSpace(lumens / ((float)Math.PI * 100f));
	}
}
