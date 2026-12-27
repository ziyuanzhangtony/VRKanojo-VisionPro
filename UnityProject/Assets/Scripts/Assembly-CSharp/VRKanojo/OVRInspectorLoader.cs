using System.Collections;
using Manager;
using UnityEngine;

namespace VRKanojo
{
	public class OVRInspectorLoader : MonoBehaviour
	{
		[Tooltip("You may want to delay summoning the menu a small amount of time to allow for physics to settle the players position. -1 means don't summon")]
		public float summonMenuDelay = 0.65f;

		[Tooltip("Panel Disable When Menu Active")]
		public Canvas[] disableCanvas;

		[SerializeField]
		[Header("Events")]
		public OVRInspector.InspectorShowEvent onInspectorShow = new OVRInspector.InspectorShowEvent();

		[SerializeField]
		public OVRInspector.InspectorHideEvent onInspectorHide = new OVRInspector.InspectorHideEvent();

		[SerializeField]
		private Vector3 InsoectorInitPos = Vector3.zero;

		[SerializeField]
		private Vector3 InsoectorInitRot = Vector3.zero;

		private void Awake()
		{
			Object[] array = Object.FindObjectsOfType(typeof(OVRInspectorLoader));
			if (array.Length > 1)
			{
				Debug.LogError("More than 1 InspectorLoader in scene");
			}
			if (!OVRInspector.instance)
			{
				GameObject gameObject = Object.Instantiate((GameObject)Resources.Load("Prefabs/VRKanojo_OVRInspector", typeof(GameObject)));
				if (null != gameObject)
				{
					if (Singleton<Scene>.IsInstance())
					{
						Singleton<Scene>.Instance.VRKanojoCommandControl_.inspectorOBJ_ = gameObject.GetComponent<OVRInspector>();
					}
					gameObject.name = "OVRInspector";
					Object.DontDestroyOnLoad(gameObject);
				}
			}
			OVRInspector.instance.onInspectorShow = onInspectorShow;
			OVRInspector.instance.onInspectorHide = onInspectorHide;
			OVRInspector.instance.SetDisableCanvas(disableCanvas);
			OVRInspector.instance.gameObject.transform.localPosition = InsoectorInitPos;
			OVRInspector.instance.gameObject.transform.localEulerAngles = InsoectorInitRot;
		}

		private void Start()
		{
			if (summonMenuDelay > 0f)
			{
				StartCoroutine(DelayedMenuSummon());
			}
		}

		private IEnumerator DelayedMenuSummon()
		{
			yield return new WaitForSeconds(summonMenuDelay);
			base.gameObject.SetActive(false);
		}
	}
}
