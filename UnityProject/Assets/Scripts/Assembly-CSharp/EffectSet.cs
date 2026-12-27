using RootMotion.FinalIK;
using UnityEngine;
using Utility;

internal class EffectSet
{
	private const float minSpeed = 0.1f;

	private const float minWeight = 0.01f;

	private float posWeight;

	private float rotWeight;

	private float speed;

	private IKEffector effector;

	public EffectSet(IKEffector effector, float posWeight, float rotWeight, float speed)
	{
		this.effector = effector;
		this.posWeight = posWeight;
		this.rotWeight = rotWeight;
		this.speed = speed;
	}

	public bool Calc(float time)
	{
		effector.positionWeight = Tween.Spring(effector.positionWeight, posWeight, speed, time);
		effector.rotationWeight = Tween.Spring(effector.rotationWeight, rotWeight, speed, time);
		if (Mathf.Abs(posWeight - effector.positionWeight) < 0.01f && Mathf.Abs(rotWeight - effector.rotationWeight) < 0.01f)
		{
			return true;
		}
		return false;
	}

	public bool IsZero()
	{
		if (effector.positionWeight <= 0.01f && effector.rotationWeight <= 0.01f)
		{
			return true;
		}
		return false;
	}

	public void ResetTarget()
	{
		effector.target = null;
	}
}
