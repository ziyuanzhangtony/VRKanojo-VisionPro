using System;
using System.Collections.Generic;

namespace BoneSwayCtrl
{
	[Serializable]
	public class CSwayParam
	{
		public bool bEntry;

		public int nPtn;

		public string strName = string.Empty;

		public float fBlendTime;

		public bool bCalc;

		public byte nCatch;

		public float fMoveRate;

		public List<CSwayParamDetail> listDetail = new List<CSwayParamDetail>();
	}
}
