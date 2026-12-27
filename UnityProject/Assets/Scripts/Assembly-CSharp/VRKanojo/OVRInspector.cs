using System;
using System.Collections;
using System.Collections.Generic;
using Manager;
using NodeConfig;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VRKanojo
{
	public class OVRInspector : MonoBehaviour
	{
		[Serializable]
		public class InspectorShowEvent : UnityEvent
		{
		}

		[Serializable]
		public class InspectorHideEvent : UnityEvent
		{
		}

		private const string filterPrefix = "ONLY_";

		private const string nodeToCull = "ONLY_GEARVR";

		public Button ModeEndButton_;

		public ConfigScene ConfigScene_;

		[Tooltip("Default distance from eye to GUI")]
		[Header("Display parameters")]
		public float eyeToGUIDistance = 1.5f;

		[Tooltip("Key to show/hide UI")]
		[Header("Show/Hide Controls")]
		public KeyCode showKey = KeyCode.Escape;

		[SerializeField]
		[Header("Events")]
		public InspectorShowEvent onInspectorShow = new InspectorShowEvent();

		[SerializeField]
		public InspectorHideEvent onInspectorHide = new InspectorHideEvent();

		public NodeEffect NodeEffect_;

		public NodeInput NodeInput_;

		private bool InitMenuCloseSEFlag;

		private Transform cameraTrans;

		private GameObject canvas;

		private int summoningIgnoreLayers;

		private Button lastSelectedContextButton;

		private float maxInspectorScale = 0.15f;

		private Vector3 cachedPosition;

		private float cachedScaleRatio;

		private EventSystem eventSystemPrefab;

		private OVRInspectorContextDetails currentContext;

		private bool menuActive;

		[SerializeField]
		private Dictionary<string, Canvas> disableCanvas_ = new Dictionary<string, Canvas>();

		[SerializeField]
		private Dictionary<string, GameObject> disableObjs_ = new Dictionary<string, GameObject>();

		public static OVRInspector instance { get; private set; }

		public bool IsMenuActive()
		{
			return menuActive;
		}

		private void Awake()
		{
			if (instance != null)
			{
				Debug.LogError("Existing OVRInspector");
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			instance = this;
			eventSystemPrefab = (EventSystem)Resources.Load("Prefabs/EventSystem", typeof(EventSystem));
			canvas = base.transform.FindChild("Canvas").gameObject;
			cameraTrans = VR_Manager.TrackingRoot;
			LockCursor();
			OnAwakeOrLevelLoad();
			Hide();
		}

		private void OnAwakeOrLevelLoad()
		{
			if (!(instance != this))
			{
				AssignCameraRig();
			}
		}

		public void AssignCameraRig()
		{
			EventSystem eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
			if (eventSystem == null)
			{
				eventSystem = UnityEngine.Object.Instantiate(eventSystemPrefab);
				eventSystem.name = "EventSystem";
				eventSystem.transform.parent = Singleton<Manager.Scene>.Instance.transform;
			}
			else
			{
				Debug.Log("there is EventSystem");
				if (eventSystem.GetComponent<OVRInputModule>() == null)
				{
					eventSystem.gameObject.AddComponent<OVRInputModule>();
				}
			}
			if (null != cameraTrans)
			{
				eventSystem.GetComponent<OVRInputModule>().rayTransform = VR_Manager.CenterEye;
				canvas.GetComponent<Canvas>().worldCamera = VR_Manager.CenterEye.GetComponent<Camera>();
				canvas.GetComponent<Canvas>().enabled = false;
			}
		}

		private void LockCursor()
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}

		public void AddSummoningIgnoreLayers(int layers)
		{
			summoningIgnoreLayers |= layers;
		}

		public void Show(float rotationAroundPlayer = 0f)
		{
			if (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading || SceneManager.GetActiveScene().name.Equals("Exit"))
			{
				return;
			}
			if (0 < disableCanvas_.Count)
			{
				foreach (Canvas value in disableCanvas_.Values)
				{
					value.enabled = false;
				}
			}
			if (0 < disableObjs_.Count)
			{
				foreach (GameObject value2 in disableObjs_.Values)
				{
					value2.transform.localScale = Vector3.zero;
				}
			}
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, "sound/data/systemse.unity3d", "MenuSelect", 0f);
			canvas.GetComponent<Canvas>().enabled = true;
			menuActive = true;
			Reposition(false, rotationAroundPlayer);
			if (true)
			{
				onInspectorShow.Invoke();
			}
		}

		public void Reposition(bool toOrigin = false, float rotationAroundPlayer = 0f)
		{
			Transform centerEye = VR_Manager.CenterEye;
			if (toOrigin)
			{
				base.transform.position = cameraTrans.position + cameraTrans.forward * eyeToGUIDistance * maxInspectorScale * centerEye.transform.lossyScale.x;
				base.transform.localScale = new Vector3(maxInspectorScale, maxInspectorScale, maxInspectorScale) * centerEye.transform.lossyScale.x;
				base.transform.rotation = Quaternion.LookRotation(cameraTrans.TransformVector(Vector3.forward), cameraTrans.TransformVector(Vector3.up));
				return;
			}
			Vector3 forward = centerEye.forward;
			forward = Quaternion.Euler(new Vector3(0f, rotationAroundPlayer, 0f)) * forward;
			forward -= Vector3.Dot(forward, cameraTrans.up) * cameraTrans.up;
			if (forward.sqrMagnitude == 0f)
			{
				forward = Vector3.forward;
			}
			forward.Normalize();
			base.transform.position = centerEye.position + forward * eyeToGUIDistance * maxInspectorScale * centerEye.transform.lossyScale.x;
			base.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
			base.transform.rotation = Quaternion.LookRotation(forward, cameraTrans.TransformVector(Vector3.up));
		}

		private float GetCurrentRotationAroundPlayer()
		{
			Transform centerEye = VR_Manager.CenterEye;
			Vector3 forward = centerEye.transform.forward;
			Vector3 rhs = base.transform.position - centerEye.position;
			forward.y = 0f;
			rhs.y = 0f;
			return Mathf.Asin(Vector3.Cross(forward, rhs).y / (forward.magnitude * rhs.magnitude)) * 57.29578f;
		}

		public void Hide(bool allowWarning = false)
		{
			if (0 < disableCanvas_.Count)
			{
				foreach (Canvas value in disableCanvas_.Values)
				{
					value.enabled = true;
				}
			}
			if (0 < disableObjs_.Count)
			{
				foreach (GameObject value2 in disableObjs_.Values)
				{
					value2.transform.localScale = Vector3.one;
				}
			}
			if (!InitMenuCloseSEFlag)
			{
				InitMenuCloseSEFlag = true;
			}
			else
			{
				Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, "sound/data/systemse.unity3d", "MenuClose", 0f);
			}
			menuActive = false;
			canvas.GetComponent<Canvas>().enabled = false;
			base.transform.localScale = Vector3.zero;
			onInspectorHide.Invoke();
		}

		public void SetDisableCanvas(Canvas[] canvas_)
		{
			disableCanvas_.Clear();
			if (canvas_ == null)
			{
				return;
			}
			for (int i = 0; i < canvas_.Length; i++)
			{
				if (!disableCanvas_.ContainsKey(canvas_[i].name))
				{
					disableCanvas_.Add(canvas_[i].name, canvas_[i]);
				}
			}
		}

		public void SetDisableObjs(GameObject[] objs_)
		{
			disableObjs_.Clear();
			if (objs_ == null)
			{
				return;
			}
			for (int i = 0; i < objs_.Length; i++)
			{
				if (!disableObjs_.ContainsKey(objs_[i].name))
				{
					disableObjs_.Add(objs_[i].name, objs_[i]);
				}
			}
		}

		public void AddDisableObj(GameObject objs_)
		{
			if (null != objs_ && !disableObjs_.ContainsKey(objs_.name))
			{
				disableObjs_.Add(objs_.name, objs_);
			}
		}

		public void AddDisableObjs(GameObject[] objs_)
		{
			if (objs_ != null)
			{
				for (int i = 0; i < objs_.Length; i++)
				{
					AddDisableObj(objs_[i]);
				}
			}
		}

		public void RemoveDisableObj(string name_)
		{
			if (disableObjs_.ContainsKey(name_))
			{
				disableObjs_.Remove(name_);
			}
		}

		private void SelectContextButton(OVRInspectorContextDetails contextDetails, Button button = null)
		{
			if ((bool)lastSelectedContextButton)
			{
				lastSelectedContextButton.interactable = true;
			}
			lastSelectedContextButton = button;
			if ((bool)lastSelectedContextButton)
			{
				lastSelectedContextButton.interactable = false;
			}
			ContextActivated(contextDetails);
		}

		private void ContextActivated(OVRInspectorContextDetails contextDetails)
		{
			if (contextDetails != currentContext)
			{
				if (currentContext != null)
				{
					currentContext.SetContextActive(this, false);
				}
				currentContext = contextDetails;
				currentContext.SetContextActive(this, true);
			}
		}

		private void SetButtonText(Button button, string newText)
		{
			foreach (Transform item in button.transform)
			{
				Text component = item.GetComponent<Text>();
				if (component != null)
				{
					component.text = newText;
					break;
				}
			}
		}

		private void Update()
		{
			if (Singleton<Manager.Scene>.IsInstance() && Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				return;
			}
			if (menuActive)
			{
				if (Input.GetKeyDown(showKey) || VK_Input.MenuButtonDown)
				{
					Hide();
				}
			}
			else if (Input.GetKeyDown(showKey) || VK_Input.MenuButtonDown)
			{
				Show(0f);
			}
		}

		public void DoQuit()
		{
			StartCoroutine(QuitApp());
		}

		private IEnumerator QuitApp()
		{
			Hide();
			yield return null;
			Application.Quit();
		}

		private int GetLayerOrReportError(string layer)
		{
			int num = LayerMask.NameToLayer(layer);
			if (num == -1)
			{
				Debug.LogError(string.Format("No \"{0}\" layer exists", layer));
			}
			return num;
		}

		private void ReparentChildren(Transform src, Transform dst, int startIndex)
		{
			int num = startIndex;
			foreach (Transform item in src)
			{
				item.SetParent(dst);
				item.SetSiblingIndex(num);
				num++;
			}
		}

		private void DestroyAllChildren(Transform t)
		{
			foreach (Transform item in t)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		private void CullPlatformSpecificObjects(GameObject obj)
		{
			bool flag = false;
			do
			{
				int childCount = obj.transform.childCount;
				flag = false;
				for (int i = 0; i < childCount; i++)
				{
					Transform child = obj.transform.GetChild(i);
					if (child.childCount > 0)
					{
						if (child.name.Equals("ONLY_GEARVR") && child.childCount > 0)
						{
							child.name = "REMOVED";
							DestroyAllChildren(child);
							flag = true;
							break;
						}
						if (child.name.IndexOf("ONLY_") == 0 && child.childCount > 0)
						{
							ReparentChildren(child, obj.transform, i + 1);
							flag = true;
							break;
						}
						CullPlatformSpecificObjects(child.gameObject);
					}
				}
			}
			while (flag);
		}

		private bool IsLabeledDontMove(GameObject panel)
		{
			return panel.tag.CompareTo("dontmove") == 0;
		}
	}
}
