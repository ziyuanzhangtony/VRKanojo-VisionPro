using System;
using System.Runtime.InteropServices;
using Manager;
using UnityEngine;

public class WaterSurfaceRenderer : MonoBehaviour
{
	private const int THREAD_COUNT = 64;

	public ComputeShader computeShader;

	private int divisionX;

	private int divisionZ;

	private float sizeX;

	private float sizeZ;

	private float tension = 0.1f;

	private float friction = 0.003f;

	private float fadeRadius = 1E+10f;

	private float fadeCurve = 4f;

	private float density = 0.5f;

	private int iterationCount = 5;

	private float minDistanceCoef = 1f;

	private ComputeBuffer particlesBuffer;

	private BathRoom_WaterParticle[] particlesData;

	private int computeForceKID;

	private int computePositionKID;

	private int countX
	{
		get
		{
			return divisionX + 1;
		}
	}

	private int countZ
	{
		get
		{
			return divisionZ + 1;
		}
	}

	private float mass
	{
		get
		{
			return density * sizeX * sizeZ / (float)(countX * countZ);
		}
	}

	private void InitParticleData()
	{
		particlesBuffer = new ComputeBuffer(countX * countZ, Marshal.SizeOf(typeof(BathRoom_WaterParticle)));
		particlesData = new BathRoom_WaterParticle[particlesBuffer.count];
		int num = 0;
		for (int i = 0; i <= divisionZ; i++)
		{
			float t = (float)i / (float)divisionZ;
			float z = Mathf.Lerp((0f - sizeZ) * 0.5f, sizeZ * 0.5f, t);
			for (int j = 0; j <= divisionX; j++)
			{
				float t2 = (float)j / (float)divisionX;
				float x = Mathf.Lerp((0f - sizeX) * 0.5f, sizeX * 0.5f, t2);
				particlesData[num++] = new BathRoom_WaterParticle(new Vector3(x, 0f, z));
			}
		}
		particlesBuffer.SetData(particlesData);
	}

	public void AddImpulse(Vector3 center, float strength, float radius)
	{
		particlesBuffer.GetData(particlesData);
		for (int i = 0; i < particlesData.Length; i++)
		{
			float num = particlesData[i].position.x - center.x;
			float num2 = particlesData[i].position.z - center.z;
			float num3 = strength * Mathf.Exp((0f - (num * num + num2 * num2)) / (2f * radius * radius));
			particlesData[i].force += num3;
		}
		particlesBuffer.SetData(particlesData);
	}

	public void BeginForce()
	{
		particlesBuffer.GetData(particlesData);
	}

	public void EndForce()
	{
		particlesBuffer.SetData(particlesData);
	}

	private IndexRect localRectToIndex(float x0, float z0, float x1, float z1, float margin = 0f)
	{
		return new IndexRect(Mathf.Max(0, (int)Mathf.Floor((float)divisionX * Mathf.InverseLerp((0f - sizeX) * 0.5f, sizeX * 0.5f, x0 - margin))), Mathf.Max(0, (int)Mathf.Floor((float)divisionZ * Mathf.InverseLerp((0f - sizeZ) * 0.5f, sizeZ * 0.5f, z0 - margin))), Mathf.Min(divisionX, (int)Mathf.Ceil((float)divisionX * Mathf.InverseLerp((0f - sizeX) * 0.5f, sizeX * 0.5f, x1 + margin))), Mathf.Min(divisionZ, (int)Mathf.Ceil((float)divisionZ * Mathf.InverseLerp((0f - sizeZ) * 0.5f, sizeZ * 0.5f, z1 + margin))));
	}

	public void AddCircleMovement(Vector3 fromLocal, Vector3 toLocal, float strength, float radius, int objectMask)
	{
		Vector2 vector = new Vector2(toLocal.x, toLocal.z);
		Vector2 vector2 = new Vector2(fromLocal.x, fromLocal.z);
		Vector2 vector3 = vector - vector2;
		float num = vector3.magnitude;
		if ((double)num < 1E-06)
		{
			return;
		}
		float num2 = 0f;
		IndexRect indexRect = localRectToIndex(vector.x, vector.y, vector.x, vector.y, radius);
		for (int i = indexRect.i0; i <= indexRect.i1; i++)
		{
			int num3 = indexRect.j0 + i * countX;
			int num4 = indexRect.j0;
			while (num4 <= indexRect.j1)
			{
				Vector3 position = particlesData[num3].position;
				Vector2 vector4 = new Vector2(position.x, position.z);
				float magnitude = (vector4 - vector).magnitude;
				if (magnitude < radius)
				{
					num2 += particlesData[num3].force;
					particlesData[num3].position.Set(position.x, 0f, position.z);
					particlesData[num3].velocity = 0f;
					particlesData[num3].force = 0f;
					particlesData[num3].stopped |= objectMask;
				}
				num4++;
				num3++;
			}
		}
		float num5 = strength;
		float num6 = new Vector2(sizeX / (float)divisionX, sizeZ / (float)divisionZ).magnitude * minDistanceCoef;
		if (num < num6)
		{
			num5 *= num / num6;
			num = num6;
			vector3 = vector3.normalized * num;
			vector2 = vector - vector3;
		}
		Vector2 rhs = vector3.normalized / num;
		Vector2 rhs2 = new Vector2(0f - vector3.y, vector3.x).normalized / radius;
		num2 /= num5;
		float num7 = (float)Math.PI * radius + num;
		float f = num7 * num7 + (float)Math.PI * 2f * (2f * radius * num + num2);
		f = (Mathf.Sqrt(f) - num7) / (float)Math.PI;
		float num8 = strength;
		if (f < num6)
		{
			num8 *= f / num6;
			f = num6;
		}
		float num9 = radius + f;
		Vector2 rhs3 = rhs2.normalized / num9;
		float z = Mathf.Min(vector2.y, vector.y);
		float z2 = Mathf.Max(vector2.y, vector.y);
		float x = Mathf.Min(vector2.x, vector.x);
		float x2 = Mathf.Max(vector2.x, vector.x);
		IndexRect indexRect2 = localRectToIndex(x, z, x2, z2, num9);
		for (int j = indexRect2.i0; j <= indexRect2.i1; j++)
		{
			int num10 = indexRect2.j0 + j * countX;
			int num11 = indexRect2.j0;
			while (num11 <= indexRect2.j1)
			{
				Vector3 position2 = particlesData[num10].position;
				Vector2 vector5 = new Vector2(position2.x, position2.z);
				Vector2 lhs = vector5 - vector2;
				Vector2 vector6 = vector5 - vector;
				float magnitude2 = lhs.magnitude;
				float magnitude3 = vector6.magnitude;
				if (!(magnitude3 < radius) && (particlesData[num10].stopped &= ~objectMask) == 0)
				{
					float num12 = Vector2.Dot(lhs, rhs);
					float num13 = Mathf.Abs(Vector2.Dot(lhs, rhs2));
					bool flag = 0f < num12 && num12 < 1f;
					if (magnitude2 < radius || (flag && num13 < 1f))
					{
						particlesData[num10].force -= num5;
					}
					else
					{
						float num14 = Mathf.Abs(Vector2.Dot(lhs, rhs3));
						if (magnitude3 < radius + f || (flag && num14 < num12))
						{
							particlesData[num10].force += num8;
						}
					}
				}
				num11++;
				num10++;
			}
		}
	}

	private void OnDisable()
	{
		particlesBuffer.Release();
	}

	private void Start()
	{
		WaterSurfaceMeshGenerator componentInChildren = GetComponentInChildren<WaterSurfaceMeshGenerator>();
		divisionX = componentInChildren.divisionX;
		divisionZ = componentInChildren.divisionZ;
		sizeX = componentInChildren.sizeX;
		sizeZ = componentInChildren.sizeZ;
		InitParticleData();
		computeForceKID = computeShader.FindKernel("ComputeForce");
		computePositionKID = computeShader.FindKernel("ComputePosition");
	}

	private void FixedUpdate()
	{
		if (2 <= Manager.Config.ImageEffectData.Quality_)
		{
			computeShader.SetBuffer(computeForceKID, "Particles", particlesBuffer);
			computeShader.SetBuffer(computePositionKID, "Particles", particlesBuffer);
			computeShader.SetFloats("Tension", tension, tension);
			computeShader.SetFloat("Friction", friction);
			computeShader.SetFloat("FadeRadius", fadeRadius);
			computeShader.SetFloat("FadeCurve", fadeCurve);
			computeShader.SetFloat("Mass", mass);
			computeShader.SetInts("Division", divisionX, divisionZ);
			computeShader.SetInt("XCount", countX);
			computeShader.SetInt("ZCount", countZ);
			computeShader.SetFloats("Pitch", sizeX / (float)divisionX, sizeZ / (float)divisionZ);
			computeShader.SetFloat("DeltaTime", Time.deltaTime);
			computeShader.SetInt("Frame", Time.frameCount & 1);
			int threadGroupsX = particlesBuffer.count / 64 + 1;
			for (int i = 0; i < iterationCount; i++)
			{
				computeShader.Dispatch(computeForceKID, threadGroupsX, 1, 1);
				computeShader.Dispatch(computePositionKID, threadGroupsX, 1, 1);
			}
		}
	}

	private void OnRenderObject()
	{
		if (2 <= Manager.Config.ImageEffectData.Quality_)
		{
			MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
			MeshRenderer[] array = componentsInChildren;
			foreach (MeshRenderer meshRenderer in array)
			{
				Material material = meshRenderer.materials[0];
				material.SetBuffer("Particles", particlesBuffer);
				material.SetInt("XDivision", divisionX);
				material.SetInt("ZDivision", divisionZ);
				material.SetInt("XCount", countX);
				material.SetInt("ZCount", countZ);
				material.SetFloat("XSize", sizeX);
				material.SetFloat("ZSize", sizeZ);
				material.SetPass(0);
			}
		}
	}
}
