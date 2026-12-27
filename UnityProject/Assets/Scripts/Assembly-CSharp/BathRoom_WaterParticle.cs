using UnityEngine;

internal struct BathRoom_WaterParticle
{
	public Vector3 position;

	public Vector3 BasePosition;

	public float velocity;

	public float force;

	public int stopped;

	public BathRoom_WaterParticle(Vector3 position)
	{
		this.position = position;
		BasePosition = position;
		velocity = 0f;
		force = 0f;
		stopped = 0;
	}
}
