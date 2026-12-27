using System.Collections.Generic;
using System.Text;
using I2.Loc;
using Manager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ADVSystem
{
	public class TextController : MonoBehaviour
	{
		private const int drawNum = 120;

		public bool TextOnFlag_;

		[SerializeField]
		private Text textText;

		[SerializeField]
		private Localize textLocalize_;

		[SerializeField]
		private RectTransform TextRootRect_;

		public UnityAction unityAction;

		private bool isClick;

		private string[] textBuf;

		private int currentLine = -1;

		private bool isPlayEnd;

		public void SetText(string _text)
		{
			if (_text.Equals(string.Empty))
			{
				textLocalize_.SetTerm("none");
				textText.text = string.Empty;
			}
			else
			{
				textLocalize_.SetTerm(_text);
			}
			_text = textText.text;
			textBuf = AnalysisText(_text).ToArray();
			currentLine = 0;
			SetNextLine();
		}

		private List<string> AnalysisText(string _text)
		{
			List<string> list = new List<string>();
			int num = 0;
			_text = _text.Replace("\r\n", "\n");
			_text = _text.Replace("\r", "\n");
			StringBuilder stringBuilder = new StringBuilder();
			do
			{
				int num2 = 40;
				stringBuilder.Length = 0;
				for (int i = 0; i < 3; i++)
				{
					if (num + num2 > _text.Length)
					{
						num2 += _text.Length - (num + num2);
						if (num2 <= 0)
						{
							break;
						}
					}
					string text = _text.Substring(num, num2);
					int num3 = text.IndexOf("\n");
					if (num3 < 0)
					{
						stringBuilder.Append(text);
						num += num2;
					}
					else
					{
						string text2 = text.Substring(0, num3 + 1);
						stringBuilder.Append(text2);
						num += text2.Length;
					}
				}
				list.Add(stringBuilder.ToString());
			}
			while (num < _text.Length);
			return list;
		}

		public void OnStartText()
		{
			isPlayEnd = false;
		}

		public void OnEndText()
		{
			if (currentLine < textBuf.Length)
			{
				SetNextLine();
			}
			else
			{
				isPlayEnd = true;
			}
		}

		private void SetNextLine()
		{
			textText.text = textBuf[currentLine];
			currentLine++;
			Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_typefaceAnimator.timeMode = TypefaceAnimator.TimeMode.Time;
			Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_typefaceAnimator.duration = (float)textText.text.Length * 0.05f;
			Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_typefaceAnimator.Play();
		}

		private void Awake()
		{
			if ((bool)Singleton<Scene>.Instance)
			{
				if (null == textText)
				{
					textText = Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_textText;
				}
				if (null == textLocalize_)
				{
					textLocalize_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_Localize_;
				}
				if (null == TextRootRect_)
				{
					TextRootRect_ = textText.gameObject.transform.parent.GetComponent<RectTransform>();
				}
			}
			textText.text = string.Empty;
			SetTextActive(Manager.Config.TextData.TextFlag);
			SetTextColor(Manager.Config.TextData.WindowColor);
		}

		private void Update()
		{
			if (Singleton<Scene>.IsInstance() && Singleton<Scene>.Instance.VRCameraFade_.IsFading)
			{
				return;
			}
			SetTextActive(Manager.Config.TextData.TextFlag);
			if (!Manager.Config.TextData.TextFlag)
			{
				return;
			}
			if (null != textText)
			{
				textText.color = Manager.Config.TextData.WindowColor;
			}
			bool flag = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || isClick || Input.GetMouseButtonDown(0);
			bool flag2 = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			isClick = false;
			if (!flag && !flag2)
			{
				return;
			}
			if (isPlayEnd)
			{
				if (unityAction != null)
				{
					unityAction();
				}
				base.enabled = false;
				textText.text = string.Empty;
			}
			else
			{
				if (textBuf != null && currentLine < textBuf.Length)
				{
					currentLine = textBuf.Length - 1;
					SetNextLine();
				}
				Singleton<Scene>.Instance.VRKanojoCommandControl_.Text_typefaceAnimator.progress = 1f;
			}
		}

		public void SetRectPos(Vector3 pos_)
		{
		}

		public void SetTextActive(bool flag_)
		{
			bool textOnFlag_ = flag_;
			textText.enabled = textOnFlag_;
			TextOnFlag_ = textOnFlag_;
		}

		public void SetTextColor(Color color_)
		{
			textText.color = color_;
		}

		private void OnDestroy()
		{
			if (null != textLocalize_)
			{
				textLocalize_.SetTerm("none");
			}
			if (null != textText)
			{
				textText.text = string.Empty;
			}
		}
	}
}
