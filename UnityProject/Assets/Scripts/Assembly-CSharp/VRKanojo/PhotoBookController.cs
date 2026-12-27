using UnityEngine;

namespace VRKanojo
{
	public class PhotoBookController : MonoBehaviour
	{
		[SerializeField]
		[Header("---PhoneController--------------")]
		private PhoneController _PhoneController;

		public void PhotoBookAfterClose()
		{
			if ((bool)_PhoneController)
			{
				_PhoneController.PhotoBookAfterClose();
			}
		}
	}
}
