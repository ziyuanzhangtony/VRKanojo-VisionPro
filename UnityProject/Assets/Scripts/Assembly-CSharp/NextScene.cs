using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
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
	private float waitTime = 2f;

	[SerializeField]
	private string nextScenes_;

	private State state;

	private void Start()
	{
		state = State.Fade;
		if (Singleton<Manager.Scene>.IsInstance())
		{
			Singleton<Manager.Scene>.Instance.SetCameraRigPos(Vector3.zero);
			Singleton<Manager.Scene>.Instance.SetCameraRigRot(Vector3.zero);
		}
	}

	private void Update()
	{
		switch (state)
		{
		case State.Fade:
			courseTime = 0f;
			state = State.FadeNow;
			Singleton<Manager.Scene>.Instance.StartFade(1, Color.white, 0.5f);
			break;
		case State.FadeNow:
			if (!Singleton<Manager.Scene>.Instance.IsFadeNow)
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
				Singleton<Manager.Scene>.Instance.StartFade(0, Color.white, 0.5f);
				state = State.End;
			}
			break;
		case State.End:
			if (!Singleton<Manager.Scene>.Instance.IsFadeNow)
			{
				state = State.End2;
				SceneManager.LoadScene(nextScenes_, LoadSceneMode.Single);
			}
			break;
		case State.End2:
			break;
		}
	}
}
