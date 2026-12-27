using UnityEngine;

public class ProjectedMesh : MonoBehaviour
{
	private GameObject m_projectedOject;

	private void Start()
	{
		CreateProjectedObject();
		GetComponent<MeshRenderer>().enabled = false;
	}

	private void Update()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		Matrix4x4 localToWorldMatrix = component.transform.localToWorldMatrix;
		Mesh mesh = component.mesh;
		Vector3[] vertices = mesh.vertices;
		Vector3[] array = new Vector3[vertices.Length];
		int num = 0;
		Vector3[] array2 = vertices;
		foreach (Vector3 v in array2)
		{
			Vector3 vector = localToWorldMatrix.MultiplyPoint(v);
			vector.y = 1000f;
			RaycastHit hitInfo;
			if (Physics.Raycast(vector, Vector3.down, out hitInfo))
			{
				if (hitInfo.transform.name.Equals("Sphere"))
				{
					Vector3 vector2 = vector;
					vector2.y = hitInfo.point.y;
					array[num] = vector2;
				}
				else
				{
					vector.y = 0f;
					array[num] = vector;
				}
			}
			else
			{
				vector.y = 0f;
				array[num] = vector;
			}
			num++;
		}
		Mesh mesh2 = m_projectedOject.GetComponent<MeshFilter>().mesh;
		mesh2.vertices = array;
	}

	private void CreateProjectedObject()
	{
		m_projectedOject = new GameObject("ProjectedObject");
		m_projectedOject.AddComponent<MeshRenderer>();
		MeshFilter meshFilter = m_projectedOject.AddComponent<MeshFilter>();
		MeshFilter component = GetComponent<MeshFilter>();
		Mesh mesh = component.mesh;
		meshFilter.mesh = mesh;
	}
}
