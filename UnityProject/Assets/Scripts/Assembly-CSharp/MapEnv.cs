using System.Collections;
using Manager;
using UnityEngine;

public class MapEnv : MonoBehaviour
{
	private IEnumerator Start()
	{
		yield return new WaitWhile(() => !Singleton<Manager.Sound>.IsInstance());
		yield return new WaitWhile(() => Manager.Sound.Mixer_ == null);
		AudioSource audio = GetComponent<AudioSource>();
		audio.outputAudioMixerGroup = Manager.Sound.Mixer_.FindMatchingGroups(Manager.Sound.Type.ENV.ToString())[0];
		audio.Play();
		Object.Destroy(this);
	}
}
