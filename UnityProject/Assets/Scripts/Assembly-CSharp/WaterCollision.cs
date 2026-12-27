using System.Collections;
using Manager;
using UnityEngine;

public class WaterCollision : Singleton<WaterCollision>
{
	public WaterSurfaceRenderer waterSurfaceRenderer;

	public Transform WaterSuracePos;

	private void Start()
	{
	}

	public void HitWaterEnter(CollisionWater_HandDammy obj, Collider col)
	{
		if (!(col.name != base.name))
		{
			StartCoroutine("ActiveTuchWater", obj);
		}
	}

	private IEnumerator ActiveTuchWater(CollisionWater_HandDammy obj)
	{
		float dis = Vector3.Distance(obj.lastHandPosition, obj.transform.position);
		if (!(dis < 0.01f))
		{
			vWaveGenerate(obj);
		}
		yield break;
	}

	public void HitWaterStay(CollisionWater_HandDammy obj, Collider col)
	{
		if (!(col.name != base.name))
		{
			vMoveWater(obj);
		}
	}

	private void vMoveWater(CollisionWater_HandDammy obj)
	{
		if (obj.transform.position.y < WaterSuracePos.position.y - 0.1f || WaterSuracePos.position.y + 0.1f < obj.transform.position.y)
		{
			obj.lastHandPosition = obj.transform.localPosition;
		}
		else
		{
			vWaveGenerate(obj);
		}
	}

	private void vWaveGenerate(CollisionWater_HandDammy obj)
	{
		if (Manager.Config.ImageEffectData.Quality_ < 3)
		{
			obj.lastHandPosition = obj.transform.localPosition;
			return;
		}
		Vector3 position = obj.transform.position;
		Vector3 vector = obj.transform.position - obj.lastHandPosition;
		Vector3 toLocal = obj.transform.position + vector;
		CapsuleCollider component = obj.GetComponent<CapsuleCollider>();
		float x = obj.transform.TransformVector(Vector3.right * component.radius).x;
		if (0.02f < vector.x || 0.02f < vector.z || vector.x < -0.02f || vector.z < -0.02f)
		{
			position -= waterSurfaceRenderer.transform.position;
			toLocal -= waterSurfaceRenderer.transform.position;
			position.x *= 1f / waterSurfaceRenderer.transform.localScale.x;
			position.z *= 1f / waterSurfaceRenderer.transform.localScale.z;
			toLocal.x *= 1f / waterSurfaceRenderer.transform.localScale.x;
			toLocal.z *= 1f / waterSurfaceRenderer.transform.localScale.z;
			x = 0.1f;
			waterSurfaceRenderer.BeginForce();
			waterSurfaceRenderer.AddCircleMovement(position, toLocal, 1f, x, 1 << obj.iColMaskID);
			waterSurfaceRenderer.EndForce();
		}
		obj.lastHandPosition = obj.transform.localPosition;
	}
}
