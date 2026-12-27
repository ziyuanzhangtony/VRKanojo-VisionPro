using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ColorPicker")]
	public class ColorPicker : MonoBehaviour
	{
		public const int ValueLimit = 80;

		[SerializeField]
		private ColorPickerRGBPalette rgbPalette;

		[SerializeField]
		private ColorPickerRGBBlock rgbBlock;

		[SerializeField]
		private ColorPickerHSVPalette hsvPalette;

		[SerializeField]
		private ColorPickerHSVBlock hsvBlock;

		[SerializeField]
		private ColorPickerABlock aBlock;

		[SerializeField]
		private ColorPickerColorBlock colorView;

		[SerializeField]
		private ColorPickerInputMode inputMode;

		[SerializeField]
		private ColorPickerPaletteMode paletteMode;

		[SerializeField]
		private Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		public ColorRGBChangedEvent OnChange = new ColorRGBChangedEvent();

		private static List<ColorPickerPaletteMode> rgbPaletteModes = new List<ColorPickerPaletteMode>
		{
			ColorPickerPaletteMode.Red,
			ColorPickerPaletteMode.Green,
			ColorPickerPaletteMode.Blue
		};

		private static List<ColorPickerPaletteMode> hsvPaletteModes = new List<ColorPickerPaletteMode>
		{
			ColorPickerPaletteMode.Hue,
			ColorPickerPaletteMode.Saturation,
			ColorPickerPaletteMode.Value
		};

		public ColorPickerRGBPalette RGBPalette
		{
			get
			{
				return rgbPalette;
			}
			set
			{
				if (rgbPalette != null)
				{
					rgbPalette.OnChangeRGB.RemoveListener(ColorRGBChanged);
				}
				rgbPalette = value;
				if (rgbPalette != null)
				{
					rgbPalette.OnChangeRGB.AddListener(ColorRGBChanged);
				}
			}
		}

		public ColorPickerRGBBlock RGBBlock
		{
			get
			{
				return rgbBlock;
			}
			set
			{
				if (rgbBlock != null)
				{
					rgbBlock.OnChangeRGB.RemoveListener(ColorRGBChanged);
				}
				rgbBlock = value;
				if (rgbBlock != null)
				{
					rgbBlock.OnChangeRGB.AddListener(ColorRGBChanged);
				}
			}
		}

		public ColorPickerHSVPalette HSVPalette
		{
			get
			{
				return hsvPalette;
			}
			set
			{
				if (hsvPalette != null)
				{
					hsvPalette.OnChangeHSV.RemoveListener(ColorHSVChanged);
				}
				hsvPalette = value;
				if (hsvPalette != null)
				{
					hsvPalette.OnChangeHSV.AddListener(ColorHSVChanged);
				}
			}
		}

		public ColorPickerHSVBlock HSVBlock
		{
			get
			{
				return hsvBlock;
			}
			set
			{
				if (hsvBlock != null)
				{
					hsvBlock.OnChangeHSV.RemoveListener(ColorHSVChanged);
				}
				hsvBlock = value;
				if (hsvBlock != null)
				{
					hsvBlock.OnChangeHSV.AddListener(ColorHSVChanged);
				}
			}
		}

		public ColorPickerABlock ABlock
		{
			get
			{
				return aBlock;
			}
			set
			{
				if (aBlock != null)
				{
					aBlock.OnChangeAlpha.RemoveListener(ColorAlphaChanged);
				}
				aBlock = value;
				if (aBlock != null)
				{
					aBlock.OnChangeAlpha.AddListener(ColorAlphaChanged);
				}
			}
		}

		public ColorPickerColorBlock ColorView
		{
			get
			{
				return colorView;
			}
			set
			{
				colorView = value;
				if (colorView != null)
				{
					colorView.SetColor(color);
				}
			}
		}

		public ColorPickerInputMode InputMode
		{
			get
			{
				return inputMode;
			}
			set
			{
				inputMode = value;
				if (rgbPalette != null)
				{
					rgbPalette.InputMode = inputMode;
				}
				if (hsvPalette != null)
				{
					hsvPalette.InputMode = inputMode;
				}
				if (rgbBlock != null)
				{
					rgbBlock.InputMode = inputMode;
				}
				if (hsvBlock != null)
				{
					hsvBlock.InputMode = inputMode;
				}
				if (aBlock != null)
				{
					aBlock.InputMode = inputMode;
				}
			}
		}

		public ColorPickerPaletteMode PaletteMode
		{
			get
			{
				return paletteMode;
			}
			set
			{
				paletteMode = value;
				if (rgbPalette != null)
				{
					rgbPalette.PaletteMode = paletteMode;
				}
				if (hsvPalette != null)
				{
					hsvPalette.PaletteMode = paletteMode;
				}
				if (rgbBlock != null)
				{
					rgbBlock.PaletteMode = paletteMode;
				}
				if (hsvBlock != null)
				{
					hsvBlock.PaletteMode = paletteMode;
				}
				if (aBlock != null)
				{
					aBlock.PaletteMode = paletteMode;
				}
			}
		}

		public Color32 Color32
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
				UpdateBlocks(color);
				OnChange.Invoke(color);
			}
		}

		public Color Color
		{
			get
			{
				return Color32;
			}
			set
			{
				Color32 = value;
			}
		}

		public void Start()
		{
			if (rgbPalette != null)
			{
				RGBPalette = rgbPalette;
				rgbPalette.Start();
			}
			if (hsvPalette != null)
			{
				HSVPalette = hsvPalette;
				hsvPalette.Start();
			}
			if (rgbBlock != null)
			{
				RGBBlock = rgbBlock;
				rgbBlock.Start();
			}
			if (hsvBlock != null)
			{
				HSVBlock = hsvBlock;
				hsvBlock.Start();
			}
			if (aBlock != null)
			{
				ABlock = aBlock;
				aBlock.Start();
			}
			InputMode = inputMode;
			PaletteMode = paletteMode;
			UpdateBlocks(color);
		}

		private void OnEnable()
		{
			UpdateBlocks(color);
		}

		private void ColorRGBChanged(Color32 newColor)
		{
			color = newColor;
			UpdateBlocks(color);
			OnChange.Invoke(color);
		}

		private void ColorHSVChanged(ColorHSV newColor)
		{
			color = newColor;
			UpdateBlocks(newColor);
			OnChange.Invoke(color);
		}

		private void ColorAlphaChanged(byte alpha)
		{
			color.a = alpha;
			if (aBlock != null)
			{
				aBlock.SetColor(color);
			}
			if (colorView != null)
			{
				colorView.SetColor(color);
			}
			OnChange.Invoke(color);
		}

		private void UpdateBlocks(Color32 newColor)
		{
			if (colorView != null)
			{
				colorView.SetColor(newColor);
			}
			if (rgbPalette != null)
			{
				rgbPalette.SetColor(newColor);
			}
			if (hsvPalette != null)
			{
				hsvPalette.SetColor(newColor);
			}
			if (rgbBlock != null)
			{
				rgbBlock.SetColor(newColor);
			}
			if (hsvBlock != null)
			{
				hsvBlock.SetColor(newColor);
			}
			if (aBlock != null)
			{
				aBlock.SetColor(newColor);
			}
		}

		private void UpdateBlocks(ColorHSV newColor)
		{
			if (colorView != null)
			{
				colorView.SetColor(newColor);
			}
			if (rgbPalette != null)
			{
				rgbPalette.SetColor(newColor);
			}
			if (hsvPalette != null)
			{
				hsvPalette.SetColor(newColor);
			}
			if (hsvBlock != null)
			{
				hsvBlock.SetColor(newColor);
			}
			if (rgbBlock != null)
			{
				rgbBlock.SetColor(newColor);
			}
			if (aBlock != null)
			{
				aBlock.SetColor(newColor);
			}
		}

		public void ToggleInputMode()
		{
			InputMode = ((InputMode == ColorPickerInputMode.RGB) ? ColorPickerInputMode.HSV : ColorPickerInputMode.RGB);
		}

		public void TogglePaletteMode()
		{
			List<ColorPickerPaletteMode> list = new List<ColorPickerPaletteMode>();
			if (rgbPalette != null)
			{
				list.AddRange(rgbPaletteModes);
			}
			if (hsvPalette != null)
			{
				list.AddRange(hsvPaletteModes);
			}
			if (list.Count != 0)
			{
				int num = list.IndexOf(PaletteMode) + 1;
				if (num == list.Count)
				{
					num = 0;
				}
				PaletteMode = list[num];
			}
		}

		private void OnDestroy()
		{
			RGBPalette = null;
			HSVPalette = null;
			RGBBlock = null;
			HSVBlock = null;
			ABlock = null;
			ColorView = null;
		}
	}
}
