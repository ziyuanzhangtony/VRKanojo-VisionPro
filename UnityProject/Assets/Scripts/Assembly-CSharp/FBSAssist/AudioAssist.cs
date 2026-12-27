using UnityEngine;

namespace FBSAssist
{
	public class AudioAssist
	{
		private float beforeVolume;

		private float RMS(ref float[] samples)
		{
			float num = 0f;
			for (int i = 0; i < samples.Length; i++)
			{
				num += samples[i] * samples[i];
			}
			num /= (float)samples.Length;
			return Mathf.Sqrt(num);
		}

		public float GetAudioWaveValue(AudioSource audioSource, byte type = 0, float correct = 2f)
		{
			float result = 0f;
			if (!audioSource.clip)
			{
				return result;
			}
			if (audioSource.isPlaying)
			{
				float[] samples = new float[1024];
				float num = 0f;
				float max = 1f;
				int num2 = audioSource.clip.samples * audioSource.clip.channels - audioSource.timeSamples;
				if (num2 <= 1024)
				{
					return result;
				}
				audioSource.clip.GetData(samples, audioSource.timeSamples);
				num = RMS(ref samples);
				float num3 = Mathf.Clamp(num * correct, 0f, max);
				result = ((!(num3 < beforeVolume)) ? ((num3 + beforeVolume) * 0.5f) : (num3 * 0.2f + beforeVolume * 0.8f));
				beforeVolume = num3;
			}
			return result;
		}
	}
}
