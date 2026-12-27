using System;
using System.Collections;
using System.Collections.Generic;
using DynamicShadowProjector;
using IllusionUtility.GetUtility;
using Manager;
using UnityEngine;
using VRKanojo;

public class CharFemaleBody : CharBody
{
	public enum DynamicBoneKind
	{
		BreastL = 0,
		BreastR = 1,
		HipL = 2,
		HipR = 3
	}

	private CharFemaleFile femaleFile;

	private CharFileInfoCustomFemale femaleCustomInfo;

	private CharFileInfoClothesFemale femaleClothesInfo;

	private CharFileInfoStatusFemale femaleStatusInfo;

	private GameObject[] _objSiru = new GameObject[Enum.GetNames(typeof(CharDefine.SiruObjKind)).Length];

	private byte[] _siruNewLv;

	public bool resetupDynamicBoneBust;

	private BustNormal[] _bustNormal = new BustNormal[4];

	public bool updateBustSize;

	public NipControl Nip = new NipControl();

	public CharFemaleCustom femaleCustom { get; private set; }

	public CharFemaleClothes femaleClothes { get; private set; }

	public GameObject[] objSiru
	{
		get
		{
			return _objSiru;
		}
		protected set
		{
			_objSiru = value;
		}
	}

	public byte[] siruNewLv
	{
		get
		{
			return _siruNewLv;
		}
		private set
		{
			_siruNewLv = value;
		}
	}

	public Material matFace { get; private set; }

	public Material matBody { get; private set; }

	public Material matHohoAka { get; private set; }

	public Material matNamidaTare { get; private set; }

	public Dictionary<DynamicBoneKind, DynamicBone_Ver02> dictDynamicBone { get; private set; }

	public BustNormal[] bustNormal
	{
		get
		{
			return _bustNormal;
		}
		private set
		{
			_bustNormal = value;
		}
	}

	public Dictionary<string, Transform> dictTransBone { get; private set; }

	public void Initialize(CharInfo info)
	{
		Init(info);
		deleteBodyBoneName = "cf_J_Root";
		deleteHeadBoneName = "cf_J_FaceRoot";
		femaleFile = base.chaFile as CharFemaleFile;
		femaleCustomInfo = base.customInfo as CharFileInfoCustomFemale;
		femaleClothesInfo = base.clothesInfo as CharFileInfoClothesFemale;
		femaleStatusInfo = base.statusInfo as CharFileInfoStatusFemale;
		CharFemaleCustom charFemaleCustom = (femaleCustom = new CharFemaleCustom(info));
		base.charCustom = charFemaleCustom;
		CharFemaleClothes charFemaleClothes = (femaleClothes = new CharFemaleClothes(info));
		base.charClothes = charFemaleClothes;
		resetupDynamicBoneBust = false;
		siruNewLv = new byte[Enum.GetValues(typeof(CharDefine.SiruParts)).Length];
		for (int i = 0; i < siruNewLv.Length; i++)
		{
			siruNewLv[i] = 0;
		}
		matFace = null;
		matBody = null;
		matHohoAka = null;
		matNamidaTare = null;
	}

	public bool Load(bool changeStatus = false)
	{
		StartCoroutine(LoadAsync(changeStatus, false));
		return true;
	}

	public IEnumerator LoadAsync(bool changeStatus = false, bool asyncFlags = true)
	{
		Release();
		if (asyncFlags)
		{
			yield return null;
		}
		base.objTop = new GameObject("BodyTop");
		GameObject objRoot = base.chaInfo.objRoot;
		if ((bool)objRoot)
		{
			base.objTop.transform.SetParent(objRoot.transform, false);
		}
		if (asyncFlags)
		{
			base.objTop.SetActive(false);
		}
		matFace = CommonLib.LoadAsset<Material>("mat/chara_00.unity3d", "sakura_m_face", true, string.Empty);
		Singleton<Character>.Instance.AddLoadAssetBundle("mat/chara_00.unity3d");
		matBody = CommonLib.LoadAsset<Material>("mat/chara_00.unity3d", "sakura_m_body_bace", true, string.Empty);
		Singleton<Character>.Instance.AddLoadAssetBundle("mat/chara_00.unity3d");
		matHohoAka = CommonLib.LoadAsset<Material>("mat/chara_00.unity3d", "sakura_m_face_hohoaka", true, string.Empty);
		Singleton<Character>.Instance.AddLoadAssetBundle("mat/chara_00.unity3d");
		if ((bool)matHohoAka)
		{
			matHohoAka.color = new Color(matHohoAka.color.r, matHohoAka.color.g, matHohoAka.color.b, 0f);
		}
		matNamidaTare = CommonLib.LoadAsset<Material>("mat/chara_00.unity3d", "sakura_m_face_namida_tare", true, string.Empty);
		Singleton<Character>.Instance.AddLoadAssetBundle("mat/chara_00.unity3d");
		if ((bool)matNamidaTare)
		{
			matNamidaTare.color = new Color(matNamidaTare.color.r, matNamidaTare.color.g, matNamidaTare.color.b, 0f);
		}
		string assetBundleName = "chara/cf_base.unity3d";
		string assetName = ((!GlobalVRKanojo.IsFemalePrefabMocapData_) ? "p_cf_anim" : "p_cf_anim_mocap");
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName, assetName, (GameObject x) =>
			{
				base.objAnim = x;
			}, true));
		}
		else
		{
			base.objAnim = CommonLib.LoadAsset<GameObject>(assetBundleName, assetName, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName);
		if (!base.objAnim)
		{
			yield break;
		}
		base.animBody = base.objAnim.GetComponent<Animator>();
		base.objAnim.transform.SetParent(base.objTop.transform, false);
		base.animIKCtrl = base.objAnim.GetComponent<AnimeIKCtrl>();
		dictTransBone = new Dictionary<string, Transform>();
		Transform[] trans_ = base.objAnim.transform.GetComponentsInChildren<Transform>();
		Transform[] array = trans_;
		foreach (Transform n in array)
		{
			dictTransBone[n.name] = n;
		}
		dictDynamicBone = new Dictionary<DynamicBoneKind, DynamicBone_Ver02>();
		DynamicBone_Ver02[] scrBone = base.objAnim.GetComponentsInChildren<DynamicBone_Ver02>(true);
		DynamicBone_Ver02[] array2 = scrBone;
		foreach (DynamicBone_Ver02 n2 in array2)
		{
			if (n2.Comment == "muneL")
			{
				dictDynamicBone[DynamicBoneKind.BreastL] = n2;
			}
			else if (n2.Comment == "muneR")
			{
				dictDynamicBone[DynamicBoneKind.BreastR] = n2;
			}
			else if (n2.Comment == "Siri_L")
			{
				dictDynamicBone[DynamicBoneKind.HipL] = n2;
			}
			else if (n2.Comment == "Siri_R")
			{
				dictDynamicBone[DynamicBoneKind.HipR] = n2;
			}
		}
		if (dictTransBone.ContainsKey("cf_J_Root"))
		{
			base.objBone = dictTransBone["cf_J_Root"].gameObject;
		}
		if ((bool)base.objBone)
		{
			aaWeightsBody.CreateBoneList(base.objBone, "cf_J");
			base.chaInfo.CreateReferenceInfo(1uL, base.objBone);
			NeckLookControllerVer2[] nlc = base.objBone.GetComponentsInChildren<NeckLookControllerVer2>(true);
			if (nlc.Length != 0)
			{
				base.neckLookCtrl = nlc[0];
			}
			if ((bool)base.neckLookCtrl)
			{
				base.chaInfo.ChangeLookNeckTarget(femaleStatusInfo.neckTargetNo);
				base.chaInfo.ChangeLookNeckPtn(1);
			}
			base.charCustom.InitShapeBody(base.objBone.transform);
		}
		if (dictTransBone.ContainsKey("cf_J_Kosi01"))
		{
			base.objKosi = dictTransBone["cf_J_Kosi01"].gameObject;
		}
		string assetBundleName2 = "chara/cf_base.unity3d";
		string assetName2 = "p_cf_collider";
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName2, assetName2, (GameObject x) =>
			{
				base.objCollider = x;
			}, true));
		}
		else
		{
			base.objCollider = CommonLib.LoadAsset<GameObject>(assetBundleName2, assetName2, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName2);
		if (!base.objCollider)
		{
			yield break;
		}
		base.objCollider.transform.SetParent(base.objTop.transform, false);
		ColliderList ColliderList_ = base.objCollider.GetComponent<ColliderList>();
		for (int i = 0; i < ColliderList_.InteractiveMark_.Length; i++)
		{
			string parentName = ColliderList_.InteractiveMark_[i].transform.parent.name;
			if (dictTransBone.ContainsKey(parentName))
			{
				ColliderList_.InteractiveMark_[i].transform.parent = dictTransBone[parentName];
			}
		}
		for (int i2 = 0; i2 < ColliderList_.TouchCollider_.Length; i2++)
		{
			string parentName2 = ColliderList_.TouchCollider_[i2].transform.parent.name;
			if (dictTransBone.ContainsKey(parentName2))
			{
				ColliderList_.TouchCollider_[i2].transform.parent = dictTransBone[parentName2];
			}
		}
		for (int i3 = 0; i3 < ColliderList_.clothCollider_.Length; i3++)
		{
			string parentName3 = ColliderList_.clothCollider_[i3].transform.parent.name;
			if (dictTransBone.ContainsKey(parentName3))
			{
				ColliderList_.clothCollider_[i3].transform.parent = dictTransBone[parentName3];
			}
		}
		for (int i4 = 0; i4 < ColliderList_.HitCollider_.Length; i4++)
		{
			string parentName4 = ColliderList_.HitCollider_[i4].transform.parent.name;
			if (dictTransBone.ContainsKey(parentName4))
			{
				ColliderList_.HitCollider_[i4].transform.parent = dictTransBone[parentName4];
			}
		}
		Transform transT_ = base.objCollider.transform.FindChild("TouchCollisionCtr");
		if (null != transT_)
		{
			base.TouchHitCollision_ = transT_.GetComponent<HitCollision>();
		}
		Transform transS_ = base.objCollider.transform.FindChild("SiruCollisionCtr");
		if (null != transS_)
		{
			base.SiruHitCollision_ = transS_.GetComponent<HitCollision>();
		}
		GameObject objRootBone = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
		Transform trfRootBone = ((!objRootBone) ? null : objRootBone.transform);
		aaWeightsBody.AssignedWeights(base.objCollider, deleteBodyBoneName, trfRootBone);
		string assetBundleName3 = "chara/cf_base.unity3d";
		string assetName3 = "p_cf_head_bone";
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName3, assetName3, (GameObject x) =>
			{
				base.objHeadBone = x;
			}, true));
		}
		else
		{
			base.objHeadBone = CommonLib.LoadAsset<GameObject>(assetBundleName3, assetName3, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName3);
		if (!base.objHeadBone)
		{
			yield break;
		}
		GameObject objHeadParent = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.HeadParent);
		base.objHeadBone.transform.SetParent(objHeadParent.transform, false);
		if ((bool)base.objHeadBone)
		{
			GameObject face_mof_ = base.objHeadBone.transform.FindLoop("face_mof");
			if ((bool)face_mof_)
			{
				base.animFace = face_mof_.GetComponent<Animator>();
				base.fbsCtrl_ = face_mof_.GetComponent<FaceBlendShape>();
				if (null != base.fbsCtrl_)
				{
					base.eyesCtrl = base.fbsCtrl_.EyesCtrl;
				}
			}
			face_mof_ = null;
		}
		EyeLookController[] elc = base.objHeadBone.GetComponentsInChildren<EyeLookController>(true);
		if (elc.Length != 0)
		{
			base.eyeLookCtrl = elc[0];
		}
		if ((bool)base.eyeLookCtrl)
		{
			EyeLookCalc eyeLookCalc = base.eyeLookCtrl.GetComponent<EyeLookCalc>();
			if ((bool)eyeLookCalc)
			{
				eyeLookCalc.Init();
				base.chaInfo.ChangeLookEyesTarget(femaleStatusInfo.eyesTargetNo);
				base.chaInfo.ChangeLookEyesPtn(1);
			}
		}
		aaWeightsHead.CreateBoneList(base.objHeadBone, "cf_J");
		string assetBundleName4 = "chara/cf_base.unity3d";
		string assetName4 = "p_cf_body_00";
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName4, assetName4, (GameObject x) =>
			{
				base.objBody = x;
			}, true));
		}
		else
		{
			base.objBody = CommonLib.LoadAsset<GameObject>(assetBundleName4, assetName4, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName4);
		if ((bool)base.objBody)
		{
			base.objBody.transform.SetParent(base.objTop.transform, false);
			GameObject objRootBone2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			Transform trfRootBone2 = ((!objRootBone2) ? null : objRootBone2.transform);
			aaWeightsBody.AssignedWeights(base.objBody, deleteBodyBoneName, trfRootBone2);
		}
		if (asyncFlags)
		{
			yield return null;
		}
		string assetBundleName5 = "chara/cf_base.unity3d";
		string assetName5 = "p_cf_body_mnpb";
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName5, assetName5, (GameObject x) =>
			{
				base.objBase = x;
			}, true));
		}
		else
		{
			base.objBase = CommonLib.LoadAsset<GameObject>(assetBundleName5, assetName5, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName5);
		if ((bool)base.objBase)
		{
			base.objBase.transform.SetParent(base.objTop.transform, false);
			base.chaInfo.CreateReferenceInfo(8uL, base.objBase);
			base.chaInfo.CreateTagInfo(8uL, base.objBase);
			GameObject objRootBone3 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			Transform trfRootBone3 = ((!objRootBone3) ? null : objRootBone3.transform);
			aaWeightsBody.AssignedWeights(base.objBase, deleteBodyBoneName, trfRootBone3);
			string[] moz = new string[2] { "cf_O_mnpa", "cf_O_mnpb" };
			MozInit(moz, base.objBase);
		}
		if (asyncFlags)
		{
			yield return null;
		}
		if (asyncFlags)
		{
			yield return StartCoroutine(ChangeHeadAsync(true));
		}
		else
		{
			ChangeHead(true);
		}
		if (asyncFlags)
		{
			yield return StartCoroutine(ChangeClothesAsync(true));
		}
		else
		{
			ChangeClothes(true);
		}
		if (asyncFlags)
		{
			yield return StartCoroutine(ChangeAccessoryAsync(true));
		}
		else
		{
			ChangeAccessory(true);
		}
		updateBustSize = true;
		resetupDynamicBoneBust = true;
		CharFemale female = base.chaInfo as CharFemale;
		female.hohoAkaRate = 0f;
		Nip.Setup(base.transform);
		Resources.UnloadUnusedAssets();
		GC.Collect();
		base.LoadEnd = true;
	}

	public void Reload(bool noChangeClothes = false, bool noChangeHead = false, bool noChangeHair = false)
	{
		Debug.Log("__Reload:noChangeHead:" + noChangeHead + " :noChangeHair:" + noChangeHair + " noChangeClothes:" + noChangeClothes);
		if (!noChangeClothes)
		{
			ChangeClothes(true);
			ChangeAccessory(true);
		}
		femaleCustom.UpdateShapeBodyValueFromCustomInfo();
		updateBustSize = true;
		resetupDynamicBoneBust = true;
		base.charClothes.UpdateClothesStateAll();
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public void ChangeHead(bool forceChange = false)
	{
		StartCoroutine(ChangeHeadAsync(base.customInfo.headId, forceChange, false));
	}

	public void ChangeHead(int _headId, bool forceChange = false)
	{
		StartCoroutine(ChangeHeadAsync(_headId, forceChange, false));
	}

	public IEnumerator ChangeHeadAsync(bool forceChange = false)
	{
		yield return StartCoroutine(ChangeHeadAsync(base.customInfo.headId, forceChange));
	}

	public IEnumerator ChangeHeadAsync(int _headId, bool forceChange = false, bool asyncFlags = true)
	{
		base.chaInfo.CreateReferenceInfo(3uL, base.objHeadBone);
		base.chaInfo.CreateTagInfo(3uL, base.objHeadBone);
		UpdateSiru(true);
		yield return null;
	}

	public void ChangeClothes(bool forceChange = false)
	{
		if ((bool)Singleton<Dress>.Instance)
		{
			if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(4))
			{
				base.clothesInfo.clothesId[4] = Singleton<Dress>.Instance.clothIDInfo[4];
			}
			if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(5))
			{
				base.clothesInfo.clothesId[5] = Singleton<Dress>.Instance.clothIDInfo[5];
			}
			if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(6))
			{
				base.clothesInfo.clothesId[6] = Singleton<Dress>.Instance.clothIDInfo[6];
			}
			if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(7))
			{
				base.clothesInfo.clothesId[7] = Singleton<Dress>.Instance.clothIDInfo[7];
			}
		}
		StartCoroutine(ChangeClothesAsync(base.clothesInfo.clothesId[0], base.clothesInfo.clothesId[1], base.clothesInfo.clothesId[2], base.clothesInfo.clothesId[3], base.clothesInfo.clothesId[4], base.clothesInfo.clothesId[5], base.clothesInfo.clothesId[6], base.clothesInfo.clothesId[7], base.clothesInfo.clothesId[8], base.clothesInfo.clothesId[9], base.clothesInfo.clothesId[10], forceChange, false));
	}

	public void ChangeClothes(int _topId = -1, int _botId = -1, int _braId = -1, int _shortsId = -1, int _swimId = -1, int _swimTopId = -1, int _swimBotId = -1, int _glovesId = -1, int _panstId = -1, int _socksId = -1, int _shoesId = -1, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesAsync(_topId, _botId, _braId, _shortsId, _swimId, _swimTopId, _swimBotId, _glovesId, _panstId, _socksId, _shoesId, forceChange, false));
	}

	public IEnumerator ChangeClothesAsync(bool forceChange = false)
	{
		yield return StartCoroutine(ChangeClothesAsync(base.clothesInfo.clothesId[0], base.clothesInfo.clothesId[1], base.clothesInfo.clothesId[2], base.clothesInfo.clothesId[3], base.clothesInfo.clothesId[4], base.clothesInfo.clothesId[5], base.clothesInfo.clothesId[6], base.clothesInfo.clothesId[7], base.clothesInfo.clothesId[8], base.clothesInfo.clothesId[9], base.clothesInfo.clothesId[10], forceChange));
	}

	public IEnumerator ChangeClothesAsync(int _topId = -1, int _botId = -1, int _braId = -1, int _shortsId = -1, int _swimId = -1, int _swimTopId = -1, int _swimBotId = -1, int _glovesId = -1, int _panstId = -1, int _socksId = -1, int _shoesId = -1, bool forceChange = false, bool asyncFlags = true)
	{
		DestoryShadowProjectorOBJ();
		if (asyncFlags)
		{
			yield return StartCoroutine(ChangeClothesTopAsync(_topId, forceChange));
			yield return StartCoroutine(ChangeClothesBotAsync(_botId, forceChange));
			yield return StartCoroutine(ChangeClothesBraAsync(_braId, forceChange));
			yield return StartCoroutine(ChangeClothesShortsAsync(_shortsId, forceChange));
			yield return StartCoroutine(ChangeClothesSwimsuitAsync(_swimId, forceChange));
			yield return StartCoroutine(ChangeClothesSwimTopAsync(_swimTopId, forceChange));
			yield return StartCoroutine(ChangeClothesSwimBotAsync(_swimBotId, forceChange));
			yield return StartCoroutine(ChangeClothesGlovesAsync(_glovesId, forceChange));
			yield return StartCoroutine(ChangeClothesPanstAsync(_panstId, forceChange));
			yield return StartCoroutine(ChangeClothesSocksAsync(_socksId, forceChange));
			yield return StartCoroutine(ChangeClothesShoesAsync(_shoesId, forceChange));
		}
		else
		{
			ChangeClothesTop(_topId, forceChange);
			ChangeClothesBot(_botId, forceChange);
			ChangeClothesBra(_braId, forceChange);
			ChangeClothesShorts(_shortsId, forceChange);
			ChangeClothesSwimsuit(_swimId, forceChange);
			ChangeClothesSwimTop(_swimTopId, forceChange);
			ChangeClothesSwimBot(_swimBotId, forceChange);
			ChangeClothesGloves(_glovesId, forceChange);
			ChangeClothesPanst(_panstId, forceChange);
			ChangeClothesSocks(_socksId, forceChange);
			ChangeClothesShoes(_shoesId, forceChange);
		}
		StartCoroutine(SetShadowProjector(asyncFlags));
	}

	public void ChangeClothesTop(int _topId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesTopAsync(_topId, forceChange, false));
	}

	public IEnumerator ChangeClothesTopAsync(int _topId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 0;
		int siruKind = 0;
		if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(0))
		{
			_topId = Singleton<Dress>.Instance.clothIDInfo[0];
			switch (_topId)
			{
			case 1:
			case 13:
				Singleton<Dress>.Instance.accIDInfo[4] = 0;
				Singleton<Dress>.Instance.accParentKeyInfo[4] = "AP_Chest";
				break;
			case 12:
			case 17:
			{
				int removeType2 = 4;
				if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(removeType2) && Singleton<Dress>.Instance.accIDInfo[removeType2] == 0)
				{
					Singleton<Dress>.Instance.accIDInfo.Remove(removeType2);
					Singleton<Dress>.Instance.accParentKeyInfo.Remove(removeType2);
				}
				break;
			}
			default:
			{
				int removeType = 4;
				if (Singleton<Dress>.Instance.accIDInfo.ContainsKey(removeType) && Singleton<Dress>.Instance.accIDInfo[removeType] == 0)
				{
					Singleton<Dress>.Instance.accIDInfo.Remove(removeType);
					Singleton<Dress>.Instance.accParentKeyInfo.Remove(removeType);
				}
				break;
			}
			}
		}
		if (_topId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _topId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
			Debug.Log("強制変更ではなく、データも存在していて、現在のIDと同じIDが指定された場合は処理は不要");
		}
		if (femaleClothesInfo.swimType)
		{
			load = false;
			release = true;
			Debug.Log("ただ、水着タイプなら、読み込みは不要だけど、解放は必要(例え、上で不要とされていても");
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(9uL);
			base.chaInfo.ReleaseTagObject(9uL);
			base.chaInfo.ReleaseRefObject(31uL);
			femaleClothes.NotBra = false;
			femaleClothes.NotBot = false;
			femaleClothes.AlwaysNip = false;
			femaleClothes.SwimBody = false;
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 5, _topId, "cf_clothesTop", true, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 5, _topId, "cf_clothesTop", true, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(9uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(9uL, base.objBody);
				base.chaInfo.CreateTagInfo(9uL, base.objClothes[kindNo]);
				femaleClothes.NotBra = ((byte.Parse(ltf.Etc[2]) != 0) ? true : false);
				femaleClothes.NotBot = byte.Parse(ltf.Etc[1]) == 2;
				femaleClothes.AlwaysNip = ((byte.Parse(ltf.Etc[4]) != 0) ? true : false);
				femaleClothes.SwimBody = ((byte.Parse(ltf.Etc[5]) != 0) ? true : false);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 5, _topId, "cf_siruTop", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 5, _topId, "cf_siruTop", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(31uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesBot(int _botId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesBotAsync(_botId, forceChange, false));
	}

	public IEnumerator ChangeClothesBotAsync(int _botId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 1;
		int siruKind = 1;
		_botId = ((!Singleton<Dress>.Instance.clothIDInfo.ContainsKey(1)) ? (-1) : Singleton<Dress>.Instance.clothIDInfo[1]);
		if (_botId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _botId == femaleClothesInfo.clothesId[kindNo])
		{
			Debug.Log("_ChangeClothesBotAsync_:" + _botId);
			load = false;
			release = false;
		}
		if (femaleClothesInfo.swimType)
		{
			Debug.Log("_ChangeClothesBotAsync_:" + _botId);
			load = false;
			release = true;
		}
		else
		{
			Dictionary<int, ListTypeFbx> dictFbx = base.chaInfo.ListInfo.GetFemaleFbxList(CharaListInfo.TypeFemaleFbx.cf_f_top);
			if (dictFbx.Count != 0)
			{
				ListTypeFbx ltfTop = null;
				if (dictFbx.TryGetValue(femaleClothesInfo.clothesId[0], out ltfTop) && "2" == ltfTop.Etc[1])
				{
					Debug.Log("_ChangeClothesBotAsync_:" + _botId);
					load = false;
					release = true;
				}
			}
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			Debug.Log("_ChangeClothesBotAsync_:" + _botId);
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(10uL);
			base.chaInfo.ReleaseTagObject(10uL);
			base.chaInfo.ReleaseRefObject(32uL);
			femaleClothes.NotShorts = false;
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 6, _botId, "cf_clothesBot", true, 1, base.objTop.transform, 20);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 6, _botId, "cf_clothesBot", true, 1, base.objTop.transform, 20);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(10uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(10uL, base.objClothes[kindNo]);
				femaleClothes.NotShorts = ((byte.Parse(ltf.Etc[3]) != 0) ? true : false);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 6, _botId, "cf_siruBot", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 6, _botId, "cf_siruBot", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(32uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesBra(int _braId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesBraAsync(_braId, forceChange, false));
	}

	public IEnumerator ChangeClothesBraAsync(int _braId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 2;
		int siruKind = 2;
		_braId = ((!Singleton<Dress>.Instance.clothIDInfo.ContainsKey(2)) ? (-1) : Singleton<Dress>.Instance.clothIDInfo[2]);
		if (_braId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _braId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (femaleClothesInfo.swimType)
		{
			load = false;
			release = true;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(14uL);
			base.chaInfo.ReleaseTagObject(14uL);
			base.chaInfo.ReleaseRefObject(33uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 7, _braId, "cf_bra", false, 1, base.objTop.transform, 1);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 7, _braId, "cf_bra", false, 1, base.objTop.transform, 1);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(14uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(14uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 7, _braId, "cf_siruBra", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 7, _braId, "cf_siruBra", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(33uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesShorts(int _shortsId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesShortsAsync(_shortsId, forceChange, false));
	}

	public IEnumerator ChangeClothesShortsAsync(int _shortsId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 3;
		int siruKind = 3;
		_shortsId = ((!Singleton<Dress>.Instance.clothIDInfo.ContainsKey(3)) ? (-1) : Singleton<Dress>.Instance.clothIDInfo[3]);
		if (_shortsId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _shortsId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (femaleClothesInfo.swimType)
		{
			load = false;
			release = true;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(15uL);
			base.chaInfo.ReleaseTagObject(15uL);
			base.chaInfo.ReleaseRefObject(34uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 8, _shortsId, "cf_shorts", false, 1, base.objTop.transform, 1);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 8, _shortsId, "cf_shorts", false, 1, base.objTop.transform, 1);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(15uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(15uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 8, _shortsId, "cf_siruShorts", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 8, _shortsId, "cf_siruShorts", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(34uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesSwimsuit(int _swimId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesSwimsuitAsync(_swimId, forceChange, false));
	}

	public IEnumerator ChangeClothesSwimsuitAsync(int _swimId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 4;
		int siruKind = 4;
		if (_swimId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _swimId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (!femaleClothesInfo.swimType)
		{
			load = false;
			release = true;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(11uL);
			base.chaInfo.ReleaseTagObject(11uL);
			base.chaInfo.ReleaseTagObject(9uL);
			base.chaInfo.ReleaseRefObject(35uL);
			femaleClothes.SwimsuitNoSeparate = false;
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 9, _swimId, "cf_swimsuit", true, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 9, _swimId, "cf_swimsuit", true, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(11uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(11uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(9uL, base.objBody);
				femaleClothes.SwimsuitNoSeparate = ((byte.Parse(ltf.Etc[1]) != 0) ? true : false);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 9, _swimId, "cf_siruSwim", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 9, _swimId, "cf_siruSwim", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(35uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesSwimTop(int _swimTopId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesSwimTopAsync(_swimTopId, forceChange, false));
	}

	public IEnumerator ChangeClothesSwimTopAsync(int _swimTopId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 5;
		int siruKind = 0;
		if (_swimTopId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _swimTopId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (!femaleClothesInfo.swimType)
		{
			load = false;
			release = true;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(12uL);
			base.chaInfo.ReleaseTagObject(12uL);
			base.chaInfo.ReleaseRefObject(31uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 10, _swimTopId, "cf_swimTop", true, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 10, _swimTopId, "cf_swimTop", true, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(12uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(12uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 10, _swimTopId, "cf_siruTop", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 10, _swimTopId, "cf_siruTop", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(31uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesSwimBot(int _swimBotId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesSwimBotAsync(_swimBotId, forceChange, false));
	}

	public IEnumerator ChangeClothesSwimBotAsync(int _swimBotId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 6;
		int siruKind = 1;
		if (_swimBotId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _swimBotId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (!femaleClothesInfo.swimType)
		{
			load = false;
			release = true;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			UnityEngine.Object.Destroy(objSiru[siruKind]);
			base.objClothes[kindNo] = null;
			objSiru[siruKind] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(13uL);
			base.chaInfo.ReleaseTagObject(13uL);
			base.chaInfo.ReleaseRefObject(32uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 11, _swimBotId, "cf_swimBot", true, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 11, _swimBotId, "cf_swimBot", true, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(13uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(13uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
				if (asyncFlags)
				{
					IEnumerator cor2 = LoadSiruFbxDataAsync((GameObject o) =>
					{
						objSiru[siruKind] = o;
					}, typeof(CharaListInfo.TypeFemaleFbx), 11, _swimBotId, "cf_siruBot", base.objClothes[kindNo].transform);
					yield return StartCoroutine(cor2);
				}
				else
				{
					objSiru[siruKind] = LoadSiruFbxData(typeof(CharaListInfo.TypeFemaleFbx), 11, _swimBotId, "cf_siruBot", base.objClothes[kindNo].transform);
				}
				if ((bool)objSiru[siruKind])
				{
					base.chaInfo.CreateReferenceInfo(32uL, objSiru[siruKind]);
				}
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesGloves(int _glovesId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesGlovesAsync(_glovesId, forceChange, false));
	}

	public IEnumerator ChangeClothesGlovesAsync(int _glovesId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 7;
		if (_glovesId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _glovesId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			base.objClothes[kindNo] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseTagObject(17uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 12, _glovesId, "cf_gloves", false, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 12, _glovesId, "cf_gloves", false, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateTagInfo(17uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesPanst(int _panstId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesPanstAsync(_panstId, forceChange, false));
	}

	public IEnumerator ChangeClothesPanstAsync(int _panstId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 8;
		_panstId = ((!Singleton<Dress>.Instance.clothIDInfo.ContainsKey(8)) ? (-1) : Singleton<Dress>.Instance.clothIDInfo[8]);
		if (_panstId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _panstId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
			Debug.LogWarning("__ChangeClothesPanstAsync_ddd___:" + femaleClothesInfo.clothesId[kindNo] + "::" + kindNo);
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			base.objClothes[kindNo] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseRefObject(16uL);
			base.chaInfo.ReleaseTagObject(16uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 13, _panstId, "cf_panst", false, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 13, _panstId, "cf_panst", false, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateReferenceInfo(16uL, base.objClothes[kindNo]);
				base.chaInfo.CreateTagInfo(16uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesSocks(int _socksId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesSocksAsync(_socksId, forceChange, false));
	}

	public IEnumerator ChangeClothesSocksAsync(int _socksId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 9;
		_socksId = ((!Singleton<Dress>.Instance.clothIDInfo.ContainsKey(9)) ? (-1) : Singleton<Dress>.Instance.clothIDInfo[9]);
		if (_socksId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _socksId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			base.objClothes[kindNo] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseTagObject(18uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 14, _socksId, "cf_socks", false, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 14, _socksId, "cf_socks", false, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateTagInfo(18uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	public void ChangeClothesShoes(int _shoesId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesShoesAsync(_shoesId, forceChange, false));
	}

	public IEnumerator ChangeClothesShoesAsync(int _shoesId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 10;
		_shoesId = ((!Singleton<Dress>.Instance.clothIDInfo.ContainsKey(10)) ? (-1) : Singleton<Dress>.Instance.clothIDInfo[10]);
		if (_shoesId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _shoesId == femaleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			base.objClothes[kindNo] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseTagObject(19uL);
			femaleClothes.RemoveStateKind(kindNo);
		}
		if (load)
		{
			if (asyncFlags)
			{
				yield return null;
			}
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objClothes[kindNo] = o;
				}, typeof(CharaListInfo.TypeFemaleFbx), 15, _shoesId, "cf_shoes", false, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeFemaleFbx), 15, _shoesId, "cf_shoes", false, 1, base.objTop.transform, 0);
			}
			if (asyncFlags)
			{
				yield return null;
			}
			if ((bool)base.objClothes[kindNo])
			{
				ListTypeFbxComponent ltfComponent = base.objClothes[kindNo].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoClothes[kindNo] = ltfComponent.ltfData);
				base.clothesInfo.clothesId[kindNo] = ltf.Id;
				base.chaInfo.CreateTagInfo(19uL, base.objClothes[kindNo]);
				femaleClothes.AddStateKind(kindNo, ltf.Etc[0]);
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			femaleClothes.ChangeClothesColor(kindNo);
		}
	}

	protected GameObject LoadSiruFbxData(Type type, int typeNo, int id, string createName, Transform trfParent)
	{
		GameObject actObj = null;
		StartCoroutine(LoadSiruFbxDataAsync((GameObject o) =>
		{
			actObj = o;
		}, type, typeNo, id, createName, trfParent, false));
		return actObj;
	}

	protected IEnumerator LoadSiruFbxDataAsync(Action<GameObject> actObj, Type type, int typeNo, int id, string createName, Transform trfParent, bool AsyncFlags = true)
	{
		Dictionary<int, ListTypeFbx> work = base.chaInfo.ListInfo.GetFemaleFbxList((CharaListInfo.TypeFemaleFbx)typeNo);
		if (work.Count == 0)
		{
			actObj(null);
			yield break;
		}
		ListTypeFbx ltf = null;
		if (!work.TryGetValue(id, out ltf))
		{
			if (id != 0)
			{
				work.TryGetValue(0, out ltf);
			}
			if (ltf == null)
			{
				actObj(null);
				yield break;
			}
		}
		if ("0" == ltf.SiruABPath)
		{
			yield break;
		}
		GameObject newObj = null;
		if (AsyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(ltf.SiruABPath, ltf.SiruPrefab, (GameObject x) =>
			{
				newObj = x;
			}, true));
		}
		else
		{
			newObj = CommonLib.LoadAsset<GameObject>(ltf.SiruABPath, ltf.SiruPrefab, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(ltf.SiruABPath);
		if (null == newObj)
		{
			actObj(null);
			yield break;
		}
		newObj.name = createName;
		if ((bool)trfParent)
		{
			newObj.transform.SetParent(trfParent, false);
		}
		GameObject objRootBone = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
		Transform trfRootBone = ((!objRootBone) ? null : objRootBone.transform);
		aaWeightsBody.AssignedWeights(newObj, deleteBodyBoneName, trfRootBone);
		actObj(newObj);
	}

	private bool UpdateSiru(bool forceChange = false)
	{
		if (!(null == matFace))
		{
			int num = 0;
			if (forceChange || femaleStatusInfo.siruLv[num] != siruNewLv[num])
			{
				femaleStatusInfo.siruLv[num] = siruNewLv[num];
				int num2 = 4;
				if (siruNewLv[num] == 0)
				{
					num2 = 3;
				}
				Material[] array = new Material[num2];
				array[0] = matHohoAka;
				array[1] = matNamidaTare;
				array[2] = matFace;
				if (siruNewLv[num] != 0)
				{
					string key = CharDefine.SiruParts.SiruFace.ToString() + siruNewLv[num].ToString("00");
					Material value = null;
					if (Singleton<Character>.Instance.dictSiruMaterial.TryGetValue(key, out value))
					{
						array[3] = value;
					}
				}
				List<GameObject> tagInfo = base.chaInfo.GetTagInfo(CharReference.TagObjKey.ObjSkinFace);
				for (int i = 0; i < tagInfo.Count; i++)
				{
					if (!(null == tagInfo[i]))
					{
						tagInfo[i].GetComponent<Renderer>().materials = array;
					}
				}
			}
		}
		if (!(null == matBody))
		{
			CharDefine.SiruParts[] array2 = new CharDefine.SiruParts[9]
			{
				CharDefine.SiruParts.SiruMune,
				CharDefine.SiruParts.SiruSenaka,
				CharDefine.SiruParts.SiruHara,
				CharDefine.SiruParts.SiruHandL,
				CharDefine.SiruParts.SiruHandR,
				CharDefine.SiruParts.SiruKokan,
				CharDefine.SiruParts.SiruHip,
				CharDefine.SiruParts.SiruLegL,
				CharDefine.SiruParts.SiruLegR
			};
			List<string> list = new List<string>();
			bool flag = false;
			for (int j = 0; j < array2.Length; j++)
			{
				if (forceChange || femaleStatusInfo.siruLv[(int)array2[j]] != siruNewLv[(int)array2[j]])
				{
					flag = true;
				}
				if (siruNewLv[(int)array2[j]] != 0)
				{
					string item = array2[j].ToString() + siruNewLv[(int)array2[j]].ToString("00");
					list.Add(item);
				}
				femaleStatusInfo.siruLv[(int)array2[j]] = siruNewLv[(int)array2[j]];
			}
			if (flag)
			{
				int num3 = 1 + list.Count;
				Material[] array3 = new Material[num3];
				array3[0] = matBody;
				for (int k = 0; k < list.Count; k++)
				{
					Material value2 = null;
					if (Singleton<Character>.Instance.dictSiruMaterial.TryGetValue(list[k], out value2))
					{
						array3[1 + k] = value2;
					}
				}
				List<GameObject> tagInfo2 = base.chaInfo.GetTagInfo(CharReference.TagObjKey.ObjSkinBody);
				for (int l = 0; l < tagInfo2.Count; l++)
				{
					if (!(null == tagInfo2[l]))
					{
						tagInfo2[l].GetComponent<Renderer>().materials = array3;
					}
				}
				List<GameObject> tagInfo3 = base.chaInfo.GetTagInfo(CharReference.TagObjKey.ObjSkinBodyNip);
				for (int m = 0; m < tagInfo3.Count; m++)
				{
					if (!(null == tagInfo3[m]))
					{
						tagInfo3[m].GetComponent<Renderer>().materials = array3;
					}
				}
			}
		}
		return true;
	}

	public DynamicBone_Ver02 getDynamicBone(DynamicBoneKind _eArea)
	{
		DynamicBone_Ver02 value = null;
		dictDynamicBone.TryGetValue(_eArea, out value);
		return value;
	}

	protected override void ReleaseSub()
	{
		dictDynamicBone = null;
		for (int i = 0; i < objSiru.Length; i++)
		{
			objSiru[i] = null;
		}
		for (int j = 0; j < siruNewLv.Length; j++)
		{
			siruNewLv[j] = 0;
		}
		UnityEngine.Object.Destroy(matFace);
		matFace = null;
		UnityEngine.Object.Destroy(matBody);
		matBody = null;
		UnityEngine.Object.Destroy(matHohoAka);
		matHohoAka = null;
		UnityEngine.Object.Destroy(matNamidaTare);
		matNamidaTare = null;
	}

	protected override void UpdateVisible()
	{
		bool flag = false;
		bool[] array = new bool[4] { true, true, true, true };
		bool[] array2 = new bool[4] { true, true, true, true };
		bool[] array3 = new bool[2] { true, true };
		bool[] array4 = new bool[2] { true, true };
		bool[] array5 = new bool[4] { true, true, true, true };
		bool[] array6 = new bool[4] { true, true, true, true };
		bool[] array7 = new bool[4] { true, true, true, true };
		if (!femaleClothesInfo.swimType && !base.charClothes.IsStateType(0, 1) && femaleStatusInfo.clothesState_[0] == 1)
		{
			femaleStatusInfo.clothesState_[0] = 2;
		}
		bool[] flags = new bool[1] { base.chaInfo.visibleAll };
		if (YS_Assist.SetActiveControl(base.objBase, flags))
		{
			flag = true;
		}
		bool[] flags2 = new bool[1] { (femaleStatusInfo.tongueState != 0) ? true : false };
		GameObject referenceInfo = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TongueB);
		if (YS_Assist.SetActiveControl(referenceInfo, flags2))
		{
			flag = true;
		}
		CharFemale charFemale = base.chaInfo as CharFemale;
		bool[] flags3 = new bool[2]
		{
			!charFemale.hideMoz,
			true
		};
		GameObject referenceInfo2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_MNPB);
		if (YS_Assist.SetActiveControl(referenceInfo2, flags3))
		{
			flag = true;
		}
		bool flag2 = true;
		if (!femaleClothesInfo.swimType && femaleStatusInfo.clothesState_[0] != 2)
		{
			flag2 = false;
		}
		if (femaleClothes.SwimBody)
		{
			flag2 = true;
		}
		bool[] flags4 = new bool[2]
		{
			base.chaInfo.visibleAll,
			flag2
		};
		if (YS_Assist.SetActiveControl(base.objBody, flags4))
		{
			flag = true;
		}
		bool[] flags5 = new bool[2]
		{
			base.chaInfo.visibleAll,
			true
		};
		if (YS_Assist.SetActiveControl(base.objHead, flags5))
		{
			flag = true;
		}
		bool[] flags6 = new bool[1] { femaleStatusInfo.tongueState == 0 };
		GameObject referenceInfo3 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TongueF);
		if (YS_Assist.SetActiveControl(referenceInfo3, flags6))
		{
			flag = true;
		}
		bool[,] array8 = new bool[4, 3]
		{
			{ false, false, false },
			{ true, false, false },
			{ true, true, false },
			{ true, true, true }
		};
		GameObject[] array9 = new GameObject[3]
		{
			base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TEARS_01),
			base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TEARS_02),
			base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TEARS_03)
		};
		for (int i = 0; i < 3; i++)
		{
			if (!(null == array9[i]) && array8[femaleStatusInfo.tearsLv, i] != array9[i].activeSelf)
			{
				array9[i].SetActive(array8[femaleStatusInfo.tearsLv, i]);
				flag = true;
			}
		}
		bool[] flags7 = new bool[1] { base.chaInfo.visibleAll };
		if (YS_Assist.SetActiveControl(base.objClothes[0], flags7))
		{
			flag = true;
		}
		if (!femaleClothesInfo.swimType)
		{
			GameObject gameObject = null;
			bool[] flags8 = new bool[1] { femaleStatusInfo.clothesState_[0] == 0 };
			array[0] = YS_Assist.CheckFlagsArray(flags8);
			gameObject = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CTOP_T_DEF);
			if (YS_Assist.SetActiveControl(gameObject, array[0]))
			{
				flag = true;
			}
			bool[] flags9 = new bool[1] { femaleStatusInfo.clothesState_[0] == 1 };
			array[1] = YS_Assist.CheckFlagsArray(flags9);
			gameObject = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CTOP_T_NUGE);
			if (YS_Assist.SetActiveControl(gameObject, array[1]))
			{
				flag = true;
			}
			bool[] flags10 = new bool[2]
			{
				femaleStatusInfo.clothesState_[1] == 0,
				(femaleStatusInfo.clothesState_[0] != 2) ? true : false
			};
			array[2] = YS_Assist.CheckFlagsArray(flags10);
			gameObject = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CTOP_B_DEF);
			if (YS_Assist.SetActiveControl(gameObject, array[2]))
			{
				flag = true;
			}
			bool[] flags11 = new bool[2]
			{
				(femaleStatusInfo.clothesState_[1] != 0) ? true : false,
				(femaleStatusInfo.clothesState_[0] != 2) ? true : false
			};
			array[3] = YS_Assist.CheckFlagsArray(flags11);
			gameObject = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CTOP_B_NUGE);
			if (YS_Assist.SetActiveControl(gameObject, array[3]))
			{
				flag = true;
			}
			bool[] flags12 = new bool[2]
			{
				base.chaInfo.visibleAll,
				!femaleClothes.NotBot
			};
			if (YS_Assist.SetActiveControl(base.objClothes[1], flags12))
			{
				flag = true;
			}
			GameObject gameObject2 = null;
			bool[] flags13 = new bool[1] { femaleStatusInfo.clothesState_[1] == 0 };
			array2[0] = YS_Assist.CheckFlagsArray(flags13);
			gameObject2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CBOT_B_DEF);
			if (YS_Assist.SetActiveControl(gameObject2, array2[0]))
			{
				flag = true;
			}
			bool[] flags14 = new bool[1] { femaleStatusInfo.clothesState_[1] == 1 };
			array2[1] = YS_Assist.CheckFlagsArray(flags14);
			gameObject2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CBOT_B_NUGE);
			if (YS_Assist.SetActiveControl(gameObject2, array2[1]))
			{
				flag = true;
			}
			bool[] flags15 = new bool[2]
			{
				femaleStatusInfo.clothesState_[0] == 0,
				(femaleStatusInfo.clothesState_[1] != 2) ? true : false
			};
			array2[2] = YS_Assist.CheckFlagsArray(flags15);
			gameObject2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CBOT_T_DEF);
			if (YS_Assist.SetActiveControl(gameObject2, array2[2]))
			{
				flag = true;
			}
			bool[] flags16 = new bool[2]
			{
				(femaleStatusInfo.clothesState_[0] != 0) ? true : false,
				(femaleStatusInfo.clothesState_[1] != 2) ? true : false
			};
			array2[3] = YS_Assist.CheckFlagsArray(flags16);
			gameObject2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_CBOT_T_NUGE);
			if (YS_Assist.SetActiveControl(gameObject2, array2[3]))
			{
				flag = true;
			}
			bool[] array10 = new bool[4]
			{
				base.chaInfo.visibleAll,
				(femaleStatusInfo.clothesState_[2] != 2) ? true : false,
				!femaleClothes.NotBra,
				(femaleStatusInfo.clothesState_[0] != 0) ? true : false
			};
			if (femaleClothes.AlwaysNip)
			{
				array10[3] = true;
			}
			if (YS_Assist.SetActiveControl(base.objClothes[2], array10))
			{
				flag = true;
			}
			GameObject gameObject3 = null;
			bool[] flags17 = new bool[1] { femaleStatusInfo.clothesState_[2] == 0 };
			array3[0] = YS_Assist.CheckFlagsArray(flags17);
			gameObject3 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_BRA_DEF);
			if (YS_Assist.SetActiveControl(gameObject3, array3[0]))
			{
				flag = true;
			}
			bool[] flags18 = new bool[1] { femaleStatusInfo.clothesState_[2] == 1 };
			array3[1] = YS_Assist.CheckFlagsArray(flags18);
			gameObject3 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_BRA_NUGE);
			if (YS_Assist.SetActiveControl(gameObject3, array3[1]))
			{
				flag = true;
			}
			bool[] flags19 = new bool[3]
			{
				base.chaInfo.visibleAll,
				(femaleStatusInfo.clothesState_[3] != 2) ? true : false,
				!femaleClothes.NotShorts
			};
			if (YS_Assist.SetActiveControl(base.objClothes[3], flags19))
			{
				flag = true;
			}
			GameObject gameObject4 = null;
			bool[] flags20 = new bool[1] { femaleStatusInfo.clothesState_[3] == 0 };
			array4[0] = YS_Assist.CheckFlagsArray(flags20);
			gameObject4 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SHORTS_DEF);
			if (YS_Assist.SetActiveControl(gameObject4, array4[0]))
			{
				flag = true;
			}
			bool[] flags21 = new bool[1] { femaleStatusInfo.clothesState_[3] == 1 };
			array4[1] = YS_Assist.CheckFlagsArray(flags21);
			gameObject4 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SHORTS_NUGE);
			if (YS_Assist.SetActiveControl(gameObject4, array4[1]))
			{
				flag = true;
			}
		}
		bool[] flags22 = new bool[2]
		{
			base.chaInfo.visibleAll,
			femaleStatusInfo.clothesState_[8] == 0
		};
		if (YS_Assist.SetActiveControl(base.objClothes[7], flags22))
		{
			flag = true;
		}
		bool[] flags23 = new bool[2]
		{
			base.chaInfo.visibleAll,
			(femaleStatusInfo.clothesState_[9] != 2) ? true : false
		};
		if (YS_Assist.SetActiveControl(base.objClothes[8], flags23))
		{
			flag = true;
		}
		GameObject gameObject5 = null;
		bool[] flags24 = new bool[1] { femaleStatusInfo.clothesState_[9] == 0 };
		gameObject5 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_PANST_DEF);
		if (YS_Assist.SetActiveControl(gameObject5, flags24))
		{
			flag = true;
		}
		bool[] flags25 = new bool[1] { femaleStatusInfo.clothesState_[9] == 1 };
		gameObject5 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_PANST_NUGE);
		if (YS_Assist.SetActiveControl(gameObject5, flags25))
		{
			flag = true;
		}
		bool[] flags26 = new bool[2]
		{
			base.chaInfo.visibleAll,
			femaleStatusInfo.clothesState_[10] == 0
		};
		if (YS_Assist.SetActiveControl(base.objClothes[9], flags26))
		{
			flag = true;
		}
		bool[] flags27 = new bool[2]
		{
			base.chaInfo.visibleAll,
			femaleStatusInfo.clothesState_[11] == 0
		};
		if (YS_Assist.SetActiveControl(base.objClothes[10], flags27))
		{
			flag = true;
		}
		if (femaleClothesInfo.swimType)
		{
			bool[] flags28 = new bool[1] { base.chaInfo.visibleAll };
			if (YS_Assist.SetActiveControl(base.objClothes[4], flags28))
			{
				flag = true;
			}
			GameObject gameObject6 = null;
			bool[] flags29 = new bool[1] { femaleStatusInfo.clothesState_[4] == 0 };
			array5[0] = YS_Assist.CheckFlagsArray(flags29);
			gameObject6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SWIM_T_DEF);
			if (YS_Assist.SetActiveControl(gameObject6, array5[0]))
			{
				flag = true;
			}
			bool[] flags30 = new bool[1] { femaleStatusInfo.clothesState_[4] == 1 };
			array5[1] = YS_Assist.CheckFlagsArray(flags30);
			gameObject6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SWIM_T_NUGE);
			if (YS_Assist.SetActiveControl(gameObject6, array5[1]))
			{
				flag = true;
			}
			bool[] flags31 = new bool[1] { femaleStatusInfo.clothesState_[5] == 0 };
			array5[2] = YS_Assist.CheckFlagsArray(flags31);
			gameObject6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SWIM_B_DEF);
			if (YS_Assist.SetActiveControl(gameObject6, array5[2]))
			{
				flag = true;
			}
			bool[] flags32 = new bool[1] { femaleStatusInfo.clothesState_[5] == 1 };
			array5[3] = YS_Assist.CheckFlagsArray(flags32);
			gameObject6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SWIM_B_NUGE);
			if (YS_Assist.SetActiveControl(gameObject6, array5[3]))
			{
				flag = true;
			}
			bool[] flags33 = new bool[2]
			{
				!femaleClothesInfo.hideSwimOptTop,
				(femaleStatusInfo.clothesState_[4] != 2) ? true : false
			};
			gameObject6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SWIM_T_OPT);
			if (YS_Assist.SetActiveControl(gameObject6, flags33))
			{
				flag = true;
			}
			bool[] flags34 = new bool[2]
			{
				!femaleClothesInfo.hideSwimOptBot,
				(femaleStatusInfo.clothesState_[5] != 2) ? true : false
			};
			gameObject6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SWIM_B_OPT);
			if (YS_Assist.SetActiveControl(gameObject6, flags34))
			{
				flag = true;
			}
			bool[] flags35 = new bool[1] { base.chaInfo.visibleAll };
			if (YS_Assist.SetActiveControl(base.objClothes[5], flags35))
			{
				flag = true;
			}
			GameObject gameObject7 = null;
			bool[] flags36 = new bool[1] { femaleStatusInfo.clothesState_[6] == 0 };
			array6[0] = YS_Assist.CheckFlagsArray(flags36);
			gameObject7 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_STOP_T_DEF);
			if (YS_Assist.SetActiveControl(gameObject7, array6[0]))
			{
				flag = true;
			}
			bool[] flags37 = new bool[1] { femaleStatusInfo.clothesState_[6] == 1 };
			array6[1] = YS_Assist.CheckFlagsArray(flags37);
			gameObject7 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_STOP_T_NUGE);
			if (YS_Assist.SetActiveControl(gameObject7, array6[1]))
			{
				flag = true;
			}
			bool[] flags38 = new bool[2]
			{
				femaleStatusInfo.clothesState_[7] == 0,
				(femaleStatusInfo.clothesState_[6] != 2) ? true : false
			};
			array6[2] = YS_Assist.CheckFlagsArray(flags38);
			gameObject7 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_STOP_B_DEF);
			if (YS_Assist.SetActiveControl(gameObject7, array6[2]))
			{
				flag = true;
			}
			bool[] flags39 = new bool[2]
			{
				(femaleStatusInfo.clothesState_[7] != 0) ? true : false,
				(femaleStatusInfo.clothesState_[6] != 2) ? true : false
			};
			array6[3] = YS_Assist.CheckFlagsArray(flags39);
			gameObject7 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_STOP_B_NUGE);
			if (YS_Assist.SetActiveControl(gameObject7, array6[3]))
			{
				flag = true;
			}
			bool[] flags40 = new bool[1] { base.chaInfo.visibleAll };
			if (YS_Assist.SetActiveControl(base.objClothes[6], flags40))
			{
				flag = true;
			}
			GameObject gameObject8 = null;
			bool[] flags41 = new bool[1] { femaleStatusInfo.clothesState_[7] == 0 };
			array7[0] = YS_Assist.CheckFlagsArray(flags41);
			gameObject8 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SBOT_B_DEF);
			if (YS_Assist.SetActiveControl(gameObject8, array7[0]))
			{
				flag = true;
			}
			bool[] flags42 = new bool[1] { femaleStatusInfo.clothesState_[7] == 1 };
			array7[1] = YS_Assist.CheckFlagsArray(flags42);
			gameObject8 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SBOT_B_NUGE);
			if (YS_Assist.SetActiveControl(gameObject8, array7[1]))
			{
				flag = true;
			}
			bool[] flags43 = new bool[2]
			{
				femaleStatusInfo.clothesState_[6] == 0,
				(femaleStatusInfo.clothesState_[7] != 2) ? true : false
			};
			array7[2] = YS_Assist.CheckFlagsArray(flags43);
			gameObject8 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SBOT_T_DEF);
			if (YS_Assist.SetActiveControl(gameObject8, array7[2]))
			{
				flag = true;
			}
			bool[] flags44 = new bool[2]
			{
				(femaleStatusInfo.clothesState_[6] != 0) ? true : false,
				(femaleStatusInfo.clothesState_[7] != 2) ? true : false
			};
			array7[3] = YS_Assist.CheckFlagsArray(flags44);
			gameObject8 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_SBOT_T_NUGE);
			if (YS_Assist.SetActiveControl(gameObject8, array7[3]))
			{
				flag = true;
			}
		}
		for (int j = 0; j < base.objAccessory.Length; j++)
		{
			bool[] flags45 = new bool[2]
			{
				base.chaInfo.visibleAll,
				femaleStatusInfo.showAccessory[j]
			};
			if (YS_Assist.SetActiveControl(base.objAccessory[j], flags45))
			{
				flag = true;
			}
		}
		if (flag)
		{
			base.chaInfo.updateShape = true;
		}
	}

	protected override void UpdateSub()
	{
		UpdateSiru();
	}

	protected override void LateUpdateSub()
	{
	}

	public void DestoryShadowProjectorOBJ()
	{
		if (null != base.objShadowProjector)
		{
			if (null != base.DrawTargetObject_)
			{
				base.DrawTargetObject_.target = null;
				base.DrawTargetObject_.enabled = false;
				base.DrawTargetObject_.m_GirlHipTrans = null;
			}
			UnityEngine.Object.Destroy(base.objShadowProjector);
			base.objShadowProjector = null;
		}
	}

	public IEnumerator SetShadowProjector(bool asyncFlags)
	{
		string assetBundleName = "chara/cf_base.unity3d";
		string assetName = "HardShadowProjector";
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName, assetName, (GameObject x) =>
			{
				base.objShadowProjector = x;
			}, true));
		}
		else
		{
			base.objShadowProjector = CommonLib.LoadAsset<GameObject>(assetBundleName, assetName, true, string.Empty);
		}
		if ((bool)base.objShadowProjector)
		{
			base.objShadowProjector.transform.SetParent(base.chaInfo.animBody.transform.parent, false);
			GameObject objHip = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			base.DrawTargetObject_ = base.objShadowProjector.GetComponent<DrawTargetObject>();
			if ((bool)base.DrawTargetObject_ && null != base.chaInfo.animBody)
			{
				base.DrawTargetObject_.target = base.chaInfo.animBody.transform.parent;
				base.DrawTargetObject_.transform.localPosition = new Vector3(0f, 0.54f, -1f);
				base.DrawTargetObject_.transform.localEulerAngles = new Vector3(80f, -90f, 0f);
				base.DrawTargetObject_.GetComponent<Projector>().nearClipPlane = 2f;
				base.DrawTargetObject_.GetComponent<Projector>().farClipPlane = 5f;
				base.DrawTargetObject_.enabled = false;
				base.DrawTargetObject_.m_GirlHipTrans = objHip.transform;
				ShadowTextureRenderer ShadowTextureRenderer_ = base.DrawTargetObject_.GetComponent<ShadowTextureRenderer>();
				ShadowTextureRenderer_.textureWidth = 512;
				ShadowTextureRenderer_.textureHeight = 512;
				base.DrawTargetObject_.enabled = true;
			}
		}
	}
}
