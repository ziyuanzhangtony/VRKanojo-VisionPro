using UnityEngine;

public class ReflectionProbeHelper : MonoBehaviour
{
	[ExecuteInEditMode]
	public bool RenderProbe;

	public float RayLength = 100f;

	public float RenderDelay = 0.1f;

	private float curTime;

	private ReflectionProbe probe;

	private void Awake()
	{
		probe = GetComponent<ReflectionProbe>();
	}

	private void Update()
	{
		if (!RenderProbe)
		{
			return;
		}
		RaycastHit hitInfo;
		float num = ((!Physics.Raycast(Camera.main.transform.position, Vector3.down, out hitInfo, RayLength)) ? 0f : hitInfo.point.y);
		float y = num - (Camera.main.transform.position.y - num);
		base.transform.position = new Vector3(Camera.main.transform.position.x, y, Camera.main.transform.position.z);
		if ((bool)probe)
		{
			curTime += Time.deltaTime;
			if (curTime > RenderDelay)
			{
				probe.RenderProbe();
				curTime = 0f;
			}
		}
	}
}
