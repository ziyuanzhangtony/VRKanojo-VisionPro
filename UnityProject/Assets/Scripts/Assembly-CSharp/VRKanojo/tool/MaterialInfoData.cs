using System;
using UnityEngine;

namespace VRKanojo.tool
{
	public class MaterialInfoData : ScriptableObject
	{
		[Serializable]
		public struct SaveTransForm
		{
			public string transName;

			public Vector3 pos;

			public Quaternion rot;

			public Vector3 scale;
		}

		public int max;

		public SaveTransForm[] saveTransform_;
	}
}
