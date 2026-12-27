using System.Collections.Generic;
using UnityEngine;

public class SpringCtrl
{
	public class POINTS
	{
		public short x;

		public short y;

		public POINTS()
		{
			MemberInit();
		}

		public POINTS(short _x, short _y)
		{
			x = _x;
			y = _y;
		}

		public void MemberInit()
		{
			x = 0;
			y = 0;
		}
	}

	public class CSpringPoint
	{
		public bool bLock;

		public float fMass;

		public float fInvMass;

		public Vector3 vPos;

		public Vector3 vVelocity;

		public Vector3 vAccel;

		public Vector3 vForce;

		public void MemberInit()
		{
			bLock = false;
			fMass = 0f;
			fInvMass = 0f;
			vPos = Vector3.zero;
			vVelocity = Vector3.zero;
			vAccel = Vector3.zero;
			vForce = Vector3.zero;
		}
	}

	public class CSpring
	{
		public uint nIdx1;

		public uint nIdx2;

		public float fLength;

		public float fConstant;

		public float fAttenuation;

		public bool bShear;

		public void MemberInit()
		{
			nIdx1 = 0u;
			nIdx2 = 0u;
			fLength = 0f;
			fConstant = 0f;
			fAttenuation = 0f;
			bShear = false;
		}
	}

	private float m_fGravity;

	private float m_fDrag;

	private float m_fMass;

	private float m_fTension;

	private float m_fShear;

	private float m_fAttenuation;

	private uint m_nPointNumW;

	private uint m_nPointNumH;

	private uint m_nNumPoint;

	private List<CSpringPoint> m_listPoint = new List<CSpringPoint>();

	private uint m_nNumSpring;

	private List<CSpring> m_listSpring = new List<CSpring>();

	private Vector3 m_vForce;

	private Vector3 m_vAutoForce;

	public float setGravity
	{
		set
		{
			m_fGravity = value;
		}
	}

	public float setDrag
	{
		set
		{
			m_fDrag = value;
		}
	}

	public float setMass
	{
		set
		{
			m_fMass = value;
			uint num = m_nPointNumW * m_nPointNumH;
			float fMass = 0f;
			if (num != 0)
			{
				fMass = m_fMass / (float)num;
			}
			foreach (CSpringPoint item in m_listPoint)
			{
				item.fMass = fMass;
				if (item.fMass != 0f)
				{
					item.fInvMass = 1f / item.fMass;
				}
				else
				{
					item.fInvMass = 0f;
				}
			}
		}
	}

	public float setTension
	{
		set
		{
			m_fTension = value;
			foreach (CSpring item in m_listSpring)
			{
				if (!item.bShear)
				{
					item.fConstant = m_fTension;
				}
			}
		}
	}

	public float setShear
	{
		set
		{
			m_fShear = value;
			foreach (CSpring item in m_listSpring)
			{
				if (!item.bShear)
				{
					item.fConstant = m_fShear;
				}
			}
		}
	}

	public float setAttenuation
	{
		set
		{
			m_fAttenuation = value;
			foreach (CSpring item in m_listSpring)
			{
				item.fAttenuation = m_fAttenuation;
			}
		}
	}

	public List<CSpringPoint> listPoint
	{
		get
		{
			return m_listPoint;
		}
	}

	public Vector3 setForce
	{
		set
		{
			m_vForce = value;
		}
	}

	public Vector3 setAutoForce
	{
		set
		{
			m_vAutoForce = value;
		}
	}

	public SpringCtrl()
	{
		MemberInit();
	}

	public bool Init(float _fMass, float _fTension, float _fShear, float _fAttenuation, float _fGravity, float _fDrag, uint _nPointNumW, uint _nPointNumH)
	{
		MemberInit();
		m_fGravity = _fGravity;
		m_fDrag = _fDrag;
		m_nPointNumW = _nPointNumW;
		m_nPointNumH = _nPointNumH;
		m_nNumPoint = m_nPointNumW * m_nPointNumH;
		if (m_nNumPoint == 0)
		{
			MemberInit();
			return false;
		}
		for (int i = 0; i < m_nNumPoint; i++)
		{
			m_listPoint.Add(new CSpringPoint());
		}
		uint[] array = new uint[4]
		{
			m_nPointNumH - 1,
			(m_nPointNumH - 1) * (m_nPointNumW - 2),
			m_nPointNumH - 1,
			m_nPointNumW - 1
		};
		m_nNumSpring = array[0] * 3 + array[1] * 4 + array[2] * 2 + array[3] * 1;
		if (m_nNumSpring == 0)
		{
			MemberInit();
			return false;
		}
		for (int j = 0; j < m_nNumSpring; j++)
		{
			m_listSpring.Add(new CSpring());
		}
		return SetParam(_fMass, _fTension, _fShear, _fAttenuation);
	}

	public bool UpdateEulerMethod(Transform _transfrom, float _ftime)
	{
		CalcForce(_transfrom);
		Vector3 zero = Vector3.zero;
		foreach (CSpringPoint item in m_listPoint)
		{
			item.vAccel *= item.fInvMass;
			zero = item.vAccel * _ftime;
			item.vVelocity += zero;
			zero = item.vVelocity * _ftime;
			item.vPos += zero;
		}
		return true;
	}

	public bool ResetAllForce()
	{
		foreach (CSpringPoint item in m_listPoint)
		{
			item.vVelocity = Vector3.zero;
			item.vAccel = Vector3.zero;
			item.vForce = Vector3.zero;
		}
		return true;
	}

	public void InitForce()
	{
		m_vAutoForce = Vector3.zero;
		foreach (CSpringPoint item in m_listPoint)
		{
			item.vVelocity = Vector3.zero;
			item.vAccel = Vector3.zero;
			item.vForce = Vector3.zero;
		}
	}

	public bool SetParam(float _fMass, float _fTension, float _fShear, float _fAttenuation)
	{
		if (m_nPointNumW == 0 || m_nPointNumH == 0)
		{
			return false;
		}
		m_fMass = _fMass;
		m_fTension = _fTension;
		m_fShear = _fShear;
		m_fAttenuation = _fAttenuation;
		int num = (int)(m_nPointNumW - 1);
		int num2 = (int)(m_nPointNumH - 1);
		float fMass = m_fMass / (float)(m_nPointNumW * m_nPointNumH);
		for (int i = 0; i < m_nPointNumH; i++)
		{
			for (int j = 0; j < m_nPointNumW; j++)
			{
				int index = i * (int)m_nPointNumH + j;
				m_listPoint[index].fMass = fMass;
				if (m_listPoint[index].fMass != 0f)
				{
					m_listPoint[index].fInvMass = 1f / m_listPoint[index].fMass;
				}
				else
				{
					m_listPoint[index].fInvMass = 0f;
				}
				m_listPoint[index].vVelocity = Vector3.zero;
				m_listPoint[index].vAccel = Vector3.zero;
				m_listPoint[index].vForce = Vector3.zero;
				m_listPoint[index].vPos = Vector3.zero;
			}
		}
		int[] array = new int[4] { 1, 0, 1, -1 };
		int[] array2 = new int[4] { 0, 1, 1, 1 };
		byte[] array3 = new byte[4];
		int num3 = 0;
		POINTS pOINTS = new POINTS();
		POINTS pOINTS2 = new POINTS();
		for (int i = 0; i < m_nPointNumH; i++)
		{
			for (int j = 0; j < m_nPointNumW; j++)
			{
				pOINTS.x = (short)j;
				pOINTS.y = (short)i;
				array3[0] = (byte)((j < num) ? 1u : 0u);
				array3[1] = (byte)((i < num2) ? 1u : 0u);
				array3[2] = (byte)((i < num2 && j < num) ? 1u : 0u);
				array3[3] = (byte)((j > 0 && i < num2) ? 1u : 0u);
				for (int k = 0; k < 4; k++)
				{
					if (array3[k] != 0)
					{
						pOINTS2.x = (short)(j + array[k]);
						pOINTS2.y = (short)(i + array2[k]);
						m_listSpring[num3].nIdx1 = (uint)(pOINTS.x + pOINTS.y * m_nPointNumH);
						m_listSpring[num3].nIdx2 = (uint)(pOINTS2.x + pOINTS2.y * m_nPointNumH);
						if (2 > k)
						{
							m_listSpring[num3].bShear = false;
							m_listSpring[num3].fConstant = m_fTension;
						}
						else
						{
							m_listSpring[num3].bShear = true;
							m_listSpring[num3].fConstant = m_fShear;
						}
						m_listSpring[num3].fAttenuation = m_fAttenuation;
						uint nIdx = m_listSpring[num3].nIdx1;
						uint nIdx2 = m_listSpring[num3].nIdx2;
						m_listSpring[num3].fLength = Vector3.Distance(m_listPoint[(int)nIdx].vPos, m_listPoint[(int)nIdx2].vPos);
						num3++;
					}
				}
			}
		}
		return true;
	}

	private bool CalcForce(Transform _trans)
	{
		foreach (CSpringPoint item in m_listPoint)
		{
			item.vForce = Vector3.zero;
		}
		float num = 0f;
		foreach (CSpringPoint item2 in m_listPoint)
		{
			if (!item2.bLock)
			{
				Vector3 direction = new Vector3(0f, m_fGravity * item2.fMass, 0f);
				direction = _trans.InverseTransformDirection(direction);
				item2.vForce += direction;
				num = item2.vVelocity.magnitude;
				Vector3 value = item2.vVelocity * -1f;
				value = Vector3.Normalize(value);
				value *= num * m_fDrag;
				item2.vForce += value;
			}
		}
		foreach (CSpring item3 in m_listSpring)
		{
			int nIdx = (int)item3.nIdx1;
			int nIdx2 = (int)item3.nIdx2;
			if (!m_listPoint[nIdx].bLock || !m_listPoint[nIdx2].bLock)
			{
				Vector3 rhs = m_listPoint[nIdx].vPos - m_listPoint[nIdx2].vPos;
				Vector3 lhs = m_listPoint[nIdx].vVelocity - m_listPoint[nIdx2].vVelocity;
				float num2 = Vector3.Dot(lhs, rhs);
				num = rhs.magnitude;
				float num3 = ((num == 0f) ? 0f : (1f / num));
				float fLength = item3.fLength;
				float fConstant = item3.fConstant;
				float fAttenuation = item3.fAttenuation;
				float num4 = fConstant * (num - fLength);
				float num5 = fAttenuation * num2 * num3;
				float num6 = 0f - (num4 + num5);
				Vector3 normalized = rhs.normalized;
				Vector3 vector = normalized * num6;
				vector += m_vForce;
				vector += m_vAutoForce;
				Vector3 vector2 = vector * -1f;
				if (!m_listPoint[nIdx].bLock)
				{
					m_listPoint[nIdx].vForce = m_listPoint[nIdx].vForce + vector;
				}
				if (!m_listPoint[nIdx2].bLock)
				{
					m_listPoint[nIdx2].vForce = m_listPoint[nIdx2].vForce + vector2;
				}
			}
		}
		return true;
	}

	public void MemberInit()
	{
		m_fGravity = 0f;
		m_fDrag = 0f;
		m_fMass = 0f;
		m_fTension = 0f;
		m_fShear = 0f;
		m_fAttenuation = 0f;
		m_nPointNumW = 0u;
		m_nPointNumH = 0u;
		m_nNumPoint = 0u;
		m_listPoint.Clear();
		m_nNumSpring = 0u;
		m_listSpring.Clear();
		m_vForce = Vector3.zero;
		m_vAutoForce = Vector3.zero;
	}
}
