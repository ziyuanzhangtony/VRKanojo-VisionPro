using UnityEngine;

public class DistansScale : MonoBehaviour
{
	[SerializeField]
	private Vector3 baseScale = Vector3.one;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.localScale = baseScale * GetDistance();
		Transform target = Camera.main.transform;
		base.transform.LookAt(target);
	}

	private float GetDistance()
	{
		return (base.transform.position - Camera.main.transform.position).magnitude;
	}
}
