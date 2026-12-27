using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

[ExecuteInEditMode]
public class OVRTrackerBounds : MonoBehaviour
{
	private static readonly int numPlanes = 6;

	private Plane[] plane = new Plane[numPlanes];

	public bool enableFade = true;

	[Tooltip("Distance from volume to start fading")]
	public float fadeDistance = 0.1f;

	[Tooltip("Maximum fade amount (from 0.0 to 1.0)")]
	public float fadeMaximum = 0.2f;

	public Color fadeColor = Color.black;

	public bool enableIcons;

	public Texture2D[] iconTextures;

	public RawImage iconImage;

	public bool enableArrow = true;

	public GameObject arrowObject;

	public Vector3 arrowOffset = Vector3.zero;

	public float arrowDistance = 0.2f;

	public float animSpeed = 10f;

	public float animDistance = 0.2f;

	public float waitTime = 10f;

	private Material fadeMaterial;

	private Color iconColor = new Color(1f, 1f, 1f, 1f);

	public void SetEnableFade(bool b)
	{
		enableFade = b;
	}

	public void SetEnableArrow(bool b)
	{
		enableArrow = b;
	}

	private void Awake()
	{
		if (Application.isPlaying)
		{
			fadeMaterial = new Material(Shader.Find("Oculus/Unlit Transparent Color"));
		}
	}

	private void OnDestroy()
	{
		if (fadeMaterial != null)
		{
			UnityEngine.Object.Destroy(fadeMaterial);
		}
	}

	private void ComputePlanes()
	{
		OVRTracker.Frustum frustum = OVRManager.tracker.GetFrustum();
		float nearZ = frustum.nearZ;
		float farZ = frustum.farZ;
		float f = (float)Math.PI / 180f * frustum.fov.x * 0.5f;
		float f2 = (float)Math.PI / 180f * frustum.fov.y * 0.5f;
		float num = Mathf.Tan(f);
		float num2 = Mathf.Tan(f2);
		plane[0] = new Plane(Vector3.zero, farZ * new Vector3(num, num2, 1f), farZ * new Vector3(num, 0f - num2, 1f));
		plane[1] = new Plane(Vector3.zero, farZ * new Vector3(0f - num, 0f - num2, 1f), farZ * new Vector3(0f - num, num2, 1f));
		plane[2] = new Plane(Vector3.zero, farZ * new Vector3(0f - num, num2, 1f), farZ * new Vector3(num, num2, 1f));
		plane[3] = new Plane(Vector3.zero, farZ * new Vector3(num, 0f - num2, 1f), farZ * new Vector3(0f - num, 0f - num2, 1f));
		plane[4] = new Plane(farZ * new Vector3(num, num2, 1f), farZ * new Vector3(0f - num, num2, 1f), farZ * new Vector3(0f - num, 0f - num2, 1f));
		plane[5] = new Plane(nearZ * new Vector3(0f - num, 0f - num2, 1f), nearZ * new Vector3(0f - num, num2, 1f), nearZ * new Vector3(num, num2, 1f));
	}

	private float DistanceToPlanes(Vector3 p, out int closestPlane)
	{
		float num = float.NegativeInfinity;
		closestPlane = 0;
		for (int i = 0; i < numPlanes; i++)
		{
			float distanceToPoint = plane[i].GetDistanceToPoint(p);
			if (distanceToPoint > num)
			{
				closestPlane = i;
				num = distanceToPoint;
			}
		}
		return num;
	}

	private static float SmoothStep(float a, float b, float x)
	{
		float num = Mathf.Clamp01((x - a) / (b - a));
		return num * num * (3f - 2f * num);
	}

	private void Update()
	{
		if (!Application.isPlaying || !OVRManager.tracker.isPresent || Time.time < waitTime)
		{
			if ((bool)arrowObject && arrowObject.activeSelf)
			{
				arrowObject.SetActive(false);
			}
			if (iconImage != null)
			{
				iconImage.enabled = false;
				iconImage.gameObject.SetActive(false);
			}
			return;
		}
		ComputePlanes();
		OVRPose pose = OVRManager.tracker.GetPose();
		Matrix4x4 matrix4x = Matrix4x4.TRS(pose.position, pose.orientation, Vector3.one);
		OVRPose oVRPose = default(OVRPose);
		oVRPose.position = InputTracking.GetLocalPosition(XRNode.Head);
		Vector3 p = matrix4x.inverse.MultiplyPoint(oVRPose.position);
		int closestPlane;
		float num = DistanceToPlanes(p, out closestPlane);
		if (enableIcons)
		{
			if (num > 0f - fadeDistance)
			{
				iconImage.gameObject.SetActive(true);
				iconImage.enabled = true;
				iconImage.texture = iconTextures[closestPlane];
				iconColor.a = SmoothStep(0f - fadeDistance, 0f, num);
				iconImage.color = iconColor;
			}
			else
			{
				iconImage.enabled = false;
				iconImage.gameObject.SetActive(false);
			}
		}
		if ((bool)arrowObject)
		{
			if (enableArrow && num > 0f - arrowDistance)
			{
				arrowObject.SetActive(true);
				Vector3 normal = plane[closestPlane].normal;
				Vector3 vector = matrix4x.MultiplyVector(normal);
				arrowObject.transform.localPosition = arrowOffset + vector * Mathf.Sin(Time.time * animSpeed) * animDistance;
				arrowObject.transform.rotation = Quaternion.FromToRotation(Vector3.forward, -vector);
			}
			else
			{
				arrowObject.SetActive(false);
			}
		}
		fadeMaximum = Mathf.Clamp01(fadeMaximum);
		fadeColor.a = SmoothStep(0f - fadeDistance, 0f, num) * fadeMaximum;
	}

	private void OnRenderObject()
	{
		if (Application.isPlaying && OVRManager.tracker.isPresent && !(Time.time < waitTime) && enableFade && (double)fadeColor.a > 0.0)
		{
			fadeMaterial.color = fadeColor;
			fadeMaterial.SetPass(0);
			GL.PushMatrix();
			GL.LoadOrtho();
			GL.Begin(7);
			GL.Vertex3(0f, 0f, 0f);
			GL.Vertex3(0f, 1f, 0f);
			GL.Vertex3(1f, 1f, 0f);
			GL.Vertex3(1f, 0f, 0f);
			GL.End();
			GL.PopMatrix();
		}
	}
}
