using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

public class FBIK_Manager : MonoBehaviour
{
	public FullBodyBipedIK fbik;

	private Dictionary<FullBodyBipedChain, ChainSet> chainSets = new Dictionary<FullBodyBipedChain, ChainSet>();

	public void SetChain(FullBodyBipedChain chain, Transform target, Transform poleVector, float posWeight, float rotWeight, float bendWeight, float speed)
	{
		IKConstraintBend bendConstraint = fbik.solver.GetBendConstraint(chain);
		IKEffector endEffector = fbik.solver.GetEndEffector(chain);
		if (target != null)
		{
			endEffector.target = target;
		}
		if (poleVector != null)
		{
			bendConstraint.bendGoal = poleVector;
		}
		if (chainSets.ContainsKey(chain))
		{
			chainSets.Remove(chain);
		}
		chainSets.Add(chain, new ChainSet(endEffector, bendConstraint, posWeight, rotWeight, bendWeight, speed));
	}

	public void SetChain(FullBodyBipedChain chain, Transform target, Transform poleVector, float weight, float speed)
	{
		SetChain(chain, target, poleVector, weight, weight, weight, speed);
	}

	private void LateUpdate()
	{
		List<FullBodyBipedChain> list = new List<FullBodyBipedChain>();
		foreach (KeyValuePair<FullBodyBipedChain, ChainSet> chainSet in chainSets)
		{
			if (chainSet.Value.Calc(Time.deltaTime))
			{
				if (chainSet.Value.IsZero())
				{
					chainSet.Value.ResetTarget();
				}
				list.Add(chainSet.Key);
			}
		}
		foreach (FullBodyBipedChain item in list)
		{
			chainSets.Remove(item);
		}
	}
}
