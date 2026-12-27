using UnityEngine;

namespace ParticlePlayground
{
	public struct PlaybackParticle
	{
		[HideInInspector]
		public Vector3 position;

		[HideInInspector]
		public Vector3 velocity;

		[HideInInspector]
		public float rotation;

		[HideInInspector]
		public float size;

		[HideInInspector]
		public float lifetime;

		[HideInInspector]
		public float startLifetime;

		[HideInInspector]
		public float playgroundLife;

		[HideInInspector]
		public float playgroundStartLifetime;

		[HideInInspector]
		public float playgroundEndLifetime;

		[HideInInspector]
		public float playgroundLifetimeSubtraction;

		[HideInInspector]
		public Color32 color;

		[HideInInspector]
		public Vector3 sourcePosition;

		[HideInInspector]
		public float startingSize;

		public PlaybackParticle(Vector3 position, Vector3 velocity, float rotation, float size, float lifetime, float startLifetime, float playgroundLife, float playgroundStartLifetime, float playgroundEndLifetime, float playgroundLifetimeSubtraction, Color32 color, Vector3 sourcePosition, float startingSize)
		{
			this.position = position;
			this.velocity = velocity;
			this.rotation = rotation;
			this.size = size;
			this.lifetime = lifetime;
			this.startLifetime = startLifetime;
			this.playgroundLife = playgroundLife;
			this.playgroundStartLifetime = playgroundStartLifetime;
			this.playgroundEndLifetime = playgroundEndLifetime;
			this.playgroundLifetimeSubtraction = playgroundLifetimeSubtraction;
			this.color = color;
			this.sourcePosition = sourcePosition;
			this.startingSize = startingSize;
		}

		public ParticleSystem.Particle CloneAsParticle(bool includeVelocity = false)
		{
			ParticleSystem.Particle result = new ParticleSystem.Particle
			{
				position = position,
				rotation = rotation,
				lifetime = lifetime,
				startLifetime = startLifetime,
				startSize = size,
				startColor = color
			};
			if (includeVelocity)
			{
				result.velocity = velocity;
			}
			return result;
		}

		public SerializedParticle CloneAsSerializedParticle()
		{
			return new SerializedParticle(position, velocity, rotation, size, lifetime, startLifetime, playgroundLife, playgroundStartLifetime, playgroundEndLifetime, playgroundLifetimeSubtraction, color, sourcePosition, startingSize);
		}

		public PlaybackParticle Clone()
		{
			return new PlaybackParticle(position, velocity, rotation, size, lifetime, startLifetime, playgroundLife, playgroundStartLifetime, playgroundEndLifetime, playgroundLifetimeSubtraction, color, sourcePosition, startingSize);
		}
	}
}
