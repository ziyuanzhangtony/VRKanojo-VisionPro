using UnityEngine;

public class LighterController : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem lighter_;

	[SerializeField]
	private Rigidbody lighterRigidbody_;

	[SerializeField]
	private Vector3 defaultPos_;

	[SerializeField]
	private Quaternion defaultRot_;

	private void Awake()
	{
		defaultPos_ = base.transform.localPosition;
		defaultRot_ = base.transform.localRotation;
	}

	private void Update()
	{
		if (base.transform.localPosition.y < 0.012f)
		{
			SetDefaultPosRot();
		}
	}

	public void LighterPlayStop(bool flag_)
	{
		if (null != lighter_)
		{
			if (flag_)
			{
				lighter_.Play();
			}
			else
			{
				lighter_.Stop();
			}
		}
	}

	private void SetDefaultPosRot()
	{
		if (null != lighterRigidbody_)
		{
			lighterRigidbody_.ResetCenterOfMass();
			lighterRigidbody_.ResetInertiaTensor();
		}
		base.transform.localPosition = new Vector3(defaultPos_.x, defaultPos_.y, defaultPos_.z);
		base.transform.localRotation = new Quaternion(defaultRot_.x, defaultRot_.y, defaultRot_.z, defaultRot_.w);
	}
}
