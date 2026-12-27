using UnityEngine;

namespace VRKanojoTouch
{
	internal class Log2D
	{
		public float time;

		public Vector2 pos;

		public Log2D(Vector2 pos)
		{
			this.pos = pos;
			time = 0f;
		}

		public void Update()
		{
			time += Time.deltaTime;
		}
	}
}
