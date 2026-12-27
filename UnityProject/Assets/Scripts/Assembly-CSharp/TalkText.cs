using UnityEngine;
using UnityEngine.UI;

public class TalkText : MonoBehaviour
{
	public Canvas canvas;

	public Text text;

	public float showTime = 3f;

	private void Start()
	{
	}

	public void Setup(string str, float time)
	{
		text.text = str;
		showTime = time;
		canvas.enabled = showTime > 0f;
	}

	private void Update()
	{
		if (showTime > 0f)
		{
			showTime -= Time.deltaTime;
		}
		canvas.enabled = showTime > 0f;
	}
}
