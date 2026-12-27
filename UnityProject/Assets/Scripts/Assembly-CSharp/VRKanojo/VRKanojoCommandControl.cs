using I2.Loc;
using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo
{
	public class VRKanojoCommandControl : MonoBehaviour
	{
		public GameObject oculusRoot;

		public GameObject viveRoot;

		[Header("---For Inspector--------------")]
		public OVRInspector inspectorOBJ_;

		[Header("---For TextController--------------")]
		public Text Text_textText;

		public Localize Text_Localize_;

		public TypefaceAnimator Text_typefaceAnimator;

		[Header("---For Yes No Controller--------------")]
		public Transform YesNo_SelectRoot_;

		public Localize YesNo_Localize_;

		public Animator YesNo_YesAnim_;

		public Animator YesNo_NoAnim_;

		public Animator YesNo_TextAnim_;

		[Header("---For VREventController--------------")]
		public Transform Event_AdviceObj_;

		public Text Event_AdviceText_;

		public Transform Event_TimerObj_;

		public Progressbar Event_TimerSlider_;

		public Lights_ADV lightObj_;

		public Light Event_cameraLightFront_;

		public Light Event_cameraLightBack_;

		public Canvas Event_TextCanvas_;

		[Header("---For Cloth Collider--------------")]
		public CapsuleCollider[] clothColliders_;

		[Header("---For Dynamic Hand--------------")]
		public DynamicBoneCollider[] d_DynamicBoneColliders_;

		[Header("---For Look Target Hand--------------")]
		public Transform Hand_Index1_R;

		public Transform Hand_Index1_L;

		[Header("---For Tang--------------")]
		public GameObject[] Tangs_;

		private void Awake()
		{
			VR_Manager.CheckDevice();
			VR_Manager.Setup(oculusRoot, viveRoot);
			for (int i = 0; i < Tangs_.Length; i++)
			{
				Tangs_[i].SetActive(false);
			}
		}

		private void Update()
		{
			VK_Input.Update();
		}
	}
}
