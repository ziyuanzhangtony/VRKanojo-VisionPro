using System;
using UnityEngine;

public class OVRRenderTrackerFrustum : MonoBehaviour
{
	public bool wireframe = true;

	public Material lineMaterial;

	public Material solidMaterial;

	public Color color = Color.yellow;

	public Color errorColor = Color.red;

	public bool drawCamera = true;

	public float cameraDisplaySize = 0.05f;

	private void DrawFrustumWire(float sx, float sy, float nearZ, float farZ, Material mat, Color color)
	{
		mat.SetColor("_Color", color);
		mat.SetPass(0);
		GL.Begin(1);
		GL.Vertex3(nearZ * sx, nearZ * sy, nearZ);
		GL.Vertex3(farZ * sx, farZ * sy, farZ);
		GL.Vertex3((0f - nearZ) * sx, nearZ * sy, nearZ);
		GL.Vertex3((0f - farZ) * sx, farZ * sy, farZ);
		GL.Vertex3((0f - nearZ) * sx, (0f - nearZ) * sy, nearZ);
		GL.Vertex3((0f - farZ) * sx, (0f - farZ) * sy, farZ);
		GL.Vertex3(nearZ * sx, (0f - nearZ) * sy, nearZ);
		GL.Vertex3(farZ * sx, (0f - farZ) * sy, farZ);
		GL.Vertex3((0f - farZ) * sx, (0f - farZ) * sy, farZ);
		GL.Vertex3(farZ * sx, (0f - farZ) * sy, farZ);
		GL.Vertex3((0f - farZ) * sx, farZ * sy, farZ);
		GL.Vertex3(farZ * sx, farZ * sy, farZ);
		GL.Vertex3(farZ * sx, (0f - farZ) * sy, farZ);
		GL.Vertex3(farZ * sx, farZ * sy, farZ);
		GL.Vertex3((0f - farZ) * sx, (0f - farZ) * sy, farZ);
		GL.Vertex3((0f - farZ) * sx, farZ * sy, farZ);
		GL.Vertex3((0f - nearZ) * sx, (0f - nearZ) * sy, nearZ);
		GL.Vertex3(nearZ * sx, (0f - nearZ) * sy, nearZ);
		GL.Vertex3((0f - nearZ) * sx, nearZ * sy, nearZ);
		GL.Vertex3(nearZ * sx, nearZ * sy, nearZ);
		GL.Vertex3(nearZ * sx, (0f - nearZ) * sy, nearZ);
		GL.Vertex3(nearZ * sx, nearZ * sy, nearZ);
		GL.Vertex3((0f - nearZ) * sx, (0f - nearZ) * sy, nearZ);
		GL.Vertex3((0f - nearZ) * sx, nearZ * sy, nearZ);
		GL.End();
	}

	private void DrawFrustumSolid(float sx, float sy, float nearZ, float farZ, Material mat, Color color)
	{
		Vector3[] array = new Vector3[8]
		{
			new Vector3((0f - sx) * nearZ, (0f - sy) * nearZ, nearZ),
			new Vector3(sx * nearZ, (0f - sy) * nearZ, nearZ),
			new Vector3((0f - sx) * nearZ, sy * nearZ, nearZ),
			new Vector3(sx * nearZ, sy * nearZ, nearZ),
			new Vector3((0f - sx) * farZ, (0f - sy) * farZ, farZ),
			new Vector3(sx * farZ, (0f - sy) * farZ, farZ),
			new Vector3((0f - sx) * farZ, sy * farZ, farZ),
			new Vector3(sx * farZ, sy * farZ, farZ)
		};
		mat.SetColor("_Color", color);
		mat.SetVector("_UAxis", new Vector3(1f, 0f, 0f));
		mat.SetVector("_VAxis", new Vector3(0f, 1f, 0f));
		mat.SetPass(0);
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex(array[1]);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex(array[0]);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex(array[2]);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex(array[3]);
		GL.End();
		GL.Begin(7);
		GL.MultiTexCoord3(1, 1f, 1f, 0f);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex(array[4]);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex(array[5]);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex(array[7]);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex(array[6]);
		GL.End();
		mat.SetVector("_UAxis", new Vector3(0f, 0f, 1f));
		mat.SetVector("_VAxis", new Vector3(0f, 1f, 0f));
		mat.SetPass(0);
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex(array[0]);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex(array[4]);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex(array[6]);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex(array[2]);
		GL.End();
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex(array[5]);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex(array[1]);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex(array[3]);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex(array[7]);
		GL.End();
		mat.SetVector("_UAxis", new Vector3(1f, 0f, 0f));
		mat.SetVector("_VAxis", new Vector3(0f, 0f, 1f));
		mat.SetPass(0);
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex(array[3]);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex(array[2]);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex(array[6]);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex(array[7]);
		GL.End();
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex(array[0]);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex(array[1]);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex(array[5]);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex(array[4]);
		GL.End();
	}

	private void OnRenderObject()
	{
		if (OVRManager.tracker.isPresent)
		{
			OVRTracker.Frustum frustum = OVRManager.tracker.GetFrustum();
			float nearZ = frustum.nearZ;
			float farZ = frustum.farZ;
			float f = (float)Math.PI / 180f * frustum.fov.x * 0.5f;
			float f2 = (float)Math.PI / 180f * frustum.fov.y * 0.5f;
			float sx = Mathf.Sin(f);
			float sy = Mathf.Sin(f2);
			OVRPose pose = OVRManager.tracker.GetPose();
			Matrix4x4 mat = Matrix4x4.TRS(pose.position, pose.orientation, Vector3.one);
			GL.PushMatrix();
			GL.MultMatrix(mat);
			Color color = ((!OVRManager.tracker.isPositionTracked) ? errorColor : this.color);
			if (drawCamera)
			{
				cameraDisplaySize = Mathf.Clamp(cameraDisplaySize, 0f, nearZ);
				DrawFrustumWire(sx, sy, 0f, cameraDisplaySize, lineMaterial, color);
			}
			if (wireframe)
			{
				DrawFrustumWire(sx, sy, nearZ, farZ, lineMaterial, color);
			}
			else
			{
				DrawFrustumSolid(sx, sy, nearZ, farZ, solidMaterial, color);
			}
			GL.PopMatrix();
		}
	}
}
