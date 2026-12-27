using UnityEngine;

namespace VRKanojo.tool
{
	public class FaceMorphingInfoData : ScriptableObject
	{
		public FaceInfoData[] transformInfoData = new FaceInfoData[3];

		public void Reflect(Transform _target, float _value, bool _isLocal = true)
		{
		}
	}
}
