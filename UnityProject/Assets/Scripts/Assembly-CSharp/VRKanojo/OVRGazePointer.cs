using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class OVRGazePointer : MonoBehaviour
	{
		[Tooltip("Should the pointer be hidden when not over interactive objects.")]
		public bool hideByDefault = true;

		[Tooltip("Time after leaving interactive object before pointer fades.")]
		public float showTimeoutPeriod = 1f;

		[Tooltip("Time after mouse pointer becoming inactive before pointer unfades.")]
		public float hideTimeoutPeriod = 0.1f;

		[Tooltip("Keep a faint version of the pointer visible while using a mouse")]
		public bool dimOnHideRequest = true;

		[Tooltip("Angular scale of pointer")]
		public float depthScaleMultiplier = 0.03f;

		private Transform centerEyeAnchor;

		private float depth;

		private float hideUntilTime;

		private int positionSetsThisFrame;

		private Vector3 lastPosition;

		private float lastShowRequestTime;

		private float lastHideRequestTime;

		[Tooltip("Radius of the cursor. Used for preventing geometry intersections.")]
		public float cursorRadius = 1f;

		private OVRProgressIndicator progressIndicator;

		private static OVRGazePointer _instance;

		public bool hidden { get; private set; }

		public float currentScale { get; private set; }

		public Vector3 positionDelta { get; private set; }

		public static OVRGazePointer instance
		{
			get
			{
				if (_instance == null)
				{
					Debug.Log(string.Format("Instanciating GazePointer", 0));
					_instance = Object.Instantiate((OVRGazePointer)Resources.Load("Prefabs/VRKanojo_GazePointerRing", typeof(OVRGazePointer)));
				}
				return _instance;
			}
		}

		public float visibilityStrength
		{
			get
			{
				float a = ((!hideByDefault) ? 1f : Mathf.Clamp01(1f - (Time.time - lastShowRequestTime) / showTimeoutPeriod));
				float b = ((!(lastHideRequestTime + hideTimeoutPeriod > Time.time)) ? 1f : ((!dimOnHideRequest) ? 0f : 0.1f));
				return Mathf.Min(a, b);
			}
		}

		public float SelectionProgress
		{
			get
			{
				return (!progressIndicator) ? 0f : progressIndicator.currentProgress;
			}
			set
			{
				if ((bool)progressIndicator)
				{
					progressIndicator.currentProgress = value;
				}
			}
		}

		public Vector3 GetTransPos
		{
			get
			{
				return base.transform.position;
			}
		}

		public void Awake()
		{
			currentScale = 1f;
			if (_instance != null && _instance != this)
			{
				base.enabled = false;
				Object.DestroyImmediate(this);
			}
			else
			{
				_instance = this;
				progressIndicator = base.transform.GetComponent<OVRProgressIndicator>();
			}
		}

		public void Start()
		{
			centerEyeAnchor = VR_Manager.CenterEye;
		}

		private void Update()
		{
			base.transform.position = centerEyeAnchor.transform.position + centerEyeAnchor.transform.forward * depth;
			if (visibilityStrength == 0f && !hidden)
			{
				Hide();
			}
			else if (visibilityStrength > 0f && hidden)
			{
				Debug.Log("___UpdateShow");
				Show();
			}
		}

		public void SetPosition(Vector3 pos, Vector3 normal)
		{
			base.transform.position = pos;
			Quaternion rotation = base.transform.rotation;
			rotation.SetLookRotation(normal, centerEyeAnchor.transform.up);
			base.transform.rotation = rotation;
			depth = (centerEyeAnchor.transform.position - pos).magnitude;
			currentScale = depth * depthScaleMultiplier;
			base.transform.localScale = new Vector3(currentScale, currentScale, currentScale);
			positionSetsThisFrame++;
		}

		public void SetPosition(Vector3 pos)
		{
			SetPosition(pos, centerEyeAnchor.transform.forward);
		}

		public float GetCurrentRadius()
		{
			return cursorRadius * currentScale;
		}

		private void LateUpdate()
		{
			if (positionSetsThisFrame == 0)
			{
				Quaternion rotation = base.transform.rotation;
				rotation.SetLookRotation(centerEyeAnchor.transform.forward, centerEyeAnchor.transform.up);
				base.transform.rotation = rotation;
			}
			positionDelta = base.transform.position - lastPosition;
			lastPosition = base.transform.position;
			positionSetsThisFrame = 0;
		}

		public void RequestHide()
		{
			if (!dimOnHideRequest)
			{
				Hide();
			}
			lastHideRequestTime = Time.time;
		}

		public void RequestShow()
		{
			Show();
			lastShowRequestTime = Time.time;
		}

		public void Hide()
		{
			GlobalVRKanojo.GazePointer_ = false;
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(false);
			}
			if ((bool)GetComponent<Renderer>())
			{
				GetComponent<Renderer>().enabled = false;
			}
			hidden = true;
		}

		public void Show()
		{
			GlobalVRKanojo.GazePointer_ = true;
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(true);
			}
			if ((bool)GetComponent<Renderer>())
			{
				GetComponent<Renderer>().enabled = true;
			}
			hidden = false;
		}
	}
}
