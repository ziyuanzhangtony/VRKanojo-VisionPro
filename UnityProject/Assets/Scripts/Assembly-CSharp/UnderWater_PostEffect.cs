using UnityEngine;

[ExecuteInEditMode]
public class UnderWater_PostEffect : MonoBehaviour
{
	public Material effect;

	public bool IsUnderwater;

	public static UnderWater_PostEffect instance;

	private bool GetOutOfWater;

	public bool CallWetLens;

	private float CurrentIntensity;

	private void Awake()
	{
		instance = this;
		CurrentIntensity = 0f;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if ((bool)effect)
		{
			effect.SetFloat("_Bypass", (!IsUnderwater) ? 1f : 0f);
			effect.SetFloat("_WetLensIntensity", CurrentIntensity);
			Graphics.Blit(source, destination, effect);
		}
	}

	private void Update()
	{
		if (CallWetLens)
		{
			CallWetLens = false;
			WetLensFx();
		}
		if (GetOutOfWater)
		{
			if (CurrentIntensity > 0f)
			{
				CurrentIntensity -= Time.deltaTime * 0.6f;
				return;
			}
			CurrentIntensity = 0f;
			GetOutOfWater = false;
		}
	}

	public void WetLensFx()
	{
		if (!GetOutOfWater)
		{
			GetOutOfWater = true;
			CurrentIntensity = 1f;
		}
	}
}
