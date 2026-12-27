using System.Collections.Generic;
using System.Linq;
using DeepCopy;
using IllusionUtility.SetUtility;
using UnityEngine;

namespace BoneSwayCtrl
{
	public class BoneSway
	{
		private delegate bool ResultMatrixFunc(FakeTransform _ftransResult, CBoneData _Bone, int _nBoneIdx);

		private delegate bool ResultTransformFunc(FakeTransform _ftransResult, CBoneData _Bone, int _nBoneIdx, FakeTransform _ftransT, FakeTransform _ftransR);

		private bool m_bLR;

		private int m_nNumBone;

		private List<CBoneData> m_listBone = new List<CBoneData>();

		private List<Vector3> m_listPos = new List<Vector3>();

		private List<Vector3> m_listRot = new List<Vector3>();

		private List<Vector3> m_listOldWorldPos = new List<Vector3>();

		private CSwayParam m_Param = new CSwayParam();

		private List<SpringCtrl> m_listSpringCtrl = new List<SpringCtrl>();

		private List<GameObject> m_listObjCalc = new List<GameObject>();

		private readonly int m_nObjCalcNum = 5;

		public BoneSway()
		{
			for (int i = 0; i < m_nObjCalcNum; i++)
			{
				m_listObjCalc.Add(new GameObject());
				m_listObjCalc[i].name = "HSecneCalc" + i;
				m_listObjCalc[i].hideFlags = HideFlags.HideInHierarchy;
			}
		}

		~BoneSway()
		{
			foreach (GameObject item in m_listObjCalc)
			{
				Object.Destroy(item);
			}
			m_listObjCalc.Clear();
			Release();
		}

		public bool Init(List<List<Transform>> _llTrans, CSwayParam _Param, bool _bLR)
		{
			bool flag = true;
			m_bLR = _bLR;
			m_nNumBone = _llTrans.Count;
			for (int i = 0; i < m_nNumBone; i++)
			{
				m_listBone.Add(new CBoneData());
				m_listSpringCtrl.Add(new SpringCtrl());
				m_listPos.Add(default(Vector3));
				m_listRot.Add(default(Vector3));
				m_listOldWorldPos.Add(default(Vector3));
				if (_llTrans[i][0] != null)
				{
					flag &= setFrameInfo(m_listBone[i].Bone, _llTrans[i][0]);
				}
				if (_llTrans[i][1] != null)
				{
					flag &= setFrameInfo(m_listBone[i].Reference, _llTrans[i][1]);
				}
				m_listBone[i].nNumLocater = _llTrans[i].Count - 2;
				for (int j = 2; j < m_listBone[i].nNumLocater + 2; j++)
				{
					m_listBone[i].listLocater.Add(new CFrameInfo());
					if (!(_llTrans[i][j] == null))
					{
						flag &= setFrameInfo(m_listBone[i].listLocater[j], _llTrans[i][j]);
					}
				}
				_Param.listDetail.Add(new CSwayParamDetail());
				flag &= m_listSpringCtrl[i].Init(_Param.listDetail[i].fMass, _Param.listDetail[i].fTension, _Param.listDetail[i].fShear, _Param.listDetail[i].fAttenuation, _Param.listDetail[i].fGravity, _Param.listDetail[i].fDrag, 2u, 1u);
				if (flag)
				{
					m_listPos[i] = m_listSpringCtrl[i].listPoint[0].vPos;
					m_listSpringCtrl[i].listPoint[0].bLock = true;
					setParamAll(_Param);
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		public bool Release()
		{
			MemberInit();
			return true;
		}

		public bool CatchProc(Transform _transRef, float _fmx, float _fmy, int _nBoneIdx)
		{
			bool flag = true;
			FakeTransform fakeTransform = new FakeTransform();
			flag &= CalcBlendMatrixT(fakeTransform, m_listBone[_nBoneIdx], true, m_Param.listDetail[_nBoneIdx]);
			Vector3 position = new Vector3(_fmx, _fmy, 0f);
			position = _transRef.TransformPoint(position);
			m_listObjCalc[0].transform.Identity();
			m_listObjCalc[0].transform.position = fakeTransform.Pos;
			m_listObjCalc[0].transform.rotation = fakeTransform.Rot;
			m_listObjCalc[0].transform.localScale = fakeTransform.Scale;
			Vector3 vector = m_listObjCalc[0].transform.InverseTransformVector(_transRef.position);
			position = m_listObjCalc[0].transform.InverseTransformVector(position);
			position -= vector;
			m_listSpringCtrl[_nBoneIdx].listPoint[0].vPos += position;
			return flag & MoveLimit(_nBoneIdx);
		}

		public bool AutoProc(float _ftime, bool _bCatch, CBoneBlend _Blend, int _nBoneIdx)
		{
			bool flag = true;
			FakeTransform fakeTransform = new FakeTransform();
			flag &= CalcBlendMatrixT(fakeTransform, m_listBone[_nBoneIdx], true, m_Param.listDetail[_nBoneIdx]);
			m_listObjCalc[0].transform.position = fakeTransform.Pos;
			m_listObjCalc[0].transform.rotation = fakeTransform.Rot;
			flag &= CalcForce(m_listObjCalc[0].transform, _nBoneIdx);
			if (_bCatch && getBoneCatch() == _nBoneIdx)
			{
				m_listSpringCtrl[_nBoneIdx].ResetAllForce();
			}
			else
			{
				flag &= m_listSpringCtrl[_nBoneIdx].UpdateEulerMethod(m_listObjCalc[0].transform, _ftime);
				flag &= MoveLimit(_nBoneIdx);
			}
			flag &= CalcRot(_nBoneIdx);
			ResultMatrixFunc[] array = new ResultMatrixFunc[3] { ResultMatrixProgram, ResultMatrixLocater, ResultMatrixBone };
			if (_Blend.bBlend)
			{
				byte nCalcKind = _Blend.pNowParam.listDetail[_nBoneIdx].Calc.nCalcKind;
				byte nCalcKind2 = _Blend.pNextParam.listDetail[_nBoneIdx].Calc.nCalcKind;
				FakeTransform fakeTransform2 = new FakeTransform();
				FakeTransform fakeTransform3 = new FakeTransform();
				array[nCalcKind](fakeTransform2, m_listBone[_nBoneIdx], _nBoneIdx);
				array[nCalcKind2](fakeTransform3, m_listBone[_nBoneIdx], _nBoneIdx);
				m_listBone[_nBoneIdx].transResult.Pos = Vector3.Lerp(fakeTransform2.Pos, fakeTransform3.Pos, _Blend.fLerp);
				m_listBone[_nBoneIdx].transResult.Rot = Quaternion.Lerp(fakeTransform2.Rot, fakeTransform3.Rot, _Blend.fLerp);
				m_listBone[_nBoneIdx].transResult.Scale = Vector3.Lerp(fakeTransform2.Scale, fakeTransform3.Scale, _Blend.fLerp);
			}
			else
			{
				FakeTransform fakeTransform4 = new FakeTransform();
				array[m_listBone[_nBoneIdx].nCalcKind](fakeTransform4, m_listBone[_nBoneIdx], _nBoneIdx);
				m_listBone[_nBoneIdx].transResult = (FakeTransform)fakeTransform4.DeepCopy();
			}
			m_listSpringCtrl[_nBoneIdx].setForce = Vector3.zero;
			return true;
		}

		private bool CalcBlendMatrixT(FakeTransform _ftransBlend, CBoneData _Bone, bool _bWorld, CSwayParamDetail _Detail)
		{
			CFrameInfo cFrameInfo = _Bone.listLocater[_Bone.anLocaterTIdx[0]];
			CFrameInfo cFrameInfo2 = _Bone.listLocater[_Bone.anLocaterTIdx[1]];
			FakeTransform fakeTransform = new FakeTransform();
			FakeTransform fakeTransform2 = new FakeTransform();
			FakeTransform fakeTransform3 = new FakeTransform();
			fakeTransform.Pos = cFrameInfo.transFrame.localPosition;
			fakeTransform.Rot = cFrameInfo.transFrame.localRotation;
			fakeTransform.Scale = cFrameInfo.transFrame.localScale;
			fakeTransform2.Pos = cFrameInfo2.transFrame.localPosition;
			fakeTransform2.Rot = cFrameInfo2.transFrame.localRotation;
			fakeTransform2.Scale = cFrameInfo2.transFrame.localScale;
			if (m_bLR)
			{
				fakeTransform3.Pos.Set(0f - _Detail.vAddT.x, _Detail.vAddT.y, _Detail.vAddT.z);
			}
			else
			{
				fakeTransform3.Pos.Set(_Detail.vAddT.x, _Detail.vAddT.y, _Detail.vAddT.z);
			}
			fakeTransform.Pos += fakeTransform3.Pos;
			fakeTransform2.Pos += fakeTransform3.Pos;
			if (_bWorld)
			{
				fakeTransform.Pos = cFrameInfo.transParent.TransformPoint(fakeTransform.Pos);
				fakeTransform.Rot = cFrameInfo.transFrame.rotation;
				fakeTransform2.Pos = cFrameInfo2.transParent.TransformPoint(fakeTransform2.Pos);
				fakeTransform2.Rot = cFrameInfo2.transFrame.rotation;
			}
			if (_Bone.anLocaterTIdx[0] == _Bone.anLocaterTIdx[1])
			{
				_ftransBlend = (FakeTransform)fakeTransform.DeepCopy();
				return true;
			}
			_ftransBlend.Pos = Vector3.Lerp(fakeTransform.Pos, fakeTransform2.Pos, _Bone.fLerp);
			_ftransBlend.Rot = Quaternion.Slerp(fakeTransform.Rot, fakeTransform2.Rot, _Bone.fLerp);
			_ftransBlend.Scale = Vector3.Lerp(fakeTransform.Scale, fakeTransform2.Scale, _Bone.fLerp);
			return true;
		}

		private bool CalcBlendMatrixR(FakeTransform _ftransBlend, CBoneData _Bone, bool _bWorld, CSwayParamDetail _Detail, bool _bAddRot, bool _bRot)
		{
			CFrameInfo cFrameInfo = _Bone.listLocater[_Bone.anLocaterRIdx[0]];
			CFrameInfo cFrameInfo2 = _Bone.listLocater[_Bone.anLocaterRIdx[1]];
			CFrameInfo reference = _Bone.Reference;
			FakeTransform fakeTransform = new FakeTransform();
			FakeTransform fakeTransform2 = new FakeTransform();
			FakeTransform fakeTransform3 = new FakeTransform();
			FakeTransform fakeTransform4 = new FakeTransform();
			fakeTransform.Pos = cFrameInfo.transFrame.localPosition;
			fakeTransform.Rot = cFrameInfo.transFrame.localRotation;
			fakeTransform.Scale = cFrameInfo.transFrame.localScale;
			fakeTransform2.Pos = cFrameInfo2.transFrame.localPosition;
			fakeTransform2.Rot = cFrameInfo2.transFrame.localRotation;
			fakeTransform2.Scale = cFrameInfo2.transFrame.localScale;
			if (m_bLR)
			{
				fakeTransform3.Pos.Set(0f - _Detail.vAddT.x, _Detail.vAddT.y, _Detail.vAddT.z);
			}
			else
			{
				fakeTransform3.Pos.Set(_Detail.vAddT.x, _Detail.vAddT.y, _Detail.vAddT.z);
			}
			fakeTransform.Pos += fakeTransform3.Pos;
			fakeTransform2.Pos += fakeTransform3.Pos;
			if (_bWorld)
			{
				fakeTransform.Pos = cFrameInfo.transParent.TransformPoint(fakeTransform.Pos);
				fakeTransform.Rot = cFrameInfo.transFrame.rotation;
				fakeTransform2.Pos = cFrameInfo2.transParent.TransformPoint(fakeTransform2.Pos);
				fakeTransform2.Rot = cFrameInfo2.transFrame.rotation;
			}
			if (_Bone.anLocaterRIdx[0] == _Bone.anLocaterRIdx[1])
			{
				if (!_bAddRot)
				{
					fakeTransform4.Rot = Quaternion.identity;
				}
				else if (m_bLR)
				{
					fakeTransform4.Rot = Quaternion.Euler(_Detail.vAddR.x, 0f - _Detail.vAddR.y, _Detail.vAddR.z);
				}
				else
				{
					fakeTransform4.Rot = Quaternion.Euler(_Detail.vAddR.x, _Detail.vAddR.y, _Detail.vAddR.z);
				}
				fakeTransform4.Rot *= fakeTransform.Rot;
				fakeTransform4.Pos = fakeTransform.Pos;
				fakeTransform4.Scale = fakeTransform.Scale;
				if (!_bRot || reference.transFrame == null)
				{
					_ftransBlend = (FakeTransform)fakeTransform4.DeepCopy();
				}
				else
				{
					CalcAutoRotation(_ftransBlend, fakeTransform4, reference.transFrame, _Detail);
				}
				return true;
			}
			_ftransBlend.Pos = Vector3.Lerp(fakeTransform.Pos, fakeTransform2.Pos, _Bone.fLerp);
			_ftransBlend.Rot = Quaternion.Slerp(fakeTransform.Rot, fakeTransform2.Rot, _Bone.fLerp);
			_ftransBlend.Scale = Vector3.Lerp(fakeTransform.Scale, fakeTransform2.Scale, _Bone.fLerp);
			if (!_bAddRot)
			{
				fakeTransform4.Rot = Quaternion.identity;
			}
			else if (m_bLR)
			{
				fakeTransform4.Rot = Quaternion.Euler(_Detail.vAddR.x, 0f - _Detail.vAddR.y, _Detail.vAddR.z);
			}
			else
			{
				fakeTransform4.Rot = Quaternion.Euler(_Detail.vAddR.x, _Detail.vAddR.y, _Detail.vAddR.z);
			}
			_ftransBlend.Rot *= fakeTransform4.Rot;
			if (_bRot && reference.transFrame != null)
			{
				CalcAutoRotation(_ftransBlend, _ftransBlend, reference.transFrame, _Detail);
			}
			return true;
		}

		private bool CalcAutoRotation(FakeTransform _ftransBlend, FakeTransform _ftransBase, Transform _transRef, CSwayParamDetail _Detail)
		{
			Quaternion identity = Quaternion.identity;
			float num = 1f;
			float num2 = 1f;
			bool flag = false;
			float num10;
			float num4;
			float num5;
			float num11;
			float num6;
			float num7;
			float num9;
			float num8;
			float num3 = (num4 = (num5 = (num6 = (num7 = (num8 = (num9 = (num10 = (num11 = 1f))))))));
			num10 = 0f;
			num11 = 0f;
			num3 = Vector3.Dot(Vector3.up, _transRef.up);
			num4 = Vector3.Dot(Vector3.up, _transRef.forward);
			float num12 = Vector3.Dot(Vector3.up, _transRef.right);
			num3 = Mathf.Abs(num3);
			if (num4 > 0f)
			{
				num = -1f;
			}
			num4 = Mathf.Abs(num4);
			if (num12 > 0f)
			{
				num2 = -1f;
			}
			num12 = Mathf.Abs(num12);
			num6 = Mathf.InverseLerp(1f, 0f, num3);
			num5 = Mathf.InverseLerp(0f, 1f, num12);
			num8 = num6 * num5;
			num9 = _Detail.fAutoRot;
			if (num2 < 0f)
			{
				num9 *= -1f;
			}
			num11 = Mathf.Lerp(0f, num9, num8);
			if (!_Detail.bAutoRotUp || num > 0f)
			{
				num6 = Mathf.InverseLerp(1f, 0f, num3);
				num7 = Mathf.InverseLerp(0f, 1f, num4);
				num8 = num6 * num7;
				num9 = _Detail.fAutoRot;
				if (!((!(num > 0f)) ? (!m_bLR) : m_bLR))
				{
					num9 *= -1f;
				}
				num10 = Mathf.Lerp(0f, num9, num8);
			}
			num8 = num10 + num11;
			identity = Quaternion.AngleAxis(MathfEx.ToDegree(num8), Vector3.up);
			_ftransBlend.Rot = _ftransBase.Rot * identity;
			_ftransBlend.Pos = _ftransBase.Pos;
			_ftransBlend.Scale = _ftransBase.Scale;
			return true;
		}

		private bool CalcForce(Transform _transFrame, int _nIdx)
		{
			CSwayParamDetail cSwayParamDetail = m_Param.listDetail[_nIdx];
			Vector3 direction = m_listOldWorldPos[_nIdx] - _transFrame.position;
			m_listOldWorldPos[_nIdx] = _transFrame.position;
			float sqrMagnitude = direction.sqrMagnitude;
			if (sqrMagnitude > Mathf.Pow(cSwayParamDetail.fForceLimit, 2f))
			{
				direction = direction.normalized * cSwayParamDetail.fForceLimit;
			}
			direction *= cSwayParamDetail.fForceScale;
			m_listSpringCtrl[_nIdx].setAutoForce = _transFrame.InverseTransformDirection(direction);
			return true;
		}

		private bool ResultMatrixProgram(FakeTransform _ftransResult, CBoneData _Bone, int _nIdx)
		{
			ResultTransformFunc[] array = new ResultTransformFunc[3] { TransformRotateAndTrans, TransformRotate, TransformTrans };
			bool flag = true;
			bool bAutoRotProc = m_Param.listDetail[_nIdx].bAutoRotProc;
			FakeTransform fakeTransform = new FakeTransform();
			FakeTransform fakeTransform2 = new FakeTransform();
			flag &= CalcBlendMatrixR(fakeTransform, _Bone, false, m_Param.listDetail[_nIdx], true, bAutoRotProc);
			flag &= CalcBlendMatrixT(fakeTransform2, _Bone, false, m_Param.listDetail[_nIdx]);
			return flag & array[_Bone.nTransformKind](_ftransResult, _Bone, _nIdx, fakeTransform2, fakeTransform);
		}

		private bool ResultMatrixLocater(FakeTransform _ftransResult, CBoneData _Bone, int _nIdx)
		{
			bool flag = true;
			bool bAutoRotProc = m_Param.listDetail[_nIdx].bAutoRotProc;
			FakeTransform fakeTransform = new FakeTransform();
			FakeTransform fakeTransform2 = new FakeTransform();
			flag &= CalcBlendMatrixR(fakeTransform, _Bone, false, m_Param.listDetail[_nIdx], true, bAutoRotProc);
			flag &= CalcBlendMatrixT(fakeTransform2, _Bone, false, m_Param.listDetail[_nIdx]);
			_ftransResult.Pos = fakeTransform2.Pos;
			_ftransResult.Rot = fakeTransform.Rot;
			_ftransResult.Scale = fakeTransform.Scale;
			return true;
		}

		private bool ResultMatrixBone(FakeTransform _ftransResult, CBoneData _Bone, int _nIdx)
		{
			_ftransResult.Pos = _Bone.Bone.transFrame.localPosition;
			_ftransResult.Rot = _Bone.Bone.transFrame.localRotation;
			_ftransResult.Scale = _Bone.Bone.transFrame.localScale;
			return true;
		}

		private bool TransformRotateAndTrans(FakeTransform _ftransResult, CBoneData _Bone, int _nIdx, FakeTransform _ftransBaseT, FakeTransform _ftransBaseR)
		{
			FakeTransform fakeTransform = new FakeTransform();
			CSwayParamDetail cSwayParamDetail = m_Param.listDetail[_nIdx];
			Quaternion quaternion = Quaternion.AngleAxis(m_listRot[_nIdx].x * _Bone.fScaleR, Vector3.right);
			Quaternion quaternion2 = Quaternion.AngleAxis(m_listRot[_nIdx].y * _Bone.fScaleR, Vector3.up);
			fakeTransform.Rot = quaternion * quaternion2;
			Vector3 b = new Vector3(_Bone.fScaleT, _Bone.fScaleT, _Bone.fScaleT);
			if (m_listSpringCtrl[_nIdx].listPoint[0].vPos.y >= 0f)
			{
				b.y = _Bone.fScaleYT;
			}
			fakeTransform.Pos = Vector3.Scale(m_listSpringCtrl[_nIdx].listPoint[0].vPos, b);
			fakeTransform.Pos += _ftransBaseT.Pos;
			float z;
			float y;
			float num;
			if (fakeTransform.Pos.z > 0f)
			{
				float t = Mathf.InverseLerp(0f, cSwayParamDetail.vLimitMaxT.z, fakeTransform.Pos.z);
				z = Mathf.Lerp(1f, cSwayParamDetail.fCrushZMax, t) * cSwayParamDetail.vAddS.z;
				num = Mathf.Lerp(1f, cSwayParamDetail.fCrushXYMin, t);
				y = num * cSwayParamDetail.vAddS.y;
				num *= cSwayParamDetail.vAddS.x;
			}
			else
			{
				float t = Mathf.InverseLerp(0f, cSwayParamDetail.vLimitMinT.z, fakeTransform.Pos.z);
				z = Mathf.Lerp(1f, cSwayParamDetail.fCrushZMin, t) * cSwayParamDetail.vAddS.z;
				num = Mathf.Lerp(1f, cSwayParamDetail.fCrushXYMax, t);
				y = num * cSwayParamDetail.vAddS.y;
				num *= cSwayParamDetail.vAddS.x;
			}
			_ftransResult.Rot = fakeTransform.Rot * _ftransBaseR.Rot;
			_ftransResult.Pos = fakeTransform.Pos;
			_ftransResult.Scale = Vector3.Scale(new Vector3(num, y, z), _ftransBaseR.Scale);
			return true;
		}

		private bool TransformRotate(FakeTransform _ftransResult, CBoneData _Bone, int _nIdx, FakeTransform _ftransBaseT, FakeTransform _ftransBaseR)
		{
			FakeTransform fakeTransform = new FakeTransform();
			CSwayParamDetail cSwayParamDetail = m_Param.listDetail[_nIdx];
			Quaternion quaternion = Quaternion.AngleAxis(m_listRot[_nIdx].x * _Bone.fScaleR, Vector3.right);
			Quaternion quaternion2 = Quaternion.AngleAxis(m_listRot[_nIdx].y * _Bone.fScaleR, Vector3.up);
			fakeTransform.Rot = quaternion * quaternion2;
			_ftransResult.Rot = fakeTransform.Rot * _ftransBaseR.Rot;
			_ftransResult.Pos = _ftransBaseR.Pos;
			_ftransResult.Scale = Vector3.Scale(cSwayParamDetail.vAddS, _ftransBaseR.Scale);
			return true;
		}

		private bool TransformTrans(FakeTransform _ftransResult, CBoneData _Bone, int _nIdx, FakeTransform _ftransBaseT, FakeTransform _ftransBaseR)
		{
			FakeTransform fakeTransform = new FakeTransform();
			CSwayParamDetail cSwayParamDetail = m_Param.listDetail[_nIdx];
			Vector3 b = new Vector3(_Bone.fScaleT, _Bone.fScaleT, _Bone.fScaleT);
			if (m_listSpringCtrl[_nIdx].listPoint[0].vPos.y >= 0f)
			{
				b.y = _Bone.fScaleYT;
			}
			fakeTransform.Pos = Vector3.Scale(m_listSpringCtrl[_nIdx].listPoint[0].vPos, b);
			fakeTransform.Pos += _ftransBaseT.Pos;
			float z;
			float y;
			float num;
			if (fakeTransform.Pos.z > 0f)
			{
				float t = Mathf.InverseLerp(0f, cSwayParamDetail.vLimitMaxT.z, fakeTransform.Pos.z);
				z = Mathf.Lerp(1f, cSwayParamDetail.fCrushZMax, t) * cSwayParamDetail.vAddS.z;
				num = Mathf.Lerp(1f, cSwayParamDetail.fCrushXYMin, t);
				y = num * cSwayParamDetail.vAddS.y;
				num *= cSwayParamDetail.vAddS.x;
			}
			else
			{
				float t = Mathf.InverseLerp(0f, cSwayParamDetail.vLimitMinT.z, fakeTransform.Pos.z);
				z = Mathf.Lerp(1f, cSwayParamDetail.fCrushZMin, t) * cSwayParamDetail.vAddS.z;
				num = Mathf.Lerp(1f, cSwayParamDetail.fCrushXYMax, t);
				y = num * cSwayParamDetail.vAddS.y;
				num *= cSwayParamDetail.vAddS.x;
			}
			_ftransResult.Rot = _ftransBaseT.Rot;
			_ftransResult.Pos = fakeTransform.Pos;
			_ftransResult.Scale = Vector3.Scale(new Vector3(num, y, z), _ftransBaseT.Scale);
			return true;
		}

		private bool MoveLimit(int _nIdx)
		{
			CSwayParamDetail cSwayParamDetail = m_Param.listDetail[_nIdx];
			SpringCtrl.CSpringPoint cSpringPoint = m_listSpringCtrl[_nIdx].listPoint[0];
			cSpringPoint.vPos.x = Mathf.Clamp(cSpringPoint.vPos.x, cSwayParamDetail.vLimitMinT.x, cSwayParamDetail.vLimitMaxT.x);
			cSpringPoint.vPos.y = Mathf.Clamp(cSpringPoint.vPos.y, cSwayParamDetail.vLimitMinT.y, cSwayParamDetail.vLimitMaxT.y);
			cSpringPoint.vPos.z = Mathf.Clamp(cSpringPoint.vPos.z, cSwayParamDetail.vLimitMinT.z, cSwayParamDetail.vLimitMaxT.z);
			return true;
		}

		private bool CalcRot(int _nIdx)
		{
			CSwayParamDetail cSwayParamDetail = m_Param.listDetail[_nIdx];
			SpringCtrl.CSpringPoint cSpringPoint = m_listSpringCtrl[_nIdx].listPoint[0];
			m_listRot[_nIdx] = Vector3.zero;
			int num = ((!(cSpringPoint.vPos.y >= 0f)) ? 1 : 0);
			int num2 = ((!(cSpringPoint.vPos.x >= 0f)) ? 1 : 0);
			float num3 = 0f;
			float num4 = 0f;
			float[] array = new float[2]
			{
				cSwayParamDetail.vLimitMaxT.y,
				cSwayParamDetail.vLimitMinT.y
			};
			float[] array2 = new float[2]
			{
				cSwayParamDetail.vLimitMaxT.x,
				cSwayParamDetail.vLimitMinT.x
			};
			float[] array3 = new float[2]
			{
				cSwayParamDetail.vLimitMaxR.y,
				cSwayParamDetail.vLimitMinR.y
			};
			float[] array4 = new float[2]
			{
				cSwayParamDetail.vLimitMaxR.x,
				cSwayParamDetail.vLimitMinR.x
			};
			if (array[num] == 1f)
			{
				num3 = (0f - cSpringPoint.vPos.y) / array[num];
			}
			if (array2[num2] == 1f)
			{
				num4 = cSpringPoint.vPos.x / array2[num2];
			}
			m_listRot[_nIdx].Set(array4[num] * num3, array3[num2] * num4, 0f);
			return true;
		}

		private void MemberInit()
		{
			m_bLR = false;
			m_nNumBone = 0;
			m_listBone.Clear();
			m_listPos.Clear();
			m_listRot.Clear();
			m_listOldWorldPos.Clear();
			m_listSpringCtrl.Clear();
			foreach (GameObject item in m_listObjCalc)
			{
				Object.Destroy(item);
			}
			m_listObjCalc.Clear();
		}

		public bool setFrameInfo(CFrameInfo _Info, Transform _transFrame)
		{
			if (null == _transFrame)
			{
				return false;
			}
			_Info.transFrame = _transFrame;
			_Info.transParent = _transFrame.parent;
			return true;
		}

		public void setParamAll(CSwayParam _Param)
		{
			m_Param = (CSwayParam)_Param.DeepCopy();
			m_Param.bCalc = _Param.bCalc;
			m_Param.bEntry = _Param.bEntry;
			m_Param.fBlendTime = _Param.fBlendTime;
			m_Param.fMoveRate = _Param.fMoveRate;
			m_Param.nCatch = _Param.nCatch;
			m_Param.nPtn = _Param.nPtn;
			m_Param.strName = _Param.strName;
			m_Param.listDetail.Clear();
			for (int i = 0; i < _Param.listDetail.Count; i++)
			{
				m_Param.listDetail.Add(new CSwayParamDetail());
				m_Param.listDetail[i].bAutoRotProc = _Param.listDetail[i].bAutoRotProc;
				m_Param.listDetail[i].bAutoRotUp = _Param.listDetail[i].bAutoRotUp;
				m_Param.listDetail[i].fAttenuation = _Param.listDetail[i].fAttenuation;
				m_Param.listDetail[i].fAutoRot = _Param.listDetail[i].fAutoRot;
				m_Param.listDetail[i].fCrushXYMax = _Param.listDetail[i].fCrushXYMax;
				m_Param.listDetail[i].fCrushXYMin = _Param.listDetail[i].fCrushXYMin;
				m_Param.listDetail[i].fCrushZMax = _Param.listDetail[i].fCrushZMax;
				m_Param.listDetail[i].fCrushZMin = _Param.listDetail[i].fCrushZMin;
				m_Param.listDetail[i].fDrag = _Param.listDetail[i].fDrag;
				m_Param.listDetail[i].fForceLimit = _Param.listDetail[i].fForceLimit;
				m_Param.listDetail[i].fForceScale = _Param.listDetail[i].fForceScale;
				m_Param.listDetail[i].fGravity = _Param.listDetail[i].fGravity;
				m_Param.listDetail[i].fInertiaScale = _Param.listDetail[i].fInertiaScale;
				m_Param.listDetail[i].fMass = _Param.listDetail[i].fMass;
				m_Param.listDetail[i].fShear = _Param.listDetail[i].fShear;
				m_Param.listDetail[i].fTension = _Param.listDetail[i].fTension;
				m_Param.listDetail[i].vAddR = _Param.listDetail[i].vAddR;
				m_Param.listDetail[i].vAddS = _Param.listDetail[i].vAddS;
				m_Param.listDetail[i].vAddT = _Param.listDetail[i].vAddT;
				m_Param.listDetail[i].vLimitMaxR = _Param.listDetail[i].vLimitMaxR;
				m_Param.listDetail[i].vLimitMaxT = _Param.listDetail[i].vLimitMaxT;
				m_Param.listDetail[i].vLimitMinR = _Param.listDetail[i].vLimitMinR;
				m_Param.listDetail[i].vLimitMinT = _Param.listDetail[i].vLimitMinT;
				m_Param.listDetail[i].Calc.fScaleR = _Param.listDetail[i].Calc.fScaleR;
				m_Param.listDetail[i].Calc.fScaleT = _Param.listDetail[i].Calc.fScaleT;
				m_Param.listDetail[i].Calc.fScaleYT = _Param.listDetail[i].Calc.fScaleYT;
				m_Param.listDetail[i].Calc.nCalcKind = _Param.listDetail[i].Calc.nCalcKind;
				m_Param.listDetail[i].Calc.nLocaterRIdx = _Param.listDetail[i].Calc.nLocaterRIdx;
				m_Param.listDetail[i].Calc.nLocaterTIdx = _Param.listDetail[i].Calc.nLocaterTIdx;
				m_Param.listDetail[i].Calc.nTransformKind = _Param.listDetail[i].Calc.nTransformKind;
			}
			setParamMoveRate(_Param.fMoveRate);
			setBoneCalc(_Param.bCalc);
			setBoneCatch(_Param.nCatch);
			foreach (var item in _Param.listDetail.Select((CSwayParamDetail v, int i2) => new
			{
				v = v,
				i = i2
			}))
			{
				setParamLimitMaxT(item.v.vLimitMaxT, item.i);
				setParamLimitMinT(item.v.vLimitMinT, item.i);
				setParamLimitMaxR(item.v.vLimitMaxR, item.i);
				setParamLimitMinR(item.v.vLimitMinR, item.i);
				setParamAddR(item.v.vAddR, item.i);
				setParamAddT(item.v.vAddT, item.i);
				setParamAddS(item.v.vAddS, item.i);
				setParamForceScale(item.v.fForceScale, item.i);
				setParamForceLimit(item.v.fForceLimit, item.i);
				setParamCalcKind(item.v.Calc.nCalcKind, item.i);
				setParamTransformKind(item.v.Calc.nTransformKind, item.i);
				setParamScaleT(item.v.Calc.fScaleT, item.i);
				setParamScaleYT(item.v.Calc.fScaleYT, item.i);
				setParamScaleR(item.v.Calc.fScaleR, item.i);
				setCrushZScale(item.v.fCrushZMax, item.v.fCrushZMin, item.i);
				setCrushXYScale(item.v.fCrushXYMax, item.v.fCrushXYMin, item.i);
				setAutoRotProc(item.v.bAutoRotProc, item.i);
				setAutoRot(item.v.fAutoRot, item.i);
				setAutoRotUp(item.v.bAutoRotUp, item.i);
				m_listSpringCtrl[item.i].SetParam(item.v.fMass, item.v.fTension, item.v.fShear, item.v.fAttenuation);
			}
		}

		public void getParamAll(ref CSwayParam _Param)
		{
			_Param = (CSwayParam)m_Param.DeepCopy();
		}

		public void setParamPtn(int _nPtn)
		{
			m_Param.nPtn = _nPtn;
		}

		public int getParamPtn()
		{
			return m_Param.nPtn;
		}

		public void setParamName(string _strName)
		{
			m_Param.strName = _strName;
		}

		public string getParamName()
		{
			return m_Param.strName;
		}

		public void setParamBlendTime(float _fBlendTime)
		{
			m_Param.fBlendTime = _fBlendTime;
		}

		public float getParamBlendTime()
		{
			return m_Param.fBlendTime;
		}

		public void setParamMoveRate(float _fMoveRate)
		{
			m_Param.fMoveRate = _fMoveRate;
		}

		public float getParamMoveRate()
		{
			return m_Param.fMoveRate;
		}

		public void setParamLimitMaxT(Vector3 _vLimitT, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vLimitMaxT = _vLimitT;
		}

		public void setParamLimitMinT(Vector3 _vLimitT, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vLimitMinT = _vLimitT;
		}

		public Vector3 getParamLimitMaxT(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vLimitMaxT;
		}

		public Vector3 getParamLimitMinT(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vLimitMinT;
		}

		public void setParamLimitMaxR(Vector3 _vLimitR, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vLimitMaxR = _vLimitR;
		}

		public void setParamLimitMinR(Vector3 _vLimitR, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vLimitMinR = _vLimitR;
		}

		public Vector3 getParamLimitMaxR(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vLimitMaxR;
		}

		public Vector3 getParamLimitMinR(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vLimitMinR;
		}

		public void setParamForceScale(float _fForceScale, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fForceScale = _fForceScale;
		}

		public float getParamForceScale(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fForceScale;
		}

		public void setParamForceLimit(float _fForceLimit, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fForceLimit = _fForceLimit;
		}

		public float getParamForceLimit(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fForceLimit;
		}

		public void setParamInertiaScale(float _fInertiaScale, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fInertiaScale = _fInertiaScale;
		}

		public float getParamInertiaScale(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fInertiaScale;
		}

		public void setParamCalcKind(byte _nCalcKind, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.nCalcKind = _nCalcKind;
			m_listBone[_nIdx].nCalcKind = _nCalcKind;
		}

		public byte getParamCalcKind(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.nCalcKind;
		}

		public void setParamLocaterTIdx(byte _nLocaterIdx, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.nLocaterTIdx = _nLocaterIdx;
		}

		public byte getParamLocaterTIdx(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.nLocaterTIdx;
		}

		public void setParamLocaterRIdx(byte _nLocaterIdx, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.nLocaterRIdx = _nLocaterIdx;
		}

		public byte getParamLocaterRIdx(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.nLocaterRIdx;
		}

		public void setParamTransformKind(byte _nTransformKind, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.nTransformKind = _nTransformKind;
			m_listBone[_nIdx].nTransformKind = _nTransformKind;
		}

		public byte getParamTransformKind(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.nTransformKind;
		}

		public void setParamScaleT(float _fScaleT, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.fScaleT = _fScaleT;
			m_listBone[_nIdx].fScaleT = _fScaleT;
		}

		public float getParamScaleT(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.fScaleT;
		}

		public void setParamScaleYT(float _fScaleYT, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.fScaleYT = _fScaleYT;
			m_listBone[_nIdx].fScaleYT = _fScaleYT;
		}

		public float getParamScaleYT(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.fScaleYT;
		}

		public void setParamScaleR(float _fScaleR, int _nIdx)
		{
			m_Param.listDetail[_nIdx].Calc.fScaleR = _fScaleR;
			m_listBone[_nIdx].fScaleR = _fScaleR;
		}

		public float getParamScaleR(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].Calc.fScaleR;
		}

		public void setParamGravity(float _fGravity, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fGravity = _fGravity;
			m_listSpringCtrl[_nIdx].setGravity = _fGravity;
		}

		public float getParamGravity(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fGravity;
		}

		public void setParamDrag(float _fDrag, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fDrag = _fDrag;
			m_listSpringCtrl[_nIdx].setDrag = _fDrag;
		}

		public float getParamDrag(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fDrag;
		}

		public void setParamTension(float _fTension, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fTension = _fTension;
			m_listSpringCtrl[_nIdx].setTension = _fTension;
		}

		public float getParamTension(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fTension;
		}

		public void setParamShear(float _fShear, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fShear = _fShear;
			m_listSpringCtrl[_nIdx].setShear = _fShear;
		}

		public float getParamShear(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fShear;
		}

		public void setParamAttenuation(float _fAttenuation, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fAttenuation = _fAttenuation;
			m_listSpringCtrl[_nIdx].setAttenuation = _fAttenuation;
		}

		public float getParamAttenuation(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fAttenuation;
		}

		public void setParamMass(float _fMass, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fMass = _fMass;
			m_listSpringCtrl[_nIdx].setMass = _fMass;
		}

		public float getParamMass(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fMass;
		}

		public void setBoneCalc(bool _bCalc)
		{
			m_Param.bCalc = _bCalc;
		}

		public bool getBoneCalc()
		{
			return m_Param.bCalc;
		}

		public void setCrushZScale(float _fScaleMax, float _fScaleMin, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fCrushZMax = _fScaleMax;
			m_Param.listDetail[_nIdx].fCrushZMin = _fScaleMin;
		}

		public void setCrushZScaleMax(float _fScale, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fCrushZMax = _fScale;
		}

		public void setCrushZScaleMin(float _fScale, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fCrushZMin = _fScale;
		}

		public float getCrushZScaleMax(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fCrushZMax;
		}

		public float getCrushZScaleMin(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fCrushZMin;
		}

		public void setCrushXYScale(float _fScaleMax, float _fScaleMin, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fCrushXYMax = _fScaleMax;
			m_Param.listDetail[_nIdx].fCrushXYMin = _fScaleMin;
		}

		public void setCrushXYScaleMax(float _fScale, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fCrushXYMax = _fScale;
		}

		public void setCrushXYScaleMin(float _fScale, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fCrushXYMin = _fScale;
		}

		public float getCrushXYScaleMax(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fCrushXYMax;
		}

		public float getCrushXYScaleMin(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fCrushXYMin;
		}

		public void setAutoRotProc(bool _bAuto, int _nIdx)
		{
			m_Param.listDetail[_nIdx].bAutoRotProc = _bAuto;
		}

		public bool getAutoRotProc(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].bAutoRotProc;
		}

		public void setAutoRot(float _fRot, int _nIdx)
		{
			m_Param.listDetail[_nIdx].fAutoRot = _fRot;
		}

		public float getAutoRot(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].fAutoRot;
		}

		public void setAutoRotUp(bool _bUp, int _nIdx)
		{
			m_Param.listDetail[_nIdx].bAutoRotUp = _bUp;
		}

		public bool getAutoRotUp(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].bAutoRotUp;
		}

		public void setBoneCatch(byte _nCatch)
		{
			m_Param.nCatch = _nCatch;
		}

		public byte getBoneCatch()
		{
			return m_Param.nCatch;
		}

		public void initLocaterHist(int _nIdx)
		{
			if (!(m_listBone[_nIdx].listLocater[0].transFrame == null))
			{
				m_listOldWorldPos[_nIdx] = m_listBone[_nIdx].listLocater[0].transFrame.position;
			}
		}

		public void initLocalPos(int _nIdx)
		{
			m_listPos[_nIdx] = Vector3.zero;
		}

		public void initForce(int _nIdx)
		{
			m_listSpringCtrl[_nIdx].InitForce();
		}

		public void setParamAddR(Vector3 _vAddR, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vAddR = _vAddR;
		}

		public Vector3 getParamAddR(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vAddR;
		}

		public void setParamAddT(Vector3 _vAddT, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vAddT = _vAddT;
		}

		public Vector3 getParamAddT(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vAddT;
		}

		public void setParamAddS(Vector3 _vAddS, int _nIdx)
		{
			m_Param.listDetail[_nIdx].vAddS = _vAddS;
		}

		public Vector3 getParamAddS(int _nIdx)
		{
			return m_Param.listDetail[_nIdx].vAddS;
		}
	}
}
