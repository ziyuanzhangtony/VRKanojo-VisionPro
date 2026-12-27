using RootMotion.FinalIK;
using UnityEngine;
using Utility;

internal class ChainSet
{
	private const float minSpeed = 0.1f;

	private const float minWeight = 0.01f;

	private float posWeight;

	private float rotWeight;

	private float bendWeight;

	private float speed;

	private IKConstraintBend bend;

	private IKEffector effector;

	public ChainSet(IKEffector effector, IKConstraintBend bend, float posWeight, float rotWeight, float bendWeight, float speed)
	{
		this.bend = bend;
		this.effector = effector;
		this.posWeight = posWeight;
		this.rotWeight = rotWeight;
		this.bendWeight = bendWeight;
		this.speed = speed;
	}

	public bool Calc(float time)
	{
		effector.positionWeight = Tween.Spring(effector.positionWeight, posWeight, speed, time);
		effector.rotationWeight = Tween.Spring(effector.rotationWeight, rotWeight, speed, time);
		bend.weight = Tween.Spring(bend.weight, bendWeight, speed, time);
		if (Mathf.Abs(posWeight - effector.positionWeight) < 0.01f && Mathf.Abs(rotWeight - effector.rotationWeight) < 0.01f && Mathf.Abs(bendWeight - bend.weight) < 0.01f)
		{
			return true;
		}
		return false;
	}

	public bool IsZero()
	{
		if (effector.positionWeight <= 0.01f && effector.rotationWeight <= 0.01f && bend.weight <= 0.01f)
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
