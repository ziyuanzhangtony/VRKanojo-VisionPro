using Manager;
using UnityEngine;

public class CheckHMDScene : BaseLoader
{
	[SerializeField]
	private Canvas Canvas_;

	private void Start()
	{
		if ((bool)Singleton<VRCamera>.Instance && null != Canvas_)
		{
			Canvas_.worldCamera = Camera.main;
		}
	}

	protected override void Update()
	{
		base.Update();
		if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
		{
			Application.Quit();
		}
	}
}
