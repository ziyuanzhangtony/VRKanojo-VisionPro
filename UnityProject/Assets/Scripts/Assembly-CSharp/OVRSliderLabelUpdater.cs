using UnityEngine;
using UnityEngine.UI;

public class OVRSliderLabelUpdater : MonoBehaviour
{
	public Text sliderValueField;

	public Slider slider;

	public bool setLabelAtStart = true;

	private void Start()
	{
		if (setLabelAtStart)
		{
			SetValue(slider.value);
		}
	}

	public void SetValue(float v)
	{
		if (sliderValueField != null)
		{
			sliderValueField.text = string.Format("{0:0.00}", v);
		}
	}
}
