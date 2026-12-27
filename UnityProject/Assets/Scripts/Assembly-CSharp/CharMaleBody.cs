using System;
using System.Collections;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using VRKanojo;

public class CharMaleBody : CharBody
{
	private CharMaleFile maleFile;

	private CharFileInfoCustomMale maleCustomInfo;

	private CharFileInfoClothesMale maleClothesInfo;

	private CharFileInfoStatusMale maleStatusInfo;

	public float sonRotTime = 1f;

	public float sonRotDeltaTime;

	public CharMaleCustom maleCustom { get; private set; }

	public CharMaleClothes maleClothes { get; private set; }

	public SkinnedMeshRenderer smrSimpleBody { get; protected set; }

	public SkinnedMeshRenderer smrSimpleTongue { get; protected set; }

	public SkinnedMeshRenderer smrSimpleHand { get; protected set; }

	public Dictionary<string, Transform> dictTransBone { get; private set; }

	public void Initialize(CharInfo info)
	{
		Init(info);
		deleteBodyBoneName = "cm_J_Root";
		deleteHeadBoneName = "cm_J_FaceRoot";
		maleFile = base.chaFile as CharMaleFile;
		maleCustomInfo = base.customInfo as CharFileInfoCustomMale;
		maleClothesInfo = base.clothesInfo as CharFileInfoClothesMale;
		maleStatusInfo = base.statusInfo as CharFileInfoStatusMale;
		CharMaleCustom charMaleCustom = (maleCustom = new CharMaleCustom(info));
		base.charCustom = charMaleCustom;
		CharMaleClothes charMaleClothes = (maleClothes = new CharMaleClothes(info));
		base.charClothes = charMaleClothes;
		smrSimpleBody = null;
		smrSimpleHand = null;
		smrSimpleTongue = null;
		sonRotTime = 1f;
		sonRotDeltaTime = 0f;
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
		string assetBundleName = "chara/cm_base.unity3d";
		string assetName = "p_cm_anim";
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
		if (dictTransBone.ContainsKey("cm_J_Root"))
		{
			base.objBone = dictTransBone["cm_J_Root"].gameObject;
		}
		if ((bool)base.objBone)
		{
			aaWeightsBody.CreateBoneList(base.objBone, "cm_J");
			base.chaInfo.CreateReferenceInfo(1uL, base.objBone);
			NeckLookControllerVer2[] nlc = base.objBone.GetComponentsInChildren<NeckLookControllerVer2>(true);
			if (nlc.Length != 0)
			{
				base.neckLookCtrl = nlc[0];
			}
			if ((bool)base.neckLookCtrl)
			{
				base.chaInfo.ChangeLookNeckTarget(maleStatusInfo.neckTargetNo);
				base.chaInfo.ChangeLookNeckPtn(1);
			}
		}
		if (dictTransBone.ContainsKey("cm_J_Kosi01"))
		{
			base.objKosi = dictTransBone["cm_J_Kosi01"].gameObject;
		}
		if ((bool)base.objKosi)
		{
		}
		string assetBundleName2 = "chara/cm_base.unity3d";
		string assetName2 = "p_cm_collider";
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
		GameObject objRootBone = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
		Transform trfRootBone = ((!objRootBone) ? null : objRootBone.transform);
		aaWeightsBody.AssignedWeights(base.objCollider, deleteBodyBoneName, trfRootBone);
		string assetBundleName3 = "chara/cm_base.unity3d";
		string assetName3 = "p_cm_head_bone";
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
				base.chaInfo.ChangeLookEyesTarget(maleStatusInfo.eyesTargetNo);
				base.chaInfo.ChangeLookEyesPtn(1);
			}
		}
		aaWeightsHead.CreateBoneList(base.objHeadBone, "cm_J");
		string assetBundleName4 = "chara/cm_base.unity3d";
		string assetName4 = ((!GlobalVRKanojo.IsThirdPerson_) ? "p_cm_body_00" : "p_cm_body_01");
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
			base.chaInfo.CreateReferenceInfo(2uL, base.objBody);
			base.objBody.transform.SetParent(base.objTop.transform, false);
			GameObject objRootBone2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			Transform trfRootBone2 = ((!objRootBone2) ? null : objRootBone2.transform);
			aaWeightsBody.AssignedWeights(base.objBody, deleteBodyBoneName, trfRootBone2);
			base.charCustom.InitShapeBody(base.objBone.transform);
		}
		if (asyncFlags)
		{
			yield return null;
		}
		string assetBundleName5 = "chara/cm_base.unity3d";
		string assetName5 = "p_cm_body_mnpb";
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
			GameObject objRootBone3 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			Transform trfRootBone3 = ((!objRootBone3) ? null : objRootBone3.transform);
			aaWeightsBody.AssignedWeights(base.objBase, deleteBodyBoneName, trfRootBone3);
			string[] moz = new string[2] { "cm_O_dan00", "cm_O_dan_f" };
			MozInit(moz, base.objBase);
		}
		if (asyncFlags)
		{
			yield return null;
		}
		string assetBundleName6 = "chara/cm_base.unity3d";
		string assetName6 = "cm_body_mnpb_gomu";
		if (asyncFlags)
		{
			yield return StartCoroutine(Load_Coroutine(assetBundleName6, assetName6, (GameObject x) =>
			{
				base.objGomu = x;
			}, true));
		}
		else
		{
			base.objGomu = CommonLib.LoadAsset<GameObject>(assetBundleName6, assetName6, true, string.Empty);
		}
		Singleton<Character>.Instance.AddLoadAssetBundle(assetBundleName6);
		if ((bool)base.objGomu)
		{
			base.objGomu.transform.SetParent(base.objTop.transform, false);
			base.chaInfo.CreateReferenceInfo(40uL, base.objGomu);
			GameObject objRootBone4 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.A_ROOTBONE);
			Transform trfRootBone4 = ((!objRootBone4) ? null : objRootBone4.transform);
			aaWeightsBody.AssignedWeights(base.objGomu, deleteBodyBoneName, trfRootBone4);
			string[] moz2 = new string[2] { "cm_O_dan00_gomu", "cm_O_dan_f" };
			MozInit(moz2, base.objGomu);
		}
		if (asyncFlags)
		{
			yield return null;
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
		Resources.UnloadUnusedAssets();
		GC.Collect();
		base.LoadEnd = true;
		if (null != base.objHeadBone)
		{
			base.objHeadBone.transform.localScale = Vector3.zero;
		}
	}

	public void Reload(bool noChangeClothes = false, bool noChangeHead = false, bool noChangeHair = false)
	{
		if (!noChangeHead)
		{
			ChangeHead(true);
		}
		if (!noChangeClothes)
		{
			ChangeClothes(true);
			ChangeAccessory(true);
		}
		maleCustom.UpdateShapeBodyValueFromCustomInfo();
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
		if (_headId == -1 || (!forceChange && null != base.objHead && _headId == base.customInfo.headId))
		{
			yield break;
		}
		if ((bool)base.objHead)
		{
			base.objHead.transform.SetParent(null);
			base.objHead.name = "delete";
			UnityEngine.Object.Destroy(base.objHead);
			base.objHead = null;
			base.infoHead = null;
			base.chaInfo.ReleaseRefObject(3uL);
			base.chaInfo.ReleaseTagObject(3uL);
			base.chaInfo.ReleaseTagObject(30uL);
		}
		if (asyncFlags)
		{
			IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
			{
				base.objHead = o;
			}, typeof(CharaListInfo.TypeMaleFbx), 0, _headId, "cm_head", false, 0, null, 0);
			yield return StartCoroutine(cor);
		}
		else
		{
			base.objHead = LoadCharaFbxData(typeof(CharaListInfo.TypeMaleFbx), 0, _headId, "cm_head", false, 0, null, 0);
		}
		if ((bool)base.objHead)
		{
			CommonLib.CopySameNameTransform(base.objHeadBone.transform, base.objHead.transform);
			base.objHead.transform.SetParent(base.objHeadBone.transform, false);
			aaWeightsHead.AssignedWeights(base.objHead, deleteHeadBoneName);
			ListTypeFbxComponent ltfComponent = base.objHead.GetComponent<ListTypeFbxComponent>();
			ListTypeFbx listTypeFbx = (base.infoHead = ltfComponent.ltfData);
			ListTypeFbx ltf = listTypeFbx;
			base.fbsCtrl_ = base.objHead.GetComponent<FaceBlendShape>();
			if (null != base.fbsCtrl_)
			{
				base.eyesCtrl = base.fbsCtrl_.EyesCtrl;
				base.chaInfo.ChangeEyesPtn(base.statusInfo.eyesPtn);
				base.chaInfo.ChangeMouthPtn(base.statusInfo.mouthPtn);
			}
			base.customInfo.headId = ltf.Id;
			base.chaInfo.CreateReferenceInfo(3uL, base.objHeadBone);
			base.chaInfo.CreateTagInfo(3uL, base.objHeadBone);
			base.chaInfo.CreateTagInfo(30uL, base.objHeadBone);
		}
		if (asyncFlags)
		{
			yield return null;
		}
		Resources.UnloadUnusedAssets();
	}

	public void ChangeHair(bool forceChange = false)
	{
		StartCoroutine(ChangeHairAsync(base.customInfo.hairId[0], forceChange, false));
	}

	public void ChangeHair(int _hairBId = -1, bool forceChange = false)
	{
		StartCoroutine(ChangeHairAsync(_hairBId, forceChange, false));
	}

	public IEnumerator ChangeHairAsync(bool forceChange = false)
	{
		yield return StartCoroutine(ChangeHairAsync(base.customInfo.hairId[0], forceChange));
	}

	public IEnumerator ChangeHairAsync(int _hairBId = -1, bool forceChange = false, bool asyncFlags = true)
	{
		int[] _hairId = new int[1] { _hairBId };
		CharaListInfo.TypeMaleFbx[] fbxType = new CharaListInfo.TypeMaleFbx[1] { CharaListInfo.TypeMaleFbx.cm_f_hair };
		string[] hairName = new string[1] { "cm_hairB" };
		ulong[] hairTag = new ulong[1] { 4uL };
		int[] defId = new int[1];
		for (int i = 0; i < _hairId.Length; i++)
		{
			int id = _hairId[i];
			if (id == -1 || (!forceChange && null != base.objHair[i] && id == base.customInfo.hairId[i]))
			{
				continue;
			}
			if ((bool)base.objHair[i])
			{
				UnityEngine.Object.Destroy(base.objHair[i]);
				base.objHair[i] = null;
				base.infoHair[i] = null;
				base.chaInfo.ReleaseTagObject(hairTag[i]);
			}
			GameObject objHairParent = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.HairParent);
			if (asyncFlags)
			{
				IEnumerator cor = LoadCharaFbxDataAsync((GameObject o) =>
				{
					base.objHair[i] = o;
				}, typeof(CharaListInfo.TypeMaleFbx), (int)fbxType[i], id, hairName[i], false, 0, objHairParent.transform, defId[i]);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objHair[i] = LoadCharaFbxData(typeof(CharaListInfo.TypeMaleFbx), (int)fbxType[i], id, hairName[i], false, 0, objHairParent.transform, defId[i]);
			}
			if ((bool)base.objHair[i])
			{
				ListTypeFbxComponent ltfComponent = base.objHair[i].GetComponent<ListTypeFbxComponent>();
				ListTypeFbx ltf = (base.infoHair[i] = ltfComponent.ltfData);
				base.customInfo.hairId[i] = ltf.Id;
				base.chaInfo.CreateTagInfo(hairTag[i], base.objHair[i]);
			}
		}
		if (asyncFlags)
		{
			yield return null;
		}
		Resources.UnloadUnusedAssets();
	}

	public void ChangeClothes(bool forceChange = false)
	{
		StartCoroutine(ChangeClothesAsync(base.clothesInfo.clothesId[0], base.clothesInfo.clothesId[1], forceChange, false));
	}

	public void ChangeClothes(int _clothesId = -1, int _shoesId = -1, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesAsync(_clothesId, _shoesId, forceChange, false));
	}

	public IEnumerator ChangeClothesAsync(bool forceChange = false)
	{
		yield return StartCoroutine(ChangeClothesAsync(base.clothesInfo.clothesId[0], base.clothesInfo.clothesId[1], forceChange));
	}

	public IEnumerator ChangeClothesAsync(int _clothesId = -1, int _shoesId = -1, bool forceChange = false, bool asyncFlags = true)
	{
		if (asyncFlags)
		{
			yield return StartCoroutine(ChangeClothesBaseAsync(_clothesId, forceChange));
			yield return StartCoroutine(ChangeClothesShoesAsync(_shoesId, forceChange));
		}
		else
		{
			ChangeClothesBase(_clothesId, forceChange);
			ChangeClothesShoes(_shoesId, forceChange);
		}
	}

	public void ChangeClothesBase(int _clothesId, bool forceChange = false)
	{
		StartCoroutine(ChangeClothesBaseAsync(_clothesId, forceChange, false));
	}

	public IEnumerator ChangeClothesBaseAsync(int _clothesId, bool forceChange = false, bool asyncFlags = true)
	{
		bool load = true;
		bool release = true;
		int kindNo = 0;
		if (_clothesId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _clothesId == maleClothesInfo.clothesId[kindNo])
		{
			load = false;
			release = false;
		}
		if (release && (bool)base.objClothes[kindNo])
		{
			UnityEngine.Object.Destroy(base.objClothes[kindNo]);
			base.objClothes[kindNo] = null;
			base.infoClothes[kindNo] = null;
			base.chaInfo.ReleaseTagObject(9uL);
			maleClothes.RemoveStateKind(0);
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
				}, typeof(CharaListInfo.TypeMaleFbx), 2, _clothesId, "cm_clothes", true, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeMaleFbx), 2, _clothesId, "cm_clothes", true, 1, base.objTop.transform, 0);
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
				base.chaInfo.CreateTagInfo(9uL, base.objBase);
				base.chaInfo.CreateTagInfo(9uL, base.objBody);
				base.chaInfo.CreateTagInfo(9uL, base.objClothes[kindNo]);
				maleClothes.AddStateKind(0, ltf.Etc[0]);
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			maleClothes.ChangeClothesColor(kindNo);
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
		int kindNo = 1;
		if (_shoesId == -1)
		{
			load = false;
			release = false;
		}
		if (!forceChange && null != base.objClothes[kindNo] && _shoesId == maleClothesInfo.clothesId[kindNo])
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
			maleClothes.RemoveStateKind(1);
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
				}, typeof(CharaListInfo.TypeMaleFbx), 3, _shoesId, "cm_shoes", false, 1, base.objTop.transform, 0);
				yield return StartCoroutine(cor);
			}
			else
			{
				base.objClothes[kindNo] = LoadCharaFbxData(typeof(CharaListInfo.TypeMaleFbx), 3, _shoesId, "cm_shoes", false, 1, base.objTop.transform, 0);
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
				maleClothes.AddStateKind(1, ltf.Etc[0]);
			}
		}
		if ((bool)base.objClothes[kindNo])
		{
			maleClothes.ChangeClothesColor(kindNo);
		}
	}

	protected override void ReleaseSub()
	{
		smrSimpleBody = null;
		smrSimpleHand = null;
		smrSimpleTongue = null;
		sonRotTime = 1f;
		sonRotDeltaTime = 0f;
	}

	protected override void UpdateVisible()
	{
		bool flag = false;
		byte b = 1;
		bool flag2 = true;
		if (!Singleton<Character>.Instance.ignoreConfig)
		{
			b = Manager.Config.EtcData.MaleType;
			flag2 = Manager.Config.EtcData.IsSon;
		}
		bool[] flags = new bool[1] { !GlobalVRKanojo.GomuSonFlag_ };
		if (YS_Assist.SetActiveControl(base.objBase, flags))
		{
			flag = true;
		}
		bool[] flags2 = new bool[1] { GlobalVRKanojo.GomuSonFlag_ };
		if (YS_Assist.SetActiveControl(base.objGomu, flags2))
		{
			flag = true;
		}
		bool[] flags3 = new bool[5]
		{
			(maleStatusInfo.tongueState != 0) ? true : false,
			0 != b,
			1 == maleStatusInfo.visibleBodyAlways,
			!maleStatusInfo.visibleSimple,
			false
		};
		GameObject referenceInfo = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TongueB);
		if (YS_Assist.SetActiveControl(referenceInfo, flags3))
		{
			flag = true;
		}
		GameObject referenceInfo2 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TongueB_Gomu);
		if (YS_Assist.SetActiveControl(referenceInfo2, flags3))
		{
			flag = true;
		}
		bool[] flags4 = new bool[4]
		{
			maleStatusInfo.clothesState_[0] != 0 || maleStatusInfo.visibleSimple || maleStatusInfo.visibleSon,
			flag2,
			maleStatusInfo.visibleSonAlways,
			true
		};
		GameObject referenceInfo3 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_Son);
		if (YS_Assist.SetActiveControl(referenceInfo3, flags4))
		{
			flag = true;
		}
		GameObject referenceInfo4 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_Son_Gomu);
		if (YS_Assist.SetActiveControl(referenceInfo4, flags4))
		{
			flag = true;
		}
		bool[] flags5 = new bool[1] { true };
		GameObject referenceInfo5 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_UHair);
		if (YS_Assist.SetActiveControl(referenceInfo5, flags5))
		{
			flag = true;
		}
		bool[] flags6 = new bool[6]
		{
			base.chaInfo.visibleAll,
			maleStatusInfo.clothesState_[0] == 0,
			1 == b,
			1 == maleStatusInfo.visibleBodyAlways,
			!maleStatusInfo.visibleSimple,
			false
		};
		if (YS_Assist.SetActiveControl(base.objClothes[0], flags6))
		{
			flag = true;
		}
		bool[] flags7 = new bool[2]
		{
			base.chaInfo.visibleAll,
			1 == b
		};
		if (YS_Assist.SetActiveControl(base.objBody, flags7))
		{
			flag = true;
		}
		bool[] flags8 = new bool[5]
		{
			base.chaInfo.visibleAll,
			2 == b,
			1 == maleStatusInfo.visibleBodyAlways,
			!maleStatusInfo.visibleSimple,
			false
		};
		GameObject referenceInfo6 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_Hand);
		if (YS_Assist.SetActiveControl(referenceInfo6, flags8))
		{
			flag = true;
		}
		GameObject referenceInfo7 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_Hand_Gomu);
		if (YS_Assist.SetActiveControl(referenceInfo7, flags8))
		{
			flag = true;
		}
		bool[] flags9 = new bool[5]
		{
			base.chaInfo.visibleAll,
			1 == b,
			1 == maleStatusInfo.visibleBodyAlways,
			!maleStatusInfo.visibleSimple,
			true
		};
		if (YS_Assist.SetActiveControl(base.objHead, flags9))
		{
			flag = true;
		}
		bool[] flags10 = new bool[1] { maleStatusInfo.tongueState == 0 };
		GameObject referenceInfo8 = base.chaInfo.GetReferenceInfo(CharReference.RefObjKey.S_TongueF);
		if (YS_Assist.SetActiveControl(referenceInfo8, flags10))
		{
			flag = true;
		}
		if (flag)
		{
			base.chaInfo.updateShape = true;
		}
	}

	protected override void UpdateSub()
	{
	}

	protected override void LateUpdateSub()
	{
	}
}
