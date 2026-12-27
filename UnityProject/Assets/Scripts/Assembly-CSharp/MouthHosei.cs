using UnityEngine;

public class MouthHosei : MonoBehaviour
{
	public SkinnedMeshRenderer skinnedMeshRenderer;

	public Transform jowHosei;

	public float jowXRote = 5f;

	public float jowXVoiceEndRote = 5f;

	private bool jowVoiceEndFlag;

	private float jowhosei;

	private float jowNowhosei;

	public float jowParameter;

	public Transform leftEraHosei;

	public Transform rightEraHosei;

	public Transform leftHohoHosei;

	public Transform rightHohoHosei;

	public Transform leftMouthHosei;

	public Transform rightMouthHosei;

	private float timeCount;

	private float randValue;

	private float voiceVolume;

	private float jowRandValue;

	private float jowNowValue;

	private void Update()
	{
		timeCount += Time.deltaTime;
		if (0.2f < timeCount)
		{
			timeCount = 0f;
			jowRandValue = Random.Range(0f, 1f);
		}
		if (voiceVolume < 0.1f)
		{
			jowRandValue = 0f;
		}
		randValue = voiceVolume * 0.01f;
		randValue = Mathf.Min(1f, randValue);
		float num = Mathf.Lerp(0.0205f, 0.0094f, randValue);
		float y = Mathf.Lerp(0.0058f, 0.0154f, randValue);
		float z = Mathf.Lerp(0.10052f, 0.108f, randValue);
		float value = Mathf.Lerp(0f, 100f, randValue);
		if (voiceVolume < 0.1f)
		{
			jowNowValue = Mathf.Lerp(jowNowValue, 1f, 0.2f);
			if (!jowVoiceEndFlag)
			{
				jowhosei = Mathf.Lerp(0f, -2f, jowNowValue);
				if (-1.9f >= jowhosei)
				{
					jowVoiceEndFlag = true;
				}
			}
			else
			{
				jowhosei = Mathf.Lerp(jowhosei, 0f, 0.2f);
			}
		}
		else
		{
			jowVoiceEndFlag = false;
			jowNowValue = Mathf.Lerp(jowNowValue, jowRandValue, 0.5f);
			jowhosei = Mathf.Lerp(jowhosei, jowXRote, jowNowValue);
		}
		jowNowhosei = Mathf.Lerp(jowNowhosei, jowhosei, jowParameter);
		if ((bool)leftMouthHosei)
		{
			leftMouthHosei.localPosition = new Vector3(0f - num, leftMouthHosei.localPosition.y, leftMouthHosei.localPosition.z);
		}
		if ((bool)rightMouthHosei)
		{
			rightMouthHosei.localPosition = new Vector3(num, rightMouthHosei.localPosition.y, rightMouthHosei.localPosition.z);
		}
		if ((bool)leftHohoHosei)
		{
			leftHohoHosei.localPosition = new Vector3(leftHohoHosei.localPosition.x, y, z);
		}
		if ((bool)rightHohoHosei)
		{
			rightHohoHosei.localPosition = new Vector3(rightHohoHosei.localPosition.x, y, z);
		}
		if ((bool)skinnedMeshRenderer)
		{
			skinnedMeshRenderer.SetBlendShapeWeight(20, value);
		}
		if ((bool)jowHosei)
		{
			jowHosei.localEulerAngles = new Vector3(jowNowhosei, 0f, 0f);
		}
	}

	public void SetVolume(float _volume)
	{
		voiceVolume = _volume;
	}
}
