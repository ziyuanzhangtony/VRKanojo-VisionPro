using UnityEngine;
using UnityEngine.UI;
using VRKanojo;

public class ToggleChangeButton : MonoBehaviour
{
	[SerializeField]
	private Toggle[] _Toggles;

	private int nowToggleNo;

	private void Start()
	{
	}

	public void NextChangeToggle()
	{
		if (GlobalVRKanojo._MenuStatus == 2)
		{
			GlobalVRKanojo._MenuStatus = 1;
		}
		nowToggleNo++;
		if (nowToggleNo >= _Toggles.Length)
		{
			nowToggleNo = 0;
		}
		for (int i = 0; i < _Toggles.Length; i++)
		{
			_Toggles[i].isOn = false;
		}
		_Toggles[nowToggleNo].isOn = true;
	}
}
