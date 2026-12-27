using UnityEngine;

namespace ParticlePlayground
{
	public struct TrailParticleInfo
	{
		public int particleId;

		public Vector3 position;

		public Vector3 velocity;

		public TrailParticleInfo(int particleId, Vector3 position, Vector3 velocity)
		{
			this.particleId = particleId;
			this.position = position;
			this.velocity = velocity;
		}
	}
}
