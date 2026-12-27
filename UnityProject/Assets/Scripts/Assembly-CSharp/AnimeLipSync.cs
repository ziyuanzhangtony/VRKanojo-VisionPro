using UnityEngine;

public class AnimeLipSync : MonoBehaviour
{
	public AudioSource audio;

	public Animator animator;

	public Transform AgoTrans_;

	public int layerNo;

	public string blendName = "Blend";

	private AudioVolumeAnalyzer analyser;

	public float volMin;

	public float volMax = 1f;

	public AnimationCurve volToMouth;

	private float volRateLerp;

	private float volRate;

	private float AgoLerpValue;

	private void Start()
	{
		analyser = new AudioVolumeAnalyzer();
		analyser.SetAudio(audio);
	}

	private void Update()
	{
		analyser.SetAudio(audio);
		float value = analyser.AnalyzeSound();
		float time = Mathf.InverseLerp(volMin, volMax, value);
		volRate = volToMouth.Evaluate(time);
		volRateLerp = Mathf.Lerp(volRateLerp, volRate, Time.deltaTime);
		animator.SetLayerWeight(layerNo, volRateLerp);
		animator.SetFloat(blendName, volRateLerp);
	}

	private void LateUpdate()
	{
		if (null != AgoTrans_)
		{
			AgoLerpValue = Mathf.Lerp(AgoLerpValue, volRate * 10f, Time.deltaTime);
			AgoTrans_.localEulerAngles = new Vector3(AgoLerpValue, 0f, 0f);
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		if (animator != null)
		{
			animator.SetLayerWeight(layerNo, 0f);
			animator.SetFloat(blendName, 0f);
		}
	}
}
