using Manager;
using UnityEngine;
using VRKanojo;
using VRKanojoTouch;

public class MassageHeadTouch : MonoBehaviour
{
	[SerializeField]
	private MassageGrabbable MassageGrabbable_;

	[SerializeField]
	private Animator anim_;

	[SerializeField]
	private AudioClip m_clipA;

	private byte[] m_hapticsClipA;

	private TrackedController trackedController;

	private float vibrationTimer;

	private float vibrationInterval = 0.2f;

	private bool isMassageOnBody;

	private bool IsMassageOnBody
	{
		get
		{
			return isMassageOnBody;
		}
		set
		{
			isMassageOnBody = value;
		}
	}

	private void Start()
	{
		if (m_clipA != null)
		{
			m_hapticsClipA = TrackedController.AudioClipToVibrationData(m_clipA);
			vibrationInterval = m_clipA.length;
		}
	}

	private void Update()
	{
		if (vibrationTimer > 0f)
		{
			vibrationTimer -= Time.deltaTime;
		}
		if (IsMassageOnBody)
		{
			if (null != anim_)
			{
				anim_.Play("MassageAnim");
			}
			if (null != trackedController && vibrationTimer <= 0f)
			{
				trackedController.Vibration(m_hapticsClipA);
				vibrationTimer = vibrationInterval;
			}
		}
	}

	private void SetMassageOnBody(bool flag_)
	{
		if (flag_)
		{
			IsMassageOnBody = true;
			return;
		}
		IsMassageOnBody = false;
		if (null != anim_)
		{
			anim_.Play("Null");
		}
		if (null != trackedController)
		{
			trackedController.VibrationStop();
		}
	}

	private void OnTriggerStay(Collider otherCollider)
	{
		if (otherCollider.gameObject.layer != LayerMask.NameToLayer("TouchCollider"))
		{
			return;
		}
		SetMassageOnBody(true);
		if (!Singleton<Voice>.Instance.IsVoiceCheck() && null != MassageGrabbable_.GrabbedHand)
		{
			Hand.HANDEDNESS handedness = MassageGrabbable_.GrabbedHand.Handedness;
			trackedController = TrackedController.GetController(handedness);
			if (Random.Range(0, 3) == 1 && Singleton<InteractiveCommandController>.IsInstance())
			{
				Singleton<InteractiveCommandController>.Instance.InteractiveProc(otherCollider.name);
			}
		}
	}

	private void OnTriggerEnter(Collider otherCollider)
	{
	}

	private void OnTriggerExit(Collider otherCollider)
	{
		if (otherCollider.gameObject.layer == LayerMask.NameToLayer("TouchCollider"))
		{
			SetMassageOnBody(false);
		}
	}
}
