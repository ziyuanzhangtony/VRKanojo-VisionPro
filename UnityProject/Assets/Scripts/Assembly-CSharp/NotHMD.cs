using UnityEngine;

public class NotHMD : BaseLoader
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

	private State state;

	private void Start()
	{
		state = State.Fade;
	}

	protected override void Update()
	{
		base.Update();
		switch (state)
		{
		case State.Fade:
			courseTime = 0f;
			state = State.FadeNow;
			break;
		case State.FadeNow:
			state = State.Wait;
			break;
		case State.Wait:
			courseTime = Mathf.Min(courseTime + Time.deltaTime, waitTime);
			if (courseTime == waitTime)
			{
				state = State.End;
			}
			break;
		case State.End:
			state = State.End2;
			break;
		case State.End2:
			break;
		}
	}
}
