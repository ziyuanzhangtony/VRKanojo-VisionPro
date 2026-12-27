using System;
using System.IO;
using UnityEngine;

[Serializable]
public class HSColorSet
{
	public const int SaveVersion = 1;

	public HsvColor hsvDiffuse = new HsvColor(19f, 0.07f, 0.63f);

	public float alpha = 1f;

	public HsvColor hsvSpecular = new HsvColor(0f, 0f, 0.8f);

	public float specularIntensity = 0.1f;

	public float specularSharpness = 0.33f;

	public Color rgbaDiffuse
	{
		get
		{
			return HsvColor.ToRgba(hsvDiffuse, alpha);
		}
	}

	public Color rgbDiffuse
	{
		get
		{
			return HsvColor.ToRgb(hsvDiffuse);
		}
	}

	public Color rgbSpecular
	{
		get
		{
			return HsvColor.ToRgb(hsvSpecular);
		}
	}

	public void SetDiffuseRGBA(Color rgba)
	{
		hsvDiffuse = HsvColor.FromRgb(rgba);
		alpha = rgba.a;
	}

	public void SetDiffuseRGB(Color rgb)
	{
		hsvDiffuse = HsvColor.FromRgb(rgb);
		alpha = 1f;
	}

	public void SetSpecularRGB(Color rgb)
	{
		hsvSpecular = HsvColor.FromRgb(rgb);
	}

	public void Copy(HSColorSet src)
	{
		hsvDiffuse = new HsvColor(src.hsvDiffuse.H, src.hsvDiffuse.S, src.hsvDiffuse.V);
		alpha = src.alpha;
		hsvSpecular = new HsvColor(src.hsvSpecular.H, src.hsvSpecular.S, src.hsvSpecular.V);
		specularIntensity = src.specularIntensity;
		specularSharpness = src.specularSharpness;
	}

	public void Save(BinaryWriter writer)
	{
		writer.Write((double)hsvDiffuse.H);
		writer.Write((double)hsvDiffuse.S);
		writer.Write((double)hsvDiffuse.V);
		writer.Write((double)alpha);
		writer.Write((double)hsvSpecular.H);
		writer.Write((double)hsvSpecular.S);
		writer.Write((double)hsvSpecular.V);
		writer.Write((double)specularIntensity);
		writer.Write((double)specularSharpness);
	}

	public void Load(BinaryReader reader, int version)
	{
		hsvDiffuse.H = (float)reader.ReadDouble();
		hsvDiffuse.S = (float)reader.ReadDouble();
		hsvDiffuse.V = (float)reader.ReadDouble();
		alpha = (float)reader.ReadDouble();
		hsvSpecular.H = (float)reader.ReadDouble();
		hsvSpecular.S = (float)reader.ReadDouble();
		hsvSpecular.V = (float)reader.ReadDouble();
		specularIntensity = (float)reader.ReadDouble();
		specularSharpness = (float)reader.ReadDouble();
	}
}
