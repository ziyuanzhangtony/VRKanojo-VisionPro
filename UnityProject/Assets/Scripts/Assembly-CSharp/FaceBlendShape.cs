using UnityEngine;

public class FaceBlendShape : MonoBehaviour
{
	private FBSBlinkControl BlinkCtrlEx;

	public FBSBlinkControl BlinkCtrl;

	public FBSCtrlEyes EyesCtrl;

	public EyeLookController EyeLookController;

	[Range(0f, 1f)]
	public float EyeLookUpCorrect = 0.1f;

	[Range(0f, 1f)]
	public float EyeLookDownCorrect = 0.3f;

	[Range(0f, 1f)]
	public float EyeLookSideCorrect = 0.1f;

	public SkinnedMeshRenderer FaceSkin_;

	public SkinnedMeshRenderer HaSkin_;

	public Mesh FaceMesh_;

	public Transform MayuHoseiL_;

	public Transform MayuHoseiR_;

	public Transform HighLightL_;

	public Transform HighLightR_;

	[Range(0f, -0.01f)]
	public float EyeHighLightUpLimit = -0.0017f;

	[Range(0f, -0.01f)]
	public float EyeHighLightDownLimit = -0.0037f;

	private void Awake()
	{
		EyesCtrl.Init();
	}

	public void SetBlinkControlEx(FBSBlinkControl ctrl)
	{
		BlinkCtrlEx = ctrl;
	}

	private void Start()
	{
		if (null != FaceSkin_)
		{
			FaceMesh_ = FaceSkin_.sharedMesh;
		}
	}

	private void LateUpdate()
	{
		if ((bool)MayuHoseiL_)
		{
			if (0.5f < EyesCtrl.OpenMax)
			{
				if (MayuHoseiL_.localPosition.y < 0f)
				{
					float num = 0f - MayuHoseiL_.localPosition.y;
					EyesCtrl.OpenHosei = num / 0.0129f * 2f;
				}
				else
				{
					EyesCtrl.OpenHosei = Mathf.Lerp(EyesCtrl.OpenHosei, 0f, Time.deltaTime * 3f);
				}
			}
			else
			{
				EyesCtrl.OpenHosei = 0f;
			}
		}
		BlinkCtrl.CalcBlink();
		FBSBlinkControl fBSBlinkControl = BlinkCtrl;
		if (BlinkCtrlEx != null)
		{
			fBSBlinkControl = BlinkCtrlEx;
		}
		float num2 = 0f;
		if (fBSBlinkControl.GetFixedFlags() == 0)
		{
			num2 = fBSBlinkControl.GetOpenRate();
			if ((bool)EyeLookController)
			{
				float angleHRate = EyeLookController.eyeLookScript.GetAngleHRate(EYE_LR.EYE_L);
				float angleVRate = EyeLookController.eyeLookScript.GetAngleVRate();
				float min = 0f - Mathf.Max(EyeLookDownCorrect, EyeLookSideCorrect);
				float num3 = 1f - EyeLookUpCorrect;
				if (num3 > EyesCtrl.OpenMax - EyesCtrl.OpenHosei)
				{
					num3 = EyesCtrl.OpenMax - EyesCtrl.OpenHosei;
				}
				float num4 = 0f;
				num4 = ((!(angleVRate > 0f)) ? (0f - MathfEx.LerpAccel(0f, EyeLookDownCorrect, 0f - angleVRate)) : MathfEx.LerpAccel(0f, EyeLookUpCorrect, angleVRate));
				num4 = ((!(angleHRate > 0f)) ? (num4 - MathfEx.LerpAccel(0f, EyeLookSideCorrect, 0f - angleHRate)) : (num4 - MathfEx.LerpAccel(0f, EyeLookSideCorrect, angleHRate)));
				num4 = Mathf.Clamp(num4, min, EyeLookUpCorrect);
				num4 *= 1f - (1f - EyesCtrl.OpenMax - EyesCtrl.OpenHosei);
				EyesCtrl.SetCorrectOpenMax(num3 + num4);
			}
		}
		else
		{
			num2 = -1f;
		}
		if (EyesCtrl.OpenMax <= 0.1f)
		{
			num2 = 1f;
		}
		EyesCtrl.CalcBlend(num2);
		if (null != FaceSkin_)
		{
			float t = FaceSkin_.GetBlendShapeWeight(0) * 0.02f;
			float y = Mathf.Lerp(EyeHighLightUpLimit, EyeHighLightDownLimit, t);
			if ((bool)HighLightL_)
			{
				HighLightL_.localPosition = new Vector3(HighLightL_.localPosition.x, y, HighLightL_.localPosition.z);
			}
			if ((bool)HighLightR_)
			{
				HighLightR_.localPosition = new Vector3(HighLightR_.localPosition.x, y, HighLightR_.localPosition.z);
			}
		}
	}
}
