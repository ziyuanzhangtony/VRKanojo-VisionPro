using ADVSystem;
using UnityEngine;

public class TouchHeadController : MonoBehaviour
{
	private float OverReActionPower;

	private void OnTriggerStay(Collider otherCollider)
	{
		if (otherCollider.gameObject.layer != LayerMask.NameToLayer("TouchCollider"))
		{
			return;
		}
		Singleton<CommandController>.Instance.VRMassageController_.SetMassageOnBody(true);
		string text = otherCollider.name;
		switch (Singleton<CommandController>.Instance.VRMassageController_.GetEventCase())
		{
		case 1:
			break;
		case 2:
			break;
		case 3:
			switch (text)
			{
			case "TouchCollider_FootR":
				OverReActionPower += Time.deltaTime;
				if (1.5f < OverReActionPower)
				{
					OverReActionPower = 0f;
					Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(100);
				}
				break;
			case "TouchCollider_FootL":
				OverReActionPower += Time.deltaTime;
				if (1.5f < OverReActionPower)
				{
					OverReActionPower = 0f;
					Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(101);
				}
				break;
			case "TouchCollider_SiriL":
			case "TouchCollider_SiriR":
				OverReActionPower += Time.deltaTime;
				if (1.5f < OverReActionPower)
				{
					OverReActionPower = 0f;
					Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(102);
				}
				break;
			}
			break;
		}
	}

	private void OnTriggerEnter(Collider otherCollider)
	{
		if (otherCollider.gameObject.layer != LayerMask.NameToLayer("TouchCollider"))
		{
			return;
		}
		Singleton<CommandController>.Instance.VRMassageController_.SetMassageOnBody(true);
		string text = otherCollider.name;
		OverReActionPower = 0f;
		if (!Singleton<CommandController>.Instance)
		{
			return;
		}
		switch (Singleton<CommandController>.Instance.VRMassageController_.GetEventCase())
		{
		case 1:
			break;
		case 2:
			break;
		case 3:
			switch (text)
			{
			case "TouchCollider_ShoulderR":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(0);
				break;
			case "TouchCollider_ShoulderL":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(1);
				break;
			case "TouchCollider_KosiR":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(2);
				break;
			case "TouchCollider_KosiL":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(3);
				break;
			case "TouchCollider_FootR":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(4);
				break;
			case "TouchCollider_FootL":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(5);
				break;
			case "TouchCollider_SiriR":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(6);
				break;
			case "TouchCollider_SiriL":
				Singleton<CommandController>.Instance.VRMassageController_.MassageReAction(7);
				break;
			}
			break;
		}
	}

	private void OnTriggerExit(Collider otherCollider)
	{
		if (otherCollider.gameObject.layer == LayerMask.NameToLayer("TouchCollider"))
		{
			Singleton<CommandController>.Instance.VRMassageController_.SetMassageOnBody(false);
			OverReActionPower = 0f;
		}
	}
}
