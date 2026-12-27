using Manager;
using UnityEngine;

namespace CustomSurfaceRender.Water
{
	[ExecuteInEditMode]
	public class WaterBase : MonoBehaviour
	{
		public Material sharedMaterial;

		public bool edgeBlend = true;

		public int waterQuality;

		public ParticleSystem oBathRoomSteamParticle;

		public void UpdateShader()
		{
			if (4 <= waterQuality)
			{
				sharedMaterial.shader.maximumLOD = 501;
			}
			else if (2 <= waterQuality)
			{
				sharedMaterial.shader.maximumLOD = 301;
			}
			else
			{
				sharedMaterial.shader.maximumLOD = 201;
			}
			if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
			{
				edgeBlend = false;
			}
			if (edgeBlend)
			{
				Shader.EnableKeyword("WATER_EDGEBLEND_ON");
				Shader.DisableKeyword("WATER_EDGEBLEND_OFF");
				if ((bool)Camera.main)
				{
					Camera.main.depthTextureMode |= DepthTextureMode.Depth;
				}
			}
			else
			{
				Shader.EnableKeyword("WATER_EDGEBLEND_OFF");
				Shader.DisableKeyword("WATER_EDGEBLEND_ON");
			}
		}

		public void WaterTileBeingRendered(Transform tr, Camera currentCam)
		{
			if ((bool)currentCam && edgeBlend)
			{
				currentCam.depthTextureMode |= DepthTextureMode.Depth;
			}
		}

		public void Update()
		{
			if ((bool)sharedMaterial)
			{
				if (Manager.Config.ImageEffectData.Quality_ != waterQuality)
				{
					ChangeQuality();
				}
				UpdateShader();
			}
		}

		private void ChangeQuality()
		{
			waterQuality = Manager.Config.ImageEffectData.Quality_;
			if (oBathRoomSteamParticle != null)
			{
				if (1 <= waterQuality)
				{
					oBathRoomSteamParticle.Play();
				}
				else
				{
					oBathRoomSteamParticle.Stop();
				}
			}
		}
	}
}
