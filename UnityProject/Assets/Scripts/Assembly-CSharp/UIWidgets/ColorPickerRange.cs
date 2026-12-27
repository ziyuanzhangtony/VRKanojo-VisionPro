using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerRange : MonoBehaviour
	{
		[SerializeField]
		private Slider slider;

		[SerializeField]
		private Image sliderBackground;

		[SerializeField]
		private Shader defaultShader;

		[SerializeField]
		private Color colorLeft = Color.black;

		[SerializeField]
		private Color colorRight = Color.white;

		[SerializeField]
		private Color color = Color.white;

		[SerializeField]
		public ColorRGBChangedEvent OnChange = new ColorRGBChangedEvent();

		private bool isStarted;

		protected bool inUpdateMode;

		protected List<float> Diffs = new List<float>();

		public Slider Slider
		{
			get
			{
				return slider;
			}
			set
			{
				SetSlider(value);
			}
		}

		public Image SliderBackground
		{
			get
			{
				return sliderBackground;
			}
			set
			{
				sliderBackground = value;
				UpdateMaterial();
			}
		}

		public Shader DefaultShader
		{
			get
			{
				return defaultShader;
			}
			set
			{
				defaultShader = value;
				UpdateMaterial();
			}
		}

		public Color ColorLeft
		{
			get
			{
				return colorLeft;
			}
			set
			{
				colorLeft = value;
				UpdateView();
				ValueChanged();
			}
		}

		public Color ColorRight
		{
			get
			{
				return colorRight;
			}
			set
			{
				colorRight = value;
				UpdateView();
				ValueChanged();
			}
		}

		public Color Color
		{
			get
			{
				return color;
			}
			set
			{
				inUpdateMode = true;
				SetColor(value);
				UpdateView();
				OnChange.Invoke(color);
				inUpdateMode = false;
			}
		}

		public virtual void Start()
		{
			if (!isStarted)
			{
				isStarted = true;
				Slider = slider;
				Slider.minValue = 0f;
				Slider.maxValue = 255f;
				Slider.wholeNumbers = true;
				UpdateMaterial();
			}
		}

		protected virtual void OnEnable()
		{
			UpdateMaterial();
		}

		protected virtual void SetSlider(Slider value)
		{
			if (slider != null)
			{
				slider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			slider = value;
			if (slider != null)
			{
				slider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		private void SliderValueChanged(float value)
		{
			ValueChanged();
		}

		protected virtual void SetColor(Color value)
		{
			Diffs.Clear();
			if (ColorRight.r - ColorLeft.r != 0f)
			{
				Diffs.Add(Mathf.Abs((value.r - ColorLeft.r) / (ColorRight.r - ColorLeft.r)));
			}
			if (ColorRight.g - ColorLeft.g != 0f)
			{
				Diffs.Add(Mathf.Abs((value.g - ColorLeft.g) / (ColorRight.g - ColorLeft.g)));
			}
			if (ColorRight.b - ColorLeft.b != 0f)
			{
				Diffs.Add(Mathf.Abs((value.b - ColorLeft.b) / (ColorRight.b - ColorLeft.b)));
			}
			if (ColorRight.a - ColorLeft.a != 0f)
			{
				Diffs.Add(Mathf.Abs((value.a - ColorLeft.a) / (ColorRight.a - ColorLeft.a)));
			}
			float num = ((Diffs.Count != 0) ? (Diffs.Sum() / (float)Diffs.Count) : 1f);
			color = Color.Lerp(ColorLeft, ColorRight, num);
			Slider.value = num * (Slider.maxValue - Slider.minValue);
		}

		protected virtual void ValueChanged()
		{
			if (!inUpdateMode)
			{
				color = Color.Lerp(ColorLeft, ColorRight, Slider.value / (Slider.maxValue - Slider.minValue));
				OnChange.Invoke(color);
			}
		}

		protected virtual void UpdateMaterial()
		{
			if (!(defaultShader == null))
			{
				sliderBackground.material = new Material(defaultShader);
				UpdateViewReal();
			}
		}

		protected virtual void UpdateView()
		{
			UpdateViewReal();
			slider.gameObject.SetActive(false);
			slider.gameObject.SetActive(true);
		}

		protected virtual void UpdateViewReal()
		{
			inUpdateMode = true;
			SetColor(color);
			if (slider.direction == Slider.Direction.LeftToRight || slider.direction == Slider.Direction.RightToLeft)
			{
				sliderBackground.material.SetColor("_ColorLeft", ColorLeft);
				sliderBackground.material.SetColor("_ColorRight", ColorRight);
			}
			else
			{
				sliderBackground.material.SetColor("_ColorBottom", ColorLeft);
				sliderBackground.material.SetColor("_ColorTop", ColorRight);
			}
			inUpdateMode = false;
		}
	}
}
