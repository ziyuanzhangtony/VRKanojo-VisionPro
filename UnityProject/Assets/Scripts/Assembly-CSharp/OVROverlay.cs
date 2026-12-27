using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.XR;

public class OVROverlay : MonoBehaviour
{
	public enum OverlayShape
	{
		Quad = 0,
		Cylinder = 1,
		Cubemap = 2,
		OffcenterCubemap = 4
	}

	public enum OverlayType
	{
		None = 0,
		Underlay = 1,
		Overlay = 2,
		OverlayShowLod = 3
	}

	private const int maxInstances = 15;

	internal static OVROverlay[] instances = new OVROverlay[15];

	public OverlayType currentOverlayType = OverlayType.Overlay;

	public bool isDynamic = true;

	public OverlayShape currentOverlayShape;

	private OverlayShape _prevOverlayShape;

	private static Material premultiplyMaterial;

	public Texture[] textures = new Texture[2];

	private Texture[][] externalTextures;

	private Texture[] cachedTextures = new Texture[2];

	private IntPtr[] texNativePtrs = new IntPtr[2]
	{
		IntPtr.Zero,
		IntPtr.Zero
	};

	private OVRPlugin.LayerLayout layout = OVRPlugin.LayerLayout.Mono;

	private int texturesPerStage = 1;

	private int layerIndex = -1;

	private int layerId;

	private GCHandle layerIdHandle;

	private IntPtr layerIdPtr = IntPtr.Zero;

	private OVRPlugin.LayerDesc layerDesc;

	private int frameIndex;

	private Renderer rend;

	[HideInInspector]
	public bool isMultiviewEnabled;

	private int prevFrameIndex = -1;

	public void OverrideOverlayTextureInfo(Texture srcTexture, IntPtr nativePtr, XRNode node)
	{
		int num = ((node == XRNode.RightEye) ? 1 : 0);
		if (textures.Length > num)
		{
			textures[num] = srcTexture;
			cachedTextures[num] = srcTexture;
			texNativePtrs[num] = nativePtr;
		}
	}

	private void Awake()
	{
		Debug.Log("Overlay Awake");
		if (premultiplyMaterial == null)
		{
			premultiplyMaterial = new Material(Shader.Find("Oculus/Alpha Premultiply"));
		}
		rend = GetComponent<Renderer>();
		if (textures.Length == 0)
		{
			textures = new Texture[1];
		}
		if (rend != null && textures[0] == null)
		{
			textures[0] = rend.material.mainTexture;
		}
		if (textures[0] != null)
		{
			cachedTextures[0] = textures[0];
			texNativePtrs[0] = textures[0].GetNativeTexturePtr();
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
			OVRPlugin.EnqueueSubmitLayer(true, false, IntPtr.Zero, IntPtr.Zero, -1, 0, OVRPose.identity.ToPosef(), Vector3.one.ToVector3f(), layerIndex, (OVRPlugin.OverlayShape)_prevOverlayShape);
			instances[layerIndex] = null;
		}
		if (layerIdPtr != IntPtr.Zero)
		{
			OVRPlugin.EnqueueDestroyLayer(layerIdPtr);
			layerIdPtr = IntPtr.Zero;
			layerIdHandle.Free();
		}
		layerIndex = -1;
	}

	private void OnRenderObject()
	{
		if (!Camera.current.CompareTag("MainCamera") || Camera.current.cameraType != CameraType.Game || layerIndex == -1 || currentOverlayType == OverlayType.None || textures.Length < texturesPerStage || Time.frameCount <= prevFrameIndex)
		{
			return;
		}
		prevFrameIndex = Time.frameCount;
		if (currentOverlayShape == OverlayShape.OffcenterCubemap)
		{
			Debug.LogWarning(string.Concat("Overlay shape ", currentOverlayShape, " is not supported on current platform"));
		}
		for (int i = 0; i < texturesPerStage; i++)
		{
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
		if (currentOverlayShape == OverlayShape.OffcenterCubemap)
		{
			oVRPose.position = base.transform.position;
			if (oVRPose.position.magnitude > 1f)
			{
				Debug.LogWarning("your cube map center offset's magnitude is greater than 1, which will cause some cube map pixel always invisible .");
			}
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
		OVRPlugin.Sizei sizei = new OVRPlugin.Sizei
		{
			w = textures[0].width,
			h = textures[0].height
		};
		int num3 = 8;
		int num4 = 1;
		int num5 = 1;
		TextureFormat format = TextureFormat.BGRA32;
		OVRPlugin.EyeTextureFormat eyeTextureFormat = OVRPlugin.EyeTextureFormat.B8G8R8A8_sRGB;
		RenderTextureFormat format2 = RenderTextureFormat.BGRA32;
		Texture2D texture2D = textures[0] as Texture2D;
		if (texture2D != null && (texture2D.format == TextureFormat.RGBAHalf || texture2D.format == TextureFormat.RGBAFloat))
		{
			format = TextureFormat.RGBAHalf;
			eyeTextureFormat = OVRPlugin.EyeTextureFormat.R16G16B16A16_FP;
			format2 = RenderTextureFormat.ARGBHalf;
		}
		RenderTexture renderTexture = textures[0] as RenderTexture;
		if (renderTexture != null)
		{
			num5 = renderTexture.antiAliasing;
			if (renderTexture.format == RenderTextureFormat.ARGBHalf)
			{
				format = TextureFormat.RGBAHalf;
				eyeTextureFormat = OVRPlugin.EyeTextureFormat.R16G16B16A16_FP;
				format2 = RenderTextureFormat.ARGBHalf;
			}
		}
		bool flag2 = !this.layerDesc.TextureSize.Equals(sizei) || this.layerDesc.SampleCount != num5 || this.layerDesc.LayerFlags != num3 || this.layerDesc.Shape != (OVRPlugin.OverlayShape)currentOverlayShape || this.layerDesc.Layout != layout || this.layerDesc.Format != eyeTextureFormat;
		OVRPlugin.LayerDesc layerDesc = default(OVRPlugin.LayerDesc);
		if (layerIdPtr != IntPtr.Zero && flag2)
		{
			if ((int)layerIdHandle.Target != 0)
			{
				OVRPlugin.EnqueueDestroyLayer(layerIdPtr);
			}
			layerDesc = OVRPlugin.CalculateLayerDesc((OVRPlugin.OverlayShape)currentOverlayShape, layout, sizei, num4, num5, eyeTextureFormat, num3);
			OVRPlugin.EnqueueSetupLayer(layerDesc, layerIdPtr);
			layerId = (int)layerIdHandle.Target;
			if (layerId > 0)
			{
				this.layerDesc = layerDesc;
			}
		}
		if (layerId <= 0)
		{
			return;
		}
		int layerTextureStageCount = OVRPlugin.GetLayerTextureStageCount(layerId);
		if (externalTextures == null)
		{
			frameIndex = 0;
			externalTextures = new Texture[texturesPerStage][];
		}
		for (int k = 0; k < texturesPerStage; k++)
		{
			if (externalTextures[k] == null)
			{
				externalTextures[k] = new Texture[layerTextureStageCount];
			}
			int num6 = frameIndex % layerTextureStageCount;
			IntPtr layerTexture = OVRPlugin.GetLayerTexture(layerId, num6, (OVRPlugin.Eye)k);
			if (layerTexture == IntPtr.Zero)
			{
				continue;
			}
			bool flag3 = isDynamic;
			Texture texture = externalTextures[k][num6];
			if (texture == null)
			{
				bool linear = eyeTextureFormat == OVRPlugin.EyeTextureFormat.B8G8R8A8_sRGB || eyeTextureFormat == OVRPlugin.EyeTextureFormat.Default;
				if (currentOverlayShape != OverlayShape.Cubemap && currentOverlayShape != OverlayShape.OffcenterCubemap)
				{
					texture = Texture2D.CreateExternalTexture(sizei.w, sizei.h, format, num4 > 1, linear, layerTexture);
				}
				externalTextures[k][num6] = texture;
				flag3 = true;
			}
			if (flag3 && currentOverlayShape != OverlayShape.Cubemap && currentOverlayShape != OverlayShape.OffcenterCubemap)
			{
				RenderTexture temporary = RenderTexture.GetTemporary(sizei.w, sizei.h, 0, format2, RenderTextureReadWrite.Default, num5);
				Graphics.Blit(textures[k], temporary, premultiplyMaterial);
				Graphics.CopyTexture(temporary, 0, 0, texture, 0, 0);
				RenderTexture.ReleaseTemporary(temporary);
			}
		}
		bool flag4 = OVRPlugin.EnqueueSubmitLayer(onTop, flag, texNativePtrs[0], texNativePtrs[1], layerId, frameIndex, oVRPose.flipZ().ToPosef(), lossyScale.ToVector3f(), layerIndex, (OVRPlugin.OverlayShape)currentOverlayShape);
		if (isDynamic)
		{
			frameIndex++;
		}
		_prevOverlayShape = currentOverlayShape;
		if ((bool)rend)
		{
			rend.enabled = !flag4;
		}
	}
}
