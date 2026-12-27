using UnityEngine;
using UnityStandardAssets.CinematicEffects;
using UnityStandardAssets.ImageEffects;
using VRKanojo.Utils;

namespace VRKanojo
{
	[RequireComponent(typeof(SSAOPro))]
	[RequireComponent(typeof(SunShafts))]
	[RequireComponent(typeof(AntiAliasing))]
	[RequireComponent(typeof(LensAberrations))]
	[RequireComponent(typeof(Bloom))]
	[RequireComponent(typeof(TonemappingColorGrading))]
	[RequireComponent(typeof(ColorSuite))]
	[RequireComponent(typeof(AlloyDeferredRendererPlus))]
	[RequireComponent(typeof(VREyeRaycaster))]
	[RequireComponent(typeof(VRInput))]
	[RequireComponent(typeof(Reticle))]
	[RequireComponent(typeof(VRCameraFade))]
	[RequireComponent(typeof(ConfigEffector))]
	public class InitCamera : MonoBehaviour
	{
	}
}
