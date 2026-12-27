using UnityEngine;

public class BreakJoint : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnJointBreak(float _t)
	{
		GlobalMethod.DebugLog("break [" + _t + "]");
	}
}
