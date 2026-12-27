using System;
using UnityEngine;

namespace VRKanojo
{
	[Serializable]
	public class BendingSegment
	{
		public Transform firstTransform;

		public Transform lastTransform;

		public float thresholdAngleDifference;

		public float thresholdAngleDifferenceV;

		public float bendingMultiplier = 0.6f;

		public float maxAngleDifference = 30f;

		public float maxBendingAngle = 80f;

		public float responsiveness = 5f;

		internal float angleH;

		internal float angleV;

		internal Vector3 dirUp;

		internal Vector3 referenceLookDir;

		internal Vector3 referenceUpDir;

		internal int chainLength;

		internal Quaternion[] origRotations;

		public Quaternion beforeRot = Quaternion.identity;

		public Quaternion beforeRot2 = Quaternion.identity;
	}
}
