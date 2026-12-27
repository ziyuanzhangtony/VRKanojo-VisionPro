using System;
using UnityEngine;

namespace BoneSwayCtrl
{
	[Serializable]
	public class CSwayParamDetail
	{
		public Vector3 vLimitMaxT = Vector3.one;

		public Vector3 vLimitMinT = Vector3.one;

		public Vector3 vLimitMaxR = Vector3.one;

		public Vector3 vLimitMinR = Vector3.one;

		public Vector3 vAddR = Vector3.zero;

		public Vector3 vAddT = Vector3.zero;

		public Vector3 vAddS = Vector3.one;

		public float fForceScale = 1f;

		public float fForceLimit = 1f;

		public float fInertiaScale;

		public CSwayParamCalc Calc = new CSwayParamCalc();

		public float fGravity;

		public float fDrag;

		public float fTension;

		public float fShear;

		public float fAttenuation;

		public float fMass;

		public float fCrushZMax;

		public float fCrushZMin;

		public float fCrushXYMax;

		public float fCrushXYMin;

		public bool bAutoRotProc;

		public float fAutoRot;

		public bool bAutoRotUp;
	}
}
