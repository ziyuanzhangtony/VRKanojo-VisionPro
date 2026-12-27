using UnityEngine;

[ExecuteInEditMode]
public class WaterFog : MonoBehaviour
{
	protected MeshRenderer waterFogObj;

	public Material FogMaterial;

	private float scaleFactor = 1f;

	private void OnEnable()
	{
		waterFogObj = base.gameObject.GetComponent<MeshRenderer>();
		if (waterFogObj == null)
		{
			Debug.LogError("Volume Fog Object must have a MeshRenderer Component!");
		}
		if (Camera.main.depthTextureMode == DepthTextureMode.None)
		{
			Camera.main.depthTextureMode = DepthTextureMode.Depth;
		}
		waterFogObj.material = FogMaterial;
	}

	private void Update()
	{
		float num = (base.transform.lossyScale.x + base.transform.lossyScale.y + base.transform.lossyScale.z) / 6f;
		Material material = ((!Application.isPlaying) ? waterFogObj.sharedMaterial : waterFogObj.material);
		if ((bool)material)
		{
			material.SetVector("FogParam", new Vector4(base.transform.position.x, base.transform.position.y, base.transform.position.z, num * scaleFactor));
		}
	}
}
