using System;
using UnityEngine;
using UnityEngine.Rendering;

internal static class OVRMixedReality
{
	public static Color chromaKeyColor = Color.green;

	private static bool useFakeExternalCamera = false;

	private static Vector3 fakeCameraPositon = new Vector3(3f, 0f, 3f);

	private static Quaternion fakeCameraRotation = Quaternion.LookRotation((new Vector3(0f, 1f, 0f) - fakeCameraPositon).normalized, Vector3.up);

	private static float fakeCameraFov = 60f;

	private static float fakeCameraAspect = 1.7777778f;

	public static bool externalCompositionObjectsInitialized = false;

	private static GameObject foregroundCameraGameObject;

	private static Camera foregroundCamera;

	private static GameObject backgroundCameraGameObject;

	private static Camera backgroundCamera;

	private static GameObject cameraProxyPlane;

	public static bool directCompositionObjectsInitialized = false;

	private static GameObject directCompositionCameraGameObject;

	private static Camera directCompositionCamera;

	private static GameObject cameraFramePlaneObject;

	public static bool directCompositionCameraDeviceOpened = false;

	private static OVRPlugin.CameraDevice directCompositionCameraDevice = OVRPlugin.CameraDevice.WebCamera0;

	public static float directCompositionChromaAlphaCutoff = 0.01f;

	public static float directCompositionChromaToleranceA = 5f;

	public static float directCompositionChromaToleranceB = 5f;

	public static float directCompositionChromaShadows = 0.02f;

	public static void Update(GameObject parentObject, Camera mainCamera, bool useDirectComposition)
	{
		if (!OVRPlugin.IsMixedRealityInitialized())
		{
			OVRPlugin.InitializeMixedReality();
		}
		Debug.Assert(OVRPlugin.IsMixedRealityInitialized());
		OVRPlugin.UpdateExternalCamera();
		OVRPlugin.UpdateCameraDevices();
		if (!useDirectComposition)
		{
			if (directCompositionObjectsInitialized)
			{
				CleanupDirectCompositionObjects();
			}
			if (!externalCompositionObjectsInitialized)
			{
				InitializeExternalCompositionObjects(parentObject, mainCamera);
			}
			UpdateExternalCompositionObjects(mainCamera);
		}
		else
		{
			if (externalCompositionObjectsInitialized)
			{
				CleanupExternalCompositionObjects();
			}
			if (!directCompositionObjectsInitialized)
			{
				InitializeDirectCompositionObjects(parentObject, mainCamera);
			}
			UpdateDirectCompositionObjects(mainCamera);
		}
	}

	public static void Cleanup()
	{
		if (directCompositionObjectsInitialized)
		{
			CleanupDirectCompositionObjects();
		}
		if (externalCompositionObjectsInitialized)
		{
			CleanupExternalCompositionObjects();
		}
		OVRPlugin.ShutdownMixedReality();
	}

	private static void InitializeExternalCompositionObjects(GameObject parentObject, Camera mainCamera)
	{
		Debug.Assert(!externalCompositionObjectsInitialized);
		Debug.Assert(!directCompositionObjectsInitialized);
		Debug.Assert(backgroundCameraGameObject == null);
		backgroundCameraGameObject = new GameObject();
		backgroundCameraGameObject.name = "MRBackgroundCamera";
		backgroundCameraGameObject.transform.parent = parentObject.transform;
		backgroundCamera = backgroundCameraGameObject.AddComponent<Camera>();
		backgroundCamera.stereoTargetEye = StereoTargetEyeMask.None;
		backgroundCamera.depth = float.MaxValue;
		backgroundCamera.rect = new Rect(0f, 0f, 0.5f, 1f);
		backgroundCamera.clearFlags = mainCamera.clearFlags;
		backgroundCamera.backgroundColor = mainCamera.backgroundColor;
		backgroundCamera.cullingMask = mainCamera.cullingMask;
		backgroundCamera.nearClipPlane = mainCamera.nearClipPlane;
		backgroundCamera.farClipPlane = mainCamera.farClipPlane;
		Debug.Assert(foregroundCameraGameObject == null);
		foregroundCameraGameObject = new GameObject();
		foregroundCameraGameObject.name = "MRForgroundCamera";
		foregroundCameraGameObject.transform.parent = parentObject.transform;
		foregroundCamera = foregroundCameraGameObject.AddComponent<Camera>();
		foregroundCamera.stereoTargetEye = StereoTargetEyeMask.None;
		foregroundCamera.depth = float.MaxValue;
		foregroundCamera.rect = new Rect(0.5f, 0f, 0.5f, 1f);
		foregroundCamera.clearFlags = CameraClearFlags.Color;
		foregroundCamera.backgroundColor = chromaKeyColor;
		foregroundCamera.cullingMask = mainCamera.cullingMask;
		foregroundCamera.nearClipPlane = mainCamera.nearClipPlane;
		foregroundCamera.farClipPlane = mainCamera.farClipPlane;
		Debug.Assert(cameraProxyPlane == null);
		cameraProxyPlane = GameObject.CreatePrimitive(PrimitiveType.Quad);
		cameraProxyPlane.name = "MRProxyClipPlane";
		cameraProxyPlane.transform.parent = parentObject.transform;
		cameraProxyPlane.GetComponent<Collider>().enabled = false;
		cameraProxyPlane.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
		Material material = new Material(Shader.Find("Unlit/OVRMRClipPlane"));
		cameraProxyPlane.GetComponent<MeshRenderer>().material = material;
		material.SetColor("_Color", chromaKeyColor);
		material.SetFloat("_Visible", 0f);
		cameraProxyPlane.transform.localScale = new Vector3(1000f, 1000f, 1000f);
		cameraProxyPlane.SetActive(true);
		OVRMRForegroundCameraManager oVRMRForegroundCameraManager = foregroundCameraGameObject.AddComponent<OVRMRForegroundCameraManager>();
		oVRMRForegroundCameraManager.clipPlaneGameObj = cameraProxyPlane;
		externalCompositionObjectsInitialized = true;
	}

	private static void CleanupExternalCompositionObjects()
	{
		Debug.Assert(externalCompositionObjectsInitialized);
		if (Application.isEditor)
		{
			UnityEngine.Object.DestroyImmediate(backgroundCameraGameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(backgroundCameraGameObject);
		}
		backgroundCameraGameObject = null;
		backgroundCamera = null;
		if (Application.isEditor)
		{
			UnityEngine.Object.DestroyImmediate(foregroundCameraGameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(foregroundCameraGameObject);
		}
		foregroundCameraGameObject = null;
		foregroundCamera = null;
		if (Application.isEditor)
		{
			UnityEngine.Object.DestroyImmediate(cameraProxyPlane);
		}
		else
		{
			UnityEngine.Object.Destroy(cameraProxyPlane);
		}
		cameraProxyPlane = null;
		externalCompositionObjectsInitialized = false;
	}

	private static void UpdateExternalCompositionObjects(Camera mainCamera)
	{
		backgroundCamera.clearFlags = mainCamera.clearFlags;
		backgroundCamera.backgroundColor = mainCamera.backgroundColor;
		backgroundCamera.cullingMask = mainCamera.cullingMask;
		backgroundCamera.nearClipPlane = mainCamera.nearClipPlane;
		backgroundCamera.farClipPlane = mainCamera.farClipPlane;
		foregroundCamera.cullingMask = mainCamera.cullingMask;
		foregroundCamera.nearClipPlane = mainCamera.nearClipPlane;
		foregroundCamera.farClipPlane = mainCamera.farClipPlane;
		if (useFakeExternalCamera || OVRPlugin.GetExternalCameraCount() == 0)
		{
			OVRPose oVRPose = default(OVRPose);
			oVRPose = OVRExtensions.ToWorldSpacePose(new OVRPose
			{
				position = fakeCameraPositon,
				orientation = fakeCameraRotation
			});
			backgroundCamera.fieldOfView = fakeCameraFov;
			backgroundCamera.aspect = fakeCameraAspect;
			backgroundCamera.transform.FromOVRPose(oVRPose);
			foregroundCamera.fieldOfView = fakeCameraFov;
			foregroundCamera.aspect = fakeCameraAspect;
			foregroundCamera.transform.FromOVRPose(oVRPose);
		}
		else
		{
			OVRPlugin.CameraExtrinsics cameraExtrinsics;
			OVRPlugin.CameraIntrinsics cameraIntrinsics;
			if (!OVRPlugin.GetMixedRealityCameraInfo(0, out cameraExtrinsics, out cameraIntrinsics))
			{
				Debug.LogError("Failed to get external camera information");
				return;
			}
			OVRPose oVRPose2 = default(OVRPose);
			OVRPose oVRPose3 = default(OVRPose);
			OVRPose oVRPose4 = cameraExtrinsics.RelativePose.ToOVRPose();
			oVRPose3 = oVRPose4;
			if (OVRPlugin.GetNodePresent(cameraExtrinsics.AttachedToNode))
			{
				OVRPose oVRPose5 = OVRPlugin.GetNodePose(cameraExtrinsics.AttachedToNode, OVRPlugin.Step.Render).ToOVRPose();
				oVRPose3 = oVRPose5 * oVRPose3;
			}
			oVRPose2 = OVRExtensions.ToWorldSpacePose(oVRPose3);
			float fieldOfView = Mathf.Atan(cameraIntrinsics.FOVPort.UpTan) * 57.29578f * 2f;
			float aspect = cameraIntrinsics.FOVPort.LeftTan / cameraIntrinsics.FOVPort.UpTan;
			backgroundCamera.fieldOfView = fieldOfView;
			backgroundCamera.aspect = aspect;
			backgroundCamera.transform.FromOVRPose(oVRPose2);
			foregroundCamera.fieldOfView = fieldOfView;
			foregroundCamera.aspect = cameraIntrinsics.FOVPort.LeftTan / cameraIntrinsics.FOVPort.UpTan;
			foregroundCamera.transform.FromOVRPose(oVRPose2);
		}
		Vector3 vector = mainCamera.transform.position - foregroundCamera.transform.position;
		vector.y = 0f;
		cameraProxyPlane.transform.position = mainCamera.transform.position;
		cameraProxyPlane.transform.LookAt(cameraProxyPlane.transform.position + vector);
	}

	private static void InitializeDirectCompositionObjects(GameObject parentObject, Camera mainCamera)
	{
		Debug.Assert(!externalCompositionObjectsInitialized);
		Debug.Assert(!directCompositionObjectsInitialized);
		Debug.Assert(directCompositionCameraGameObject == null);
		directCompositionCameraGameObject = new GameObject();
		directCompositionCameraGameObject.name = "MRDirectCompositionCamera";
		directCompositionCameraGameObject.transform.parent = parentObject.transform;
		directCompositionCamera = directCompositionCameraGameObject.AddComponent<Camera>();
		directCompositionCamera.stereoTargetEye = StereoTargetEyeMask.None;
		directCompositionCamera.depth = float.MaxValue;
		directCompositionCamera.rect = new Rect(0f, 0f, 1f, 1f);
		directCompositionCamera.clearFlags = mainCamera.clearFlags;
		directCompositionCamera.backgroundColor = mainCamera.backgroundColor;
		directCompositionCamera.cullingMask = mainCamera.cullingMask;
		directCompositionCamera.nearClipPlane = mainCamera.nearClipPlane;
		directCompositionCamera.farClipPlane = mainCamera.farClipPlane;
		Debug.Assert(cameraFramePlaneObject == null);
		cameraFramePlaneObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		cameraFramePlaneObject.name = "MRCameraFrame";
		cameraFramePlaneObject.transform.parent = parentObject.transform;
		cameraFramePlaneObject.GetComponent<Collider>().enabled = false;
		cameraFramePlaneObject.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
		Material material = new Material(Shader.Find("Unlit/OVRMRCameraFrame"));
		cameraFramePlaneObject.GetComponent<MeshRenderer>().material = material;
		material.SetColor("_Color", Color.white);
		material.SetFloat("_Visible", 0f);
		cameraFramePlaneObject.transform.localScale = new Vector3(4f, 4f, 4f);
		cameraFramePlaneObject.SetActive(true);
		OVRMRDirectCompositionCameraManager oVRMRDirectCompositionCameraManager = directCompositionCameraGameObject.AddComponent<OVRMRDirectCompositionCameraManager>();
		oVRMRDirectCompositionCameraManager.cameraFrameGameObj = cameraFramePlaneObject;
		Debug.Assert(!directCompositionCameraDeviceOpened);
		Debug.Assert(!OVRPlugin.HasCameraDeviceOpened(directCompositionCameraDevice));
		if (OVRPlugin.IsCameraDeviceAvailable(directCompositionCameraDevice))
		{
			OVRPlugin.CameraExtrinsics cameraExtrinsics;
			OVRPlugin.CameraIntrinsics cameraIntrinsics;
			if (OVRPlugin.GetExternalCameraCount() > 0 && OVRPlugin.GetMixedRealityCameraInfo(0, out cameraExtrinsics, out cameraIntrinsics))
			{
				OVRPlugin.SetCameraDevicePreferredColorFrameSize(directCompositionCameraDevice, cameraIntrinsics.ImageSensorPixelResolution.w, cameraIntrinsics.ImageSensorPixelResolution.h);
			}
			OVRPlugin.OpenCameraDevice(directCompositionCameraDevice);
			if (OVRPlugin.HasCameraDeviceOpened(directCompositionCameraDevice))
			{
				directCompositionCameraDeviceOpened = true;
			}
		}
		directCompositionObjectsInitialized = true;
	}

	private static void CleanupDirectCompositionObjects()
	{
		Debug.Assert(directCompositionObjectsInitialized);
		if (Application.isEditor)
		{
			UnityEngine.Object.DestroyImmediate(directCompositionCameraGameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(directCompositionCameraGameObject);
		}
		directCompositionCameraGameObject = null;
		directCompositionCamera = null;
		if (Application.isEditor)
		{
			UnityEngine.Object.DestroyImmediate(cameraFramePlaneObject);
		}
		else
		{
			UnityEngine.Object.Destroy(cameraFramePlaneObject);
		}
		if (directCompositionCameraDeviceOpened)
		{
			OVRPlugin.CloseCameraDevice(directCompositionCameraDevice);
		}
		directCompositionObjectsInitialized = false;
	}

	private static void UpdateDirectCompositionObjects(Camera mainCamera)
	{
		directCompositionCamera.clearFlags = mainCamera.clearFlags;
		directCompositionCamera.backgroundColor = mainCamera.backgroundColor;
		directCompositionCamera.cullingMask = mainCamera.cullingMask;
		directCompositionCamera.nearClipPlane = mainCamera.nearClipPlane;
		directCompositionCamera.farClipPlane = mainCamera.farClipPlane;
		OVRPlugin.CameraExtrinsics cameraExtrinsics;
		OVRPlugin.CameraIntrinsics cameraIntrinsics;
		if (useFakeExternalCamera || OVRPlugin.GetExternalCameraCount() == 0)
		{
			OVRPose oVRPose = default(OVRPose);
			oVRPose = OVRExtensions.ToWorldSpacePose(new OVRPose
			{
				position = fakeCameraPositon,
				orientation = fakeCameraRotation
			});
			directCompositionCamera.fieldOfView = fakeCameraFov;
			directCompositionCamera.aspect = fakeCameraAspect;
			directCompositionCamera.transform.FromOVRPose(oVRPose);
		}
		else if (OVRPlugin.GetMixedRealityCameraInfo(0, out cameraExtrinsics, out cameraIntrinsics))
		{
			OVRPose oVRPose2 = default(OVRPose);
			OVRPose oVRPose3 = default(OVRPose);
			OVRPose oVRPose4 = cameraExtrinsics.RelativePose.ToOVRPose();
			oVRPose3 = oVRPose4;
			if (OVRPlugin.GetNodePresent(cameraExtrinsics.AttachedToNode))
			{
				OVRPose oVRPose5 = OVRPlugin.GetNodePose(cameraExtrinsics.AttachedToNode, OVRPlugin.Step.Render).ToOVRPose();
				oVRPose3 = oVRPose5 * oVRPose3;
			}
			oVRPose2 = OVRExtensions.ToWorldSpacePose(oVRPose3);
			float fieldOfView = Mathf.Atan(cameraIntrinsics.FOVPort.UpTan) * 57.29578f * 2f;
			float aspect = cameraIntrinsics.FOVPort.LeftTan / cameraIntrinsics.FOVPort.UpTan;
			directCompositionCamera.fieldOfView = fieldOfView;
			directCompositionCamera.aspect = aspect;
			directCompositionCamera.transform.FromOVRPose(oVRPose2);
		}
		else
		{
			Debug.LogWarning("Failed to get external camera information");
		}
		if (OVRPlugin.HasCameraDeviceOpened(directCompositionCameraDevice) && OVRPlugin.IsCameraDeviceColorFrameAvailable(directCompositionCameraDevice))
		{
			cameraFramePlaneObject.GetComponent<MeshRenderer>().material.mainTexture = OVRPlugin.GetCameraDeviceColorFrameTexture(directCompositionCameraDevice);
		}
		Vector3 rhs = mainCamera.transform.position - directCompositionCameraGameObject.transform.position;
		float num = Vector3.Dot(directCompositionCameraGameObject.transform.forward, rhs);
		cameraFramePlaneObject.transform.position = directCompositionCameraGameObject.transform.position + directCompositionCameraGameObject.transform.forward * num;
		cameraFramePlaneObject.transform.rotation = directCompositionCameraGameObject.transform.rotation;
		float num2 = Mathf.Tan(directCompositionCamera.fieldOfView * ((float)Math.PI / 180f) * 0.5f);
		cameraFramePlaneObject.transform.localScale = new Vector3(num * directCompositionCamera.aspect * num2 * 2f, num * num2 * 2f, 1f);
	}
}
