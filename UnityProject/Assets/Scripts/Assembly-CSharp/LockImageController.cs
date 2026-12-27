using UnityEngine;
using UnityEngine.UI;

public class LockImageController : MonoBehaviour
{
	[SerializeField]
	private Image Image_;

	[SerializeField]
	private Selectable Selectable_;

	private void Start()
	{
		Image_ = GetComponent<Image>();
	}

	private void Update()
	{
		if (null != Selectable_)
		{
			Image_.enabled = !Selectable_.IsInteractable();
		}
	}
}
