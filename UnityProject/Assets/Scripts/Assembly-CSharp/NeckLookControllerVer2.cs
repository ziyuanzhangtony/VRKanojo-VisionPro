using Manager;
using UnityEngine;

[RequireComponent(typeof(NeckLookCalcVer2))]
public class NeckLookControllerVer2 : MonoBehaviour
{
	public NeckLookCalcVer2 neckLookScript;

	public int ptnNo;

	public Transform target;

	public float rate = 1f;

	private void Start()
	{
		if (null == target)
		{
			target = VR_Manager.CenterEye;
			if (null == target && (bool)Camera.main)
			{
				target = Camera.main.transform;
			}
		}
	}

	private void LateUpdate()
	{
		if (neckLookScript == null)
		{
			return;
		}
		neckLookScript.UpdateCall(ptnNo);
		if (target != null)
		{
			if (null != neckLookScript)
			{
				Vector3 position = target.position;
				neckLookScript.NeckUpdateCalc(position, ptnNo);
			}
		}
		else
		{
			neckLookScript.NeckUpdateCalc(Vector3.zero, ptnNo, true);
		}
	}
}
