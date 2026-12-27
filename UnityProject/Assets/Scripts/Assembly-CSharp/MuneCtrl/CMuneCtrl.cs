using System.Collections.Generic;
using BoneSwayCtrl;
using UnityEngine;

namespace MuneCtrl
{
	public class CMuneCtrl : MonoBehaviour
	{
		public BoneSway[] m_aMune = new BoneSway[2];

		private int m_nNumBone;

		private List<int> m_listNumLocater = new List<int>();

		private bool m_bSucceed;

		private CMuneParamCtrl m_ParamCtrl = new CMuneParamCtrl();

		private bool m_bAllocParam;

		private Vector2 m_Mouse = new Vector2(0f, 0f);

		private float m_ftime;

		private int m_nCatchMode;

		private Transform m_transRef;

		public bool Load(long nPtn, string strAsset, string strResource)
		{
			return true;
		}
	}
}
