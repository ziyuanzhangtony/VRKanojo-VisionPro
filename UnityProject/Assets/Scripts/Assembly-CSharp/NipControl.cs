using ASA;
using UnityEngine;

public class NipControl
{
	public enum FLAG
	{
		NONE = 0,
		L = 1,
		R = 2,
		BOTH = 3
	}

	private Transform transNip01_L;

	private Transform transNip02_L;

	private Transform transNip02_s_L;

	private Transform transNip01_R;

	private Transform transNip02_R;

	private Transform transNip02_s_R;

	private readonly Vector3 nip01Min = new Vector3(0f, 0f, 0.0035f);

	private readonly Vector3 nip01Max = new Vector3(0f, 0f, 0.005f);

	private readonly Vector3 nip02Min = new Vector3(0f, 0f, 0.007f);

	private readonly Vector3 nip02Max = new Vector3(0f, 0f, 0.01f);

	private readonly Vector3 nip02sMin = new Vector3(1f, 1f, 1f);

	private readonly Vector3 nip02sMax = new Vector3(1.75f, 1.75f, 1.75f);

	public float NipValueL { get; private set; }

	public float NipValueR { get; private set; }

	public bool NipCalcL { get; private set; }

	public bool NipCalcR { get; private set; }

	public void Setup(Transform bodyRoot)
	{
		transNip01_L = ASA_Utility.FindTransform(bodyRoot, "cf_J_Mune_Nip01_L");
		transNip02_L = ASA_Utility.FindTransform(bodyRoot, "cf_J_Mune_Nip02_L");
		transNip02_s_L = ASA_Utility.FindTransform(bodyRoot, "cf_J_Mune_Nip02_s_L");
		transNip01_R = ASA_Utility.FindTransform(bodyRoot, "cf_J_Mune_Nip01_R");
		transNip02_R = ASA_Utility.FindTransform(bodyRoot, "cf_J_Mune_Nip02_R");
		transNip02_s_R = ASA_Utility.FindTransform(bodyRoot, "cf_J_Mune_Nip02_s_R");
		NipValueL = 0f;
		NipValueR = 0f;
		NipCalcL = true;
		NipCalcR = true;
	}

	public void SetValue(float value, FLAG flag = FLAG.BOTH)
	{
		if ((flag & FLAG.L) != FLAG.NONE)
		{
			NipValueL = value;
		}
		if ((flag & FLAG.R) != FLAG.NONE)
		{
			NipValueR = value;
		}
	}

	public void SetCalc(bool value, FLAG flag = FLAG.BOTH)
	{
		if ((flag & FLAG.L) != FLAG.NONE)
		{
			NipCalcL = value;
		}
		if ((flag & FLAG.R) != FLAG.NONE)
		{
			NipCalcR = value;
		}
	}

	public void Calc()
	{
		if (NipCalcL)
		{
			transNip01_L.localPosition = Vector3.Lerp(nip01Min, nip01Max, NipValueL);
			transNip02_L.localPosition = Vector3.Lerp(nip02Min, nip02Max, NipValueL);
			transNip02_s_L.localScale = Vector3.Lerp(nip02sMin, nip02sMax, NipValueL);
		}
		if (NipCalcR)
		{
			transNip01_R.localPosition = Vector3.Lerp(nip01Min, nip01Max, NipValueR);
			transNip02_R.localPosition = Vector3.Lerp(nip02Min, nip02Max, NipValueR);
			transNip02_s_R.localScale = Vector3.Lerp(nip02sMin, nip02sMax, NipValueR);
		}
	}
}
