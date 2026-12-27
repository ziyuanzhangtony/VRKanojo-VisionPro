using UnityEngine;

public class RigidBrake : MonoBehaviour
{
	private Rigidbody rig;

	public float brake = 0.1f;

	public float lockTime = 1f;

	private float timer;

	private bool hitted;

	private float noLockTime = 0.1f;

	private VK_H_Houshi_Sonyu h;

	private void Start()
	{
		rig = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (!hitted && timer < noLockTime)
		{
			timer += Time.deltaTime;
		}
		else if (hitted && timer < lockTime)
		{
			timer += Time.deltaTime;
		}
	}

	private void OnCollisionEnter(Collision col)
	{
		if (!(timer < noLockTime))
		{
			if (h != null)
			{
				Vector3 v = Quaternion.Inverse(col.collider.transform.rotation) * rig.velocity;
				h.HitSperm(col.gameObject.name, v);
			}
			rig.velocity *= brake;
			hitted = true;
		}
	}

	private void OnCollisionStay(Collision col)
	{
		if (!(timer < noLockTime))
		{
			rig.velocity *= brake;
			hitted = true;
			if (timer >= lockTime)
			{
				Lock(col.collider.transform);
			}
		}
	}

	private void Lock(Transform lockTrans)
	{
		MortalObj component = base.transform.parent.GetComponent<MortalObj>();
		if (component != null)
		{
			component.Kill();
		}
	}

	public void SetH(VK_H_Houshi_Sonyu h)
	{
		this.h = h;
	}
}
