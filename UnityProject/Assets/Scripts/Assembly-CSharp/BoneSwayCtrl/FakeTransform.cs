using UnityEngine;

namespace BoneSwayCtrl
{
	public class FakeTransform
	{
		public Vector3 Pos;

		public Quaternion Rot;

		public Vector3 Scale;

		public FakeTransform()
		{
			Pos = Vector3.zero;
			Rot = Quaternion.identity;
			Scale = Vector3.one;
		}

		public FakeTransform(FakeTransform _In)
		{
			Pos = _In.Pos;
			Rot = _In.Rot;
			Scale = _In.Scale;
		}
	}
}
