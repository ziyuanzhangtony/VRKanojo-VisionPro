using System.Collections.Generic;
using UnityEngine;

namespace ADVSystem
{
	public class CameraAssist : MonoBehaviour
	{
		public Transform[] transTarget;

		public Dictionary<string, int> targetDic_ = new Dictionary<string, int>();

		public int Num
		{
			get
			{
				return (transTarget != null) ? transTarget.Length : 0;
			}
		}

		private void Awake()
		{
			if (transTarget != null)
			{
				for (int i = 0; i < transTarget.Length; i++)
				{
					targetDic_[transTarget[i].name] = i;
				}
			}
		}
	}
}
