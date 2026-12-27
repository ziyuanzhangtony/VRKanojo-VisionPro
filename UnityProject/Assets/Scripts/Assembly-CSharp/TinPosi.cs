using UnityEngine;
using UnityEngine.XR;

public class TinPosi : MonoBehaviour
{
	public Transform tinRoot;

	public float rate = 1f;

	private Quaternion camDef;

	private Quaternion tinDef;

	public float maxX = 10f;

	public float minX = -10f;

	public float maxY = 10f;

	public float minY = -10f;

	private void Start()
	{
	}

	public void Setup(Transform tinRoot)
	{
		this.tinRoot = tinRoot;
		tinDef = tinRoot.rotation;
		camDef = InputTracking.GetLocalRotation(XRNode.Head);
	}

	private void OnEnable()
	{
		if (tinRoot != null)
		{
			tinDef = tinRoot.rotation;
			camDef = InputTracking.GetLocalRotation(XRNode.Head);
		}
	}

	private void LateUpdate()
	{
		if (!(tinRoot == null))
		{
			Quaternion localRotation = InputTracking.GetLocalRotation(XRNode.Head);
			Vector3 euler = (Quaternion.Inverse(camDef) * localRotation).eulerAngles * rate;
			euler.x = Mathf.DeltaAngle(0f, euler.x);
			euler.y = Mathf.DeltaAngle(0f, euler.y);
			euler.z = 0f;
			euler.x = Mathf.Clamp(euler.x, minX, maxX);
			euler.y = Mathf.Clamp(euler.y, minY, maxY);
			tinRoot.rotation = tinDef * Quaternion.Euler(euler);
		}
	}
}
