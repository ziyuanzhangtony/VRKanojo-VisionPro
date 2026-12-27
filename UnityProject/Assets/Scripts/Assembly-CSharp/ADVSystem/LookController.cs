using UnityEngine;

namespace ADVSystem
{
	public class LookController : MonoBehaviour
	{
		public Animator animator_;

		public void SetAnimEvent(AnimationClip aclip_)
		{
		}

		public void LookSetNo(int no)
		{
			Singleton<CommandController>.Instance.EyeControl(no);
		}

		public void LookSetSSSS(int no)
		{
		}
	}
}
