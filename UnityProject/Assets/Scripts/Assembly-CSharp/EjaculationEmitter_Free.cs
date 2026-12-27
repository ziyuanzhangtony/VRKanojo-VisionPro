using Manager;
using UnityEngine;

public class EjaculationEmitter_Free : MonoBehaviour
{
	public GameObject[] original;

	[Range(-180f, 0f)]
	public float directionMin;

	[Range(0f, 180f)]
	public float directionMax;

	[Range(-180f, 0f)]
	public float elevationMin;

	[Range(0f, 180f)]
	public float elevationMax;

	public float speedMin = 1f;

	public float speedMax = 1f;

	public int emitNum = 1;

	public Transform setParent;

	public float interval = 0.25f;

	private float timer;

	[SerializeField]
	private VK_H_Houshi_Sonyu h;

	private void Start()
	{
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
		}
		float num = VK_Input.H_FreeEjaculation();
		if (timer <= 0f && num > 0f)
		{
			Emit(num);
		}
	}

	private void Emit(float input)
	{
		for (int i = 0; i < emitNum; i++)
		{
			float y = Random.Range(directionMin, directionMax);
			float x = Random.Range(elevationMin, elevationMax);
			float num = Mathf.Lerp(speedMin, speedMax, input);
			Quaternion quaternion = base.transform.rotation * Quaternion.Euler(x, y, 0f);
			Vector3 velocity = quaternion * Vector3.forward * num;
			int num2 = Random.Range(0, original.Length);
			GameObject gameObject = Object.Instantiate(original[num2]);
			gameObject.SetActive(true);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.rotation = base.transform.rotation;
			gameObject.transform.SetParent(setParent);
			Rigidbody[] componentsInChildren = gameObject.GetComponentsInChildren<Rigidbody>();
			Rigidbody[] array = componentsInChildren;
			foreach (Rigidbody rigidbody in array)
			{
				rigidbody.velocity = velocity;
			}
			RigidBrake[] componentsInChildren2 = gameObject.GetComponentsInChildren<RigidBrake>();
			RigidBrake[] array2 = componentsInChildren2;
			foreach (RigidBrake rigidBrake in array2)
			{
				rigidBrake.SetH(h);
			}
		}
		timer = interval;
	}
}
