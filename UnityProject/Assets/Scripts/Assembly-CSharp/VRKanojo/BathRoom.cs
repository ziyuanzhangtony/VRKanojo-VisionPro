using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class BathRoom : VK_SceneBase
	{
		[SerializeField]
		[Header("---Init Position--------------")]
		private Transform cameraInitPos;

		private new void Start()
		{
			base.Start();
			Singleton<Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
			Singleton<Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation);
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_bathroom", 0.5f, Singleton<InteractiveCommandController>.Instance.seTransTargets_[0]);
			}
			FadeIn(false);
		}
	}
}
