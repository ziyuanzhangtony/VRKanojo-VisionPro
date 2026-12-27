using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class HMDColliderControl : MonoBehaviour
	{
		private void OnTriggerEnter(Collider otherCollider)
		{
			if (otherCollider.gameObject.layer == LayerMask.NameToLayer("Chara") && otherCollider.name.Equals("HMDHitCollider"))
			{
				CharMale male = Singleton<Character>.Instance.GetMale(0);
				if ((bool)male)
				{
					male.maleStatusInfo.visibleBodyAlways = 1;
				}
			}
		}

		private void OnTriggerExit(Collider otherCollider)
		{
			if (otherCollider.gameObject.layer == LayerMask.NameToLayer("Chara") && otherCollider.name.Equals("HMDHitCollider"))
			{
				CharMale male = Singleton<Character>.Instance.GetMale(0);
				if ((bool)male)
				{
					male.maleStatusInfo.visibleBodyAlways = 0;
				}
			}
		}
	}
}
