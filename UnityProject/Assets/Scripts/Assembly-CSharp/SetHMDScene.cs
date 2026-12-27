using Manager;
using UnityEngine;

public class SetHMDScene : BaseLoader
{
	[SerializeField]
	private Canvas Canvas_;

	[SerializeField]
	private string nextScenes_;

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
	}
}
