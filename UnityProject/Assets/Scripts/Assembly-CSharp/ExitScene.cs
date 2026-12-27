using Manager;
using UnityEngine;
using VRKanojo;
using VRKanojo.Utils;

public class ExitScene : MonoBehaviour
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
	private Canvas Canvas_;

	[SerializeField]
	private float waitTime = 2f;

	[SerializeField]
	private VRCameraFade VRCameraFade_;

	private State state;

	private void Start()
	{
		state = State.Fade;
		if ((bool)Singleton<Scene>.Instance)
		{
			Singleton<Scene>.Instance.SetCameraRigPos(new Vector3(0f, 0f, 0f));
			Singleton<Scene>.Instance.SetCameraRigRot(new Vector3(0f, 0f, 0f));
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
		}
	}

	private void Update()
	{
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
			courseTime = Mathf.Min(courseTime + Time.deltaTime, waitTime);
			if (courseTime == waitTime)
			{
				Singleton<Manager.Sound>.Instance.StopBGM(2f);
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
				Application.Quit();
			}
			break;
		case State.End2:
			break;
		}
	}
}
