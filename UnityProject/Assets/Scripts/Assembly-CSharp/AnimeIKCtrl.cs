using System;
using System.Collections.Generic;
using IllusionUtility.GetUtility;
using RootMotion.FinalIK;
using UnityEngine;
using Utility;

public class AnimeIKCtrl : MonoBehaviour
{
	[Serializable]
	public class IKTargetCorrectionInfo
	{
		public int _editNo;

		public Vector3 _tmin = Vector3.zero;

		public Vector3 _tmax = Vector3.zero;

		public Vector3 _rmin = Vector3.zero;

		public Vector3 _rmax = Vector3.zero;

		public Transform TargetBone { get; set; }

		public void Init()
		{
			_editNo = 0;
			_tmin = Vector3.zero;
			_tmax = Vector3.zero;
			_rmin = Vector3.zero;
			_rmax = Vector3.zero;
			TargetBone = null;
		}

		public void Copy(IKTargetCorrectionInfo _in)
		{
			_editNo = _in._editNo;
			_tmin = _in._tmin;
			_tmax = _in._tmax;
			_rmin = _in._rmin;
			_rmax = _in._rmax;
			TargetBone = _in.TargetBone;
		}
	}

	[Serializable]
	public class IKTargetCorrection
	{
		public List<IKTargetCorrectionInfo> _info = new List<IKTargetCorrectionInfo>();

		public Transform TargetBone { get; set; }

		public void Init()
		{
			TargetBone = null;
			_info = new List<IKTargetCorrectionInfo>();
		}

		public void Copy(IKTargetCorrection _in)
		{
			_info = new List<IKTargetCorrectionInfo>(_in._info);
			TargetBone = _in.TargetBone;
		}
	}

	[Serializable]
	public class IKInfo
	{
		public int _sex;

		public string _target;

		public float _postionWeight;

		public float _rotationWeight;

		public IKTargetCorrection _targetCorrection = new IKTargetCorrection();

		public string _chain;

		public float _chainWeight;

		public IKTargetCorrection _chainCorrection = new IKTargetCorrection();
	}

	[Serializable]
	public class AnimeIKInfo
	{
		public enum BlendType
		{
			Type0 = 0,
			Type1 = 1
		}

		public string _animeName;

		public IKInfo _bodyIK = new IKInfo();

		public IKInfo _leftArmIK = new IKInfo();

		public IKInfo _rightArmIK = new IKInfo();

		public IKInfo _LeftLegIK = new IKInfo();

		public IKInfo _rightLegIK = new IKInfo();

		public float _blendTime = 0.5f;
	}

	public class IKBlendInfo
	{
		public enum BlendType
		{
			Type0 = 0,
			Type1 = 1,
			Type2 = 2,
			Type3 = 3
		}

		public Transform _fromTarget;

		public Transform _toTarget;

		public float[] _fromWeight;

		public float[] _toWeight;

		public BlendType _type = BlendType.Type3;

		public GameObject _lerpTarget = new GameObject();

		public IKEffector _effector;

		public IKConstraintBend _bend;

		public IKTargetCorrection[] _targetCorrection = new IKTargetCorrection[2];

		public IKBlendInfo()
		{
			_lerpTarget.name = "IKBlendLerpTarget";
			_targetCorrection[0] = new IKTargetCorrection();
			_targetCorrection[1] = new IKTargetCorrection();
		}

		public void Reset()
		{
			_fromTarget = null;
			_toTarget = null;
			_type = BlendType.Type3;
		}
	}

	private enum IKBlendKind
	{
		Kind0 = 0,
		Kind1 = 1,
		Kind2 = 2,
		Kind3 = 3,
		Kind4 = 4,
		Kind5 = 5,
		Kind6 = 6,
		Kind7 = 7,
		Kind8 = 8,
		Num = 9
	}

	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private FullBodyBipedIK _ik;

	[SerializeField]
	private AnimeIKInfo[] _ikList;

	private IKBlendInfo[] _ikBlend;

	private IKTargetCorrection[] _ikTarget;

	private AnimatorTransitionInfo _animeTransInfo;

	private AnimeIKInfo.BlendType _blendType;

	private float _blendTime = 0.5f;

	private float _time;

	private bool _isIKBlend;

	private AnimeIKInfo _ikInfoOld;

	private AnimeIKInfo _ikInfoNext;

	public bool bDrawGUI = true;

	public bool enabled_ { get; set; }

	public float[] _editRate { get; set; }

	public GameObject _partnerObj { get; set; }

	public GameObject _itemObj { get; set; }

	public FullBodyBipedIK IK
	{
		get
		{
			return _ik;
		}
		set
		{
			_ik = value;
		}
	}

	public bool IsIKBlend
	{
		get
		{
			return _isIKBlend;
		}
	}

	public bool IsInit { get; private set; }

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		if (!IsInit)
		{
			IsInit = false;
			if (_animator == null)
			{
				UnityEngine.Object.Destroy(this);
			}
			if (_ik == null)
			{
				UnityEngine.Object.Destroy(this);
			}
			_ikBlend = new IKBlendInfo[9];
			_ikTarget = new IKTargetCorrection[9];
			int[] array = new int[9] { 2, 2, 1, 2, 1, 2, 1, 2, 1 };
			for (int i = 0; i < 9; i++)
			{
				_ikBlend[i] = new IKBlendInfo();
				_ikBlend[i]._fromWeight = new float[array[i]];
				_ikBlend[i]._toWeight = new float[array[i]];
				_ikBlend[i]._lerpTarget.transform.parent = base.transform;
				_ikBlend[i]._lerpTarget.transform.name = _ikBlend[i]._lerpTarget.transform.name + "_" + i;
				_ikTarget[i] = new IKTargetCorrection();
				_ikTarget[i].Init();
			}
			IsInit = true;
		}
	}

	private void LateUpdate()
	{
		if (!_ik.solver.initiated)
		{
			return;
		}
		UpdateAnimeIK();
		if (_animator.runtimeAnimatorController == null)
		{
			return;
		}
		_animeTransInfo = _animator.GetAnimatorTransitionInfo(0);
		if (_isIKBlend)
		{
			if (!_ik.enabled)
			{
				_isIKBlend = false;
			}
			else
			{
				switch (_blendType)
				{
				case AnimeIKInfo.BlendType.Type0:
					if (_animeTransInfo.normalizedTime == 0f)
					{
						SetForceIK(_ikInfoNext);
						_ikInfoNext = null;
						_isIKBlend = false;
					}
					break;
				case AnimeIKInfo.BlendType.Type1:
					if (_blendTime == 0f || Mathf.InverseLerp(0f, _blendTime, _time) >= 1f)
					{
						SetForceIK(_ikInfoNext);
						_ikInfoNext = null;
						_isIKBlend = false;
					}
					break;
				}
			}
		}
		UpdateIKTargetCorrection();
		float t = 0f;
		if (_isIKBlend)
		{
			switch (_blendType)
			{
			case AnimeIKInfo.BlendType.Type0:
				t = _animeTransInfo.normalizedTime;
				break;
			case AnimeIKInfo.BlendType.Type1:
				_time += Time.deltaTime;
				_time = Mathf.Clamp(_time + Time.deltaTime, 0f, _blendTime);
				t = Mathf.InverseLerp(0f, _blendTime, _time);
				break;
			}
		}
		IKBlendInfo[] ikBlend = _ikBlend;
		foreach (IKBlendInfo iKBlendInfo in ikBlend)
		{
			switch (iKBlendInfo._type)
			{
			case IKBlendInfo.BlendType.Type0:
				if (iKBlendInfo._effector != null)
				{
					iKBlendInfo._effector.positionWeight = Mathf.Lerp(iKBlendInfo._fromWeight[0], iKBlendInfo._toWeight[0], t);
					iKBlendInfo._effector.rotationWeight = Mathf.Lerp(iKBlendInfo._fromWeight[1], iKBlendInfo._toWeight[1], t);
				}
				else if (iKBlendInfo._bend != null)
				{
					iKBlendInfo._bend.weight = Mathf.Lerp(iKBlendInfo._fromWeight[0], iKBlendInfo._toWeight[0], t);
				}
				break;
			case IKBlendInfo.BlendType.Type1:
			{
				Vector3[] array = new Vector3[2]
				{
					Vector3.zero,
					Vector3.zero
				};
				Vector3[] array2 = new Vector3[2]
				{
					Vector3.zero,
					Vector3.zero
				};
				Vector3 a = iKBlendInfo._fromTarget.position + array[0];
				Vector3 b = iKBlendInfo._toTarget.position + array[1];
				iKBlendInfo._lerpTarget.transform.position = Vector3.Lerp(a, b, t);
				Quaternion a2 = ((!(iKBlendInfo._fromTarget.transform.parent != null)) ? Quaternion.identity : iKBlendInfo._fromTarget.transform.parent.rotation) * Quaternion.Euler(iKBlendInfo._fromTarget.transform.localRotation.eulerAngles + array2[0]);
				Quaternion b2 = ((!(iKBlendInfo._toTarget.transform.parent != null)) ? Quaternion.identity : iKBlendInfo._toTarget.transform.parent.rotation) * Quaternion.Euler(iKBlendInfo._toTarget.transform.localRotation.eulerAngles + array2[1]);
				iKBlendInfo._lerpTarget.transform.rotation = Quaternion.Slerp(a2, b2, t);
				if (iKBlendInfo._effector != null)
				{
					iKBlendInfo._effector.positionWeight = Mathf.Lerp(iKBlendInfo._fromWeight[0], iKBlendInfo._toWeight[0], t);
					iKBlendInfo._effector.rotationWeight = Mathf.Lerp(iKBlendInfo._fromWeight[1], iKBlendInfo._toWeight[1], t);
				}
				else if (iKBlendInfo._bend != null)
				{
					iKBlendInfo._bend.bendGoal = iKBlendInfo._lerpTarget.transform;
					iKBlendInfo._bend.weight = Mathf.Lerp(iKBlendInfo._fromWeight[0], iKBlendInfo._toWeight[0], t);
				}
				break;
			}
			case IKBlendInfo.BlendType.Type2:
				if (iKBlendInfo._effector != null)
				{
					iKBlendInfo._effector.positionWeight = Mathf.Lerp(iKBlendInfo._fromWeight[0], iKBlendInfo._toWeight[0], t);
					iKBlendInfo._effector.rotationWeight = Mathf.Lerp(iKBlendInfo._fromWeight[1], iKBlendInfo._toWeight[1], t);
				}
				else if (iKBlendInfo._bend != null)
				{
					iKBlendInfo._bend.weight = Mathf.Lerp(iKBlendInfo._fromWeight[0], iKBlendInfo._toWeight[0], t);
				}
				break;
			}
		}
		if (_ik != null && _ik.isActiveAndEnabled)
		{
			_ik.solver.Update();
		}
	}

	public void Release()
	{
		_ikList = null;
	}

	public void SetForceIK(AnimeIKInfo animeInfo)
	{
		_ikInfoOld = null;
		bool flag = false;
		flag |= SetIKInfo(0, -1, animeInfo._bodyIK, _ik.solver.bodyEffector, null);
		flag |= SetIKInfo(1, 2, animeInfo._leftArmIK, _ik.solver.leftHandEffector, _ik.solver.leftArmChain.bendConstraint);
		flag |= SetIKInfo(3, 4, animeInfo._rightArmIK, _ik.solver.rightHandEffector, _ik.solver.rightArmChain.bendConstraint);
		flag |= SetIKInfo(5, 6, animeInfo._LeftLegIK, _ik.solver.leftFootEffector, _ik.solver.leftLegChain.bendConstraint);
		flag |= SetIKInfo(7, 8, animeInfo._rightLegIK, _ik.solver.rightFootEffector, _ik.solver.rightLegChain.bendConstraint);
		_ik.enabled = flag;
		_ikInfoOld = animeInfo;
		IKBlendInfo[] ikBlend = _ikBlend;
		foreach (IKBlendInfo iKBlendInfo in ikBlend)
		{
			iKBlendInfo._type = IKBlendInfo.BlendType.Type3;
		}
		if (!flag)
		{
			_ik.enabled = false;
		}
	}

	public void SetBlendIK(AnimeIKInfo animeInfo, bool animeTrans = true)
	{
		bool flag = false;
		flag |= SetBlendInfo(0, -1, animeInfo._bodyIK, (_ikInfoOld == null) ? null : _ikInfoOld._bodyIK, _ik.solver.bodyEffector, null);
		flag |= SetBlendInfo(1, 2, animeInfo._leftArmIK, (_ikInfoOld == null) ? null : _ikInfoOld._leftArmIK, _ik.solver.leftHandEffector, _ik.solver.leftArmChain.bendConstraint);
		flag |= SetBlendInfo(3, 4, animeInfo._rightArmIK, (_ikInfoOld == null) ? null : _ikInfoOld._rightArmIK, _ik.solver.rightHandEffector, _ik.solver.rightArmChain.bendConstraint);
		flag |= SetBlendInfo(5, 6, animeInfo._LeftLegIK, (_ikInfoOld == null) ? null : _ikInfoOld._LeftLegIK, _ik.solver.leftFootEffector, _ik.solver.leftLegChain.bendConstraint);
		flag |= SetBlendInfo(7, 8, animeInfo._rightLegIK, (_ikInfoOld == null) ? null : _ikInfoOld._rightLegIK, _ik.solver.rightFootEffector, _ik.solver.rightLegChain.bendConstraint);
		_ik.enabled = flag;
		_blendType = ((!animeTrans) ? AnimeIKInfo.BlendType.Type1 : AnimeIKInfo.BlendType.Type0);
		_blendTime = animeInfo._blendTime;
		_time = 0f;
		_isIKBlend = true;
		if (flag)
		{
			_ikInfoNext = animeInfo;
			return;
		}
		bool flag2 = false;
		flag2 |= SetBlendInfo(0, -1, null, (_ikInfoOld == null) ? null : _ikInfoOld._bodyIK, _ik.solver.bodyEffector, null);
		flag2 |= SetBlendInfo(1, 2, null, (_ikInfoOld == null) ? null : _ikInfoOld._leftArmIK, _ik.solver.leftHandEffector, _ik.solver.leftArmChain.bendConstraint);
		flag2 |= SetBlendInfo(3, 4, null, (_ikInfoOld == null) ? null : _ikInfoOld._rightArmIK, _ik.solver.rightHandEffector, _ik.solver.rightArmChain.bendConstraint);
		flag2 |= SetBlendInfo(5, 6, null, (_ikInfoOld == null) ? null : _ikInfoOld._LeftLegIK, _ik.solver.leftFootEffector, _ik.solver.leftLegChain.bendConstraint);
		flag2 |= SetBlendInfo(7, 8, null, (_ikInfoOld == null) ? null : _ikInfoOld._rightLegIK, _ik.solver.rightFootEffector, _ik.solver.rightLegChain.bendConstraint);
		_ik.enabled = flag2;
	}

	public void SetIK(string _name)
	{
		AnimeIKInfo[] ikList = _ikList;
		foreach (AnimeIKInfo animeIKInfo in ikList)
		{
			if (string.Compare(animeIKInfo._animeName, _name) == 0)
			{
				SetBlendIK(animeIKInfo, false);
				break;
			}
		}
	}

	private void UpdateIKTargetCorrection()
	{
		int num = _ikTarget.Length;
		for (int i = 0; i < num; i++)
		{
			IKTargetCorrection iKTargetCorrection = _ikTarget[i];
			if (!(iKTargetCorrection.TargetBone == null))
			{
				Vector3 position = iKTargetCorrection.TargetBone.position;
				Vector3 localEulerAngles = iKTargetCorrection.TargetBone.transform.localEulerAngles;
				for (int j = 0; j < iKTargetCorrection._info.Count; j++)
				{
					float shapeValue = GetShapeValue(Mathf.Max(iKTargetCorrection._info[j]._editNo, 0));
					Vector3 direction = ((!(shapeValue >= 0.5f)) ? Vector3.Lerp(iKTargetCorrection._info[j]._tmin, Vector3.zero, Mathf.InverseLerp(0f, 0.5f, shapeValue)) : Vector3.Lerp(Vector3.zero, iKTargetCorrection._info[j]._tmax, Mathf.InverseLerp(0.5f, 1f, shapeValue)));
					direction = iKTargetCorrection.TargetBone.TransformDirection(direction);
					position += direction;
					direction = ((!(shapeValue >= 0.5f)) ? Vector3.Lerp(iKTargetCorrection._info[j]._rmin, Vector3.zero, Mathf.InverseLerp(0f, 0.5f, shapeValue)) : Vector3.Lerp(Vector3.zero, iKTargetCorrection._info[j]._rmax, Mathf.InverseLerp(0.5f, 1f, shapeValue)));
					localEulerAngles += direction;
				}
				iKTargetCorrection.TargetBone.position = position;
				iKTargetCorrection.TargetBone.transform.localEulerAngles = localEulerAngles;
				_ikBlend[i]._lerpTarget.transform.position = position;
			}
		}
	}

	private bool SetIKInfo(int _kind, int _chain, IKInfo _info, IKEffector _effector, IKConstraintBend _bend)
	{
		Transform transform = null;
		if (_info._target.Length != 0)
		{
			GameObject findObject = getFindObject(_info._sex, _info._target);
			transform = ((!(findObject != null)) ? null : findObject.transform);
		}
		_effector.target = transform;
		_effector.positionWeight = ((!(transform != null)) ? 0f : _info._postionWeight);
		_effector.rotationWeight = ((!(transform != null)) ? 0f : _info._rotationWeight);
		_ikTarget[_kind].Copy(_info._targetCorrection);
		_ikTarget[_kind].TargetBone = transform;
		_ikBlend[_kind]._type = IKBlendInfo.BlendType.Type3;
		_ikBlend[_kind]._toTarget = transform;
		if (transform == null)
		{
			if (_bend != null)
			{
				_bend.bendGoal = null;
				_bend.weight = 0f;
			}
			return false;
		}
		if (_bend == null || _chain == -1)
		{
			if (_bend != null)
			{
				_bend.bendGoal = null;
				_bend.weight = 0f;
			}
			return true;
		}
		Transform transform2 = null;
		if (_info._chain.Length != 0)
		{
			GameObject gameObject = base.gameObject.transform.FindLoop(_info._chain);
			transform2 = ((!(gameObject != null)) ? null : gameObject.transform);
		}
		_bend.bendGoal = transform2;
		_bend.weight = _info._chainWeight;
		_ikTarget[_chain].Copy(_info._chainCorrection);
		_ikTarget[_chain].TargetBone = transform2;
		_ikBlend[_chain]._type = IKBlendInfo.BlendType.Type3;
		_ikBlend[_chain]._toTarget = transform2;
		return true;
	}

	private bool SetBlendInfo(int _kind, int _chain, IKInfo _info, IKInfo _infoOld, IKEffector _effector, IKConstraintBend _bend)
	{
		_ikTarget[_kind].Init();
		if (_chain != -1)
		{
			_ikTarget[_chain].Init();
		}
		_ikBlend[_kind]._effector = _effector;
		_ikBlend[_kind]._fromTarget = _ikBlend[_kind]._toTarget;
		_ikBlend[_kind]._toTarget = null;
		if (_info != null && _info._target.Length != 0)
		{
			GameObject findObject = getFindObject(_info._sex, _info._target);
			_ikBlend[_kind]._toTarget = ((!(findObject != null)) ? null : findObject.transform);
		}
		if (_ikBlend[_kind]._fromTarget == null && _ikBlend[_kind]._toTarget != null)
		{
			_ikBlend[_kind]._type = IKBlendInfo.BlendType.Type0;
			_ikBlend[_kind]._fromWeight[0] = 0f;
			_ikBlend[_kind]._fromWeight[1] = 0f;
			_ikBlend[_kind]._toWeight[0] = _info._postionWeight;
			_ikBlend[_kind]._toWeight[1] = _info._rotationWeight;
			_effector.target = _ikBlend[_kind]._toTarget;
			_effector.positionWeight = 0f;
			_effector.rotationWeight = 0f;
			_ikBlend[_kind]._targetCorrection[0].Init();
			_ikBlend[_kind]._targetCorrection[1].Copy(_info._targetCorrection);
			_ikBlend[_kind]._targetCorrection[1].TargetBone = _ikBlend[_kind]._toTarget;
			_ikTarget[_kind].Copy(_info._targetCorrection);
			_ikTarget[_kind].TargetBone = _ikBlend[_kind]._toTarget;
		}
		else if (_ikBlend[_kind]._fromTarget != null && _ikBlend[_kind]._toTarget != null)
		{
			_ikBlend[_kind]._type = IKBlendInfo.BlendType.Type1;
			_ikBlend[_kind]._fromWeight[0] = _effector.positionWeight;
			_ikBlend[_kind]._fromWeight[1] = _effector.rotationWeight;
			_ikBlend[_kind]._toWeight[0] = _info._postionWeight;
			_ikBlend[_kind]._toWeight[1] = _info._rotationWeight;
			Vector3 position = _ikBlend[_kind]._fromTarget.position;
			_ikBlend[_kind]._lerpTarget.transform.position = position;
			Quaternion rotation = _ikBlend[_kind]._fromTarget.rotation;
			_ikBlend[_kind]._lerpTarget.transform.rotation = rotation;
			_effector.target = _ikBlend[_kind]._lerpTarget.transform;
			_ikTarget[_kind].Init();
			if (_infoOld != null)
			{
				_ikBlend[_kind]._targetCorrection[0].Copy(_infoOld._targetCorrection);
				_ikBlend[_kind]._targetCorrection[0].TargetBone = _ikBlend[_kind]._fromTarget;
				_ikBlend[_kind]._targetCorrection[1].Copy(_info._targetCorrection);
				_ikBlend[_kind]._targetCorrection[1].TargetBone = _ikBlend[_kind]._toTarget;
			}
			else
			{
				_ikBlend[_kind]._targetCorrection[0].Init();
				_ikBlend[_kind]._targetCorrection[1].Init();
			}
		}
		else
		{
			if (!(_ikBlend[_kind]._fromTarget != null) || !(_ikBlend[_kind]._toTarget == null))
			{
				_ikBlend[_kind].Reset();
				_effector.target = null;
				_effector.positionWeight = 0f;
				_effector.rotationWeight = 0f;
				if (_bend != null)
				{
					_bend.bendGoal = null;
					_bend.weight = 0f;
				}
				return false;
			}
			_ikBlend[_kind]._type = IKBlendInfo.BlendType.Type2;
			_ikBlend[_kind]._fromWeight[0] = _effector.positionWeight;
			_ikBlend[_kind]._fromWeight[1] = _effector.rotationWeight;
			_ikBlend[_kind]._toWeight[0] = 0f;
			_ikBlend[_kind]._toWeight[1] = 0f;
			if (_infoOld != null)
			{
				_ikBlend[_kind]._targetCorrection[0].Copy(_infoOld._targetCorrection);
				_ikBlend[_kind]._targetCorrection[0].TargetBone = _ikBlend[_kind]._fromTarget;
				_ikBlend[_kind]._targetCorrection[1].Init();
			}
			else
			{
				_ikBlend[_kind]._targetCorrection[0].Init();
				_ikBlend[_kind]._targetCorrection[1].Init();
			}
			_ikTarget[_kind].Copy(_info._targetCorrection);
			_ikTarget[_kind].TargetBone = _ikBlend[_kind]._fromTarget;
		}
		if (_chain == -1 || _bend == null)
		{
			if (_bend != null)
			{
				_bend.bendGoal = null;
				_bend.weight = 0f;
			}
			return true;
		}
		_ikBlend[_chain]._bend = _bend;
		_ikBlend[_chain]._fromTarget = _ikBlend[_chain]._toTarget;
		_ikBlend[_chain]._toTarget = null;
		if (_info != null && _info._chain.Length != 0)
		{
			GameObject gameObject = base.gameObject.transform.FindLoop(_info._chain);
			_ikBlend[_chain]._toTarget = ((!(gameObject != null)) ? null : gameObject.transform);
		}
		if (_ikBlend[_chain]._fromTarget == null && _ikBlend[_chain]._toTarget != null)
		{
			_ikBlend[_chain]._type = IKBlendInfo.BlendType.Type0;
			_bend.bendGoal = _ikBlend[_chain]._toTarget;
			_ikBlend[_chain]._fromWeight[0] = 0f;
			_ikBlend[_chain]._toWeight[0] = _info._chainWeight;
			_ikTarget[_chain].Copy(_info._chainCorrection);
			_ikTarget[_chain].TargetBone = _ikBlend[_chain]._toTarget;
		}
		else if (_ikBlend[_chain]._fromTarget != null && _ikBlend[_chain]._toTarget != null)
		{
			_ikBlend[_chain]._type = IKBlendInfo.BlendType.Type1;
			_bend.bendGoal = _ikBlend[_chain]._lerpTarget.transform;
			_ikBlend[_kind]._lerpTarget.transform.position = _ikBlend[_chain]._fromTarget.position;
			_ikBlend[_kind]._lerpTarget.transform.rotation = _ikBlend[_chain]._fromTarget.rotation;
			_ikBlend[_chain]._fromWeight[0] = _bend.weight;
			_ikBlend[_chain]._toWeight[0] = _info._chainWeight;
			_ikTarget[_chain].Init();
			if (_infoOld != null)
			{
				_ikBlend[_chain]._targetCorrection[0].Copy(_infoOld._chainCorrection);
				_ikBlend[_chain]._targetCorrection[0].TargetBone = _ikBlend[_chain]._fromTarget;
				_ikBlend[_chain]._targetCorrection[1].Copy(_info._chainCorrection);
				_ikBlend[_chain]._targetCorrection[1].TargetBone = _ikBlend[_chain]._toTarget;
			}
			else
			{
				_ikBlend[_chain]._targetCorrection[0].Init();
				_ikBlend[_chain]._targetCorrection[1].Init();
			}
		}
		else if (_ikBlend[_chain]._fromTarget != null && _ikBlend[_chain]._toTarget == null)
		{
			_ikBlend[_chain]._type = IKBlendInfo.BlendType.Type2;
			_ikBlend[_chain]._fromWeight[0] = _bend.weight;
			_ikBlend[_chain]._toWeight[0] = 0f;
			_ikTarget[_chain].Copy(_info._chainCorrection);
			_ikTarget[_chain].TargetBone = _ikBlend[_chain]._fromTarget;
		}
		else
		{
			_ikBlend[_chain].Reset();
			_bend.bendGoal = null;
			_bend.weight = 0f;
		}
		return true;
	}

	public void SetAnimeIK()
	{
		AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
		AnimeIKInfo[] ikList = _ikList;
		foreach (AnimeIKInfo animeIKInfo in ikList)
		{
			if (currentAnimatorStateInfo.IsName(animeIKInfo._animeName))
			{
				SetForceIK(animeIKInfo);
				_ikInfoNext = null;
				_isIKBlend = false;
				break;
			}
		}
	}

	public void SetAnimeIK(string _strAnimName)
	{
		AnimeIKInfo[] ikList = _ikList;
		foreach (AnimeIKInfo animeIKInfo in ikList)
		{
			if (!(_strAnimName != animeIKInfo._animeName))
			{
				SetForceIK(animeIKInfo);
				_ikInfoNext = null;
				_isIKBlend = false;
				break;
			}
		}
	}

	public void SetNextAnimeIK()
	{
		AnimatorStateInfo nextAnimatorStateInfo = _animator.GetNextAnimatorStateInfo(0);
		AnimeIKInfo[] ikList = _ikList;
		foreach (AnimeIKInfo animeIKInfo in ikList)
		{
			if (nextAnimatorStateInfo.IsName(animeIKInfo._animeName))
			{
				SetBlendIK(animeIKInfo);
				break;
			}
		}
	}

	private void UpdateAnimeIK()
	{
		if (!(_animator.runtimeAnimatorController == null))
		{
			_animeTransInfo = _animator.GetAnimatorTransitionInfo(0);
			if (!IsIKBlend && _animeTransInfo.normalizedTime != 0f)
			{
				SetNextAnimeIK();
			}
		}
	}

	public bool LoadExcelData(string _strAssetPath, string _strResourcePath, bool _bSetIK = true, bool _direct = false)
	{
		ExcelData excelData = LoadFindExcelData(_strAssetPath, _strResourcePath, _direct);
		if (excelData == null)
		{
			return false;
		}
		List<string> cell = excelData.GetCell(2);
		List<string> row = excelData.GetRow(1);
		List<ExcelData.Param> list = excelData.Get(new ExcelData.Specify(1, 4), new ExcelData.Specify(cell.Count, row.Count));
		int count = list.Count;
		if (count == 0 || count < 102)
		{
			Debug.LogWarning("excel : [" + _strResourcePath + "]は最低でも102行は必要");
			return false;
		}
		int count2 = list[0].list.Count;
		if (count2 == 0)
		{
			Debug.LogWarning("excel : [" + _strResourcePath + "]は読み込む列がない");
			return false;
		}
		_ikList = new AnimeIKInfo[count2];
		for (int i = 0; i < count2; i++)
		{
			_ikList[i] = new AnimeIKInfo();
			int num = 0;
			_ikList[i]._animeName = list[num++].list[i];
			IKInfo[] array = new IKInfo[5]
			{
				_ikList[i]._bodyIK,
				_ikList[i]._leftArmIK,
				_ikList[i]._rightArmIK,
				_ikList[i]._LeftLegIK,
				_ikList[i]._rightLegIK
			};
			for (int j = 0; j < 5; j++)
			{
				array[j]._sex = int.Parse(list[num++].list[i]);
				array[j]._target = list[num++].list[i];
				array[j]._postionWeight = float.Parse(list[num++].list[i]);
				array[j]._rotationWeight = float.Parse(list[num++].list[i]);
				for (int k = 0; k < 7; k++)
				{
					IKTargetCorrectionInfo iKTargetCorrectionInfo = new IKTargetCorrectionInfo();
					string text = list[num++].list[i];
					if (text == string.Empty)
					{
						num += 12;
						continue;
					}
					iKTargetCorrectionInfo._editNo = int.Parse(text);
					iKTargetCorrectionInfo._tmin = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					iKTargetCorrectionInfo._tmax = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					iKTargetCorrectionInfo._rmin = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					iKTargetCorrectionInfo._rmax = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					array[j]._targetCorrection._info.Add(iKTargetCorrectionInfo);
				}
				array[j]._chain = list[num++].list[i];
				array[j]._chainWeight = float.Parse(list[num++].list[i]);
				for (int l = 0; l < 7; l++)
				{
					IKTargetCorrectionInfo iKTargetCorrectionInfo2 = new IKTargetCorrectionInfo();
					string text2 = list[num++].list[i];
					if (text2 == string.Empty)
					{
						num += 12;
						continue;
					}
					iKTargetCorrectionInfo2._editNo = int.Parse(text2);
					iKTargetCorrectionInfo2._tmin = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					iKTargetCorrectionInfo2._tmax = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					iKTargetCorrectionInfo2._rmin = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					iKTargetCorrectionInfo2._rmax = new Vector3(float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]), float.Parse(list[num++].list[i]));
					array[j]._chainCorrection._info.Add(iKTargetCorrectionInfo2);
				}
			}
			_ikList[i]._blendTime = float.Parse(list[num++].list[i]);
		}
		if (_bSetIK)
		{
			SetAnimeIK();
		}
		return true;
	}

	private ExcelData LoadFindExcelData(string _strAssetPath, string _strResourcePath, bool _direct)
	{
		if (_direct)
		{
			return LoadFindExcelDataDirect(_strAssetPath, _strResourcePath);
		}
		List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath(_strAssetPath);
		bool flag = false;
		int num = -1;
		for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
		{
			string[] allAssetName = AssetBundleCheck.GetAllAssetName(assetBundleNameListFromPath[i], false);
			for (int j = 0; j < allAssetName.Length; j++)
			{
				if (allAssetName[j].Compare(_strResourcePath, true))
				{
					flag = true;
					num = i;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (!flag || num < 0)
		{
			Debug.LogWarning("[" + _strAssetPath + "]内に[" + _strResourcePath + "]は見つかりません");
			return null;
		}
		ExcelData excelData = LoadFindExcelDataDirect(assetBundleNameListFromPath[num], _strResourcePath);
		if (excelData != null)
		{
			return excelData;
		}
		return null;
	}

	private ExcelData LoadFindExcelDataDirect(string _strAssetPath, string _strResourcePath)
	{
		ExcelData excelData = CommonLib.LoadAsset<ExcelData>(_strAssetPath, _strResourcePath, false, string.Empty);
		AssetBundleManager.UnloadAssetBundle(_strAssetPath);
		if (excelData != null)
		{
			return excelData;
		}
		return null;
	}

	private GameObject getFindObject(int _nSex, string _strTarget)
	{
		GameObject result = null;
		switch (_nSex)
		{
		case 0:
			result = base.gameObject.transform.FindLoop(_strTarget);
			break;
		case 1:
			result = ((!(_partnerObj != null)) ? null : _partnerObj.transform.FindLoop(_strTarget));
			break;
		case 2:
			result = ((!(_itemObj != null)) ? null : _itemObj.transform.FindLoop(_strTarget));
			break;
		}
		return result;
	}

	private float GetShapeValue(int _idx)
	{
		return 0.5f;
	}
}
