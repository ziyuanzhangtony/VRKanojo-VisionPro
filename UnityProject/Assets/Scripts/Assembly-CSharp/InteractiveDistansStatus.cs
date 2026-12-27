using Manager;
using UnityEngine;

public class InteractiveDistansStatus : MonoBehaviour
{
	public enum INTERACTIVEDISTANS_TYPE
	{
		NONE = 0,
		SHORT = 1,
		MIDDLE = 2,
		LONG = 3,
		NUM = 4
	}

	private Transform tMain;

	private Transform tTarget;

	private float fDistans;

	private float fStartInterval = 5f;

	private float fCheckInterval;

	private float[] fInterval_;

	private float[] fRange_;

	private INTERACTIVEDISTANS_TYPE tempStatus;

	public bool isStatusChange { get; private set; }

	public INTERACTIVEDISTANS_TYPE distansStatus { get; private set; }

	private void Start()
	{
		isStatusChange = false;
		distansStatus = INTERACTIVEDISTANS_TYPE.NONE;
		fInterval_ = new float[4];
		fInterval_[0] = 5f;
		fInterval_[1] = 0.5f;
		fInterval_[2] = 3f;
		fInterval_[3] = 3f;
		fRange_ = new float[4];
		fRange_[1] = 0.5f;
		fRange_[2] = 1.5f;
		fRange_[3] = 2f;
		fCheckInterval = 99999f;
	}

	private void Update()
	{
		if (0f <= fStartInterval)
		{
			fStartInterval -= Time.deltaTime;
		}
		else
		{
			if (tMain == null || tTarget == null)
			{
				return;
			}
			INTERACTIVEDISTANS_TYPE iNTERACTIVEDISTANS_TYPE = INTERACTIVEDISTANS_TYPE.NONE;
			fDistans = Vector3.Distance(tMain.position, tTarget.position);
			iNTERACTIVEDISTANS_TYPE = ((fDistans <= fRange_[1]) ? INTERACTIVEDISTANS_TYPE.SHORT : ((!(fRange_[3] < fDistans)) ? INTERACTIVEDISTANS_TYPE.MIDDLE : INTERACTIVEDISTANS_TYPE.LONG));
			if (iNTERACTIVEDISTANS_TYPE != tempStatus)
			{
				tempStatus = iNTERACTIVEDISTANS_TYPE;
				fCheckInterval = fInterval_[(int)iNTERACTIVEDISTANS_TYPE];
			}
			if (!(0f <= fCheckInterval))
			{
				return;
			}
			fCheckInterval -= Time.deltaTime;
			if (fCheckInterval < 0f)
			{
				Quaternion quaternion = Quaternion.LookRotation(tMain.position - tTarget.position);
				if (!((double)quaternion.y < -0.4) && !(0.4 < (double)quaternion.y) && !((double)quaternion.x < -0.5) && !(0.5 < (double)quaternion.x))
				{
					isStatusChange = true;
					distansStatus = tempStatus;
				}
			}
		}
	}

	public void Setup(CharFemale female)
	{
		if (!(female == null))
		{
			tMain = Singleton<Scene>.Instance.MainCamera_.transform;
			tTarget = female.chaBody.objHeadBone.transform;
		}
	}

	public void ResetStatus()
	{
		isStatusChange = true;
		distansStatus = INTERACTIVEDISTANS_TYPE.NONE;
		fCheckInterval = fInterval_[0];
	}
}
