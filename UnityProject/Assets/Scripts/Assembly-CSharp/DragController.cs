using UnityEngine;

public class DragController : MonoBehaviour
{
	public Camera mainCamera;

	public OceanSurfaceRenderer oceanSurfaceRenderer;

	private bool bObjectCheckFlag;

	private GameObject oRHandColObj;

	private GameObject oRHandObj;

	private GameObject oWaterTarget;

	private GameObject oWaterSplash;

	private GameObject oWaterSplashBase;

	private static bool bDebugFlag = false;

	public CapsuleCollider ccRHandObject;

	private Draggable grabbedObject;

	private static Vector3 lastPosition = default(Vector3);

	private Vector3 dragPosDiffOnScreen;

	private void Update()
	{
		if (!bObjectCheckFlag)
		{
			GetInitObject();
		}
		if (!bObjectCheckFlag || !oRHandColObj.activeInHierarchy || !oRHandObj.activeInHierarchy || !(ccRHandObject != null))
		{
			return;
		}
		ActiveParticle_WaterSplash_Debug();
		float num = Vector3.Distance(lastPosition, oRHandObj.transform.position);
		Vector3 position = oRHandObj.transform.position;
		Vector3 vector = oRHandObj.transform.position - lastPosition;
		Vector3 toLocal = oRHandObj.transform.position + vector;
		if (0.01f < num || num < -0.01f)
		{
			CapsuleCollider component = oRHandColObj.GetComponent<CapsuleCollider>();
			float num2 = oRHandObj.transform.TransformVector(Vector3.right * component.radius).x;
			if (num2 < 0f)
			{
				num2 *= -1f;
			}
			if (position.y - num2 < oceanSurfaceRenderer.transform.position.y && oceanSurfaceRenderer.transform.position.y < position.y + num2)
			{
				position -= oceanSurfaceRenderer.transform.localPosition;
				toLocal -= oceanSurfaceRenderer.transform.localPosition;
				position.x *= 1f / oceanSurfaceRenderer.transform.localScale.x;
				position.z *= 1f / oceanSurfaceRenderer.transform.localScale.z;
				toLocal.x *= 1f / oceanSurfaceRenderer.transform.localScale.x;
				toLocal.z *= 1f / oceanSurfaceRenderer.transform.localScale.z;
				num2 = 0.1f;
				oceanSurfaceRenderer.BeginForce();
				oceanSurfaceRenderer.AddCircleMovement(position, toLocal, 4f, num2, 1);
				oceanSurfaceRenderer.EndForce();
				ActiveParticle_WaterSplashBase();
			}
		}
		lastPosition = oRHandObj.transform.position;
	}

	private void ActiveParticle_WaterSplashBase()
	{
		oWaterSplashBase.transform.position = oRHandObj.transform.position;
		oWaterSplashBase.transform.position.Set(oceanSurfaceRenderer.transform.position.x, oceanSurfaceRenderer.transform.position.y + 0.03f, oceanSurfaceRenderer.transform.position.z);
		ParticleSystem component = oWaterSplashBase.GetComponent<ParticleSystem>();
		component.loop = false;
		component.Play();
	}

	private void ActiveParticle_WaterSplash()
	{
		float num = Vector3.Distance(lastPosition, oRHandObj.transform.position);
		Debug.Log("Distance : " + num);
		oWaterSplash.transform.position = lastPosition;
		oWaterSplash.transform.LookAt(oRHandObj.transform);
		ParticleSystem component = oWaterSplash.GetComponent<ParticleSystem>();
		component.startSpeed = 1f + num;
		component.loop = false;
		component.Play();
	}

	private void ActiveParticle_WaterSplash_Debug()
	{
		bool flag = false;
		if (Input.GetKeyDown(KeyCode.A))
		{
			if (bDebugFlag)
			{
				flag = true;
				bDebugFlag = false;
			}
			else
			{
				bDebugFlag = true;
			}
		}
		if (bDebugFlag)
		{
			float num = Vector3.Distance(lastPosition, oRHandObj.transform.position);
			oWaterSplash.transform.position = oRHandObj.transform.position;
			oWaterSplash.transform.rotation = oRHandObj.transform.rotation;
			ParticleSystem component = oWaterSplash.GetComponent<ParticleSystem>();
			component.startSpeed = 1f + num;
			component.Play();
		}
		if (flag)
		{
			ParticleSystem component2 = oWaterSplash.GetComponent<ParticleSystem>();
			component2.Stop();
		}
	}

	private void GetInitObject()
	{
		if (mainCamera == null)
		{
			mainCamera = GameObject.Find("CenterEyeAnchor").GetComponent<Camera>();
			if (mainCamera != null)
			{
				Debug.Log(mainCamera);
			}
		}
		if (oRHandObj == null)
		{
			oRHandObj = GameObject.Find("Hand_R_Null");
			lastPosition = oRHandObj.transform.position;
		}
		if (ccRHandObject == null)
		{
			oRHandColObj = GameObject.Find("clothCollider_hand_R");
			if (oRHandColObj != null)
			{
				ccRHandObject = oRHandColObj.GetComponent<CapsuleCollider>();
			}
		}
		if (oWaterTarget == null)
		{
			oWaterTarget = GameObject.Find("Water4Advanced");
		}
		if (oWaterSplash == null)
		{
			oWaterSplash = GameObject.Find("Particle System_WaterSplash");
		}
		if (oWaterSplashBase == null)
		{
			oWaterSplashBase = GameObject.Find("Particle System_WaterSplashBase");
		}
		if (mainCamera != null && mainCamera != null && oRHandObj != null && ccRHandObject != null && oWaterSplash != null)
		{
			bObjectCheckFlag = true;
		}
	}
}
