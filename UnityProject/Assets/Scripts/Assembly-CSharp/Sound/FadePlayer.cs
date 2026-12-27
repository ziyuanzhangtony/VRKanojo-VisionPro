using UnityEngine;

namespace Sound
{
	public class FadePlayer
	{
		public class State
		{
			protected FadePlayer player;

			public State(FadePlayer player)
			{
				this.player = player;
			}

			public virtual void Play()
			{
			}

			public virtual void Pause()
			{
			}

			public virtual void Stop()
			{
			}

			public virtual bool Update()
			{
				return true;
			}
		}

		public class Wait : State
		{
			public Wait(FadePlayer player)
				: base(player)
			{
			}

			public override void Play()
			{
				if (player.fadeInTime > 0f)
				{
					player.state = new FadeIn(player);
				}
				else
				{
					player.state = new Playing(player);
				}
			}
		}

		public class FadeIn : State
		{
			private float t;

			public FadeIn(FadePlayer player)
				: base(player)
			{
				player.audio.Play();
				player.audio.volume = 0f;
			}

			public override void Pause()
			{
				player.state = new Paused(player, this);
			}

			public override void Stop()
			{
				player.state = new FadeOut(player);
			}

			public override bool Update()
			{
				t += Time.deltaTime;
				player.audio.volume = Mathf.Lerp(0f, player.currentVolume, t / player.fadeInTime);
				if (t >= player.fadeInTime)
				{
					player.state = new Playing(player);
					return true;
				}
				return false;
			}
		}

		public class Playing : State
		{
			public Playing(FadePlayer player)
				: base(player)
			{
				if (!player.audio.isPlaying)
				{
					player.audio.Play();
				}
			}

			public override void Pause()
			{
				player.state = new Paused(player, this);
			}

			public override void Stop()
			{
				player.state = new FadeOut(player);
			}
		}

		public class Paused : State
		{
			private State preState;

			public Paused(FadePlayer player, State preState)
				: base(player)
			{
				this.preState = preState;
				player.audio.Pause();
			}

			public override void Stop()
			{
				player.audio.Stop();
				player.state = new Wait(player);
			}

			public override void Play()
			{
				player.state = preState;
				player.audio.Play();
			}
		}

		public class FadeOut : State
		{
			private float t;

			public FadeOut(FadePlayer player)
				: base(player)
			{
				player.currentVolume = player.audio.volume;
			}

			public override void Pause()
			{
				player.state = new Paused(player, this);
			}

			public override bool Update()
			{
				t += Time.deltaTime;
				player.audio.volume = player.currentVolume * (1f - t / player.fadeOutTime);
				if (t >= player.fadeOutTime)
				{
					player.audio.volume = 0f;
					player.audio.Stop();
					player.state = new Wait(player);
					return true;
				}
				return false;
			}
		}

		public float currentVolume = 1f;

		private GameObject obj;

		private State state;

		private float fadeInTime;

		private float fadeOutTime;

		public AudioSource audio
		{
			get
			{
				return obj.GetComponent<AudioSource>();
			}
		}

		public State NowState
		{
			get
			{
				return state;
			}
		}

		public FadePlayer(float currentVolume, GameObject root)
		{
			obj = root;
			this.currentVolume = currentVolume;
			state = new Wait(this);
		}

		public void Destory()
		{
			Object.Destroy(obj);
		}

		public void Play(float fadeTime = 0f)
		{
			obj.name = "Playing";
			fadeInTime = fadeTime;
			state.Play();
		}

		public void Pause()
		{
			obj.name = "Pausing";
			state.Pause();
		}

		public void Stop(float fadeTime)
		{
			obj.name = "FadeOut";
			fadeOutTime = fadeTime;
			state.Stop();
		}

		public void Update()
		{
			state.Update();
		}
	}
}
