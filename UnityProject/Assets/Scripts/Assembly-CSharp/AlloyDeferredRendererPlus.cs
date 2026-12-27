using System;
using UnityEngine;
using UnityEngine.Rendering;

[AddComponentMenu("Alloy/Deferred Renderer Plus")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
public class AlloyDeferredRendererPlus : MonoBehaviour
{
	[Serializable]
	public struct SkinSettingsData
	{
		public bool Enabled;

		public Texture2D Lut;

		public Vector3 Absorption;

		public Vector3 AoColorBleed;

		[Range(0f, 1f)]
		public float Weight;

		[Range(0.01f, 1f)]
		public float MaskCutoff;

		[Range(0f, 1f)]
		public float BumpBlur;
	}

	[Serializable]
	public struct TransmissionSettingsData
	{
		public bool Enabled;

		[Range(0f, 1f)]
		public float Weight;

		[Range(0f, 1f)]
		public float ShadowWeight;

		[Tooltip("Amount that the transmission is distorted by surface normals.")]
		[Range(0f, 1f)]
		public float BumpDistortion;

		[MinValue(1f)]
		public float Falloff;
	}

	private const float c_blurWdith = 0.15f;

	private const float c_blurDepthDifferenceMultiplier = 100f;

	private const string c_copyTransmissionBufferName = "AlloyCopyTransmission";

	private const string c_blurNormalsBufferName = "AlloyBlurNormals";

	private const CameraEvent c_copyTransmissionEvent = CameraEvent.AfterGBuffer;

	private const CameraEvent c_blurNormalsEvent = CameraEvent.BeforeLighting;

	public SkinSettingsData SkinSettings = new SkinSettingsData
	{
		Enabled = true,
		Absorption = new Vector3(-8f, -40f, -64f),
		AoColorBleed = new Vector3(0.4f, 0.15f, 0.13f),
		Weight = 1f,
		MaskCutoff = 0.33f,
		BumpBlur = 0.7f
	};

	public TransmissionSettingsData TransmissionSettings = new TransmissionSettingsData
	{
		Enabled = true,
		Weight = 1f,
		ShadowWeight = 1f,
		BumpDistortion = 0.1f,
		Falloff = 1f
	};

	[HideInInspector]
	public Texture2D SkinLut;

	[HideInInspector]
	public Shader DeferredTransmissionBlit;

	[HideInInspector]
	public Shader DeferredBlurredNormals;

	private Material m_deferredTransmissionBlitMaterial;

	private Material m_deferredBlurredNormalsMaterial;

	private Camera m_camera;

	private bool m_isTransmissionEnabled;

	private bool m_isScatteringEnabled;

	private CommandBuffer m_copyTransmission;

	private CommandBuffer m_renderBlurredNormals;

	private void Awake()
	{
		m_camera = GetComponent<Camera>();
	}

	private void Reset()
	{
		InitializeBuffers();
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
		InitializeBuffers();
	}

	private void OnDisable()
	{
		RemoveCommandBuffersFromCamera();
	}

	private void OnDestroy()
	{
		DestroyCommandBuffers();
	}

	public void Refresh()
	{
		bool flag = SkinSettings.Enabled;
		bool flag2 = TransmissionSettings.Enabled || flag;
		if (m_isTransmissionEnabled != flag2 || m_isScatteringEnabled != flag)
		{
			m_isScatteringEnabled = flag;
			m_isTransmissionEnabled = flag2;
			DestroyCommandBuffers();
			InitializeBuffers();
		}
		RefreshProperties();
	}

	private void InitializeBuffers()
	{
		m_isScatteringEnabled = SkinSettings.Enabled;
		m_isTransmissionEnabled = TransmissionSettings.Enabled || m_isScatteringEnabled;
		if (SkinSettings.Lut == null)
		{
			SkinSettings.Lut = SkinLut;
		}
		if ((m_isTransmissionEnabled || m_isScatteringEnabled) && m_camera != null && DeferredTransmissionBlit != null && m_copyTransmission == null)
		{
			int num = Shader.PropertyToID("_DeferredPlusBuffer");
			m_deferredTransmissionBlitMaterial = new Material(DeferredTransmissionBlit);
			m_deferredTransmissionBlitMaterial.hideFlags = HideFlags.HideAndDontSave;
			m_copyTransmission = new CommandBuffer();
			m_copyTransmission.name = "AlloyCopyTransmission";
			if (!m_isScatteringEnabled)
			{
				m_copyTransmission.GetTemporaryRT(num, -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
				m_copyTransmission.Blit(BuiltinRenderTextureType.CameraTarget, num, m_deferredTransmissionBlitMaterial);
				m_copyTransmission.ReleaseTemporaryRT(num);
			}
			else
			{
				m_copyTransmission.SetGlobalTexture("_DeferredTransmissionBuffer", BuiltinRenderTextureType.CameraTarget);
				int width = Screen.width / 2;
				int height = Screen.height / 2;
				int num2 = Shader.PropertyToID("_DeferredBlurredNormalPingBuffer");
				int num3 = Shader.PropertyToID("_DeferredBlurredNormalPongBuffer");
				m_deferredBlurredNormalsMaterial = new Material(DeferredBlurredNormals);
				m_deferredBlurredNormalsMaterial.hideFlags = HideFlags.HideAndDontSave;
				m_renderBlurredNormals = new CommandBuffer();
				m_renderBlurredNormals.name = "AlloyBlurNormals";
				m_renderBlurredNormals.GetTemporaryRT(num, -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
				m_renderBlurredNormals.GetTemporaryRT(num2, width, height, 0, FilterMode.Point, RenderTextureFormat.ARGBHalf);
				m_renderBlurredNormals.GetTemporaryRT(num3, width, height, 0, FilterMode.Point, RenderTextureFormat.ARGBHalf);
				m_renderBlurredNormals.Blit(BuiltinRenderTextureType.GBuffer2, num2, m_deferredBlurredNormalsMaterial, 0);
				m_renderBlurredNormals.Blit(num2, num3, m_deferredBlurredNormalsMaterial, 1);
				m_renderBlurredNormals.Blit(num3, num2, m_deferredBlurredNormalsMaterial, 2);
				m_renderBlurredNormals.Blit(num2, num, m_deferredBlurredNormalsMaterial, 3);
				m_renderBlurredNormals.ReleaseTemporaryRT(num);
				m_renderBlurredNormals.ReleaseTemporaryRT(num2);
				m_renderBlurredNormals.ReleaseTemporaryRT(num3);
			}
		}
		m_camera.depthTextureMode |= DepthTextureMode.Depth;
		if (m_copyTransmission != null && !CameraHasCommandBuffer(CameraEvent.AfterGBuffer, "AlloyCopyTransmission"))
		{
			m_camera.AddCommandBuffer(CameraEvent.AfterGBuffer, m_copyTransmission);
		}
		if (m_renderBlurredNormals != null && !CameraHasCommandBuffer(CameraEvent.BeforeLighting, "AlloyBlurNormals"))
		{
			m_camera.AddCommandBuffer(CameraEvent.BeforeLighting, m_renderBlurredNormals);
		}
		RefreshProperties();
	}

	private void RefreshProperties()
	{
		if (m_isTransmissionEnabled || m_isScatteringEnabled)
		{
			float x = ((!m_isTransmissionEnabled) ? 0f : Mathf.GammaToLinearSpace(TransmissionSettings.Weight));
			Shader.SetGlobalVector("_DeferredTransmissionParams", new Vector4(x, TransmissionSettings.Falloff, TransmissionSettings.BumpDistortion, TransmissionSettings.ShadowWeight));
			if (m_isScatteringEnabled)
			{
				float num = 1f / Mathf.Tan((float)Math.PI / 360f * m_camera.fieldOfView);
				float x2 = 0.15f * num;
				float y = 100f * num;
				Shader.SetGlobalVector("_DeferredBlurredNormalsParams", new Vector2(x2, y));
				Shader.SetGlobalTexture("_DeferredSkinLut", SkinSettings.Lut);
				Shader.SetGlobalVector("_DeferredSkinParams", new Vector3(SkinSettings.Weight, 1f / SkinSettings.MaskCutoff, SkinSettings.BumpBlur));
				Shader.SetGlobalVector("_DeferredSkinColorBleedAoWeights", SkinSettings.AoColorBleed);
				Shader.SetGlobalVector("_DeferredSkinTransmissionAbsorption", SkinSettings.Absorption);
			}
		}
	}

	private void DestroyCommandBuffers()
	{
		RemoveCommandBuffersFromCamera();
		m_copyTransmission = null;
		m_renderBlurredNormals = null;
		if (m_deferredTransmissionBlitMaterial != null)
		{
			UnityEngine.Object.DestroyImmediate(m_deferredTransmissionBlitMaterial);
			m_deferredTransmissionBlitMaterial = null;
		}
		if (m_deferredBlurredNormalsMaterial != null)
		{
			UnityEngine.Object.DestroyImmediate(m_deferredBlurredNormalsMaterial);
			m_deferredBlurredNormalsMaterial = null;
		}
	}

	private bool CameraHasCommandBuffer(CameraEvent evt, string name)
	{
		CommandBuffer[] commandBuffers = m_camera.GetCommandBuffers(evt);
		foreach (CommandBuffer commandBuffer in commandBuffers)
		{
			if (commandBuffer.name == name)
			{
				return true;
			}
		}
		return false;
	}

	private void RemoveCommandBuffersFromCamera()
	{
		if (m_copyTransmission != null)
		{
			m_camera.RemoveCommandBuffer(CameraEvent.AfterGBuffer, m_copyTransmission);
		}
		if (m_renderBlurredNormals != null)
		{
			m_camera.RemoveCommandBuffer(CameraEvent.BeforeLighting, m_renderBlurredNormals);
		}
	}
}
