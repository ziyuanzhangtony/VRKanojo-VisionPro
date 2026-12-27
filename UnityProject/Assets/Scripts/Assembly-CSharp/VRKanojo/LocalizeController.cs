using I2.Loc;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace VRKanojo
{
	public class LocalizeController : MonoBehaviour
	{
		[SerializeField]
		private Localize Text_Localize_;

		[SerializeField]
		private Text Text_textText;

		[SerializeField]
		private TypefaceAnimator Text_typefaceAnimator;

		private void Start()
		{
			if ((bool)Singleton<Scene>.Instance)
			{
				if (null == Text_Localize_)
				{
					Text_Localize_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_Localize_;
				}
				if (null == Text_textText)
				{
					Text_textText = Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_textText;
				}
				if (null == Text_typefaceAnimator)
				{
					Text_typefaceAnimator = Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_typefaceAnimator;
				}
			}
		}

		private void Update()
		{
			if (null != Text_textText)
			{
				Text_textText.enabled = Manager.Config.TextData.TextFlag;
			}
			if (Manager.Config.TextData.TextFlag && null != Text_textText)
			{
				Text_textText.color = Manager.Config.TextData.WindowColor;
			}
		}

		public void SetActive_(bool flag_)
		{
			if (null != Text_textText)
			{
				Text_textText.enabled = flag_;
			}
		}

		public void SetLocalizeText(string text_)
		{
			if (!ScriptLocalization.Get(text_).Equals(string.Empty))
			{
				if (null != Text_Localize_)
				{
					Text_Localize_.SetTerm(text_);
				}
				if (null != Text_typefaceAnimator)
				{
					Text_typefaceAnimator.timeMode = TypefaceAnimator.TimeMode.Time;
					Text_typefaceAnimator.duration = (float)Text_textText.text.Length * 0.05f;
					Text_typefaceAnimator.Play();
				}
			}
		}

		private void OnDestroy()
		{
			if (null != Text_Localize_)
			{
				Text_Localize_.SetTerm("none");
			}
			if (null != Text_textText)
			{
				Text_textText.text = string.Empty;
			}
		}
	}
}
