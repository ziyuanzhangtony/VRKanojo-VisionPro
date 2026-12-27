using ASA;
using Manager;
using UnityEngine;

public class PlayerLookingCheck : MonoBehaviour
{
	public enum LOOK_TYPE
	{
		NORMAL = 0,
		LOOKING_AROUND = 1,
		GAZE_FACE = 2,
		GAZE_BUST = 3,
		GAZE_ASOKO = 4,
		GAZE_HIP = 5
	}

	private Transform camTrans;

	[SerializeField]
	private LayerMask layerMask;

	[SerializeField]
	private QueryTriggerInteraction query;

	[SerializeField]
	private Collider[] headCollider;

	[SerializeField]
	private Collider[] bustCollider;

	[SerializeField]
	private Collider[] hipCollider;

	[SerializeField]
	private Collider[] asokoCollider;

	[SerializeField]
	private float raycastDis = 2f;

	[SerializeField]
	private float lookEnableDot = -0.5f;

	private LOOK_TYPE prevGazeType;

	private float gazeTimer;

	[SerializeField]
	private float gazeTime = 5f;

	[SerializeField]
	private float gazeInterval = 20f;

	private float gazeIntervalTimer;

	[SerializeField]
	private float lookingAroundCheckTime = 5f;

	[SerializeField]
	private float lookingAroundInterval = 10f;

	[SerializeField]
	private float lookingAroundThreshold = 135f;

	private float lookingAroundCheckTimer;

	private float lookingAroundIntervalTimer;

	private float lookingAroundCheck;

	private Quaternion prevLookingRot;

	public LOOK_TYPE Gaze { get; private set; }

	private void Start()
	{
		camTrans = Singleton<Scene>.Instance.MainCamera_.transform;
		prevGazeType = LOOK_TYPE.NORMAL;
		Gaze = LOOK_TYPE.NORMAL;
		prevLookingRot = camTrans.rotation;
	}

	public void Setup(CharFemale female)
	{
		headCollider = new Collider[1];
		headCollider[0] = ASA_Utility.FindComponent<Collider>(female.animBody.gameObject, "VKHit_head");
	}

	private void Update()
	{
		Vector3 position = camTrans.position;
		Vector3 vector = camTrans.rotation * Vector3.forward;
		Ray ray = new Ray(position, vector);
		LOOK_TYPE lOOK_TYPE = LOOK_TYPE.NORMAL;
		if (gazeIntervalTimer >= 0f)
		{
			gazeIntervalTimer -= Time.deltaTime;
		}
		else
		{
			Collider[] array = headCollider;
			foreach (Collider collider in array)
			{
				float num = Vector3.Dot(collider.transform.rotation * Vector3.forward, vector);
				if (num <= lookEnableDot && RaycastToCollider(collider, ray))
				{
					lOOK_TYPE = LOOK_TYPE.GAZE_FACE;
				}
			}
			Collider[] array2 = bustCollider;
			foreach (Collider collider2 in array2)
			{
				float num2 = Vector3.Dot(collider2.transform.rotation * Vector3.forward, vector);
				if (num2 <= lookEnableDot && RaycastToCollider(collider2, ray))
				{
					lOOK_TYPE = LOOK_TYPE.GAZE_BUST;
				}
			}
			Collider[] array3 = hipCollider;
			foreach (Collider collider3 in array3)
			{
				float num3 = Vector3.Dot(collider3.transform.rotation * Vector3.back, vector);
				if (num3 <= lookEnableDot && RaycastToCollider(collider3, ray))
				{
					lOOK_TYPE = LOOK_TYPE.GAZE_FACE;
				}
			}
			Collider[] array4 = asokoCollider;
			foreach (Collider collider4 in array4)
			{
				float num4 = Vector3.Dot(collider4.transform.rotation * Vector3.forward, vector);
				if (num4 <= lookEnableDot && RaycastToCollider(collider4, ray))
				{
					lOOK_TYPE = LOOK_TYPE.GAZE_ASOKO;
				}
			}
		}
		Gaze = LOOK_TYPE.NORMAL;
		if (lOOK_TYPE != LOOK_TYPE.NORMAL)
		{
			if (prevGazeType == lOOK_TYPE)
			{
				gazeTimer += Time.deltaTime;
				if (gazeTimer >= gazeTime)
				{
					Gaze = lOOK_TYPE;
					ResetLookingAround();
				}
			}
			else
			{
				gazeTimer = 0f;
			}
			prevGazeType = lOOK_TYPE;
		}
		Quaternion rotation = camTrans.rotation;
		if (lookingAroundIntervalTimer > 0f)
		{
			lookingAroundIntervalTimer -= Time.deltaTime;
		}
		else
		{
			lookingAroundCheckTimer += Time.deltaTime;
			lookingAroundCheck += Quaternion.Angle(prevLookingRot, rotation);
			if (lookingAroundCheckTimer >= lookingAroundCheckTime)
			{
				if (lookingAroundCheck >= lookingAroundThreshold)
				{
					Gaze = LOOK_TYPE.LOOKING_AROUND;
				}
				lookingAroundCheckTimer = 0f;
				lookingAroundCheck = 0f;
			}
		}
		prevLookingRot = rotation;
	}

	private bool RaycastToCollider(Collider collider, Ray ray)
	{
		RaycastHit hitInfo;
		if (collider.Raycast(ray, out hitInfo, raycastDis))
		{
			return true;
		}
		return false;
	}

	public void ResetGaze()
	{
		prevGazeType = LOOK_TYPE.NORMAL;
		Gaze = LOOK_TYPE.NORMAL;
		gazeTimer = 0f;
		gazeIntervalTimer = gazeInterval;
	}

	public void ResetLookingAround()
	{
		lookingAroundIntervalTimer = lookingAroundInterval;
		lookingAroundCheck = 0f;
		lookingAroundCheckTimer = 0f;
	}
}
