using Manager;
using UnityEngine;

public class EyeLookController : MonoBehaviour
{
	public float handLookDistance_ = 0.25f;

	public EyeLookCalc eyeLookScript;

	public int ptnNo;

	public Transform target;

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
		if (null != eyeLookScript && Singleton<Scene>.IsInstance())
		{
			float num = Vector3.Distance(base.transform.position, Singleton<Scene>.Instance.VRKanojoCommandControl_.Hand_Index1_L.position);
			float num2 = Vector3.Distance(base.transform.position, Singleton<Scene>.Instance.VRKanojoCommandControl_.Hand_Index1_R.position);
			if (num2 < handLookDistance_ && Singleton<Scene>.Instance.VRKanojoCommandControl_.Hand_Index1_R.parent.gameObject.activeInHierarchy)
			{
				eyeLookScript.EyeUpdateCalc(Singleton<Scene>.Instance.VRKanojoCommandControl_.Hand_Index1_R.position, 1);
				return;
			}
			if (num < handLookDistance_ && Singleton<Scene>.Instance.VRKanojoCommandControl_.Hand_Index1_L.parent.gameObject.activeInHierarchy)
			{
				eyeLookScript.EyeUpdateCalc(Singleton<Scene>.Instance.VRKanojoCommandControl_.Hand_Index1_L.position, 1);
			}
		}
		if (target != null && null != eyeLookScript)
		{
			eyeLookScript.EyeUpdateCalc(target.position, ptnNo);
		}
	}
}
