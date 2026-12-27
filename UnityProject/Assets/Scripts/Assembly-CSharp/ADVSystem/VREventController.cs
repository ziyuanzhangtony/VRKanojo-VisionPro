using System.Collections;
using I2.Loc;
using Manager;
using UIWidgets;
using UnityEngine;

namespace ADVSystem
{
	public class VREventController : MonoBehaviour
	{
		public LayerMask mask_;

		public Transform AdviceObj_;

		public Transform TimerObj_;

		public Progressbar TimerSlider_;

		public Canvas TextCanvas_;

		public int EventType_;

		public Localize textLocalize_;

		private void Awake()
		{
			if ((bool)Singleton<Scene>.Instance)
			{
				if (null == AdviceObj_)
				{
					AdviceObj_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_AdviceObj_;
				}
				if (null == TimerObj_)
				{
					TimerObj_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TimerObj_;
				}
				if (null == TimerSlider_)
				{
					TimerSlider_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TimerSlider_;
				}
				if (null == TextCanvas_)
				{
					TextCanvas_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_;
				}
				if (null == textLocalize_)
				{
					textLocalize_ = Singleton<Scene>.Instance.VRKanojoCommandControl_.Event_AdviceText_.gameObject.GetComponent<Localize>();
				}
			}
			if (null != AdviceObj_)
			{
				AdviceObj_.localScale = Vector3.zero;
			}
			if (null != TimerObj_)
			{
				TimerObj_.localScale = Vector3.zero;
			}
		}

		public IEnumerator EventEndWait(float waitTime_)
		{
			float endTime = waitTime_ * 0.01f;
			for (int i = 0; i < 100; i++)
			{
				TimerSlider_.Value = i;
				yield return new WaitForSeconds(endTime);
			}
			if (null != TimerObj_)
			{
				TimerObj_.localScale = Vector3.zero;
			}
			CommandHelper.Instance.StartCoroutine(EventEndWait_2(1f));
		}

		public IEnumerator EventEndWait_2(float waitTime_)
		{
			yield return new WaitForSeconds(waitTime_);
			if (null != AdviceObj_)
			{
				AdviceObj_.localScale = Vector3.zero;
			}
			Singleton<CommandController>.Instance.IsCommandEnd = true;
		}

		public IEnumerator NextWait(float waitTime_)
		{
			float endTime = waitTime_ * 0.01f;
			for (int i = 0; i < 100; i++)
			{
				TimerSlider_.Value = i;
				yield return new WaitForSeconds(endTime);
			}
			TimerSlider_.Value = 100;
			Singleton<CommandController>.Instance.IsCommandEnd = true;
		}

		public IEnumerator StopWait(float waitTime_)
		{
			float endTime = waitTime_ * 0.01f;
			for (int i = 0; i < 100; i++)
			{
				TimerSlider_.Value = i;
				yield return new WaitForSeconds(endTime);
			}
			TimerSlider_.Value = 100;
			Singleton<CommandController>.Instance.IsCommandEnd = false;
		}

		public IEnumerator Advice(string text_, float waitTime_)
		{
			if (null != TimerObj_)
			{
				TimerObj_.localScale = new Vector3(50f, 50f, 50f);
			}
			if (null != AdviceObj_)
			{
				AdviceObj_.localScale = new Vector3(50f, 50f, 50f);
			}
			Debug.Log(text_);
			if (null != textLocalize_)
			{
				textLocalize_.SetTerm(text_);
			}
			yield return new WaitForSeconds(1f);
		}
	}
}
