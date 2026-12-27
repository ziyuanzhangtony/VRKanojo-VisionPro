using UnityEngine;

[ExecuteInEditMode]
public class causticsProjector : MonoBehaviour
{
	public Texture2D[] images;

	public float Delay;

	public int curImage;

	private float curTime;

	private Projector p;

	public bool setParameters = true;

	public float CausticIntensity;

	public float HeightCut;

	public float UnderWaterCut;

	public float CausticsSize = 0.33f;

	public bool UpdateProjector;

	private void Update()
	{
		if ((bool)p)
		{
			curTime += Time.deltaTime;
			if (curTime >= Delay)
			{
				curTime = 0f;
				p.material.SetTexture("_Caustic", images[curImage]);
				if (curImage < images.Length - 1)
				{
					curImage++;
				}
				else
				{
					curImage = 0;
				}
			}
			SetParameters();
		}
		else
		{
			p = GetComponent<Projector>();
		}
	}

	private void SetParameters()
	{
		p.material.SetFloat("_HeightCut", HeightCut);
		p.material.SetFloat("_UnderwaterCut", UnderWaterCut);
		p.material.SetFloat("_CausticsScale", CausticsSize);
		p.material.SetFloat("_CausticIntensity", CausticIntensity);
	}
}
