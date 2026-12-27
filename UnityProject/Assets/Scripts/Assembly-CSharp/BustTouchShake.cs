using ASA;
using UnityEngine;

public class BustTouchShake : MonoBehaviour
{
	private DynamicBone_Ver02 dynamicBone;

	public float noReactTime = 0.5f;

	public float reactChangeSpeed = 0.25f;

	private Animator animator;

	public string reactionAnimeLayerName = "Biku";

	private int reactionAnimeLayer;

	public string reactionAnimeNameL;

	public string reactionAnimeNameR;

	public float reactionThreshold = 1f;

	public string directionBaseBoneName;

	private Transform directionBaseBone;

	private float timer;

	public void Setup(Animator animator, DynamicBone_Ver02 dynamicBone)
	{
		this.animator = animator;
		this.dynamicBone = dynamicBone;
		directionBaseBone = ASA_Utility.FindTransform(animator.transform, directionBaseBoneName);
		if (directionBaseBone == null)
		{
			Debug.LogError("みつからない:" + directionBaseBoneName);
		}
		reactionAnimeLayer = animator.GetLayerIndex(reactionAnimeLayerName);
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
		}
	}

	public bool Shake(Vector3 v)
	{
		if (dynamicBone == null || timer > 0f)
		{
			return false;
		}
		int particleCount = dynamicBone.getParticleCount();
		for (int i = 0; i < particleCount; i++)
		{
			DynamicBone_Ver02.Particle particle = dynamicBone.getParticle(i);
			particle.Position += v * Time.deltaTime;
		}
		timer = noReactTime;
		if (v.magnitude >= reactionThreshold)
		{
			if (directionBaseBone.InverseTransformVector(v).x < 0f)
			{
				animator.CrossFadeInFixedTime(reactionAnimeNameL, reactChangeSpeed, reactionAnimeLayer);
			}
			else
			{
				animator.CrossFadeInFixedTime(reactionAnimeNameR, reactChangeSpeed, reactionAnimeLayer);
			}
		}
		return true;
	}
}
