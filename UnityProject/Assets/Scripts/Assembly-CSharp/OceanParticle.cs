using UnityEngine;

internal struct OceanParticle
{
	public Vector3 position;

	public float velocity;

	public float force;

	public int stopped;

	public OceanParticle(Vector3 position)
	{
		this.position = position;
		velocity = 0f;
		force = 0f;
		stopped = 0;
	}
}
