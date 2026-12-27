using System;
using System.Collections;
using System.Collections.Generic;
using DynamicShadowProjector;
using FBSAssist;
using IllusionUtility.GetUtility;
using Manager;
using UnityEngine;

public abstract class CharBody : BaseLoader
{
	public class IKObjectRefresh
	{
		private List<GameObject> lstIKObj = new List<GameObject>();

		public void CreateInfo(GameObject _objAnim, string prefix)
		{
			lstIKObj.Clear();
			Debug.Log("___:" + prefix);
			_objAnim.transform.FindLoopPrefix(lstIKObj, prefix);
		}

		public void Refresh()
		{
			List<GameObject> list = new List<GameObject>();
			Transform transform = null;
			string empty = string.Empty;
			foreach (GameObject item in lstIKObj)
			{
				transform = item.transform.parent;
				empty = item.name;
				item.name = "delete";
				item.transform.SetParent(null);
				UnityEngine.Object.Destroy(item);
				GameObject gameObject = new GameObject(empty);
				gameObject.transform.SetParent(transform, true);
				list.Add(gameObject);
			}
			lstIKObj = list;
		}
	}

	protected string deleteBodyBoneName = string.Empty;

	protected string deleteHeadBoneName = string.Empty;

	public bool updateShapeBody;

	public bool resetDynamicBone;

	protected AssignedAnotherWeights aaWeightsBody = new AssignedAnotherWeights();

	protected AssignedAnotherWeights aaWeightsHead = new AssignedAnotherWeights();

	public AudioSource asVoice;

	protected AudioAssist fbsaaVoice = new AudioAssist();

	private GameObject[] _objHair;

	private ListTypeFbx[] _infoHair;

	private GameObject[] _objClothes;

	private ListTypeFbx[] _infoClothes;

	private GameObject[] _objAccessory;

	private ListTypeFbx[] _infoAccessory;

	protected List<GameObject> lstMoz = new List<GameObject>();

	public bool LoadEnd { get; protected set; }

	public CharInfo chaInfo { get; protected set; }

	public CharFile chaFile { get; protected set; }

	public CharFileInfoCustom customInfo { get; protected set; }

	public CharFileInfoStatus statusInfo { get; protected set; }

	public CharFileInfoClothes clothesInfo { get; protected set; }

	public CharCustom charCustom { get; protected set; }

	public CharClothes charClothes { get; protected set; }

	public Animator animBody { get; protected set; }

	public Animator animFace { get; protected set; }

	public AnimeIKCtrl animIKCtrl { get; protected set; }

	public NeckLookControllerVer2 neckLookCtrl { get; protected set; }

	public EyeLookController eyeLookCtrl { get; protected set; }

	public DrawTargetObject DrawTargetObject_ { get; protected set; }

	public HitCollision TouchHitCollision_ { get; protected set; }

	public HitCollision SiruHitCollision_ { get; protected set; }

	public FaceBlendShape fbsCtrl_ { get; protected set; }

	public FBSCtrlEyes eyesCtrl { get; protected set; }

	public float voiceCorrectValue { get; protected set; }

	public GameObject objTop { get; protected set; }

	public GameObject objAnim { get; protected set; }

	public GameObject objKosi { get; protected set; }

	public GameObject objBone { get; protected set; }

	public GameObject objBase { get; protected set; }

	public GameObject objBody { get; protected set; }

	public GameObject objHeadBone { get; protected set; }

	public GameObject objHead { get; protected set; }

	public GameObject objChikuwa { get; protected set; }

	public GameObject objGomu { get; protected set; }

	public GameObject objCollider { get; protected set; }

	public GameObject objShadowProjector { get; protected set; }

	public IKObjectRefresh ikObjRefresh { get; protected set; }

	public ListTypeFbx infoHead { get; protected set; }

	public GameObject[] objHair
	{
		get
		{
			return _objHair;
		}
		protected set
		{
			_objHair = value;
		}
	}

	public ListTypeFbx[] infoHair
	{
		get
		{
			return _infoHair;
		}
		protected set
		{
			_infoHair = value;
		}
	}

	public GameObject[] objClothes
	{
		get
		{
			return _objClothes;
		}
		protected set
		{
			_objClothes = value;
		}
	}

	public ListTypeFbx[] infoClothes
	{
		get
		{
			return _infoClothes;
		}
		protected set
		{
			_infoClothes = value;
		}
	}

	public GameObject[] objAccessory
	{
		get
		{
			return _objAccessory;
		}
		protected set
		{
			_objAccessory = value;
		}
	}

	public ListTypeFbx[] infoAccessory
	{
		get
		{
			return _infoAccessory;
		}
		protected set
		{
			_infoAccessory = value;
		}
	}

	public CustomTextureControl customTexCtrlFace { get; protected set; }

	public CustomTextureControl customTexCtrlBody { get; protected set; }

	protected void Init(CharInfo info)
	{
		chaInfo = info;
		chaFile = chaInfo.chaFile;
		customInfo = chaInfo.customInfo;
		statusInfo = chaInfo.statusInfo;
		clothesInfo = chaInfo.clothesInfo;
		charCustom = null;
		charClothes = null;
		LoadEnd = false;
		animBody = null;
		ikObjRefresh = null;
		animFace = null;
		neckLookCtrl = null;
		eyeLookCtrl = null;
		fbsCtrl_ = null;
		eyesCtrl = null;
		asVoice = null;
		voiceCorrectValue = -1f;
		objTop = null;
		objAnim = null;
		objKosi = null;
		objBone = null;
		objBase = null;
		objBody = null;
		objHeadBone = null;
		objHead = null;
		infoHead = null;
		objCollider = null;
		objChikuwa = null;
		objGomu = null;
		TouchHitCollision_ = null;
		SiruHitCollision_ = null;
		objClothes = new GameObject[clothesInfo.clothesKindNum];
		infoClothes = new ListTypeFbx[clothesInfo.clothesKindNum];
		objAccessory = new GameObject[12];
		infoAccessory = new ListTypeFbx[12];
	}

	protected GameObject LoadCharaFbxData(Type type, int typeNo, int id, string createName, bool copyDynamicBone, byte copyWeights, Transform trfParent, int defaultId, bool worldPositionStays = false)
	{
		GameObject actObj = null;
		StartCoroutine(LoadCharaFbxDataAsync((GameObject o) =>
		{
			actObj = o;
		}, type, typeNo, id, createName, copyDynamicBone, copyWeights, trfParent, defaultId, false, worldPositionStays));
		return actObj;
	}

	protected IEnumerator LoadCharaFbxDataAsync(Action<GameObject> actObj, Type type, int typeNo, int id, string createName, bool copyDynamicBone, byte copyWeights, Transform trfParent, int defaultId, bool AsyncFlags = true, bool worldPositionStays = false)
	{
		byte loadKind = 0;
		Dictionary<int, ListTypeFbx> work = null;
		if (type == typeof(CharaListInfo.TypeMaleFbx))
		{
			loadKind = 0;
		}
		else if (type == typeof(CharaListInfo.TypeFemaleFbx))
		{
			loadKind = 1;
		}
		else
		{
			if (type != typeof(CharaListInfo.TypeAccessoryFbx))
			{
				yield break;
			}
			loadKind = 2;
		}
		switch (loadKind)
		{
		case 0:
			work = chaInfo.ListInfo.GetMaleFbxList((CharaListInfo.TypeMaleFbx)typeNo);
			break;
		case 1:
			work = chaInfo.ListInfo.GetFemaleFbxList((CharaListInfo.TypeFemaleFbx)typeNo);
			break;
		default:
			work = chaInfo.ListInfo.GetAccessoryFbxList((CharaListInfo.TypeAccessoryFbx)typeNo);
			break;
		}
		if (work.Count == 0)
		{
			actObj(null);
			yield break;
		}
		bool reCheck = false;
		ListTypeFbx ltf = null;
		if (!work.TryGetValue(id, out ltf))
		{
			if (loadKind == 2)
			{
				yield break;
			}
			Debug.LogWarning("_defaultId:" + defaultId);
			id = defaultId;
			work.TryGetValue(id, out ltf);
			if (ltf == null && !work.TryGetValue(0, out ltf))
			{
				actObj(null);
				yield break;
			}
		}
		if (chaInfo.Sex == 0)
		{
			if (string.Empty == ltf.PrefabM)
			{
				yield break;
			}
		}
		else if (string.Empty == ltf.PrefabF)
		{
			yield break;
		}
		string assetName = ((chaInfo.Sex != 0) ? ltf.PrefabF : ltf.PrefabM);
		GameObject newObj = null;
		if (AsyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(ltf.ABPath, assetName, (GameObject x) =>
			{
				newObj = x;
			}, true));
		}
		else
		{
			newObj = CommonLib.LoadAsset<GameObject>(ltf.ABPath, assetName, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(ltf.ABPath);
		if (null == newObj)
		{
			actObj(null);
			yield break;
		}
		newObj.name = createName;
		if ((bool)trfParent)
		{
			newObj.transform.SetParent(trfParent, worldPositionStays);
		}
		DynamicBoneCollider[] collider = objBone.GetComponentsInChildren<DynamicBoneCollider>(true);
		Dictionary<string, GameObject> dictBone = aaWeightsBody.dictBone;
		DynamicBone[] db = newObj.GetComponentsInChildren<DynamicBone>(true);
		DynamicBone[] array = db;
		foreach (DynamicBone d in array)
		{
			if (copyDynamicBone)
			{
				if ((bool)d.m_Root)
				{
					foreach (KeyValuePair<string, GameObject> bone in dictBone)
					{
						if (bone.Key != d.m_Root.name)
						{
							continue;
						}
						d.m_Root = bone.Value.transform;
						break;
					}
				}
				if (d.m_Exclusions != null && d.m_Exclusions.Count != 0)
				{
					for (int i = 0; i < d.m_Exclusions.Count; i++)
					{
						if (null == d.m_Exclusions[i])
						{
							continue;
						}
						foreach (KeyValuePair<string, GameObject> bone2 in dictBone)
						{
							if (bone2.Key != d.m_Exclusions[i].name)
							{
								continue;
							}
							d.m_Exclusions[i] = bone2.Value.transform;
							break;
						}
					}
				}
			}
			if (d.m_Colliders != null)
			{
				d.m_Colliders.Clear();
				for (int i2 = 0; i2 < collider.Length; i2++)
				{
					d.m_Colliders.Add(collider[i2]);
				}
			}
		}
		switch (copyWeights)
		{
		case 1:
		{
			GameObject objRootBone = chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			Transform trfRootBone = ((!objRootBone) ? null : objRootBone.transform);
			aaWeightsBody.AssignedWeights(newObj, deleteBodyBoneName, trfRootBone);
			break;
		}
		case 2:
			aaWeightsHead.AssignedWeights(newObj, deleteHeadBoneName);
			break;
		}
		ListTypeFbxComponent ltfComponent = newObj.AddComponent<ListTypeFbxComponent>();
		ltfComponent.ltfData = ltf.Clone();
		actObj(newObj);
	}

	public void ChangeAccessory(bool forceChange = false)
	{
		for (int i = 0; i < 12; i++)
		{
			StartCoroutine(ChangeAccessoryAsync(i, clothesInfo.accessory[i].type, clothesInfo.accessory[i].id, clothesInfo.accessory[i].parentKey, forceChange, false));
		}
	}

	public void ChangeAccessory(int _slotNo, int _acsType, int _acsId, string parentKey, bool forceChange = false)
	{
		StartCoroutine(ChangeAccessoryAsync(_slotNo, _acsType, _acsId, parentKey, forceChange, false));
	}

	public IEnumerator ChangeAccessoryAsync(bool forceChange = false)
	{
		for (int i = 0; i < 12; i++)
		{
			yield return StartCoroutine(ChangeAccessoryAsync(i, clothesInfo.accessory[i].type, clothesInfo.accessory[i].id, clothesInfo.accessory[i].parentKey, forceChange));
		}
	}

	public IEnumerator ChangeAccessoryAsync(int _slotNo, int _acsType, int _acsId, string parentKey, bool forceChange = false, bool asyncFlags = true)
	{
		ulong[] tagFlags = new ulong[12]
		{
			20uL, 21uL, 22uL, 23uL, 24uL, 25uL, 26uL, 27uL, 28uL, 29uL,
			38uL, 39uL
		};
		if (!MathfEx.RangeEqualOn(0, _slotNo, 11))
		{
			yield break;
		}
		if ((bool)Singleton<Dress>.Instance)
		{
			if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(_slotNo))
			{
				_acsType = (clothesInfo.accessory[_slotNo].type = _slotNo);
				_acsId = (clothesInfo.accessory[_slotNo].id = Singleton<Dress>.Instance.accIDInfo[_slotNo]);
			}
			else
			{
				_acsType = -1;
			}
		}
		ListTypeFbx ltf = null;
		bool load = true;
		bool release = true;
		int typeNum = Enum.GetNames(typeof(CharaListInfo.TypeAccessoryFbx)).Length;
		if (_acsType == -1 || !MathfEx.RangeEqualOn(0, _acsType, typeNum - 1))
		{
			release = true;
			load = false;
		}
		else
		{
			if (_acsId == -1)
			{
				release = false;
				load = false;
			}
			if (!forceChange && null != objAccessory[_slotNo] && _acsType == clothesInfo.accessory[_slotNo].type && _acsId == clothesInfo.accessory[_slotNo].id)
			{
				load = false;
				release = false;
			}
			if (_acsId != -1)
			{
				Dictionary<int, ListTypeFbx> work = chaInfo.ListInfo.GetAccessoryFbxList((CharaListInfo.TypeAccessoryFbx)_acsType);
				if (work == null)
				{
					release = true;
					load = false;
				}
				else if (!work.TryGetValue(_acsId, out ltf))
				{
					release = true;
					load = false;
				}
			}
		}
		if (release)
		{
			if (!load)
			{
				clothesInfo.accessory[_slotNo].MemberInitialize();
			}
			if ((bool)objAccessory[_slotNo])
			{
				UnityEngine.Object.Destroy(objAccessory[_slotNo]);
				objAccessory[_slotNo] = null;
				infoAccessory[_slotNo] = null;
				chaInfo.ReleaseTagObject(tagFlags[_slotNo]);
			}
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			byte weight = 0;
			Transform trfParent = null;
			if ("0" == ltf.Parent)
			{
				weight = 2;
				trfParent = objTop.transform;
				Debug.Log(trfParent.name);
			}
			if (asyncFlags)
			{
				int _slotNo2 = default(int);
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					objAccessory[_slotNo2] = o;
				}, typeof(CharaListInfo.TypeAccessoryFbx), _acsType, _acsId, "ca_slot" + _slotNo.ToString("00"), false, weight, trfParent, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				objAccessory[_slotNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeAccessoryFbx), _acsType, _acsId, "ca_slot" + _slotNo.ToString("00"), false, weight, trfParent, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)objAccessory[_slotNo])
			{
				ListTypeFbxComponent ltfComponent = objAccessory[_slotNo].GetComponent<ListTypeFbxComponent>();
				ltf = (infoAccessory[_slotNo] = ltfComponent.ltfData);
				clothesInfo.accessory[_slotNo].type = _acsType;
				clothesInfo.accessory[_slotNo].id = ltf.Id;
				chaInfo.CreateTagInfo(tagFlags[_slotNo], objAccessory[_slotNo]);
			}
			else
			{
				clothesInfo.accessory[_slotNo].type = -1;
				clothesInfo.accessory[_slotNo].id = 0;
			}
		}
		if ((bool)objAccessory[_slotNo])
		{
			if (string.Empty == parentKey)
			{
				parentKey = ltf.Parent;
			}
			charClothes.ChangeAccessoryParent(_slotNo, parentKey);
		}
	}

	public RuntimeAnimatorController LoadAnimation(string assetBundleName, string assetName)
	{
		if (null == animBody)
		{
			return null;
		}
		RuntimeAnimatorController runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(assetBundleName, assetName, false, string.Empty);
		if (null == runtimeAnimatorController)
		{
			return null;
		}
		animBody.runtimeAnimatorController = runtimeAnimatorController;
		AssetBundleManager.UnloadAssetBundle(assetBundleName);
		return runtimeAnimatorController;
	}

	public RuntimeAnimatorController LoadFaceAnimation(string assetBundleName, string assetName)
	{
		if (null == animFace)
		{
			return null;
		}
		RuntimeAnimatorController runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(assetBundleName, assetName, false, string.Empty);
		if (null == runtimeAnimatorController)
		{
			return null;
		}
		animFace.runtimeAnimatorController = runtimeAnimatorController;
		AssetBundleManager.UnloadAssetBundle(assetBundleName);
		return runtimeAnimatorController;
	}

	public bool loadAnimeIKCtrlList(string _strAssetPath, string _strResourcePath, bool _bSetIK = true, bool _direct = false)
	{
		if (animIKCtrl == null)
		{
			return false;
		}
		animIKCtrl.Init();
		return animIKCtrl.LoadExcelData(_strAssetPath, _strResourcePath, _bSetIK, _direct);
	}

	protected void MozInit(string[] mozObjName, GameObject obj_)
	{
		lstMoz.Clear();
		for (int i = 0; i < mozObjName.Length; i++)
		{
			GameObject gameObject = obj_.transform.FindLoop(mozObjName[i]);
			if (!(null == gameObject))
			{
				lstMoz.Add(gameObject);
			}
		}
		Texture[] array = new Texture[4];
		string assetBundleName = "chara/etc.unity3d";
		string empty = string.Empty;
		empty = "cf_t_mnpb_00_";
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = CommonLib.LoadAsset<Texture>(assetBundleName, empty + j.ToString("00"), false, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName);
		foreach (GameObject item in lstMoz)
		{
			ChangePtnAnime changePtnAnime = item.AddComponent<ChangePtnAnime>();
			changePtnAnime.Init(array);
		}
	}

	public void ResetDynamicBone()
	{
	}

	public bool SetVoice(Transform trfVoice)
	{
		if (null == trfVoice)
		{
			asVoice = null;
			return false;
		}
		asVoice = trfVoice.GetComponent<AudioSource>();
		if (null == asVoice)
		{
			return false;
		}
		return true;
	}

	private void UpdateBlendShapeVoice()
	{
		if ((bool)asVoice && !asVoice.isPlaying)
		{
		}
	}

	public void OnDestroy()
	{
		Release();
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public void Release()
	{
		if ((bool)objTop)
		{
			UnityEngine.Object.Destroy(objTop);
		}
		if ((bool)animIKCtrl)
		{
			animIKCtrl.Release();
		}
		animIKCtrl = null;
		chaInfo.ReleaseRefAll();
		chaInfo.ReleaseTagAll();
		charCustom.ReleaseShapeBody();
		ReleaseSub();
		LoadEnd = false;
		animBody = null;
		ikObjRefresh = null;
		animFace = null;
		if (aaWeightsBody != null)
		{
			aaWeightsBody.Release();
		}
		if (aaWeightsHead != null)
		{
			aaWeightsHead.Release();
		}
		neckLookCtrl = null;
		eyeLookCtrl = null;
		fbsCtrl_ = null;
		eyesCtrl = null;
		objTop = null;
		objAnim = null;
		objKosi = null;
		objBone = null;
		objBase = null;
		objBody = null;
		objHeadBone = null;
		objHead = null;
		infoHead = null;
		objChikuwa = null;
		objGomu = null;
		objCollider = null;
		TouchHitCollision_ = null;
		SiruHitCollision_ = null;
		for (int i = 0; i < clothesInfo.clothesKindNum; i++)
		{
			objClothes[i] = null;
			infoClothes[i] = null;
		}
		lstMoz.Clear();
		for (int j = 0; j < objAccessory.Length; j++)
		{
			objAccessory[j] = null;
			infoAccessory[j] = null;
		}
		updateShapeBody = true;
	}

	protected abstract void ReleaseSub();

	public void ForceUpdate()
	{
		if (LoadEnd)
		{
			UpdateVisible();
			UpdateBlendShapeVoice();
			UpdateSub();
		}
	}

	protected override void Update()
	{
		base.Update();
		ForceUpdate();
	}

	public void ForceLateUpdate()
	{
		if (LoadEnd)
		{
			if (updateShapeBody)
			{
				charCustom.UpdateShapeBody();
				updateShapeBody = false;
			}
			LateUpdateSub();
			if (resetDynamicBone)
			{
				ResetDynamicBone();
				resetDynamicBone = false;
			}
		}
	}

	private void LateUpdate()
	{
		if (LoadEnd)
		{
			ForceLateUpdate();
		}
	}

	protected abstract void UpdateVisible();

	protected abstract void UpdateSub();

	protected abstract void LateUpdateSub();
}
