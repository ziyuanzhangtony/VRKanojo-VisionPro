using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Manager;
using SceneAssist;
using UnityEngine;
using UnityEngine.XR;
using VRKanojo;

namespace ADVSystem
{
	public class SelectController : MonoBehaviour
	{
		private struct Sample
		{
			public float timestamp;

			public Quaternion orientation;

			public Vector3 eulerAngles;

			public Sample(float timestamp, Quaternion orientation)
			{
				this.timestamp = timestamp;
				this.orientation = orientation;
				eulerAngles = orientation.eulerAngles;
				eulerAngles.x = MathfEx.WrapAngle(eulerAngles.x);
				eulerAngles.y = MathfEx.WrapAngle(eulerAngles.y);
			}
		}

		private const float detectInterval = 0.5f;

		private bool selectFlag;

		private string selectNo = string.Empty;

		private LinkedList<Sample> samples;

		private float waitTime;

		public void Awake()
		{
			Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.transform.localScale = Vector3.zero;
			Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.transform.localScale = Vector3.zero;
			Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_.transform.localScale = Vector3.zero;
		}

		public void SetSelect(Dictionary<string, string> _dic)
		{
			samples = new LinkedList<Sample>();
			Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_SelectRoot_.localScale = Vector3.one;
			if (_dic.ContainsKey("Pos"))
			{
				string text = _dic["Pos"];
				string[] array = text.Split(',');
				Debug.Log("pos_[1]," + array[1]);
				float y = Singleton<Scene>.Instance.MainCamera_.transform.position.y;
				Debug.Log("MainCamera_.y," + y);
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_SelectRoot_.localPosition = new Vector3(float.Parse(array[0]), y, float.Parse(array[2]));
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_SelectRoot_.position = new Vector3(Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_SelectRoot_.position.x, y, Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_SelectRoot_.position.z);
			}
			if (_dic.ContainsKey("Rot"))
			{
				string text2 = _dic["Rot"];
				string[] array2 = text2.Split(',');
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_SelectRoot_.localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
			}
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.Play("Yes On");
			}
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.Play("No On");
			}
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_.Play("On");
			}
			if (_dic.ContainsKey("SelectText") && null != Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_Localize_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_Localize_.SetTerm(_dic["SelectText"]);
			}
			selectNo = "_" + _dic["sno"];
			selectFlag = true;
		}

		private void OnClick(string _tag)
		{
			selectFlag = false;
			Assist.PlayDecisionSE();
			Singleton<CommandController>.Instance.JumpToTag(_tag + selectNo);
		}

		public void SelectEnd()
		{
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.Play("Yes Off");
			}
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.Play("No Off");
			}
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_.Play("Off");
			}
		}

		public IEnumerator OffSelectYesNo(bool YesNo_, float startTime_)
		{
			if (CommandHelper._stopCoroutine != null)
			{
				CommandHelper.Instance.StopCoroutine(CommandHelper.coroutineMethod);
				CommandHelper.coroutineMethod = null;
				CommandHelper._stopCoroutine = null;
			}
			if (YesNo_)
			{
				Singleton<Game>.Instance.yesCount++;
			}
			else
			{
				Singleton<Game>.Instance.noCount++;
			}
			if (!YesNo_)
			{
				if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_)
				{
					Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.Play("Yes Off");
				}
			}
			else if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.Play("No Off");
			}
			if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_TextAnim_.Play("Off");
			}
			yield return new WaitForSeconds(startTime_);
			if (YesNo_)
			{
				if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_)
				{
					Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_YesAnim_.Play("Yes Off");
				}
			}
			else if ((bool)Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_)
			{
				Singleton<Scene>.Instance.VRKanojoCommandControl_.YesNo_NoAnim_.Play("No Off");
			}
		}

		public void GetGraphEntries(out float[] timestamps, out Quaternion[] orientations)
		{
			int count = samples.Count;
			timestamps = new float[count];
			orientations = new Quaternion[count];
			int num = 0;
			foreach (Sample sample in samples)
			{
				timestamps[num] = sample.timestamp;
				orientations[num] = sample.orientation;
				num++;
			}
		}

		private IEnumerable<Sample> Range(float startTime, float endTime)
		{
			return samples.Where((Sample sample) => sample.timestamp < Time.time - startTime && sample.timestamp >= Time.time - endTime);
		}

		private void DetectNod()
		{
			try
			{
				float num = Range(0.2f, 0.4f).Average((Sample sample) => sample.eulerAngles.x);
				float num2 = Range(0.01f, 0.2f).Max((Sample sample) => sample.eulerAngles.x);
				float x = samples.First().eulerAngles.x;
				if (num2 - num > 10f && Mathf.Abs(x - num) < 5f)
				{
					OnClick("Yes");
					StartCoroutine(OffSelectYesNo(true, 1.5f));
					waitTime = 0.5f;
				}
			}
			catch (InvalidOperationException)
			{
			}
		}

		private void DetectHeadshake()
		{
			try
			{
				float num = Range(0.2f, 0.4f).Average((Sample sample) => sample.eulerAngles.y);
				float num2 = Range(0.01f, 0.2f).Max((Sample sample) => sample.eulerAngles.y);
				float num3 = Range(0.01f, 0.2f).Min((Sample sample) => sample.eulerAngles.y);
				float y = samples.First().eulerAngles.y;
				if ((num2 - num > 10f || num - num3 > 10f) && Mathf.Abs(y - num) < 5f)
				{
					OnClick("No");
					StartCoroutine(OffSelectYesNo(false, 1.5f));
					waitTime = 0.5f;
				}
			}
			catch (InvalidOperationException)
			{
			}
		}

		private void Update()
		{
			if (!selectFlag)
			{
				return;
			}
			if (XRSettings.isDeviceActive)
			{
				Quaternion localRotation = InputTracking.GetLocalRotation(XRNode.Head);
				samples.AddFirst(new Sample(Time.time, localRotation));
				if (samples.Count >= 120)
				{
					samples.RemoveLast();
				}
				if (waitTime > 0f)
				{
					waitTime -= Time.deltaTime;
				}
				else
				{
					DetectNod();
					DetectHeadshake();
				}
				if (GlobalVRKanojo.ForceMouse_)
				{
					if (Input.GetMouseButtonDown(0))
					{
						Debug.Log("TriggerYes");
						OnClick("Yes");
						StartCoroutine(OffSelectYesNo(true, 1.5f));
						waitTime = 0.5f;
					}
					else if (Input.GetMouseButtonDown(1))
					{
						Debug.Log("TriggerNo");
						OnClick("No");
						StartCoroutine(OffSelectYesNo(false, 1.5f));
						waitTime = 0.5f;
					}
				}
			}
			else if (GlobalVRKanojo.ForceMouse_)
			{
				if (Input.GetMouseButtonDown(0))
				{
					Debug.Log("TriggerYes");
					OnClick("Yes");
					StartCoroutine(OffSelectYesNo(true, 1.5f));
					waitTime = 0.5f;
				}
				else if (Input.GetMouseButtonDown(1))
				{
					Debug.Log("TriggerNo");
					OnClick("No");
					StartCoroutine(OffSelectYesNo(false, 1.5f));
					waitTime = 0.5f;
				}
			}
		}
	}
}
