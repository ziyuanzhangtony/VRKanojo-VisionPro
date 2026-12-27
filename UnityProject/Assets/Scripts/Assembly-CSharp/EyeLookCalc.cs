using System.IO;
using UnityEngine;

public class EyeLookCalc : MonoBehaviour
{
	public static bool isEnabled = true;

	public Transform rootNode;

	public EyeObject[] eyeObjs;

	public Vector3 headLookVector = Vector3.forward;

	public Vector3 headUpVector = Vector3.up;

	public EyeTypeState[] eyeTypeStates;

	public float[] angleHRate;

	public float angleVRate;

	public float sorasiRate = 1f;

	public bool isDebugDraw = true;

	public int ptnDraw;

	public float drawLineLength = 1f;

	private int nowPtnNo;

	private bool initEnd;

	public GameObject targetObj;

	private Vector3 targetPos = Vector3.zero;

	public Quaternion[] fixAngle = new Quaternion[2];

	public Vector3 TargetPos
	{
		get
		{
			return targetPos;
		}
		set
		{
			targetPos = value;
		}
	}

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

	private void OnDrawGizmos()
	{
		if (!isDebugDraw)
		{
			return;
		}
		if ((bool)rootNode)
		{
			Gizmos.color = new Color(1f, 1f, 1f, 0.8f);
			if (eyeTypeStates.Length > ptnDraw)
			{
				EyeTypeState eyeTypeState = eyeTypeStates[ptnDraw];
				Gizmos.color = new Color(0f, 1f, 1f, 0.8f);
				Vector3 vector = rootNode.TransformDirection(Quaternion.Euler(0f, eyeTypeState.hAngleLimit, 0f) * Vector3.forward * drawLineLength) + rootNode.position;
				Gizmos.DrawLine(rootNode.position, vector);
				Vector3 vector2 = rootNode.TransformDirection(Quaternion.Euler(0f, 0f - eyeTypeState.hAngleLimit, 0f) * Vector3.forward * drawLineLength) + rootNode.position;
				Gizmos.DrawLine(rootNode.position, vector2);
				Vector3 vector3 = rootNode.TransformDirection(Quaternion.Euler(eyeTypeState.vAngleLimit, 0f, 0f) * Vector3.forward * drawLineLength) + rootNode.position;
				Gizmos.DrawLine(rootNode.position, vector3);
				Vector3 vector4 = rootNode.TransformDirection(Quaternion.Euler(0f - eyeTypeState.vAngleLimit, 0f, 0f) * Vector3.forward * drawLineLength) + rootNode.position;
				Gizmos.DrawLine(rootNode.position, vector4);
				Gizmos.DrawLine(vector, vector4);
				Gizmos.DrawLine(vector4, vector2);
				Gizmos.DrawLine(vector2, vector3);
				Gizmos.DrawLine(vector3, vector);
				Gizmos.color = new Color(1f, 0f, 1f, 0.8f);
				for (int i = 0; i < eyeObjs.Length; i++)
				{
					vector = eyeObjs[i].eyeTransform.TransformDirection(Quaternion.Euler(0f, eyeTypeState.minBendingAngle * (float)((eyeObjs[i].eyeLR == EYE_LR.EYE_R) ? 1 : (-1)), 0f) * Vector3.forward * drawLineLength) + eyeObjs[i].eyeTransform.position;
					Gizmos.DrawLine(eyeObjs[i].eyeTransform.position, vector);
					vector2 = eyeObjs[i].eyeTransform.TransformDirection(Quaternion.Euler(0f, eyeTypeState.maxBendingAngle * (float)((eyeObjs[i].eyeLR == EYE_LR.EYE_R) ? 1 : (-1)), 0f) * Vector3.forward * drawLineLength) + eyeObjs[i].eyeTransform.position;
					Gizmos.DrawLine(eyeObjs[i].eyeTransform.position, vector2);
					vector3 = eyeObjs[i].eyeTransform.TransformDirection(Quaternion.Euler(eyeTypeState.upBendingAngle, 0f, 0f) * Vector3.forward * drawLineLength) + eyeObjs[i].eyeTransform.position;
					Gizmos.DrawLine(eyeObjs[i].eyeTransform.position, vector3);
					vector4 = eyeObjs[i].eyeTransform.TransformDirection(Quaternion.Euler(eyeTypeState.downBendingAngle, 0f, 0f) * Vector3.forward * drawLineLength) + eyeObjs[i].eyeTransform.position;
					Gizmos.DrawLine(eyeObjs[i].eyeTransform.position, vector4);
					Gizmos.DrawLine(vector, vector4);
					Gizmos.DrawLine(vector4, vector2);
					Gizmos.DrawLine(vector2, vector3);
					Gizmos.DrawLine(vector3, vector);
				}
			}
			Gizmos.color = new Color(1f, 1f, 0f, 0.8f);
			for (int j = 0; j < eyeObjs.Length; j++)
			{
				Gizmos.DrawLine(eyeObjs[j].eyeTransform.position, eyeObjs[j].eyeTransform.position + eyeObjs[j].eyeTransform.forward * drawLineLength);
			}
		}
		Gizmos.color = Color.white;
	}

	public void Init()
	{
		if (rootNode == null)
		{
			rootNode = base.transform;
		}
		EyeObject[] array = eyeObjs;
		foreach (EyeObject eyeObject in array)
		{
			Quaternion rotation = eyeObject.eyeTransform.parent.rotation;
			Quaternion quaternion = Quaternion.Inverse(rotation);
			eyeObject.referenceLookDir = quaternion * rootNode.rotation * headLookVector.normalized;
			eyeObject.referenceUpDir = quaternion * rootNode.rotation * headUpVector.normalized;
			eyeObject.angleH = 0f;
			eyeObject.angleV = 0f;
			eyeObject.dirUp = eyeObject.referenceUpDir;
			eyeObject.origRotation = default(Quaternion);
			eyeObject.origRotation = eyeObject.eyeTransform.localRotation;
			angleHRate = new float[2];
		}
		initEnd = true;
	}

	public void EyeUpdateCalc(Vector3 target, int ptnNo)
	{
		if (!initEnd)
		{
			if (targetObj != null && targetObj.activeSelf)
			{
				targetObj.SetActive(false);
			}
			return;
		}
		nowPtnNo = ptnNo;
		if (!isEnabled)
		{
			if (targetObj != null && targetObj.activeSelf)
			{
				targetObj.SetActive(false);
			}
			return;
		}
		if (Time.deltaTime == 0f)
		{
			if (targetObj != null && targetObj.activeSelf)
			{
				targetObj.SetActive(false);
			}
			return;
		}
		EyeTypeState eyeTypeState = new EyeTypeState();
		eyeTypeState = eyeTypeStates[ptnNo];
		EYE_LOOK_TYPE eYE_LOOK_TYPE = EYE_LOOK_TYPE.NO_LOOK;
		eYE_LOOK_TYPE = eyeTypeStates[ptnNo].lookType;
		if (eYE_LOOK_TYPE == EYE_LOOK_TYPE.NO_LOOK)
		{
			eyeObjs[0].eyeTransform.localRotation = fixAngle[0];
			eyeObjs[1].eyeTransform.localRotation = fixAngle[1];
			if (targetObj != null && targetObj.activeSelf)
			{
				targetObj.SetActive(false);
			}
			return;
		}
		Vector3 vector = target - rootNode.position;
		float num = Vector3.Distance(target, rootNode.position);
		if (num < eyeTypeStates[ptnNo].nearDis)
		{
			vector = vector.normalized * eyeTypeStates[ptnNo].nearDis;
			target = rootNode.position + vector;
		}
		Vector3 vector2 = new Vector3(vector.x, rootNode.forward.y, vector.z);
		float num2 = Vector3.Dot(vector2, rootNode.forward);
		float num3 = Vector3.Angle(vector2, rootNode.forward);
		vector2 = new Vector3(rootNode.forward.x, vector.y, vector.z);
		float num4 = Vector3.Dot(vector2, rootNode.forward);
		float num5 = Vector3.Angle(vector2, rootNode.forward);
		if (num2 < 0f || num4 < 0f || num3 > eyeTypeStates[ptnNo].hAngleLimit || num5 > eyeTypeStates[ptnNo].vAngleLimit)
		{
			eYE_LOOK_TYPE = EYE_LOOK_TYPE.FORWARD;
		}
		if (eYE_LOOK_TYPE == EYE_LOOK_TYPE.FORWARD)
		{
			target = rootNode.position + rootNode.forward * eyeTypeStates[ptnNo].forntTagDis;
		}
		if (eYE_LOOK_TYPE == EYE_LOOK_TYPE.CONTROL)
		{
			if (targetObj != null)
			{
				if (!targetObj.activeSelf)
				{
					targetObj.SetActive(true);
				}
				target = Vector3.MoveTowards(rootNode.transform.position, targetObj.transform.position, eyeTypeStates[ptnNo].forntTagDis);
				targetObj.transform.position = Vector3.MoveTowards(rootNode.transform.position, target, 0.5f);
			}
		}
		else if (targetObj != null)
		{
			targetObj.transform.position = Vector3.MoveTowards(rootNode.transform.position, target, 0.5f);
			if (targetObj.activeSelf)
			{
				targetObj.SetActive(false);
			}
		}
		float num6 = -1f;
		EyeObject[] array = eyeObjs;
		foreach (EyeObject eyeObject in array)
		{
			eyeObject.eyeTransform.localRotation = eyeObject.origRotation;
			Quaternion rotation = eyeObject.eyeTransform.parent.rotation;
			Quaternion quaternion = Quaternion.Inverse(rotation);
			Vector3 normalized = (target - eyeObject.eyeTransform.position).normalized;
			Vector3 vector3 = quaternion * normalized;
			float f = AngleAroundAxis(eyeObject.referenceLookDir, vector3, eyeObject.referenceUpDir);
			Vector3 axis = Vector3.Cross(eyeObject.referenceUpDir, vector3);
			Vector3 dirA = vector3 - Vector3.Project(vector3, eyeObject.referenceUpDir);
			float f2 = AngleAroundAxis(dirA, vector3, axis);
			float f3 = Mathf.Max(0f, Mathf.Abs(f) - eyeTypeState.thresholdAngleDifference) * Mathf.Sign(f);
			float f4 = Mathf.Max(0f, Mathf.Abs(f2) - eyeTypeState.thresholdAngleDifference) * Mathf.Sign(f2);
			f = Mathf.Max(Mathf.Abs(f3) * Mathf.Abs(eyeTypeState.bendingMultiplier), Mathf.Abs(f) - eyeTypeState.maxAngleDifference) * Mathf.Sign(f) * Mathf.Sign(eyeTypeState.bendingMultiplier);
			f2 = Mathf.Max(Mathf.Abs(f4) * Mathf.Abs(eyeTypeState.bendingMultiplier), Mathf.Abs(f2) - eyeTypeState.maxAngleDifference) * Mathf.Sign(f2) * Mathf.Sign(eyeTypeState.bendingMultiplier);
			float max = eyeTypeState.maxBendingAngle;
			float min = eyeTypeState.minBendingAngle;
			if (eyeObject.eyeLR == EYE_LR.EYE_R)
			{
				max = 0f - eyeTypeState.minBendingAngle;
				min = 0f - eyeTypeState.maxBendingAngle;
			}
			f = Mathf.Clamp(f, min, max);
			f2 = Mathf.Clamp(f2, eyeTypeState.upBendingAngle, eyeTypeState.downBendingAngle);
			Vector3 axis2 = Vector3.Cross(eyeObject.referenceUpDir, eyeObject.referenceLookDir);
			if (eYE_LOOK_TYPE == EYE_LOOK_TYPE.AWAY)
			{
				if (num6 == -1f)
				{
					float num7 = Mathf.Lerp(-1f, 1f, Mathf.InverseLerp(0f - eyeTypeStates[nowPtnNo].maxBendingAngle, 0f - eyeTypeStates[nowPtnNo].minBendingAngle, eyeObject.angleH));
					float num8 = Mathf.Lerp(-1f, 1f, Mathf.InverseLerp(0f - eyeTypeStates[nowPtnNo].maxBendingAngle, 0f - eyeTypeStates[nowPtnNo].minBendingAngle, f));
					float num9 = num7 - num8;
					if (Mathf.Abs(num9) < sorasiRate)
					{
						num7 = ((num9 < 0f) ? ((!(num8 < 0f - sorasiRate)) ? (num8 - sorasiRate) : (num8 + sorasiRate)) : ((!(num9 > 0f)) ? (num8 + sorasiRate) : ((!(num8 > sorasiRate)) ? (num8 + sorasiRate) : (num8 - sorasiRate))));
						num6 = Mathf.InverseLerp(-1f, 1f, num7);
						f = Mathf.Lerp(0f - eyeTypeStates[nowPtnNo].maxBendingAngle, 0f - eyeTypeStates[nowPtnNo].minBendingAngle, num6);
					}
					else
					{
						num6 = Mathf.InverseLerp(-1f, 1f, num7);
						f = eyeObject.angleH;
					}
				}
				else
				{
					f = Mathf.Lerp(0f - eyeTypeStates[nowPtnNo].maxBendingAngle, 0f - eyeTypeStates[nowPtnNo].minBendingAngle, num6);
				}
				f2 = 0f - f2;
			}
			eyeObject.angleH = Mathf.Lerp(eyeObject.angleH, f, Time.deltaTime * eyeTypeState.leapSpeed);
			eyeObject.angleV = Mathf.Lerp(eyeObject.angleV, f2, Time.deltaTime * eyeTypeState.leapSpeed);
			vector3 = Quaternion.AngleAxis(eyeObject.angleH, eyeObject.referenceUpDir) * Quaternion.AngleAxis(eyeObject.angleV, axis2) * eyeObject.referenceLookDir;
			Vector3 tangent = eyeObject.referenceUpDir;
			Vector3.OrthoNormalize(ref vector3, ref tangent);
			Vector3 normal = vector3;
			eyeObject.dirUp = Vector3.Slerp(eyeObject.dirUp, tangent, Time.deltaTime * 5f);
			Vector3.OrthoNormalize(ref normal, ref eyeObject.dirUp);
			Quaternion quaternion2 = rotation * Quaternion.LookRotation(normal, eyeObject.dirUp) * Quaternion.Inverse(rotation * Quaternion.LookRotation(eyeObject.referenceLookDir, eyeObject.referenceUpDir));
			eyeObject.eyeTransform.rotation = quaternion2 * eyeObject.eyeTransform.rotation;
		}
		targetPos = target;
		fixAngle[0] = eyeObjs[0].eyeTransform.localRotation;
		fixAngle[1] = eyeObjs[1].eyeTransform.localRotation;
		AngleHRateCalc();
		angleVRate = AngleVRateCalc();
	}

	public static float AngleAroundAxis(Vector3 dirA, Vector3 dirB, Vector3 axis)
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

	private void AngleHRateCalc()
	{
		for (int i = 0; i < 2; i++)
		{
			if (eyeObjs[i] != null)
			{
				if (eyeObjs[i].eyeLR == EYE_LR.EYE_R)
				{
					angleHRate[i] = Mathf.Lerp(-1f, 1f, Mathf.InverseLerp(0f - eyeTypeStates[nowPtnNo].maxBendingAngle, 0f - eyeTypeStates[nowPtnNo].minBendingAngle, eyeObjs[i].angleH));
				}
				else
				{
					angleHRate[i] = Mathf.Lerp(-1f, 1f, Mathf.InverseLerp(eyeTypeStates[nowPtnNo].minBendingAngle, eyeTypeStates[nowPtnNo].maxBendingAngle, eyeObjs[i].angleH));
				}
			}
		}
	}

	private float AngleVRateCalc()
	{
		if (eyeObjs[0] != null)
		{
			if (eyeTypeStates[nowPtnNo].downBendingAngle <= eyeTypeStates[nowPtnNo].upBendingAngle)
			{
				if (0f <= eyeObjs[0].angleV)
				{
					return 0f - Mathf.InverseLerp(0f, eyeTypeStates[nowPtnNo].upBendingAngle, eyeObjs[0].angleV);
				}
				return Mathf.InverseLerp(0f, eyeTypeStates[nowPtnNo].downBendingAngle, eyeObjs[0].angleV);
			}
			if (0f <= eyeObjs[0].angleV)
			{
				return 0f - Mathf.InverseLerp(0f, eyeTypeStates[nowPtnNo].downBendingAngle, eyeObjs[0].angleV);
			}
			return Mathf.InverseLerp(0f, eyeTypeStates[nowPtnNo].upBendingAngle, eyeObjs[0].angleV);
		}
		return 0f;
	}

	public float GetAngleHRate(EYE_LR eyeLR)
	{
		if (eyeLR == EYE_LR.EYE_L)
		{
			return angleHRate[0];
		}
		return angleHRate[1];
	}

	public float GetAngleVRate()
	{
		return angleVRate;
	}

	public void SaveAngle(BinaryWriter writer)
	{
		fixAngle[0] = eyeObjs[0].eyeTransform.localRotation;
		fixAngle[1] = eyeObjs[1].eyeTransform.localRotation;
		writer.Write(fixAngle[0].x);
		writer.Write(fixAngle[0].y);
		writer.Write(fixAngle[0].z);
		writer.Write(fixAngle[0].w);
		writer.Write(fixAngle[1].x);
		writer.Write(fixAngle[1].y);
		writer.Write(fixAngle[1].z);
		writer.Write(fixAngle[1].w);
	}

	public void LoadAngle(BinaryReader reader)
	{
		fixAngle[0] = new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		fixAngle[1] = new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		eyeObjs[0].eyeTransform.localRotation = fixAngle[0];
		eyeObjs[1].eyeTransform.localRotation = fixAngle[1];
	}
}
