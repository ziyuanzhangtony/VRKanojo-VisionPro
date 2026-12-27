using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojo;
using VRKanojo.Utils;

public class LogoScene : BaseLoader
{
	private enum State
	{
		Fade = 0,
		FadeNow = 1,
		Wait = 2,
		End = 3,
		End2 = 4
	}

	private float courseTime;

	[SerializeField]
	private bool recenterFlag;

	[SerializeField]
	private Canvas Canvas_;

	[SerializeField]
	private float waitTime = 2f;

	[SerializeField]
	private VRCameraFade VRCameraFade_;

	[SerializeField]
	private string nextScenes_;

	private State state;

	protected override void Awake()
	{
	}

	private void Start()
	{
		if ((bool)Singleton<Manager.Scene>.Instance)
		{
			if (null == Singleton<Manager.Scene>.Instance.CameraRig_)
			{
				Singleton<Manager.Scene>.Instance.InitCameraRig();
			}
			Debug.Log("OVRManager.instance.trackingOriginType," + OVRManager.instance.trackingOriginType);
		}
		state = State.Fade;
		if (Singleton<VRCamera>.IsInstance())
		{
			if (null != Canvas_)
			{
				Canvas_.worldCamera = Camera.main;
			}
			if (null == VRCameraFade_)
			{
				VRCameraFade_ = Camera.main.GetComponent<VRCameraFade>();
			}
			ConfigEffector component = Camera.main.GetComponent<ConfigEffector>();
			if (null != component)
			{
				component.EffectAllDisable();
			}
			else
			{
				Debug.Log("___Non ConfigEffector");
			}
			if (recenterFlag && (bool)Singleton<VRCamera>.Instance)
			{
				Singleton<VRCamera>.Instance.VRDeviceReCenter();
			}
		}
	}

	protected override void Update()
	{
		base.Update();
		SetPosition();
		switch (state)
		{
		case State.Fade:
			courseTime = 0f;
			state = State.FadeNow;
			if (null != VRCameraFade_)
			{
				VRCameraFade_.FadeIn(false);
			}
			break;
		case State.FadeNow:
			if (null != VRCameraFade_ && !VRCameraFade_.IsFading)
			{
				state = State.Wait;
			}
			break;
		case State.Wait:
			if (VK_Input.DecisionDown)
			{
				waitTime = 0f;
			}
			courseTime = Mathf.Min(courseTime + Time.deltaTime, waitTime);
			if (courseTime == waitTime)
			{
				if (null != VRCameraFade_)
				{
					VRCameraFade_.FadeOut(false);
				}
				state = State.End;
			}
			break;
		case State.End:
			if (null != VRCameraFade_ && !VRCameraFade_.IsFading)
			{
				state = State.End2;
				SceneManager.LoadScene(nextScenes_, LoadSceneMode.Single);
			}
			break;
		case State.End2:
			break;
		}
	}

	private void SetPosition()
	{
		Transform transform = Camera.main.transform;
		float y = Mathf.Lerp(Canvas_.transform.position.y, transform.position.y - 1.5f, 0.1f);
		Canvas_.transform.position = new Vector3(Canvas_.transform.position.x, y, Canvas_.transform.position.z);
	}
}
