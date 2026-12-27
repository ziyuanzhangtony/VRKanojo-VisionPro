using UnityEngine;
using UnityEngine.UI;

public class ChangeSliderValueText : MonoBehaviour
{
	[SerializeField]
	private Slider mainSlider;

	[SerializeField]
	private Text valueText_;

	private void Start()
	{
		mainSlider.onValueChanged.AddListener(delegate
		{
			ChangeSliderValue();
		});
	}

	public void ChangeSliderValue()
	{
		valueText_.text = mainSlider.value.ToString();
	}
}
