using UnityEngine;
using net.krej.AutoQualityChooser;
using net.krej.FPSCounter;
using net.krej.Singleton;

public class ParticleAmountIncreaser : MonoBehaviour
{
	private ParticleSystem particles;

	private void Start()
	{
		particles = GetComponent<ParticleSystem>();
		SetEmissionRate(0f);
	}

	private void Update()
	{
		if ((double)net.krej.Singleton.Singleton<FramerateCounter>.Instance.currentFrameRate >= 0.9 * (double)net.krej.Singleton.Singleton<AutoQualityChooser>.Instance.settings.minAcceptableFramerate)
		{
			SetEmissionRate(GetEmissionRate() + Time.deltaTime * 10f);
		}
	}

	private void SetEmissionRate(float value)
	{
		ParticleSystem.EmissionModule emission = particles.emission;
		ParticleSystem.MinMaxCurve rate = emission.rate;
		rate.constantMax = value;
		emission.rate = rate;
	}

	private float GetEmissionRate()
	{
		return particles.emission.rate.constantMax;
	}
}
