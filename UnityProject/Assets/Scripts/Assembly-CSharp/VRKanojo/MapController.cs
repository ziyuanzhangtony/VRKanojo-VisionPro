using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRKanojo
{
	public class MapController : MonoBehaviour
	{
		[SerializeField]
		private string MapName_;

		[SerializeField]
		private GameObject[] MapHelper_;

		private void Start()
		{
			if (MapHelper_ == null || 0 >= MapHelper_.Length)
			{
				return;
			}
			switch (SceneManager.GetActiveScene().name)
			{
			case "DressRoom":
				MapHelper_[0].SetActive(false);
				break;
			case "VK_Adv":
			{
				for (int i = 0; i < MapHelper_.Length; i++)
				{
					MapHelper_[i].SetActive(false);
				}
				break;
			}
			}
		}
	}
}
