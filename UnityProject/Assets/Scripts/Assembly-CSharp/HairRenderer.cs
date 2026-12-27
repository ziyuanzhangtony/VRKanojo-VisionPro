using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class HairRenderer : MonoBehaviour
{
	public enum DebugMode
	{
		DBG_NONE = 0,
		DBG_OCCLUSION = 1,
		DBG_GRAYMASK = 2,
		DBG_MASKEDALBEDO = 3,
		DBG_SPECULAR = 4,
		DBG_LIGHTING = 5,
		DBG_FLOW = 6
	}

	public enum Mode
	{
		Original = 0,
		StaticHeightBased = 1,
		DynamicRadialDistance = 2
	}

	private class MeshSorter
	{
		private class Triangle
		{
			public int i0;

			public int i1;

			public int i2;

			public Triangle(int i0, int i1, int i2)
			{
				this.i0 = i0;
				this.i1 = i1;
				this.i2 = i2;
			}
		}

		private class Patch
		{
			public MeshSorter owner;

			public HashSet<int> indices;

			public HashSet<Triangle> triangles;

			public Patch(MeshSorter owner, Triangle t)
			{
				this.owner = owner;
				indices = new HashSet<int>();
				triangles = new HashSet<Triangle>();
				if (t != null)
				{
					AddTriangle(t);
				}
			}

			public bool AddTriangle(Triangle t)
			{
				if (triangles.Contains(t))
				{
					return false;
				}
				triangles.Add(t);
				indices.Add(t.i0);
				indices.Add(t.i1);
				indices.Add(t.i2);
				return true;
			}

			public bool Merge(Patch p)
			{
				int num = 0;
				foreach (int index in p.indices)
				{
					if (indices.Contains(index))
					{
						if (++num >= 1)
						{
							break;
						}
						continue;
					}
					Vector3 vector = owner.vertices[index];
					foreach (int index2 in indices)
					{
						Vector3 vector2 = owner.vertices[index2];
						if (Vector3.SqrMagnitude(vector - vector2) <= 1.0000001E-06f && ++num >= 1)
						{
							goto end_IL_00d3;
						}
					}
					continue;
					end_IL_00d3:
					break;
				}
				if (num >= 1)
				{
					foreach (Triangle triangle in p.triangles)
					{
						AddTriangle(triangle);
					}
					return true;
				}
				return false;
			}
		}

		private struct SortablePatch
		{
			public Vector3 centroid;

			public float layer;

			public int[] indices;

			public SortablePatch(int[] i, Vector3 c, float l)
			{
				indices = i;
				centroid = c;
				layer = l;
			}
		}

		private Vector3[] vertices;

		private Vector2[] uvs;

		private Color[] colors;

		private SortablePatch[] sortablePatches;

		private uint[] sortingList;

		public Color[] staticPatchColors;

		public int[] staticPatchIndices;

		public MeshSorter(Vector3[] vertices, Vector2[] uvs, Color[] colors, int[] indices, Transform space, Transform[] spheres)
		{
			this.vertices = vertices;
			this.uvs = uvs;
			this.colors = colors;
			List<Patch> list = new List<Patch>
			{
				new Patch(this, new Triangle(indices[0], indices[1], indices[2]))
			};
			Patch patch = list[0];
			int i = 3;
			for (int num = indices.Length; i < num; i += 3)
			{
				Patch patch2 = new Patch(this, new Triangle(indices[i], indices[i + 1], indices[i + 2]));
				if (!patch.Merge(patch2))
				{
					list.Add(patch2);
					patch = patch2;
				}
			}
			staticPatchColors = new Color[vertices.Length];
			List<int> list2 = new List<int>();
			int num2 = 0;
			foreach (Patch item in list)
			{
				foreach (Triangle triangle in item.triangles)
				{
					list2.Add(triangle.i0);
					list2.Add(triangle.i1);
					list2.Add(triangle.i2);
				}
				num2++;
			}
			staticPatchIndices = list2.ToArray();
			sortingList = new uint[list.Count];
			sortablePatches = new SortablePatch[list.Count];
			int j = 0;
			for (int count = list.Count; j < count; j++)
			{
				Patch patch3 = list[j];
				Vector3 zero = Vector3.zero;
				float num3 = float.MaxValue;
				foreach (int index in patch3.indices)
				{
					Vector3 vector = vertices[index];
					zero += vector;
					num3 = Mathf.Min(num3, space.TransformPoint(vector).y - space.position.y);
				}
				zero /= (float)patch3.indices.Count;
				int[] array = new int[patch3.triangles.Count * 3];
				int num4 = 0;
				foreach (Triangle triangle2 in patch3.triangles)
				{
					array[num4++] = triangle2.i0;
					array[num4++] = triangle2.i1;
					array[num4++] = triangle2.i2;
				}
				sortablePatches[j] = new SortablePatch(array, zero, num3);
			}
		}

		private void SetDebugColor(int patchCount, int patchIdx, int offset, int[] indices)
		{
			float num = Mathf.Ceil((float)patchCount / 3f);
			float num2 = 2f * num;
			float num3 = patchIdx;
			Color color = default(Color);
			if (num3 <= num)
			{
				color.r = Mathf.Clamp01(num3 / num);
			}
			else if (num3 - num <= num)
			{
				color.g = Mathf.Clamp01((num3 - num) / num);
			}
			else
			{
				color.b = Mathf.Clamp01((num3 - num2) / num);
			}
			if (indices != null)
			{
				int i = 0;
				for (int num4 = indices.Length; i < num4; i++)
				{
					staticPatchColors[indices[i]] = color;
				}
			}
			else
			{
				staticPatchColors[offset] = color;
			}
		}

		public void BuildNormalizedPatches()
		{
			int i = 0;
			for (int num = sortablePatches.Length; i < num; i++)
			{
				SortablePatch sortablePatch = sortablePatches[i];
				int[] indices = sortablePatch.indices;
				float num2 = 1f;
				float num3 = 0f;
				int j = 0;
				for (int num4 = indices.Length; j < num4; j++)
				{
					Vector2 vector = uvs[indices[j]];
					num2 = Mathf.Min(num2, vector.y);
					num3 = Mathf.Max(num3, vector.y);
				}
				float num5 = 1f / (num3 - num2);
				float num6 = num2;
				int k = 0;
				for (int num7 = indices.Length; k < num7; k++)
				{
					int num8 = indices[k];
					float num9 = Mathf.Clamp01((uvs[num8].y - num6) * num5);
					float num10 = num9 * num9;
					float num11 = num10 * num9;
					float a = ((colors.Length <= 0) ? 1f : colors[num8].a);
					staticPatchColors[num8] = new Color(1f - num9, 1f - num10, 1f - num11, a);
				}
			}
		}

		public void SortIndices(Vector3 eye, int[] indices, float distScale)
		{
			int i = 0;
			for (int num = sortingList.Length; i < num; i++)
			{
				SortablePatch sortablePatch = sortablePatches[i];
				float num2 = sortablePatch.layer + Vector3.SqrMagnitude(eye - sortablePatch.centroid) * distScale;
				int num3 = Mathf.RoundToInt(Mathf.Clamp(num2 * 100f, 0f, 1048575f));
				sortingList[i] = (uint)(((num3 & 0xFFFFF) << 20) | (i & 0xFFF));
			}
			Array.Sort(sortingList);
			int j = 0;
			int num4 = sortingList.Length;
			int num5 = 0;
			for (; j < num4; j++)
			{
				uint num6 = sortingList[j] & 0xFFF;
				int[] indices2 = sortablePatches[num6].indices;
				Array.Copy(indices2, 0, indices, num5, indices2.Length);
				num5 += indices2.Length;
			}
		}
	}

	public Renderer sourceRenderer;

	public Mode mode = Mode.StaticHeightBased;

	public bool useOpaquePass = true;

	public float opaqueAlphaRef = 0.8f;

	public bool frontWriteDepth;

	public float frontBackAlphaRef = 0.01f;

	public DebugMode debugMode;

	[HideInInspector]
	public Transform[] headSpheres;

	[HideInInspector]
	public Transform headShell;

	[HideInInspector]
	public float sortDistanceScale = 1f;

	private Mesh m_sourceMesh;

	private Mesh m_sortedMesh;

	private int[] m_sortedIndices;

	private MeshFilter m_meshFilter;

	private MeshSorter m_meshSorter;

	private Material m_materialOpaque;

	private Material m_materialBack;

	private Material m_materialFront;

	private void Awake()
	{
		debugMode = DebugMode.DBG_NONE;
		base.gameObject.layer = sourceRenderer.gameObject.layer;
		if (sourceRenderer is MeshRenderer)
		{
			m_sourceMesh = ((MeshRenderer)sourceRenderer).GetComponent<MeshFilter>().sharedMesh;
		}
		else if (sourceRenderer is SkinnedMeshRenderer)
		{
			m_sourceMesh = ((SkinnedMeshRenderer)sourceRenderer).sharedMesh;
		}
		else
		{
			Debug.LogError("Invalid source renderer type");
		}
		CreateMeshData();
		CreateMaterials();
		UpdateMaterials();
		UpdateKeywords();
		SelectMesh();
	}

	private void CreateMeshData()
	{
		Vector3[] vertices = m_sourceMesh.vertices;
		Vector2[] uv = m_sourceMesh.uv;
		Color[] colors = m_sourceMesh.colors;
		int[] triangles = m_sourceMesh.triangles;
		m_sortedIndices = new int[triangles.Length];
		m_meshSorter = new MeshSorter(vertices, uv, colors, triangles, sourceRenderer.transform, headSpheres);
		m_meshSorter.BuildNormalizedPatches();
		m_meshSorter.SortIndices(Vector3.zero, m_sortedIndices, 0f);
		m_sortedMesh = new Mesh();
		m_sortedMesh.vertices = vertices;
		m_sortedMesh.uv = uv;
		m_sortedMesh.normals = m_sourceMesh.normals;
		m_sortedMesh.tangents = m_sourceMesh.tangents;
		m_sortedMesh.colors = m_meshSorter.staticPatchColors;
		m_sortedMesh.triangles = m_sortedIndices;
		m_sortedMesh.bindposes = m_sourceMesh.bindposes;
		m_sortedMesh.boneWeights = m_sourceMesh.boneWeights;
		m_sourceMesh.RecalculateBounds();
	}

	private void CreateMaterials()
	{
		Material sharedMaterial = sourceRenderer.sharedMaterial;
		m_materialOpaque = new Material(sharedMaterial);
		m_materialOpaque.name = "HairOpaque";
		m_materialOpaque.renderQueue = 2450;
		m_materialOpaque.shaderKeywords = sharedMaterial.shaderKeywords;
		m_materialOpaque.DisableKeyword("_ALPHABLEND_ON");
		m_materialOpaque.EnableKeyword("_ALPHATEST_ON");
		m_materialOpaque.SetInt("_SrcBlend", 1);
		m_materialOpaque.SetInt("_DstBlend", 0);
		m_materialOpaque.SetInt("_ZWrite", 1);
		m_materialOpaque.SetInt("_ZTest", 4);
		m_materialOpaque.SetInt("_Cull", 0);
		m_materialBack = new Material(sharedMaterial);
		m_materialBack.name = "HairBack";
		m_materialBack.renderQueue = 2501;
		m_materialBack.shaderKeywords = sharedMaterial.shaderKeywords;
		m_materialBack.EnableKeyword("_ALPHABLEND_ON");
		m_materialBack.SetInt("_SrcBlend", 5);
		m_materialBack.SetInt("_DstBlend", 10);
		m_materialBack.SetInt("_ZTest", 2);
		m_materialBack.SetInt("_Cull", 1);
		m_materialFront = new Material(sharedMaterial);
		m_materialFront.name = "HairFront";
		m_materialFront.renderQueue = 2502;
		m_materialFront.shaderKeywords = sharedMaterial.shaderKeywords;
		m_materialFront.EnableKeyword("_ALPHABLEND_ON");
		m_materialFront.SetInt("_SrcBlend", 5);
		m_materialFront.SetInt("_DstBlend", 10);
		m_materialFront.SetInt("_ZTest", 2);
		m_materialFront.SetInt("_Cull", 2);
	}

	private void UpdateMaterials()
	{
		m_materialOpaque.SetFloat("_Cutoff", opaqueAlphaRef);
		m_materialFront.SetInt("_ZWrite", frontWriteDepth ? 1 : 0);
		m_materialBack.SetInt("_ZWrite", 0);
		m_materialFront.SetFloat("_Cutoff", frontBackAlphaRef);
		m_materialBack.SetFloat("_Cutoff", frontBackAlphaRef);
		if (frontBackAlphaRef > 0f)
		{
			m_materialFront.EnableKeyword("_ALPHATEST_ON");
			m_materialBack.EnableKeyword("_ALPHATEST_ON");
		}
		else
		{
			m_materialFront.DisableKeyword("_ALPHATEST_ON");
			m_materialBack.DisableKeyword("_ALPHATEST_ON");
		}
	}

	private void UpdateKeywords()
	{
		Material[] array = new Material[3] { m_materialOpaque, m_materialBack, m_materialFront };
		foreach (Material material in array)
		{
			string[] names = Enum.GetNames(typeof(DebugMode));
			foreach (string keyword in names)
			{
				material.DisableKeyword(keyword);
			}
			material.EnableKeyword(debugMode.ToString());
		}
	}

	private Material AddChild(Material m)
	{
		GameObject gameObject = new GameObject(m.name);
		gameObject.layer = base.gameObject.layer;
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		Material material = m;
		if (sourceRenderer is MeshRenderer)
		{
			gameObject.AddComponent<MeshFilter>().sharedMesh = m_sortedMesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.material = m;
			material = meshRenderer.material;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = true;
		}
		else
		{
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.rootBone = (sourceRenderer as SkinnedMeshRenderer).rootBone;
			skinnedMeshRenderer.bones = (sourceRenderer as SkinnedMeshRenderer).bones;
			skinnedMeshRenderer.material = m;
			material = skinnedMeshRenderer.material;
			skinnedMeshRenderer.sharedMesh = m_sortedMesh;
		}
		return material;
	}

	private void SelectMesh()
	{
		foreach (object item in base.transform)
		{
			UnityEngine.Object.Destroy((item as Transform).gameObject);
		}
		sourceRenderer.enabled = false;
		if (useOpaquePass)
		{
			m_materialOpaque = AddChild(m_materialOpaque);
		}
		m_materialBack = AddChild(m_materialBack);
		m_materialFront = AddChild(m_materialFront);
	}

	private void OnValidate()
	{
		if (mode == Mode.DynamicRadialDistance)
		{
			Debug.LogWarning("DynamicRadialDistance is not really supported. Falling back to StaticHeightBased. (change code if you really want to try this)");
			mode = Mode.StaticHeightBased;
		}
		if ((bool)m_sourceMesh)
		{
			sortDistanceScale = Mathf.Clamp01(sortDistanceScale);
			opaqueAlphaRef = Mathf.Clamp(opaqueAlphaRef, 0f, 1.001f);
			frontBackAlphaRef = Mathf.Clamp(frontBackAlphaRef, 0f, 1.001f);
			UpdateMaterials();
			UpdateKeywords();
			SelectMesh();
		}
	}

	private void LateUpdate()
	{
		if (!(Camera.current == null) && mode == Mode.DynamicRadialDistance)
		{
			Vector3 position = Camera.current.transform.position;
			Vector3 direction = headShell.transform.position - position;
			Ray ray = new Ray(position, direction);
			RaycastHit hitInfo;
			if (headShell.GetComponent<SphereCollider>().Raycast(ray, out hitInfo, direction.magnitude))
			{
				m_meshSorter.SortIndices(base.transform.InverseTransformPoint(hitInfo.point), m_sortedIndices, sortDistanceScale);
				m_sortedMesh.triangles = m_sortedIndices;
				m_sortedMesh.colors = m_meshSorter.staticPatchColors;
			}
			else
			{
				Debug.LogWarning("Failed to find head ray.. inside shell?");
			}
		}
	}
}
