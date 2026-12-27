using System;
using UnityEngine;
using UnityEngine.UI;

public class VRMenuMove : MonoBehaviour
{
	[SerializeField]
	private Text _watchText;

	private float secondTime;

	private bool secondFlag;

	private void Update()
	{
		if (null != _watchText)
		{
			SetWatch();
		}
	}

	private void SetWatch()
	{
		secondTime += Time.deltaTime;
		if (1f <= secondTime)
		{
			secondTime = 0f;
			secondFlag = !secondFlag;
		}
		string text = "PM";
		if (int.Parse(DateTime.Now.ToString("HH")) < 12)
		{
			text = "AM";
		}
		if ((bool)_watchText)
		{
			_watchText.text = ((!secondFlag) ? (DateTime.Now.ToString("hh mm ") + text) : (DateTime.Now.ToString("hh:mm ") + text));
		}
	}
}
