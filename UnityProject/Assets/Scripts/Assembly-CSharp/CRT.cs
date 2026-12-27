using UnityEngine;

[ExecuteInEditMode]
public class CRT : MonoBehaviour
{
	[SerializeField]
	private Material material;

	[SerializeField]
	[Range(0f, 1f)]
	private float noiseX;

	[SerializeField]
	[Range(0f, 1f)]
	private float rgbNoise;

	[SerializeField]
	[Range(0f, 1f)]
	private float sinNoiseScale;

	[SerializeField]
	[Range(0f, 10f)]
	private float sinNoiseWidth;

	[SerializeField]
	private float sinNoiseOffset;

	[SerializeField]
	private Vector2 offset;

	[Range(0f, 2f)]
	[SerializeField]
	private float scanLineTail = 1.5f;

	[Range(-10f, 10f)]
	[SerializeField]
	private float scanLineSpeed = 10f;

	public float NoiseX
	{
		get
		{
			return noiseX;
		}
		set
		{
			noiseX = value;
		}
	}

	public float RGBNoise
	{
		get
		{
			return rgbNoise;
		}
		set
		{
			rgbNoise = value;
		}
	}

	public float SinNoiseScale
	{
		get
		{
			return sinNoiseScale;
		}
		set
		{
			sinNoiseScale = value;
		}
	}

	public float SinNoiseWidth
	{
		get
		{
			return sinNoiseWidth;
		}
		set
		{
			sinNoiseWidth = value;
		}
	}

	public float SinNoiseOffset
	{
		get
		{
			return sinNoiseOffset;
		}
		set
		{
			sinNoiseOffset = value;
		}
	}

	public Vector2 Offset
	{
		get
		{
			return offset;
		}
		set
		{
			offset = value;
		}
	}

	public float ScanLineTail
	{
		get
		{
			return scanLineTail;
		}
		set
		{
			scanLineTail = value;
		}
	}

	public float ScanLineSpeed
	{
		get
		{
			return scanLineSpeed;
		}
		set
		{
			scanLineSpeed = value;
		}
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		material.SetFloat("_NoiseX", noiseX);
		material.SetFloat("_RGBNoise", rgbNoise);
		material.SetFloat("_SinNoiseScale", sinNoiseScale);
		material.SetFloat("_SinNoiseWidth", sinNoiseWidth);
		material.SetFloat("_SinNoiseOffset", sinNoiseOffset);
		material.SetFloat("_ScanLineSpeed", scanLineSpeed);
		material.SetFloat("_ScanLineTail", scanLineTail);
		material.SetVector("_Offset", offset);
		Graphics.Blit(src, dest, material);
	}
}
