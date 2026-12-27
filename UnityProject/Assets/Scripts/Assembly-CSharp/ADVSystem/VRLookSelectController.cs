using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VRKanojo;

namespace ADVSystem
{
	public class VRLookSelectController : MonoBehaviour
	{
		[SerializeField]
		private Transform lookSelectRoot_;

		[SerializeField]
		private AudioSource AudioSource_;

		private Dictionary<string, GameObject> loolSelectDic_ = new Dictionary<string, GameObject>();

		private bool audioStop;

		public void StartSelect()
		{
			StartCoroutine(AudioLoop());
		}

		private IEnumerator AudioLoop()
		{
			while (!audioStop)
			{
				yield return new WaitForSeconds(1.3f);
				if (!audioStop && null != AudioSource_)
				{
					AudioSource_.Stop();
					AudioSource_.Play();
				}
			}
			audioStop = false;
		}

		public void SetSelect(string jumpTag_, Vector3 pos_, Vector3 rot_, Vector3 scale_)
		{
			string text = "adv/00.unity3d";
			string text2 = "TimeIconRoot";
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<GameObject>(text, text2, string.Empty);
			if (assetBundleLoadAssetOperation == null)
			{
				Debug.Log("TimeIconControl_:" + text + " :" + text2);
				return;
			}
			GameObject asset = assetBundleLoadAssetOperation.GetAsset<GameObject>();
			if (null == asset)
			{
				Debug.LogError("ありえない");
				return;
			}
			loolSelectDic_[jumpTag_] = Object.Instantiate(asset);
			loolSelectDic_[jumpTag_].name = jumpTag_;
			if (null != lookSelectRoot_)
			{
				loolSelectDic_[jumpTag_].transform.parent = lookSelectRoot_;
			}
			TimeIconControl timeIconControl = null;
			timeIconControl = loolSelectDic_[jumpTag_].GetComponentInChildren<TimeIconControl>();
			if ((bool)timeIconControl)
			{
				loolSelectDic_[jumpTag_].transform.localPosition = pos_;
				loolSelectDic_[jumpTag_].transform.localEulerAngles = rot_;
				loolSelectDic_[jumpTag_].transform.localScale = scale_;
				timeIconControl.gameObject.GetComponent<Animator>().Play("On");
				timeIconControl.JumpTag_ = jumpTag_;
			}
		}

		public void LookEventEnd()
		{
			if (CommandHelper._stopCoroutine != null)
			{
				CommandHelper.Instance.StopCoroutine(CommandHelper.coroutineMethod);
				CommandHelper.coroutineMethod = null;
				CommandHelper._stopCoroutine = null;
			}
			foreach (KeyValuePair<string, GameObject> item in loolSelectDic_)
			{
				if (null != item.Value)
				{
					item.Value.SetActive(false);
					Object.Destroy(item.Value);
				}
			}
			loolSelectDic_.Clear();
			if (null != AudioSource_)
			{
				AudioSource_.Stop();
			}
			audioStop = true;
		}

		public void EventCancel()
		{
			foreach (KeyValuePair<string, GameObject> item in loolSelectDic_)
			{
				Object.Destroy(item.Value);
			}
			loolSelectDic_.Clear();
			if (null != AudioSource_)
			{
				AudioSource_.Stop();
			}
			audioStop = true;
		}

		private void Start()
		{
			loolSelectDic_.Clear();
		}
	}
}
