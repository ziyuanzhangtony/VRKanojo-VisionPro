using UnityEngine;
using UnityEngine.Events;
using net.krej.Singleton;

namespace net.krej.FPSCounter
{
	public class FramerateCounter : net.krej.Singleton.Singleton<FramerateCounter>
	{
		public float currentFrameRate;

		public UnityEvent onFramerateCalculated = new UnityEvent();

		private float updateRate = 1f;

		private float accum;

		private int frames;

		private float timeleft;

		private void Update()
		{
			timeleft -= Time.deltaTime;
			accum += Time.timeScale / Time.deltaTime;
			frames++;
			if ((double)timeleft <= 0.0)
			{
				StartNewInterval();
			}
		}

		private void StartNewInterval()
		{
			currentFrameRate = accum / (float)frames;
			ResetTimeLeft();
			accum = 0f;
			frames = 0;
			onFramerateCalculated.Invoke();
		}

		public void ResetTimeLeft()
		{
			timeleft = 1f / updateRate;
		}
	}
}
