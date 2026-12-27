using System;
using UnityEngine;
using UnityEngine.UI;

namespace Config
{
	public class ColorPicker : MonoBehaviour
	{
		public enum ColorType
		{
			Hue = 0,
			Saturation = 1,
			Value = 2,
			Red = 3,
			Green = 4,
			Blue = 5,
			Alpha = 6
		}

		public enum PickerMode
		{
			Hue = 0,
			Saturation = 1,
			Value = 2,
			Red = 3,
			Green = 4,
			Blue = 5
		}

		public enum ControlType
		{
			PickerRect = 0,
			PickerSlider = 1,
			PickerSliderA = 2
		}

		public delegate void UpdateColor(Color color);

		public UpdateColor updateColorFunc;

		public Image imgColorSample;

		public PickerMode pickerMode;

		public Toggle[] togglePickerMode = new Toggle[Enum.GetValues(typeof(PickerMode)).Length];

		public Slider pickerSlider;

		public Slider pickerSliderA;

		public Image[] imgPicker = new Image[2];

		public UI_InfoPicker infoPicker;

		public RectTransform rtfPickerPos;

		[SerializeField]
		private bool isAlpha = true;

		private float[] colorValue = new float[Enum.GetValues(typeof(ColorType)).Length];

		private Texture2D[] texPickerRect = new Texture2D[2];

		private Vector2[] texPickerSize = new Vector2[2];

		private bool disableSetColor;

		private bool initSetColor;

		public void ChangePickerMode(UI_Parameter param)
		{
			if (null == param)
			{
				return;
			}
			Toggle component = param.GetComponent<Toggle>();
			if ((bool)component && component.isOn)
			{
				PickerMode pickerMode = (PickerMode)(int)Enum.ToObject(typeof(PickerMode), param.index);
				if (this.pickerMode != pickerMode)
				{
					this.pickerMode = pickerMode;
					ChangePickerMode();
				}
			}
		}

		public void ChangePickerRectColor()
		{
			if (null == texPickerRect[0])
			{
				return;
			}
			int num = (int)pickerMode / 3;
			int num2 = (int)pickerMode % 3;
			int num3 = (int)texPickerSize[0].x;
			int num4 = (int)texPickerSize[0].y;
			Color[] array = new Color[num4 * num3];
			switch (num)
			{
			case 0:
			{
				int[,] array3 = new int[3, 3]
				{
					{ 1, 2, 0 },
					{ 0, 2, 1 },
					{ 0, 1, 2 }
				};
				float[] rateHSV = GetRateHSV();
				for (int k = 0; k < num4; k++)
				{
					for (int l = 0; l < num3; l++)
					{
						rateHSV[array3[num2, 0]] = Mathf.InverseLerp(0f, texPickerSize[0].x, l);
						rateHSV[array3[num2, 1]] = Mathf.InverseLerp(0f, texPickerSize[0].y, k);
						array[k * num3 + l] = HsvColor.ToRgb(360f * rateHSV[0], rateHSV[1], rateHSV[2]);
					}
				}
				break;
			}
			case 1:
			{
				int[,] array2 = new int[3, 3]
				{
					{ 2, 1, 0 },
					{ 2, 0, 1 },
					{ 0, 1, 2 }
				};
				float[] rateRGB = GetRateRGB();
				for (int i = 0; i < num4; i++)
				{
					for (int j = 0; j < num3; j++)
					{
						rateRGB[array2[num2, 0]] = Mathf.InverseLerp(0f, texPickerSize[0].x, j);
						rateRGB[array2[num2, 1]] = Mathf.InverseLerp(0f, texPickerSize[0].y, i);
						array[i * num3 + j] = new Color(rateRGB[0], rateRGB[1], rateRGB[2]);
					}
				}
				break;
			}
			}
			texPickerRect[0].SetPixels(array);
			texPickerRect[0].Apply();
		}

		public void ChangePickerSliderColor()
		{
			if (null == texPickerRect[1])
			{
				return;
			}
			int num = (int)pickerMode / 3;
			int num2 = (int)pickerMode % 3;
			int num3 = (int)texPickerSize[1].x;
			int num4 = (int)texPickerSize[1].y;
			Color[] array = new Color[num4 * num3];
			switch (num)
			{
			case 0:
			{
				float[] rateHSV = GetRateHSV();
				if (num2 == 0)
				{
					rateHSV[1] = 1f;
					rateHSV[2] = 1f;
				}
				for (int k = 0; k < num4; k++)
				{
					for (int l = 0; l < num3; l++)
					{
						rateHSV[num2] = Mathf.InverseLerp(0f, texPickerSize[1].y, k);
						array[k * num3 + l] = HsvColor.ToRgb(rateHSV[0] * 360f, rateHSV[1], rateHSV[2]);
					}
				}
				break;
			}
			case 1:
			{
				float[] rateRGB = GetRateRGB();
				for (int i = 0; i < num4; i++)
				{
					for (int j = 0; j < num3; j++)
					{
						rateRGB[num2] = Mathf.InverseLerp(0f, texPickerSize[1].y, i);
						array[i * num3 + j] = new Color(rateRGB[0], rateRGB[1], rateRGB[2]);
					}
				}
				break;
			}
			}
			texPickerRect[1].SetPixels(array);
			texPickerRect[1].Apply();
		}

		public void ChangePickerRectPos()
		{
			if (!(null == rtfPickerPos))
			{
				switch (pickerMode)
				{
				case PickerMode.Hue:
				{
					float[] rateHSV3 = GetRateHSV();
					float x6 = imgPicker[0].rectTransform.sizeDelta.x * rateHSV3[1];
					float y6 = imgPicker[0].rectTransform.sizeDelta.y * rateHSV3[2];
					rtfPickerPos.anchoredPosition = new Vector2(x6, y6);
					break;
				}
				case PickerMode.Saturation:
				{
					float[] rateHSV2 = GetRateHSV();
					float x5 = imgPicker[0].rectTransform.sizeDelta.x * rateHSV2[0];
					float y5 = imgPicker[0].rectTransform.sizeDelta.y * rateHSV2[2];
					rtfPickerPos.anchoredPosition = new Vector2(x5, y5);
					break;
				}
				case PickerMode.Value:
				{
					float[] rateHSV = GetRateHSV();
					float x4 = imgPicker[0].rectTransform.sizeDelta.x * rateHSV[0];
					float y4 = imgPicker[0].rectTransform.sizeDelta.y * rateHSV[1];
					rtfPickerPos.anchoredPosition = new Vector2(x4, y4);
					break;
				}
				case PickerMode.Red:
				{
					float[] rateRGB3 = GetRateRGB();
					float x3 = imgPicker[0].rectTransform.sizeDelta.x * rateRGB3[2];
					float y3 = imgPicker[0].rectTransform.sizeDelta.y * rateRGB3[1];
					rtfPickerPos.anchoredPosition = new Vector2(x3, y3);
					break;
				}
				case PickerMode.Green:
				{
					float[] rateRGB2 = GetRateRGB();
					float x2 = imgPicker[0].rectTransform.sizeDelta.x * rateRGB2[2];
					float y2 = imgPicker[0].rectTransform.sizeDelta.y * rateRGB2[0];
					rtfPickerPos.anchoredPosition = new Vector2(x2, y2);
					break;
				}
				case PickerMode.Blue:
				{
					float[] rateRGB = GetRateRGB();
					float x = imgPicker[0].rectTransform.sizeDelta.x * rateRGB[0];
					float y = imgPicker[0].rectTransform.sizeDelta.y * rateRGB[1];
					rtfPickerPos.anchoredPosition = new Vector2(x, y);
					break;
				}
				}
			}
		}

		public void ChangePickerSliderPos()
		{
			if (!(null == pickerSlider))
			{
				switch (pickerMode)
				{
				case PickerMode.Hue:
				{
					float[] rateHSV3 = GetRateHSV();
					pickerSlider.value = rateHSV3[0];
					break;
				}
				case PickerMode.Saturation:
				{
					float[] rateHSV2 = GetRateHSV();
					pickerSlider.value = rateHSV2[1];
					break;
				}
				case PickerMode.Value:
				{
					float[] rateHSV = GetRateHSV();
					pickerSlider.value = rateHSV[2];
					break;
				}
				case PickerMode.Red:
				{
					float[] rateRGB3 = GetRateRGB();
					pickerSlider.value = rateRGB3[0];
					break;
				}
				case PickerMode.Green:
				{
					float[] rateRGB2 = GetRateRGB();
					pickerSlider.value = rateRGB2[1];
					break;
				}
				case PickerMode.Blue:
				{
					float[] rateRGB = GetRateRGB();
					pickerSlider.value = rateRGB[2];
					break;
				}
				}
			}
		}

		public void ChangePickerSliderAPos()
		{
			if (!(null == pickerSliderA))
			{
				pickerSliderA.value = GetColorAlpha();
			}
		}

		public void SetColor(HsvColor _hsv, ControlType ctrlType)
		{
			if (!disableSetColor)
			{
				colorValue[0] = _hsv.H;
				colorValue[1] = _hsv.S;
				colorValue[2] = _hsv.V;
				Color color = HsvColor.ToRgb(_hsv);
				colorValue[3] = color.r;
				colorValue[4] = color.g;
				colorValue[5] = color.b;
				SetColor(ctrlType);
			}
		}

		public void SetColor(Color _rgb, ControlType ctrlType)
		{
			if (!disableSetColor)
			{
				colorValue[3] = _rgb.r;
				colorValue[4] = _rgb.g;
				colorValue[5] = _rgb.b;
				colorValue[6] = _rgb.a;
				HsvColor hsvColor = HsvColor.FromRgb(_rgb);
				colorValue[0] = hsvColor.H;
				colorValue[1] = hsvColor.S;
				colorValue[2] = hsvColor.V;
				SetColor(ctrlType);
			}
		}

		public void SetAlpha(float _alpha, ControlType ctrlType)
		{
			if (!disableSetColor)
			{
				colorValue[6] = _alpha;
				SetColor(ctrlType);
			}
		}

		public void SetColor(ControlType ctrlType)
		{
			if (!disableSetColor)
			{
				disableSetColor = true;
				switch (ctrlType)
				{
				case ControlType.PickerRect:
					ChangePickerSliderColor();
					break;
				case ControlType.PickerSlider:
					ChangePickerRectColor();
					break;
				}
				if ((bool)imgColorSample)
				{
					imgColorSample.color = new Color(colorValue[3], colorValue[4], colorValue[5], colorValue[6]);
				}
				if (updateColorFunc != null)
				{
					Color color = new Color(colorValue[3], colorValue[4], colorValue[5], colorValue[6]);
					updateColorFunc(color);
				}
				disableSetColor = false;
			}
		}

		public void SetColor(Color _color)
		{
			initSetColor = true;
			colorValue[3] = _color.r;
			colorValue[4] = _color.g;
			colorValue[5] = _color.b;
			colorValue[6] = _color.a;
			HsvColor hsvColor = HsvColor.FromRgb(_color);
			colorValue[0] = hsvColor.H;
			colorValue[1] = hsvColor.S;
			colorValue[2] = hsvColor.V;
			ChangePickerRectPos();
			ChangePickerSliderPos();
			ChangePickerSliderAPos();
		}

		private void ChangePickerMode()
		{
			disableSetColor = true;
			ChangePickerRectPos();
			ChangePickerSliderPos();
			ChangePickerRectColor();
			ChangePickerSliderColor();
			disableSetColor = false;
		}

		private float[] GetRateRGB()
		{
			return new float[4]
			{
				colorValue[3],
				colorValue[4],
				colorValue[5],
				colorValue[6]
			};
		}

		private float[] GetRateHSV()
		{
			return new float[3]
			{
				Mathf.InverseLerp(0f, 360f, colorValue[0]),
				colorValue[1],
				colorValue[2]
			};
		}

		public Color GetColorRGB()
		{
			return new Color(colorValue[3], colorValue[4], colorValue[5], colorValue[6]);
		}

		public HsvColor GetColorHSV()
		{
			return new HsvColor(colorValue[0], colorValue[1], colorValue[2]);
		}

		public float GetColorAlpha()
		{
			return colorValue[6];
		}

		public void OnChangePickerSliderValue(float value)
		{
			switch (pickerMode)
			{
			case PickerMode.Hue:
			{
				HsvColor colorHSV3 = GetColorHSV();
				colorHSV3.H = value * 360f;
				SetColor(colorHSV3, ControlType.PickerSlider);
				break;
			}
			case PickerMode.Saturation:
			{
				HsvColor colorHSV2 = GetColorHSV();
				colorHSV2.S = value;
				SetColor(colorHSV2, ControlType.PickerSlider);
				break;
			}
			case PickerMode.Value:
			{
				HsvColor colorHSV = GetColorHSV();
				colorHSV.V = value;
				SetColor(colorHSV, ControlType.PickerSlider);
				break;
			}
			case PickerMode.Red:
			{
				Color colorRGB3 = GetColorRGB();
				colorRGB3.r = value;
				SetColor(colorRGB3, ControlType.PickerSlider);
				break;
			}
			case PickerMode.Green:
			{
				Color colorRGB2 = GetColorRGB();
				colorRGB2.g = value;
				SetColor(colorRGB2, ControlType.PickerSlider);
				break;
			}
			case PickerMode.Blue:
			{
				Color colorRGB = GetColorRGB();
				colorRGB.b = value;
				SetColor(colorRGB, ControlType.PickerSlider);
				break;
			}
			}
		}

		public void OnChangePickerSliderValueA(float value)
		{
			SetAlpha(value, ControlType.PickerSliderA);
		}

		public void OnChangePickerRectValue()
		{
			float x = infoPicker.imagePos.x;
			float y = infoPicker.imagePos.y;
			Vector2 zero = Vector2.zero;
			zero.x = rtfPickerPos.localPosition.x;
			zero.y = rtfPickerPos.localPosition.y;
			if (zero.x != x || zero.y != y)
			{
				rtfPickerPos.localPosition = new Vector3(x, y, 0f);
				switch (pickerMode)
				{
				case PickerMode.Hue:
				{
					HsvColor colorHSV3 = GetColorHSV();
					colorHSV3.S = infoPicker.imageRate.x;
					colorHSV3.V = infoPicker.imageRate.y;
					SetColor(colorHSV3, ControlType.PickerRect);
					break;
				}
				case PickerMode.Saturation:
				{
					HsvColor colorHSV2 = GetColorHSV();
					colorHSV2.H = infoPicker.imageRate.x * 360f;
					colorHSV2.V = infoPicker.imageRate.y;
					SetColor(colorHSV2, ControlType.PickerRect);
					break;
				}
				case PickerMode.Value:
				{
					HsvColor colorHSV = GetColorHSV();
					colorHSV.H = infoPicker.imageRate.x * 360f;
					colorHSV.S = infoPicker.imageRate.y;
					SetColor(colorHSV, ControlType.PickerRect);
					break;
				}
				case PickerMode.Red:
				{
					Color colorRGB3 = GetColorRGB();
					colorRGB3.b = infoPicker.imageRate.x;
					colorRGB3.g = infoPicker.imageRate.y;
					SetColor(colorRGB3, ControlType.PickerRect);
					break;
				}
				case PickerMode.Green:
				{
					Color colorRGB2 = GetColorRGB();
					colorRGB2.b = infoPicker.imageRate.x;
					colorRGB2.r = infoPicker.imageRate.y;
					SetColor(colorRGB2, ControlType.PickerRect);
					break;
				}
				case PickerMode.Blue:
				{
					Color colorRGB = GetColorRGB();
					colorRGB.r = infoPicker.imageRate.x;
					colorRGB.g = infoPicker.imageRate.y;
					SetColor(colorRGB, ControlType.PickerRect);
					break;
				}
				}
			}
		}

		private void Start()
		{
			if (!initSetColor)
			{
				colorValue[0] = 0f;
				colorValue[1] = 0f;
				colorValue[2] = 1f;
				colorValue[3] = 1f;
				colorValue[4] = 1f;
				colorValue[5] = 1f;
				colorValue[6] = 1f;
				initSetColor = true;
			}
			if ((bool)pickerSliderA)
			{
				pickerSliderA.gameObject.SetActive(isAlpha);
			}
			for (int i = 0; i < imgPicker.Length; i++)
			{
				if ((bool)imgPicker[i])
				{
					texPickerRect[i] = imgPicker[i].mainTexture as Texture2D;
					texPickerSize[i].x = texPickerRect[i].width;
					texPickerSize[i].y = texPickerRect[i].height;
				}
			}
			if (0 < togglePickerMode.Length && (bool)togglePickerMode[(int)pickerMode])
			{
				Toggle toggle = togglePickerMode[(int)pickerMode];
				if ((bool)toggle)
				{
					toggle.isOn = true;
				}
			}
			ChangePickerMode();
		}

		private void Update()
		{
			if ((bool)infoPicker && infoPicker.isOn && (bool)rtfPickerPos)
			{
				OnChangePickerRectValue();
			}
		}
	}
}
