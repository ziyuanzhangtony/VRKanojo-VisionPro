using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class Lights_ADV : MonoBehaviour
	{
		private CharFemale female;

		[SerializeField]
		private bool enabled_;

		private void Start()
		{
			if (enabled_)
			{
				female = Singleton<Character>.Instance.GetFemale(0);
			}
		}

		private void LateUpdate()
		{
			if (enabled_)
			{
				if (null != female)
				{
					base.transform.LookAt(female.chaBody.objHeadBone.transform.position);
					base.transform.localRotation = new Quaternion(base.transform.localRotation.x, base.transform.localRotation.y, 0f, base.transform.localRotation.w);
				}
				else
				{
					female = Singleton<Character>.Instance.GetFemale(0);
					base.transform.rotation = Quaternion.identity;
				}
			}
		}
	}
}
