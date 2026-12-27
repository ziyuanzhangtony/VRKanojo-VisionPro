using RootMotion.FinalIK;
using UnityEngine;

namespace VRKanojo
{
	public class VRIKControl : MonoBehaviour
	{
		public enum IKROTSCALE
		{
			cf_J_ArmElbo_dam_01_L = 0,
			cf_J_ArmElbo_dam_01_R = 1,
			cf_J_LegUp01_L = 2,
			cf_J_LegUp01_R = 3,
			cf_J_LegKnee_back_L = 4,
			cf_J_LegKnee_back_R = 5
		}

		[SerializeField]
		private FullBodyBipedIK FullBodyBipedIK_;

		[SerializeField]
		private Animator animator_;

		public Animator Anim
		{
			get
			{
				return animator_;
			}
		}

		public void SetFullBodyBipedIK(bool flag)
		{
			if ((bool)FullBodyBipedIK_)
			{
				FullBodyBipedIK_.enabled = flag;
			}
		}

		public void SetVRIK(bool flag)
		{
			if ((bool)FullBodyBipedIK_)
			{
				FullBodyBipedIK_.enabled = flag;
			}
		}
	}
}
