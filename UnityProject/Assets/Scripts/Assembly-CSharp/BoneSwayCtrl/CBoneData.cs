using System.Collections.Generic;

namespace BoneSwayCtrl
{
	public class CBoneData
	{
		public int nNumLocater;

		public List<CFrameInfo> listLocater = new List<CFrameInfo>();

		public CFrameInfo Bone = new CFrameInfo();

		public CFrameInfo Reference = new CFrameInfo();

		public FakeTransform transResult;

		public float fLerp;

		public byte nCalcKind;

		public byte[] anLocaterTIdx = new byte[2];

		public byte[] anLocaterRIdx = new byte[2];

		public byte nTransformKind;

		public float fScaleT = 1f;

		public float fScaleYT = 1f;

		public float fScaleR = 1f;
	}
}
