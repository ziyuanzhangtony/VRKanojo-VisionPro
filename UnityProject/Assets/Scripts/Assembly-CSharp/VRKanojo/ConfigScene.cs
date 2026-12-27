using System.Collections.Generic;
using System.Linq;
using Manager;
using NodeConfig;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VRKanojo
{
	public class ConfigScene : BaseLoader
	{
		[Header("Header-----------------------------------------")]
		public Selectable ClothHeader_;

		public Selectable AccessoryHeader_;

		public Selectable ViewHeder_;

		public Selectable ProHeader_;

		[Header("ModeEnd-----------------------------------------")]
		[Space(10f)]
		public Button ModeEnd_;

		[Space(10f)]
		[Header("ModeEnd-----------------------------------------")]
		public GameObject NonControllerPanel_;

		[Header("Config Node-----------------------------------------")]
		[SerializeField]
		[Space(10f)]
		private List<NodeBase> listNode = new List<NodeBase>();

		private void Start()
		{
			listNode.ForEach((NodeBase v) =>
			{
				v.Init();
			});
			HeaderInit();
		}

		protected override void Update()
		{
			if (!Singleton<Manager.Scene>.IsInstance() || !Singleton<Manager.Scene>.Instance.IsNowLoadingFade)
			{
				bool flag = false;
				flag |= SceneManager.GetActiveScene().name.Equals("VR_Houshi");
				flag |= SceneManager.GetActiveScene().name.Equals("VR_Sonyu");
				flag |= SceneManager.GetActiveScene().name.Equals("aibu");
				flag |= SceneManager.GetActiveScene().name.Equals("kiss");
				flag |= SceneManager.GetActiveScene().name.Equals("TrueLesson");
				flag |= SceneManager.GetActiveScene().name.Equals("DressRoom");
				flag |= SceneManager.GetActiveScene().name.Equals("PhotoRoom");
				flag |= SceneManager.GetActiveScene().name.Equals("Route");
				flag |= SceneManager.GetActiveScene().name.Equals("InteractiveRoute");
				if (null != ModeEnd_)
				{
					ModeEnd_.gameObject.SetActive(flag);
				}
				NonControllerPanel_.SetActive(Manager.Config.IntputData.controlType == 0);
				base.Update();
			}
		}

		public void HeaderInit()
		{
			if (Singleton<Game>.IsInstance())
			{
				ClothHeader_.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
				ViewHeder_.gameObject.SetActive(GlobalVRKanojo.isEnableSexMode);
				ClothHeader_.interactable = Singleton<Game>.Instance.isEnding;
				AccessoryHeader_.interactable = Singleton<Game>.Instance.isEnding;
				ProHeader_.interactable = Singleton<Game>.Instance.isEnding;
			}
		}

		public void NodeReActive()
		{
			NodeBase[] array = listNode.Where((NodeBase v) => v.name == "Guide content").ToArray();
			if (array != null)
			{
				NodeBase[] array2 = array;
				for (int num = 0; num < array2.Length; num++)
				{
					NodeGame nodeGame = (NodeGame)array2[num];
					nodeGame.HGuideSwitchReActive();
				}
			}
			NodeBase[] array3 = listNode.Where((NodeBase v) => v.name == "Main content").ToArray();
			if (array3 != null)
			{
				NodeBase[] array4 = array3;
				for (int num2 = 0; num2 < array4.Length; num2++)
				{
					NodeInput nodeInput = (NodeInput)array4[num2];
					nodeInput.HInteractiveSwitchReActive();
				}
			}
		}
	}
}
