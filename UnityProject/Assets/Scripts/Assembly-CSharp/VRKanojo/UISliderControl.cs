using System;
using UIWidgets;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VRKanojo
{
	public class UISliderControl : MonoBehaviour
	{
		[Serializable]
		public class CameraParseChangedEvent : UnityEvent<int>
		{
		}

		[SerializeField]
		private Slider aSlider;

		[SerializeField]
		private Spinner aInput;

		public CameraParseChangedEvent OnChangeParse = new CameraParseChangedEvent();

		private bool isStarted;

		protected bool inUpdateMode;

		protected int value_;

		public Slider ASlider
		{
			get
			{
				return aSlider;
			}
			set
			{
				SetASlider(value);
			}
		}

		public Spinner AInput
		{
			get
			{
				return aInput;
			}
			set
			{
				SetAInput(value);
			}
		}

		public virtual void Start()
		{
			if (!isStarted)
			{
				isStarted = true;
				ASlider = aSlider;
				AInput = aInput;
			}
		}

		protected virtual void SetASlider(Slider value)
		{
			if (aSlider != null)
			{
				aSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			aSlider = value;
			if (aSlider != null)
			{
				aSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetAInput(Spinner value)
		{
			if (aInput != null)
			{
				aInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			aInput = value;
			if (aInput != null)
			{
				aInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
		}

		private void SpinnerValueChanged(int value)
		{
			ValueChanged(false);
		}

		private void SliderValueChanged(float value)
		{
			ValueChanged();
		}

		protected virtual void ValueChanged(bool isSlider = true)
		{
			if (!inUpdateMode)
			{
				OnChangeParse.Invoke(GetParse(isSlider));
			}
		}

		protected int GetParse(bool isSlider = true)
		{
			if (aSlider != null && isSlider)
			{
				value_ = (int)aSlider.value;
				aInput.Value = (int)aSlider.value;
				return (int)aSlider.value;
			}
			if (aInput != null)
			{
				value_ = aInput.Value;
				aSlider.value = aInput.Value;
				return aInput.Value;
			}
			return value_;
		}

		protected virtual void UpdateView()
		{
			inUpdateMode = true;
			if (aSlider != null)
			{
				aSlider.value = value_;
			}
			if (aInput != null)
			{
				aInput.Value = value_;
			}
			inUpdateMode = false;
		}

		protected virtual void OnDestroy()
		{
			aSlider = null;
			aInput = null;
		}

		public void GetCameraParse(float value_)
		{
			aSlider.value = value_;
			aInput.Value = (int)value_;
		}

		public void GetVRRenderTextureScale(float value_)
		{
			aSlider.value = value_ * 100f;
			aInput.Value = (int)(value_ * 100f);
		}
	}
}
