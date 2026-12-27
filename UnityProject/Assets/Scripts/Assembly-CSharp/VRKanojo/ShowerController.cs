using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class ShowerController : MonoBehaviour
	{
		[SerializeField]
		[Header("---Shower OBJ--------------")]
		private ParticleSystem Shower_;

		private void Start()
		{
			Shower_.Stop();
			GlobalVRKanojo.handPoseId = 4;
		}

		private void Update()
		{
			if (VK_Input.GetRightHandTrigger())
			{
				if (Shower_.isStopped)
				{
					Shower_.Play();
				}
			}
			else if (Shower_.isPlaying)
			{
				Shower_.Stop();
			}
		}
	}
}
