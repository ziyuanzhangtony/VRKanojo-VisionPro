using UnityEngine;
using Valve.VR;

[RequireComponent(typeof(AudioListener))]
public class SteamVR_Ears : MonoBehaviour
{
	public SteamVR_Camera vrcam;

	private bool usingSpeakers;

	private Quaternion offset;

	private void OnNewPosesApplied()
	{
		Transform origin = vrcam.origin;
		Quaternion quaternion = ((!(origin != null)) ? Quaternion.identity : origin.rotation);
		base.transform.rotation = quaternion * offset;
	}

	private void OnEnable()
	{
		usingSpeakers = false;
		CXRSettings settings = OpenVR.Settings;
		if (settings != null)
		{
			EXRSettingsError peError = EXRSettingsError.None;
			if (settings.GetBool("steamvr", "usingSpeakers", ref peError))
			{
				usingSpeakers = true;
				float y = settings.GetFloat("steamvr", "speakersForwardYawOffsetDegrees", ref peError);
				offset = Quaternion.Euler(0f, y, 0f);
			}
		}
		if (usingSpeakers)
		{
			SteamVR_Events.NewPosesApplied.Listen(OnNewPosesApplied);
		}
	}

	private void OnDisable()
	{
		if (usingSpeakers)
		{
			SteamVR_Events.NewPosesApplied.Remove(OnNewPosesApplied);
		}
	}
}
