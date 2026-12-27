using System;
using UnityEngine;

public class WaterSurfaceMeshGenerator : MonoBehaviour
{
	public Mesh templateMesh;

	public int divisionX = 60;

	public int divisionZ = 120;

	public float sizeX = 60f;

	public float sizeZ = 120f;

	public string saveAsAnAssetInPath = "Assets/Scripts/Izumida/Water/OceanSurface/OceanSurfaceMesh2.asset";

	public bool isGenerat;

	private void Start()
	{
		if (!isGenerat)
		{
			return;
		}
		int num = divisionX + 1;
		int num2 = divisionZ + 1;
		double num3 = 0.0;
		double num4 = 10f / sizeX;
		Vector3[] array = new Vector3[num * num2];
		Vector2[] array2 = new Vector2[num * num2];
		int num5 = 0;
		for (int i = 0; i <= divisionZ; i++)
		{
			num3 = 0.0;
			num4 = Math.Sin((double)i / (double)sizeZ * Math.PI) * 10.0;
			for (int j = 0; j <= divisionX; j++)
			{
				float num6 = (float)j / (float)divisionX;
				float num7 = (float)i / (float)divisionZ;
				if (j < divisionX - 10)
				{
					array[num5].Set((num6 - 0.5f) * sizeX, 0f, (num7 - 0.5f) * sizeZ);
				}
				else
				{
					num3 += num4 / 10.0;
					float new_x = (num6 - 0.5f) * sizeX + (float)num3;
					array[num5].Set(new_x, 0f, (num7 - 0.5f) * sizeZ);
				}
				array2[num5++].Set(num6, num7);
			}
		}
		int[] array3 = new int[6 * divisionX * divisionZ];
		int num8 = 0;
		int num9 = 0;
		int num10 = 1;
		int num11 = num;
		int num12 = num + 1;
		for (int k = 0; k < divisionZ; k++)
		{
			for (int l = 0; l < divisionX; l++)
			{
				array3[num8++] = num9;
				array3[num8++] = num11++;
				array3[num8++] = num12;
				array3[num8++] = num10++;
				array3[num8++] = num12++;
				array3[num8++] = num9++;
			}
			num9++;
			num10++;
			num11++;
			num12++;
		}
		Mesh mesh = UnityEngine.Object.Instantiate(templateMesh);
		mesh = UnityEngine.Object.Instantiate(templateMesh);
		mesh.name = "BathroomWaterSurfaceMesh";
		mesh.vertices = array;
		mesh.uv = array2;
		mesh.triangles = array3;
		MeshFilter component = GetComponent<MeshFilter>();
		component.sharedMesh = mesh;
	}
}
