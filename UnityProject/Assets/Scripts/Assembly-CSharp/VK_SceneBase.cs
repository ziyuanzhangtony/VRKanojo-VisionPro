using Manager;
using UnityEngine;
using UnityEngine.XR;
using VRKanojo;
using Valve.VR;

public class VK_SceneBase : MonoBehaviour
{
	[SerializeField]
	[Header("---Map--------------")]
	protected GameObject Map_;

	[SerializeField]
	protected bool NightFlag_;

	[SerializeField]
	protected string MapName_;

	[SerializeField]
	[Header("---LightMap--------------")]
	protected LightMapDataObject LightMapDataObject_;

	[Tooltip("Panel Disable When Menu Active")]
	[SerializeField]
	protected Canvas[] disableCanvas;

	[SerializeField]
	[Tooltip("OBJ Disable When Menu Active")]
	protected GameObject[] disableObjs;

	protected int quality_ = 2;

	public void Start()
	{
		bool flag = false;
		if (!GlobalVRKanojo.InitSetUpFlag_)
		{
			InitSetting();
			GlobalVRKanojo.InitSetUpFlag_ = true;
			GlobalVRKanojo.UpdateEffectEnable_ = true;
		}
		if (null != Map_)
		{
			Singleton<Map>.Instance.objMap = Map_;
			Singleton<Map>.Instance.mapTransInfo_.Clear();
			Transform[] componentsInChildren = Singleton<Map>.Instance.objMap.GetComponentsInChildren<Transform>();
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				Singleton<Map>.Instance.mapTransInfo_[componentsInChildren[i].name] = componentsInChildren[i];
			}
		}
		else
		{
			if (0 < GlobalVRKanojo.iSelectedMap_)
			{
				Singleton<Map>.Instance.LoadMap(GlobalVRKanojo.iSelectedMap_);
				flag = true;
			}
			else if (MapName_.Equals("Map00ADV"))
			{
				Singleton<Map>.Instance.LoadMap("map/00.unity3d", MapName_);
			}
			else if (MapName_.Equals("Map02"))
			{
				Singleton<Map>.Instance.LoadMap("map/02.unity3d", MapName_);
			}
			else if (NightFlag_)
			{
				if (GlobalVRKanojo.NightMapFlag_)
				{
					Singleton<Map>.Instance.LoadMap("map/01.unity3d", "Map01");
				}
				else
				{
					Singleton<Map>.Instance.LoadMap("map/00.unity3d", "Map00");
				}
			}
			else
			{
				Singleton<Map>.Instance.LoadMap("map/00.unity3d", MapName_);
			}
			Singleton<Map>.Instance.ReflectConfig();
			Transform[] componentsInChildren2 = Singleton<Map>.Instance.objMap.GetComponentsInChildren<Transform>();
			for (int j = 1; j < componentsInChildren2.Length; j++)
			{
				Singleton<Map>.Instance.mapTransInfo_[componentsInChildren2[j].name] = componentsInChildren2[j];
			}
		}
		if (!flag && null != LightMapDataObject_)
		{
			LightMapDataObject_.Change();
		}
		if (null != OVRInspector.instance)
		{
			OVRInspector.instance.SetDisableCanvas(disableCanvas);
			OVRInspector.instance.SetDisableObjs(disableObjs);
		}
		if ((bool)Singleton<Scene>.Instance && null != Singleton<Scene>.Instance.ConfigEffector_ && null != Singleton<Scene>.Instance.ConfigEffector_.SunShafts_)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("SunShaftLight");
			if (null != gameObject)
			{
				Singleton<Scene>.Instance.ConfigEffector_.SunShafts_.sunTransform = gameObject.transform;
			}
		}
	}

	public void CanvasDisabled()
	{
		for (int i = 0; i < disableCanvas.Length; i++)
		{
			disableCanvas[i].enabled = false;
		}
	}

	public void ObjectsDisabled()
	{
		for (int i = 0; i < disableObjs.Length; i++)
		{
			disableObjs[i].SetActive(false);
		}
	}

	public void VRReCenter()
	{
		if (Manager.Config.IntputData.recenterType == 1)
		{
			Singleton<VRCamera>.Instance.VRDeviceReCenter();
		}
	}

	public void FadeIn(bool audioFade = false)
	{
		VRReCenter();
		if (Singleton<Scene>.IsInstance())
		{
			Singleton<Scene>.Instance.VRCameraFade_.FadeIn(true);
		}
	}

	public void FadeOut(bool audioFade = false)
	{
		if (Singleton<Scene>.IsInstance())
		{
			Singleton<Scene>.Instance.VRCameraFade_.FadeOut(true);
		}
	}

	public void FadeIn(float duration = 2f, bool audioFade = false)
	{
		VRReCenter();
		if (Singleton<Scene>.IsInstance())
		{
			Singleton<Scene>.Instance.VRCameraFade_.FadeIn(duration, true);
		}
	}

	public void FadeOut(float duration = 2f, bool audioFade = false)
	{
		if (Singleton<Scene>.IsInstance())
		{
			Singleton<Scene>.Instance.VRCameraFade_.FadeOut(duration, true);
		}
	}

	private void InitSetting()
	{
		XRSettings.eyeTextureResolutionScale = 1f;
		if (VR_Manager.Platform == VR_Manager.PLATFORM.OculusRift)
		{
			OVRManager.instance.trackingOriginType = OVRManager.TrackingOrigin.FloorLevel;
		}
		else if (VR_Manager.Platform == VR_Manager.PLATFORM.OpenVR)
		{
			SteamVR_Render.instance.trackingSpace = ETrackingUniverseOrigin.TrackingUniverseStanding;
		}
	}
}
