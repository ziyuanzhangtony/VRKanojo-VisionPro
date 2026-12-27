using UnityEngine;

namespace Utility
{
	public static class Audio
	{
		public static void PlayEndDestroy(this AudioSource self, float delayTime)
		{
			Object.Destroy(self.gameObject, delayTime + self.clip.length);
		}
	}
}
