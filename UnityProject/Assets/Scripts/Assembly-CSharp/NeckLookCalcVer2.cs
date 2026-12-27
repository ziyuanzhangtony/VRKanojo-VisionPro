using UnityEngine;

public class NeckLookCalcVer2 : MonoBehaviour
{
	public bool isEnabled = true;

	public Transform transformAim;

	public Transform boneCalcAngle;

	public NeckObjectVer2[] aBones;

	public NeckTypeStateVer2[] neckTypeStates;

	[Tooltip("表示するパターン番号")]
	public int ptnDraw;

	public float drawLineLength = 1f;

	public float changeTypeLeapTime = 1f;

	public AnimationCurve changeTypeLerpCurve = new AnimationCurve();

	[Tooltip("無条件でこれだけ回る")]
	public Vector2 nowAngle;

	[Range(0f, 1f)]
	public float calcLerp = 1f;

	public float hoseiSmooth;

	public float beforeHoseiLoaclRoteX;

	public float beforeHoseiLoaclRoteY;

	public float beforeHoseiLoaclRoteZ;

	public float hoseiLoaclRoteX;

	public float hoseiLoaclRoteY;

	public float hoseiLoaclRoteZ;

	private int nowPtnNo;

	private bool initEnd;

	private Vector3 backupPos = Vector3.zero;

	private float changeTypeTimer;

	private NECK_LOOK_TYPE_VER2 lookType;

	private void Awake()
	{
		if (!initEnd)
		{
			Init();
		}
	}

	private void Start()
	{
		if (!initEnd)
		{
			Init();
		}
	}

	public void Init()
	{
		NeckObjectVer2[] array = aBones;
		foreach (NeckObjectVer2 neckObjectVer in array)
		{
			if (neckObjectVer.referenceCalc == null)
			{
				neckObjectVer.referenceCalc = base.transform;
			}
			neckObjectVer.angleH = 0f;
			neckObjectVer.angleV = 0f;
			neckObjectVer.angleHRate = 0f;
			neckObjectVer.angleVRate = 0f;
		}
		lookType = NECK_LOOK_TYPE_VER2.ANIMATION;
		initEnd = true;
	}

	public void UpdateCall(int ptnNo)
	{
		if (ptnNo >= neckTypeStates.Length)
		{
			ptnNo = 0;
		}
		if (lookType != neckTypeStates[ptnNo].lookType)
		{
			lookType = neckTypeStates[ptnNo].lookType;
			changeTypeTimer = 0f;
			for (int i = 0; i < aBones.Length; i++)
			{
				aBones[i].fixAngleBackup = aBones[i].fixAngle;
			}
		}
		if (lookType == NECK_LOOK_TYPE_VER2.TARGET)
		{
			for (int j = 0; j < aBones.Length; j++)
			{
				aBones[j].backupLocalRotaionByTarget = aBones[j].neckBone.localRotation;
				aBones[j].neckBone.localRotation = aBones[j].fixAngle;
			}
		}
	}

	public void NeckUpdateCalc(Vector3 target, int ptnNo, bool _isUseBackUpPos = false)
	{
		if (!initEnd)
		{
			return;
		}
		nowPtnNo = ptnNo;
		if (!isEnabled || Time.deltaTime == 0f)
		{
			return;
		}
		NeckTypeStateVer2 neckTypeStateVer = neckTypeStates[nowPtnNo];
		if (!_isUseBackUpPos)
		{
			backupPos = target;
		}
		if (neckTypeStateVer.aParam.Length != aBones.Length)
		{
			Debug.LogWarning("パラメーターの個数と骨の個数が合っていない");
			return;
		}
		changeTypeTimer = Mathf.Clamp(changeTypeTimer + Time.deltaTime, 0f, changeTypeLeapTime);
		float num = Mathf.InverseLerp(0f, changeTypeLeapTime, changeTypeTimer);
		if (changeTypeLerpCurve != null)
		{
			num = changeTypeLerpCurve.Evaluate(num);
		}
		if (neckTypeStateVer.lookType == NECK_LOOK_TYPE_VER2.ANIMATION)
		{
			for (int i = 0; i < aBones.Length; i++)
			{
				aBones[i].fixAngle = aBones[i].neckBone.localRotation;
				aBones[i].neckBone.localRotation = Quaternion.Slerp(aBones[i].fixAngleBackup, aBones[i].fixAngle, num);
			}
			return;
		}
		if (neckTypeStateVer.lookType == NECK_LOOK_TYPE_VER2.FORWARD)
		{
			for (int j = 0; j < aBones.Length; j++)
			{
				aBones[j].fixAngle = Quaternion.identity;
				Quaternion b = Quaternion.Slerp(aBones[j].neckBone.localRotation, aBones[j].fixAngle, calcLerp);
				aBones[j].neckBone.localRotation = Quaternion.Slerp(aBones[j].fixAngleBackup, b, num);
			}
			return;
		}
		if (neckTypeStateVer.lookType == NECK_LOOK_TYPE_VER2.FIX)
		{
			for (int k = 0; k < aBones.Length; k++)
			{
				Quaternion b2 = Quaternion.Slerp(aBones[k].neckBone.localRotation, aBones[k].fixAngle, calcLerp);
				aBones[k].neckBone.localRotation = Quaternion.Slerp(aBones[k].fixAngleBackup, b2, num);
			}
			return;
		}
		Vector3 dirB = target - boneCalcAngle.position;
		float f = AngleAroundAxis(boneCalcAngle.forward, dirB, boneCalcAngle.up);
		float f2 = AngleAroundAxis(boneCalcAngle.forward, dirB, boneCalcAngle.right);
		bool flag = false;
		float num2 = ((!neckTypeStateVer.isLimitBreakBackup) ? neckTypeStates[ptnNo].limitBreakCorrectionValue : 0f);
		if (Mathf.Abs(f) > neckTypeStates[ptnNo].hAngleLimit + num2 || Mathf.Abs(f2) > neckTypeStates[ptnNo].vAngleLimit + num2)
		{
			flag = true;
		}
		neckTypeStateVer.isLimitBreakBackup = flag;
		if (flag)
		{
			nowAngle = Vector2.zero;
		}
		else
		{
			if (_isUseBackUpPos)
			{
				target = backupPos;
			}
			nowAngle = GetAngleToTarget(target, aBones[aBones.Length - 1], 1f);
			if (neckTypeStateVer.lookType == NECK_LOOK_TYPE_VER2.TARGET)
			{
				Matrix4x4 matrix4x = Matrix4x4.TRS(transformAim.position, boneCalcAngle.rotation, transformAim.lossyScale);
				Vector3 vector = matrix4x.inverse.MultiplyPoint3x4(target);
				Vector3 vector2 = matrix4x.inverse.MultiplyPoint3x4(boneCalcAngle.position);
				if (vector.z < 0f && vector.y < 0f)
				{
					if (vector2.x < 0f)
					{
						if (vector2.x < vector.x && vector.x < 0f)
						{
							target = transformAim.position;
						}
					}
					else if (vector2.x > vector.x && vector.x > 0f)
					{
						target = transformAim.position;
					}
				}
				if ((transformAim.position - target).magnitude == 0f)
				{
					for (int l = 0; l < aBones.Length; l++)
					{
						CalcNeckBone(aBones[l]);
						aBones[l].neckBone.localRotation = Quaternion.Slerp(aBones[l].fixAngleBackup, aBones[l].fixAngle, num);
					}
					return;
				}
			}
			else if (neckTypeStateVer.lookType == NECK_LOOK_TYPE_VER2.AWAY)
			{
				float num3 = 0f;
				float num4 = 0f;
				for (int m = 0; m < aBones.Length; m++)
				{
					num3 += aBones[m].angleH;
				}
				if (nowAngle.y <= num3)
				{
					for (int n = 0; n < aBones.Length; n++)
					{
						num4 += neckTypeStateVer.aParam[n].maxBendingAngle;
					}
					if (nowAngle.y <= num4 - neckTypeStateVer.limitAway || nowAngle.y < 0f)
					{
						nowAngle.y = num4;
					}
					else
					{
						nowAngle.y = 0f;
						for (int num5 = 0; num5 < aBones.Length; num5++)
						{
							nowAngle.y += neckTypeStateVer.aParam[num5].minBendingAngle;
						}
					}
				}
				else if (nowAngle.y > num3)
				{
					for (int num6 = 0; num6 < aBones.Length; num6++)
					{
						num4 += neckTypeStateVer.aParam[num6].minBendingAngle;
					}
					if (nowAngle.y >= num4 + neckTypeStateVer.limitAway || nowAngle.y > 0f)
					{
						nowAngle.y = num4;
					}
					else
					{
						nowAngle.y = 0f;
						for (int num7 = 0; num7 < aBones.Length; num7++)
						{
							nowAngle.y += neckTypeStateVer.aParam[num7].maxBendingAngle;
						}
					}
				}
				nowAngle.x = 0f - nowAngle.x;
			}
		}
		Vector2 _Angle = nowAngle;
		for (int num8 = aBones.Length - 1; num8 > -1; num8--)
		{
			RotateToAngle(aBones[num8], neckTypeStateVer, num8, ref _Angle);
		}
		for (int num9 = 0; num9 < aBones.Length; num9++)
		{
			Quaternion b3 = Quaternion.Slerp(aBones[num9].backupLocalRotaionByTarget, aBones[num9].fixAngle, calcLerp);
			aBones[num9].neckBone.localRotation = Quaternion.Slerp(aBones[num9].fixAngleBackup, b3, num);
		}
	}

	private Vector2 GetAngleToTarget(Vector3 _targetPosition, NeckObjectVer2 _bone, float _weight)
	{
		Quaternion quaternion = Quaternion.FromToRotation(transformAim.rotation * Vector3.forward, _targetPosition - transformAim.position);
		Quaternion quaternion2 = quaternion * _bone.neckBone.rotation;
		float num = AngleAroundAxis(boneCalcAngle.forward, quaternion2 * Vector3.forward, boneCalcAngle.up);
		quaternion = Quaternion.AngleAxis(num, boneCalcAngle.up) * boneCalcAngle.rotation;
		Vector3 axis = Vector3.Cross(boneCalcAngle.up, quaternion * Vector3.forward);
		float x = AngleAroundAxis(quaternion * Vector3.forward, quaternion2 * Vector3.forward, axis);
		return new Vector2(x, num);
	}

	private void RotateToAngle(NeckObjectVer2 _bone, NeckTypeStateVer2 _param, int _boneNum, ref Vector2 _Angle)
	{
		float num = Mathf.Clamp(_Angle.y, _param.aParam[_boneNum].minBendingAngle, _param.aParam[_boneNum].maxBendingAngle);
		float num2 = Mathf.Clamp(_Angle.x, _param.aParam[_boneNum].upBendingAngle, _param.aParam[_boneNum].downBendingAngle);
		_Angle -= new Vector2(num2, num);
		float t = Mathf.Clamp01(Time.deltaTime * _param.leapSpeed);
		_bone.angleH = Mathf.Lerp(_bone.angleH, num, t);
		_bone.angleV = Mathf.Lerp(_bone.angleV, num2, t);
		CalcNeckBone(_bone);
	}

	private void CalcNeckBone(NeckObjectVer2 _bone)
	{
		Quaternion rotation = Quaternion.AngleAxis(_bone.angleH, _bone.referenceCalc.up) * Quaternion.AngleAxis(_bone.angleV, _bone.referenceCalc.right) * _bone.referenceCalc.rotation;
		_bone.neckBone.rotation = rotation;
		_bone.fixAngle = _bone.neckBone.localRotation;
	}

	private float AngleAroundAxis(Vector3 dirA, Vector3 dirB, Vector3 axis)
	{
		dirA -= Vector3.Project(dirA, axis);
		dirB -= Vector3.Project(dirB, axis);
		float num = Vector3.Angle(dirA, dirB);
		return num * (float)((!(Vector3.Dot(axis, Vector3.Cross(dirA, dirB)) < 0f)) ? 1 : (-1));
	}

	public void setEnable(bool setFlag)
	{
		isEnabled = setFlag;
	}
}
