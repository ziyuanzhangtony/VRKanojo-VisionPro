using UnityEngine;

internal class OVRMRDirectCompositionCameraManager : MonoBehaviour
{
	public GameObject cameraFrameGameObj;

	private Material cameraFrameMaterial;

	private void OnPreRender()
	{
		if ((bool)cameraFrameGameObj)
		{
			if (cameraFrameMaterial == null)
			{
				cameraFrameMaterial = cameraFrameGameObj.GetComponent<MeshRenderer>().material;
			}
			cameraFrameMaterial.SetFloat("_Visible", 1f);
			cameraFrameMaterial.SetFloat("_ChromaAlphaCutoff", OVRMixedReality.directCompositionChromaAlphaCutoff);
			cameraFrameMaterial.SetFloat("_ChromaToleranceA", OVRMixedReality.directCompositionChromaToleranceA);
			cameraFrameMaterial.SetFloat("_ChromaToleranceB", OVRMixedReality.directCompositionChromaToleranceB);
			cameraFrameMaterial.SetFloat("_ChromaShadows", OVRMixedReality.directCompositionChromaShadows);
		}
	}

	private void OnPostRender()
	{
		if ((bool)cameraFrameGameObj)
		{
			Debug.Assert(cameraFrameMaterial);
			cameraFrameMaterial.SetFloat("_Visible", 0f);
		}
	}
}
