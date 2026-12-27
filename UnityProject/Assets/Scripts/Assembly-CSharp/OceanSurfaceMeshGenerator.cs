using UnityEngine;

public class OceanSurfaceMeshGenerator : MonoBehaviour
{
	public Mesh templateMesh;

	public int divisionX = 150;

	public int divisionZ = 100;

	public float sizeX = 150f;

	public float sizeZ = 100f;

	public string saveAsAnAssetInPath = "Assets/Scripts/Izumida/Water/OceanSurface/WaterSurfaceMesh2.asset";

	private void Start()
	{
		int num = divisionX + 1;
		int num2 = divisionZ + 1;
		Vector3[] array = new Vector3[num * num2];
		Vector2[] array2 = new Vector2[num * num2];
		int num3 = 0;
		for (int i = 0; i <= divisionZ; i++)
		{
			for (int j = 0; j <= divisionX; j++)
			{
				float num4 = (float)j / (float)divisionX;
				float num5 = (float)i / (float)divisionZ;
				array[num3].Set((num4 - 0.5f) * sizeX, 0f, (num5 - 0.5f) * sizeZ);
				array2[num3++].Set(num4, num5);
			}
		}
		int[] array3 = new int[6 * divisionX * divisionZ];
		int num6 = 0;
		int num7 = 0;
		int num8 = 1;
		int num9 = num;
		int num10 = num + 1;
		for (int k = 0; k < divisionZ; k++)
		{
			for (int l = 0; l < divisionX; l++)
			{
				array3[num6++] = num7;
				array3[num6++] = num9++;
				array3[num6++] = num10;
				array3[num6++] = num8++;
				array3[num6++] = num10++;
				array3[num6++] = num7++;
			}
			num7++;
			num8++;
			num9++;
			num10++;
		}
		Mesh mesh = Object.Instantiate(templateMesh);
		mesh = Object.Instantiate(templateMesh);
		mesh.name = "BathroomWaterSurfaceMesh";
		mesh.vertices = array;
		mesh.uv = array2;
		mesh.triangles = array3;
		MeshFilter component = GetComponent<MeshFilter>();
		component.sharedMesh = mesh;
	}
}
