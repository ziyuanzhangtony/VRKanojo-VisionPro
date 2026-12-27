using UnityEngine;

public class Billboard : MonoBehaviour
{
	public Vector3 offset;

	public bool pitchLock;

	private Quaternion offsetQtn;

	private void Awake()
	{
		offsetQtn = Quaternion.Euler(offset);
	}

	private void OnValidate()
	{
		offsetQtn = Quaternion.Euler(offset);
	}

	private void LateUpdate()
	{
		Vector3 forward = Camera.main.transform.position - base.transform.position;
		if (pitchLock)
		{
			forward.y = 0f;
		}
		Quaternion quaternion = Quaternion.LookRotation(forward);
		base.transform.rotation = quaternion * offsetQtn;
	}
}
