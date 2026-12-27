using ASA;
using Manager;
using UnityEngine;

public class InteractiveLookingStatus : MonoBehaviour
{
	public enum LOOK_TYPE
	{
		NORMAL = 0,
		LOOKING_AROUND = 1,
		GAZE_FACE = 2,
		GAZE_BUST = 3,
		GAZE_ASOKO = 4,
		GAZE_HIP = 5,
		GAZE_KOSI = 6,
		GAZE_LEG = 7,
		GAZE_BELLY = 8
	}

	private Transform camTrans;

	[SerializeField]
	private LayerMask layerMask;

	[SerializeField]
	private QueryTriggerInteraction query;

	[SerializeField]
	private string[] colliderName;

	private Collider[] checkCollider;

	[SerializeField]
	private float raycastDis = 2f;

	private string prevLookCol;

	private float gazeTimer;

	[SerializeField]
	private float gazeTime = 3f;

	[SerializeField]
	private float gazeInterval = 5f;

	private float gazeIntervalTimer;

	public string LookingColName { get; private set; }

	private void Start()
	{
		camTrans = Singleton<Scene>.Instance.MainCamera_.transform;
		prevLookCol = null;
		LookingColName = null;
	}

	public void Setup(CharFemale female)
	{
		int num = colliderName.Length;
		checkCollider = new Collider[num];
		for (int i = 0; i < num; i++)
		{
			checkCollider[i] = ASA_Utility.FindComponent<Collider>(female.animBody.gameObject, colliderName[i]);
			if (checkCollider[i] == null)
			{
				checkCollider[i] = ASA_Utility.FindComponent<Collider>(Singleton<Map>.Instance.objMap, colliderName[i]);
			}
		}
	}

	private void Update()
	{
		if (checkCollider == null)
		{
			return;
		}
		Vector3 position = camTrans.position;
		Vector3 direction = camTrans.rotation * Vector3.forward;
		Ray ray = new Ray(position, direction);
		string text = null;
		if (gazeIntervalTimer >= 0f)
		{
			gazeIntervalTimer -= Time.deltaTime;
		}
		else
		{
			float num = 100f;
			Collider[] array = checkCollider;
			foreach (Collider collider in array)
			{
				if (RaycastToCollider(collider, ray))
				{
					float num2 = Vector3.Distance(collider.transform.position, position);
					if (num > num2)
					{
						num = num2;
						text = collider.name;
					}
				}
			}
		}
		LookingColName = null;
		if (text == null)
		{
			return;
		}
		if (prevLookCol == text)
		{
			gazeTimer += Time.deltaTime;
			if (gazeTimer >= gazeTime)
			{
				LookingColName = text;
			}
		}
		else
		{
			gazeTimer = 0f;
		}
		prevLookCol = text;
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
		prevLookCol = null;
		LookingColName = null;
		gazeTimer = 0f;
		gazeIntervalTimer = gazeInterval;
	}

	public void ResetLookingAround()
	{
	}
}
