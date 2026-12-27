using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.XR;

namespace VRKanojo
{
	public class VROverlay : MonoBehaviour
	{
		public enum OverlayShape
		{
			Quad = 0,
			Cylinder = 1,
			Cubemap = 2
		}

		public enum OverlayType
		{
			None = 0,
			Underlay = 1,
			Overlay = 2,
			OverlayShowLod = 3
		}

		private const int maxInstances = 15;

		private static VROverlay[] instances = new VROverlay[15];

		public OverlayType currentOverlayType = OverlayType.Overlay;

		public bool isDynamic = true;

		public OverlayShape currentOverlayShape;

		public Texture[] textures = new Texture[2];

		private Texture[] cachedTextures = new Texture[2];

		private IntPtr[] texNativePtrs = new IntPtr[2]
		{
			IntPtr.Zero,
			IntPtr.Zero
		};

		private int layerIndex = -1;

		private int layerId;

		private GCHandle layerIdHandle;

		private IntPtr layerIdPtr = IntPtr.Zero;

		private int frameIndex;

		private Renderer rend;

		public void OverrideOverlayTextureInfo(Texture srcTexture, IntPtr nativePtr, XRNode node)
		{
			int num = ((node == XRNode.RightEye) ? 1 : 0);
			textures[num] = srcTexture;
			cachedTextures[num] = srcTexture;
			texNativePtrs[num] = nativePtr;
		}

		private void Awake()
		{
			rend = GetComponent<Renderer>();
			for (int i = 0; i < 2; i++)
			{
				if (rend != null && textures[i] == null)
				{
					textures[i] = rend.material.mainTexture;
				}
				if (textures[i] != null)
				{
					cachedTextures[i] = textures[i];
					texNativePtrs[i] = textures[i].GetNativeTexturePtr();
				}
			}
		}

		private void OnEnable()
		{
			if (!OVRManager.isHmdPresent)
			{
				base.enabled = false;
				return;
			}
			OnDisable();
			for (int i = 0; i < 15; i++)
			{
				if (instances[i] == null || instances[i] == this)
				{
					layerIndex = i;
					instances[i] = this;
					break;
				}
			}
			layerIdHandle = GCHandle.Alloc(layerId, GCHandleType.Pinned);
			layerIdPtr = layerIdHandle.AddrOfPinnedObject();
		}

		private void OnDisable()
		{
			if (layerIndex != -1)
			{
				OVRPlugin.EnqueueSubmitLayer(true, false, IntPtr.Zero, IntPtr.Zero, -1, 0, OVRPose.identity.ToPosef(), Vector3.one.ToVector3f(), layerIndex);
				instances[layerIndex] = null;
			}
			if (layerIdPtr != IntPtr.Zero)
			{
				layerIdPtr = IntPtr.Zero;
				layerIdHandle.Free();
			}
			layerIndex = -1;
		}

		private void OnRenderObject()
		{
			if (!Camera.current.CompareTag("MainCamera") || Camera.current.cameraType != CameraType.Game || layerIndex == -1 || currentOverlayType == OverlayType.None)
			{
				return;
			}
			if (currentOverlayShape == OverlayShape.Cylinder)
			{
				Debug.LogWarning(string.Concat("Overlay shape ", currentOverlayShape, " is not supported on current platform"));
			}
			for (int i = 0; i < 2; i++)
			{
				if (i >= textures.Length)
				{
					continue;
				}
				if (textures[i] != cachedTextures[i])
				{
					cachedTextures[i] = textures[i];
					if (cachedTextures[i] != null)
					{
						texNativePtrs[i] = cachedTextures[i].GetNativeTexturePtr();
					}
				}
				if (currentOverlayShape == OverlayShape.Cubemap && textures[i] != null && textures[i].GetType() != typeof(Cubemap))
				{
					Debug.LogError("Need Cubemap texture for cube map overlay");
					return;
				}
			}
			if (cachedTextures[0] == null || texNativePtrs[0] == IntPtr.Zero)
			{
				return;
			}
			bool onTop = currentOverlayType == OverlayType.Overlay;
			bool flag = false;
			Transform parent = base.transform;
			while (parent != null && !flag)
			{
				flag |= parent == Camera.current.transform;
				parent = parent.parent;
			}
			OVRPose oVRPose = ((!flag) ? base.transform.ToTrackingSpacePose() : base.transform.ToHeadSpacePose());
			Vector3 lossyScale = base.transform.lossyScale;
			for (int j = 0; j < 3; j++)
			{
				int index2;
				int index = (index2 = j);
				float num = lossyScale[index2];
				lossyScale[index] = num / Camera.current.transform.lossyScale[j];
			}
			if (currentOverlayShape == OverlayShape.Cubemap)
			{
				oVRPose.position = Camera.current.transform.position;
			}
			if (currentOverlayShape == OverlayShape.Cylinder)
			{
				float num2 = lossyScale.x / lossyScale.z / (float)Math.PI * 180f;
				if (num2 > 180f)
				{
					Debug.LogError("Cylinder overlay's arc angle has to be below 180 degree, current arc angle is " + num2 + " degree.");
					return;
				}
			}
			bool flag2 = frameIndex == 0;
			if (layerIdPtr != IntPtr.Zero && flag2)
			{
				layerId = (int)layerIdHandle.Target;
			}
			bool flag3 = OVRPlugin.EnqueueSubmitLayer(onTop, flag, texNativePtrs[0], texNativePtrs[1], layerId, frameIndex, oVRPose.flipZ().ToPosef(), lossyScale.ToVector3f(), layerIndex, (OVRPlugin.OverlayShape)currentOverlayShape);
			if (isDynamic)
			{
				frameIndex++;
			}
			if ((bool)rend)
			{
				rend.enabled = !flag3;
			}
		}
	}
}
