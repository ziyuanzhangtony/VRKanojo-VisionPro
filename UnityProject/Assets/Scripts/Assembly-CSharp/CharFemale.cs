using System;
using System.Collections;
using System.Collections.Generic;
using IllusionUtility.GetUtility;
using Manager;
using UnityEngine;
using VRKanojo;
using VRKanojo.tool;

[Serializable]
public class CharFemale : CharInfo
{
	public bool hideMoz;

	public ClothControl BraClothControl_;

	public ClothControl SkirtClothControl_;

	public ClothControl EpuronClothControl_;

	private YieldInstruction fadeInstruction = new WaitForEndOfFrame();

	public CharFemaleBody femaleBody { get; private set; }

	public CharFemaleCustom femaleCustom { get; private set; }

	public CharFemaleClothes femaleClothes { get; private set; }

	public CharFemaleFile femaleFile { get; private set; }

	public CharFileInfoCustomFemale femaleCustomInfo { get; private set; }

	public CharFileInfoClothesFemale femaleClothesInfo { get; private set; }

	public CharFileInfoStatusFemale femaleStatusInfo { get; private set; }

	public float hohoAkaRate
	{
		get
		{
			return femaleStatusInfo.hohoAkaRate;
		}
		set
		{
			ChangeHohoAkaRate(value);
		}
	}

	public float SetHohoAkaRate
	{
		get
		{
			return femaleStatusInfo.hohoAkaRate;
		}
		set
		{
			femaleStatusInfo.hohoAkaRate = value;
		}
	}

	public byte tearsLv
	{
		get
		{
			return femaleStatusInfo.tearsLv;
		}
		set
		{
			femaleStatusInfo.tearsLv = (byte)Mathf.Clamp(value, 0, 3);
		}
	}

	public bool resetupDynamicBoneBust
	{
		get
		{
			return femaleBody.resetupDynamicBoneBust;
		}
		set
		{
			femaleBody.resetupDynamicBoneBust = value;
		}
	}

	public override bool Load(bool changeStatus = false)
	{
		return femaleBody.Load(changeStatus);
	}

	public override void Reload(bool noChangeClothes = false, bool noChangeHead = false, bool noChangeHair = false)
	{
		femaleBody.Reload(noChangeClothes, noChangeHead, noChangeHair);
	}

	public override IEnumerator LoadAsync(bool changeStatus = false)
	{
		yield return StartCoroutine(femaleBody.LoadAsync(changeStatus));
	}

	public void SetNipStand(float value)
	{
		femaleCustom.SetShapeBodyValue(CharDefine.cf_bodyshapename.Length - 1, value);
	}

	private void ChangeHohoAkaRate(float value)
	{
		femaleStatusInfo.hohoAkaRate = value;
		List<GameObject> tagInfo = GetTagInfo(TagObjKey.ObjSkinFace);
		if (tagInfo.Count != 0 && 2 <= tagInfo[0].GetComponent<Renderer>().materials.Length && null != femaleBody.matHohoAka)
		{
			Material matHohoAka = femaleBody.matHohoAka;
			Color color = new Color(matHohoAka.color.r, matHohoAka.color.g, matHohoAka.color.b, value);
			tagInfo[0].GetComponent<Renderer>().materials[0].SetColor("_Color", color);
		}
	}

	public void UpdateHohoAkaRate()
	{
		List<GameObject> tagInfo = GetTagInfo(TagObjKey.ObjSkinFace);
		if (tagInfo.Count != 0 && 2 <= tagInfo[0].GetComponent<Renderer>().materials.Length && null != femaleBody.matHohoAka)
		{
			Material matHohoAka = femaleBody.matHohoAka;
			float a = tagInfo[0].GetComponent<Renderer>().materials[0].color.a;
			float a2 = Mathf.Lerp(a, femaleStatusInfo.hohoAkaRate, Time.deltaTime);
			Color color = new Color(matHohoAka.color.r, matHohoAka.color.g, matHohoAka.color.b, a2);
			tagInfo[0].GetComponent<Renderer>().materials[0].SetColor("_Color", color);
		}
	}

	public DynamicBone_Ver02 getDynamicBone(CharFemaleBody.DynamicBoneKind _eArea)
	{
		return femaleBody.getDynamicBone(_eArea);
	}

	public void Initialize(GameObject _objRoot, int id, int no)
	{
		MemberInitialize();
		base.ListInfo = Singleton<Character>.Instance.charaListInfo;
		base.objRoot = _objRoot;
		base.CharID = id;
		base.LoadNo = no;
		base.Sex = 1;
		hideMoz = false;
		CharFemaleFile charFemaleFile = (femaleFile = new CharFemaleFile());
		base.chaFile = charFemaleFile;
		if (femaleFile != null)
		{
			CharFileInfoCustomFemale charFileInfoCustomFemale = (femaleCustomInfo = femaleFile.femaleCustomInfo);
			base.customInfo = charFileInfoCustomFemale;
			CharFileInfoClothesFemale charFileInfoClothesFemale = (femaleClothesInfo = femaleFile.femaleClothesInfo);
			base.clothesInfo = charFileInfoClothesFemale;
			CharFileInfoStatusFemale charFileInfoStatusFemale = (femaleStatusInfo = femaleFile.femaleStatusInfo);
			base.statusInfo = charFileInfoStatusFemale;
		}
		CharFemaleBody charFemaleBody = (femaleBody = _objRoot.AddComponent<CharFemaleBody>());
		base.chaBody = charFemaleBody;
		if ((bool)base.chaBody)
		{
			femaleBody.Initialize(this);
			CharFemaleCustom charFemaleCustom = (femaleCustom = femaleBody.femaleCustom);
			base.chaCustom = charFemaleCustom;
			CharFemaleClothes charFemaleClothes = (femaleClothes = femaleBody.femaleClothes);
			base.chaClothes = charFemaleClothes;
		}
	}

	public void HideEyeHighlight(bool hide)
	{
		femaleStatusInfo.hideEyesHighlight = hide;
		List<GameObject> tagInfo = GetTagInfo(TagObjKey.ObjEyeHi);
		for (int i = 0; i < tagInfo.Count; i++)
		{
			if (!(null == tagInfo[i]))
			{
				tagInfo[i].GetComponent<Renderer>().enabled = !hide;
			}
		}
	}

	protected override void ChangeMouthPtnSub(int ptn, bool blend)
	{
		switch (ptn)
		{
		case 0:
			ChangeTongueState(0);
			break;
		case 1:
			ChangeTongueState(1);
			break;
		case 2:
			ChangeTongueState(1);
			break;
		}
	}

	public void SetFaceFromScenario(string assetName)
	{
		if (!assetName.Equals(string.Empty))
		{
			FaceInfoData faceInfoData = CommonLib.LoadAsset<FaceInfoData>("face/00.unity3d", assetName, false, string.Empty);
			if (!(null == faceInfoData))
			{
				StartCoroutine(SetLeapFace(faceInfoData));
			}
		}
	}

	private IEnumerator SetLeapFace(FaceInfoData data)
	{
		float limit = 1f;
		float elapsedTime = 0f;
		SkinnedMeshRenderer FaceSkin_ = base.chaBody.objHeadBone.transform.FindLoop("P_face").GetComponent<SkinnedMeshRenderer>();
		Material hohoAkaMate = null;
		Material Namida_tare_Mate = null;
		if (1 < FaceSkin_.materials.Length)
		{
			hohoAkaMate = FaceSkin_.materials[0];
			Namida_tare_Mate = FaceSkin_.materials[1];
		}
		Color HohoAkaColor_ = ((!(null != hohoAkaMate)) ? Color.white : hohoAkaMate.GetColor("_Color"));
		Color Namida_tare_Color_ = ((!(null != Namida_tare_Mate)) ? Color.white : Namida_tare_Mate.GetColor("_Color"));
		MeshRenderer NamidaMesh_ = base.chaBody.objHeadBone.transform.FindLoop("P_namida").GetComponent<MeshRenderer>();
		Material NamidaMate = NamidaMesh_.materials[0];
		Color NamidaColor_ = NamidaMate.GetColor("_Color");
		float before_HohoAkaColor_ = HohoAkaColor_.a;
		float before_Namida_tare_Color_ = Namida_tare_Color_.a;
		float before_NamidaColor_ = NamidaColor_.a;
		while (elapsedTime < limit)
		{
			yield return fadeInstruction;
			elapsedTime += Time.deltaTime;
			float lerpValue = elapsedTime / limit;
			if (before_HohoAkaColor_ != data.HohoAka_ && null != hohoAkaMate)
			{
				HohoAkaColor_.a = Mathf.Lerp(before_HohoAkaColor_, data.HohoAka_, lerpValue);
				hohoAkaMate.SetColor("_Color", HohoAkaColor_);
			}
			if (before_Namida_tare_Color_ != data.Namida_tare_ && null != Namida_tare_Mate)
			{
				Namida_tare_Color_.a = Mathf.Lerp(before_Namida_tare_Color_, data.Namida_tare_, lerpValue);
				Namida_tare_Mate.SetColor("_Color", Namida_tare_Color_);
			}
			if (before_NamidaColor_ != data.Namida_)
			{
				NamidaColor_.a = Mathf.Lerp(before_NamidaColor_, data.Namida_, lerpValue);
				NamidaMate.SetColor("_Color", NamidaColor_);
			}
		}
		data = null;
	}

	public void SetSiruFlags(CharDefine.SiruParts parts, byte lv)
	{
		femaleBody.siruNewLv[(int)parts] = lv;
	}

	public byte GetSiruFlags(CharDefine.SiruParts parts)
	{
		return femaleStatusInfo.siruLv[(int)parts];
	}

	public bool InitDynamicBone()
	{
		foreach (KeyValuePair<CharFemaleBody.DynamicBoneKind, DynamicBone_Ver02> item in femaleBody.dictDynamicBone)
		{
			if (null != item.Value)
			{
				item.Value.ResetParticlesPosition();
			}
		}
		return true;
	}

	public bool ReSetupDynamicBone()
	{
		DynamicBone_Ver02 value = null;
		if (femaleBody.dictDynamicBone.TryGetValue(CharFemaleBody.DynamicBoneKind.BreastL, out value))
		{
			value.ResetPosition();
		}
		if (femaleBody.dictDynamicBone.TryGetValue(CharFemaleBody.DynamicBoneKind.BreastR, out value))
		{
			value.ResetPosition();
		}
		return true;
	}

	public bool playYure(int _nArea, bool _bPlay)
	{
		DynamicBone_Ver02 value = null;
		if (_nArea == 0)
		{
			if (femaleBody.dictDynamicBone.TryGetValue(CharFemaleBody.DynamicBoneKind.BreastL, out value))
			{
				value.enabled = _bPlay;
			}
			if (femaleBody.dictDynamicBone.TryGetValue(CharFemaleBody.DynamicBoneKind.BreastR, out value))
			{
				value.enabled = _bPlay;
			}
		}
		else
		{
			if (femaleBody.dictDynamicBone.TryGetValue(CharFemaleBody.DynamicBoneKind.HipL, out value))
			{
				value.enabled = _bPlay;
			}
			if (femaleBody.dictDynamicBone.TryGetValue(CharFemaleBody.DynamicBoneKind.HipR, out value))
			{
				value.enabled = _bPlay;
			}
		}
		return true;
	}

	public bool playYure(CharFemaleBody.DynamicBoneKind _eArea, bool _bPlay)
	{
		DynamicBone_Ver02 value = null;
		if (femaleBody.dictDynamicBone.TryGetValue(_eArea, out value))
		{
			value.enabled = _bPlay;
		}
		return true;
	}

	public bool getDynamicBoneStatus(CharFemaleBody.DynamicBoneKind _eArea)
	{
		DynamicBone_Ver02 value = null;
		if (femaleBody.dictDynamicBone.TryGetValue(_eArea, out value))
		{
			return value.enabled;
		}
		return false;
	}

	public void LoadScale(string _assetbundle, string _file)
	{
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<ExcelData>(_assetbundle, _file, string.Empty);
		if (assetBundleLoadAssetOperation == null)
		{
			Debug.Log("LoadScale:" + _assetbundle + " :" + _file);
			return;
		}
		ExcelData asset = assetBundleLoadAssetOperation.GetAsset<ExcelData>();
		if (null == asset)
		{
			Debug.LogError("ありえない");
			return;
		}
		Transform[] componentsInChildren = base.animBody.GetComponentsInChildren<Transform>();
		int count = asset.list.Count;
		for (int i = 0; i < count; i++)
		{
			ExcelData.Param param = asset.list[i];
			if (param.list.Count == 0)
			{
				continue;
			}
			string text = param.list[0];
			if (text.Length == 0)
			{
				continue;
			}
			for (int j = 1; j < componentsInChildren.Length; j++)
			{
				Transform transform = componentsInChildren[j];
				if (transform.name.Equals(param.list[0]))
				{
					transform.localScale = new Vector3(float.Parse(param.list[1]), float.Parse(param.list[2]), float.Parse(param.list[3]));
					break;
				}
			}
		}
	}

	public void SetHeadLookController(bool typeFlag = false, bool override_ = false)
	{
		HeadLookController component = base.animBody.GetComponent<HeadLookController>();
		if ((bool)component)
		{
			GameObject gameObject = base.animBody.transform.FindLoop("cf_J_Spine01");
			GameObject gameObject2 = base.animBody.transform.FindLoop("cf_J_Spine03");
			GameObject gameObject3 = base.animBody.transform.FindLoop("cf_J_Neck");
			GameObject gameObject4 = base.animBody.transform.FindLoop("cf_J_Head");
			if (typeFlag)
			{
				Transform firstTransform = component.segments[1].firstTransform;
				Transform lastTransform = component.segments[1].lastTransform;
				float thresholdAngleDifference = component.segments[1].thresholdAngleDifference;
				float bendingMultiplier = component.segments[1].bendingMultiplier;
				float maxAngleDifference = component.segments[1].maxAngleDifference;
				float maxBendingAngle = component.segments[1].maxBendingAngle;
				float responsiveness = component.segments[1].responsiveness;
				component.segments = new BendingSegment[1];
				component.segments[0] = new BendingSegment();
				component.segments[0].firstTransform = firstTransform;
				component.segments[0].lastTransform = lastTransform;
				component.segments[0].thresholdAngleDifference = thresholdAngleDifference;
				component.segments[0].bendingMultiplier = bendingMultiplier;
				component.segments[0].maxAngleDifference = maxAngleDifference;
				component.segments[0].maxBendingAngle = maxBendingAngle;
				component.segments[0].responsiveness = responsiveness;
				component.overrideAnimation = override_;
				component.SetUpSegments();
			}
			else
			{
				component.segments = new BendingSegment[2];
				component.segments[0] = new BendingSegment();
				component.segments[0].firstTransform = gameObject.transform;
				component.segments[0].lastTransform = gameObject2.transform;
				component.segments[0].thresholdAngleDifference = 30f;
				component.segments[0].thresholdAngleDifferenceV = 60f;
				component.segments[0].bendingMultiplier = 0.6f;
				component.segments[0].maxAngleDifference = 90f;
				component.segments[0].maxBendingAngle = 40f;
				component.segments[0].responsiveness = 2.5f;
				component.segments[1] = new BendingSegment();
				component.segments[1].firstTransform = gameObject3.transform;
				component.segments[1].lastTransform = gameObject4.transform;
				component.segments[1].thresholdAngleDifference = 30f;
				component.segments[1].thresholdAngleDifferenceV = 60f;
				component.segments[1].bendingMultiplier = 0.6f;
				component.segments[1].maxAngleDifference = 90f;
				component.segments[1].maxBendingAngle = 40f;
				component.segments[1].responsiveness = 2.5f;
				component.overrideAnimation = override_;
				component.SetUpSegments();
			}
		}
	}

	public void SetClothSimulator(bool clothEnable_ = false)
	{
		SetSkirtClothSimulator(clothEnable_);
		SetBraClothSimulator(clothEnable_);
		SetEpuronClothSimulator(clothEnable_);
	}

	public void SetSkirtClothSimulator(bool clothEnable_ = false)
	{
		bool flag = false;
		if (!(null != base.chaBody.objClothes[1]))
		{
			return;
		}
		ClothCapsule component = base.objCollider.gameObject.GetComponent<ClothCapsule>();
		if (!(null != component))
		{
			return;
		}
		if (null != base.chaBody.objClothes[1])
		{
			SkirtClothControl_ = base.chaBody.objClothes[1].GetComponent<ClothControl>();
			flag = true;
		}
		if (null == SkirtClothControl_ && null != base.chaBody.objClothes[0])
		{
			SkirtClothControl_ = base.chaBody.objClothes[0].GetComponent<ClothControl>();
			flag = false;
		}
		if (!(null != SkirtClothControl_))
		{
			return;
		}
		int num = 0;
		if ((bool)Singleton<Scene>.Instance)
		{
			num = Singleton<Scene>.Instance.VRKanojoCommandControl_.clothColliders_.Length;
		}
		int num2 = 0;
		ClothCapsule clothCapsule = null;
		if (null != Singleton<Map>.Instance && null != Singleton<Map>.Instance.objMap)
		{
			clothCapsule = Singleton<Map>.Instance.objMap.GetComponent<ClothCapsule>();
			if (null != clothCapsule)
			{
				num2 = clothCapsule.ClothCapsules_.Length;
			}
		}
		SkirtClothControl_.Cloth_.enabled = false;
		int num3 = 0;
		int num4 = ((!flag) ? component.ClothCapsules_.Length : 3);
		CapsuleCollider[] array = new CapsuleCollider[num4 + num2 + num];
		for (int i = 0; i < num4; i++)
		{
			CapsuleCollider[] components = component.ClothCapsules_[i].GetComponents<CapsuleCollider>();
			for (int j = 0; j < components.Length; j++)
			{
				array[num3] = components[j];
				num3++;
			}
		}
		if (0 < num)
		{
			for (int k = 0; k < num; k++)
			{
				array[num3] = Singleton<Scene>.Instance.VRKanojoCommandControl_.clothColliders_[k].GetComponent<CapsuleCollider>();
				num3++;
			}
		}
		int num5 = 0;
		if (null != clothCapsule)
		{
			for (int l = 0; l < num2; l++)
			{
				array[num3] = clothCapsule.ClothCapsules_[l].GetComponent<CapsuleCollider>();
				num3++;
			}
			num5 = clothCapsule.ClothSphereColliderL.Length;
		}
		SkirtClothControl_.Cloth_.capsuleColliders = new CapsuleCollider[array.Length];
		SkirtClothControl_.Cloth_.capsuleColliders = array;
		int num6 = component.ClothSphereColliderL.Length;
		num6 /= 2;
		int num7 = component.ClothSphereColliderR.Length;
		num7 /= 2;
		int num8 = num6 + num7;
		ClothSphereColliderPair[] array2 = new ClothSphereColliderPair[num8 + num5];
		for (int m = 0; m < num6; m++)
		{
			SphereCollider component2 = component.ClothSphereColliderL[m * 2].GetComponent<SphereCollider>();
			SphereCollider component3 = component.ClothSphereColliderL[m * 2 + 1].GetComponent<SphereCollider>();
			array2[m] = new ClothSphereColliderPair(component2, component3);
		}
		for (int n = 0; n < num7; n++)
		{
			SphereCollider component4 = component.ClothSphereColliderR[n * 2].GetComponent<SphereCollider>();
			SphereCollider component5 = component.ClothSphereColliderR[n * 2 + 1].GetComponent<SphereCollider>();
			array2[num6 + n] = new ClothSphereColliderPair(component4, component5);
		}
		for (int num9 = 0; num9 < num5; num9++)
		{
			array2[num8 + num9] = new ClothSphereColliderPair(clothCapsule.ClothSphereColliderL[num9].GetComponent<SphereCollider>(), clothCapsule.ClothSphereColliderR[num9].GetComponent<SphereCollider>());
		}
		SkirtClothControl_.Cloth_.sphereColliders = array2;
		SkirtClothControl_.Cloth_.externalAcceleration = new Vector3(0f, 0f, 0f);
		SkirtClothControl_.Cloth_.randomAcceleration = new Vector3(0f, 0f, 0f);
		SkirtClothControl_.Cloth_.enabled = clothEnable_;
	}

	public void SetBraClothSimulator(bool clothEnable_ = false)
	{
		if (!(null != base.chaBody.objClothes[2]))
		{
			return;
		}
		ClothCapsule component = base.objCollider.gameObject.GetComponent<ClothCapsule>();
		if (!(null != component))
		{
			return;
		}
		if (null != base.chaBody.objClothes[2])
		{
			BraClothControl_ = base.chaBody.objClothes[2].GetComponent<ClothControl>();
		}
		if (!(null != BraClothControl_))
		{
			return;
		}
		int num = 0;
		if ((bool)Singleton<Scene>.Instance)
		{
			num = Singleton<Scene>.Instance.VRKanojoCommandControl_.clothColliders_.Length;
		}
		BraClothControl_.Cloth_.enabled = false;
		int num2 = 0;
		CapsuleCollider[] array = new CapsuleCollider[component.TopClothCapsules_.Length + num];
		for (int i = 0; i < component.TopClothCapsules_.Length; i++)
		{
			CapsuleCollider[] components = component.TopClothCapsules_[i].GetComponents<CapsuleCollider>();
			for (int j = 0; j < components.Length; j++)
			{
				array[num2] = components[j];
				num2++;
			}
		}
		if (0 < num)
		{
			for (int k = 0; k < num; k++)
			{
				array[num2] = Singleton<Scene>.Instance.VRKanojoCommandControl_.clothColliders_[k].GetComponent<CapsuleCollider>();
				num2++;
			}
		}
		BraClothControl_.Cloth_.capsuleColliders = new CapsuleCollider[array.Length];
		BraClothControl_.Cloth_.capsuleColliders = array;
		BraClothControl_.Cloth_.externalAcceleration = new Vector3(0f, 0f, 0f);
		BraClothControl_.Cloth_.randomAcceleration = new Vector3(0f, 0f, 0f);
		BraClothControl_.Cloth_.enabled = clothEnable_;
	}

	public void SetEpuronClothSimulator(bool clothEnable_ = false)
	{
		bool flag = false;
		if (!(null != base.chaBody.objClothes[0]))
		{
			return;
		}
		ClothCapsule component = base.objCollider.gameObject.GetComponent<ClothCapsule>();
		if (!(null != component))
		{
			return;
		}
		if (null == EpuronClothControl_ && null != base.chaBody.objClothes[0])
		{
			EpuronClothControl_ = base.chaBody.objClothes[0].GetComponent<ClothControl>();
			flag = false;
		}
		if (!(null != EpuronClothControl_))
		{
			return;
		}
		int num = 0;
		if ((bool)Singleton<Scene>.Instance)
		{
			num = Singleton<Scene>.Instance.VRKanojoCommandControl_.clothColliders_.Length;
		}
		int num2 = 0;
		ClothCapsule clothCapsule = null;
		if (null != Singleton<Map>.Instance && null != Singleton<Map>.Instance.objMap)
		{
			clothCapsule = Singleton<Map>.Instance.objMap.GetComponent<ClothCapsule>();
			if (null != clothCapsule)
			{
				num2 = clothCapsule.ClothCapsules_.Length;
			}
		}
		SkirtClothControl_.Cloth_.enabled = false;
		int num3 = 0;
		int num4 = ((!flag) ? component.ClothCapsules_.Length : 3);
		int num5 = component.EpuronClothCapsules_.Length;
		CapsuleCollider[] array = new CapsuleCollider[num4 + num2 + num + num5];
		for (int i = 0; i < num4; i++)
		{
			CapsuleCollider[] components = component.ClothCapsules_[i].GetComponents<CapsuleCollider>();
			for (int j = 0; j < components.Length; j++)
			{
				array[num3] = components[j];
				num3++;
			}
		}
		if (0 < num)
		{
			for (int k = 0; k < num; k++)
			{
				array[num3] = Singleton<Scene>.Instance.VRKanojoCommandControl_.clothColliders_[k].GetComponent<CapsuleCollider>();
				num3++;
			}
		}
		int num6 = 0;
		if (null != clothCapsule)
		{
			for (int l = 0; l < num2; l++)
			{
				array[num3] = clothCapsule.ClothCapsules_[l].GetComponent<CapsuleCollider>();
				num3++;
			}
			num6 = clothCapsule.ClothSphereColliderL.Length;
		}
		for (int m = 0; m < num5; m++)
		{
			array[num3] = component.EpuronClothCapsules_[m].GetComponent<CapsuleCollider>();
			num3++;
		}
		EpuronClothControl_.Cloth_.capsuleColliders = new CapsuleCollider[array.Length];
		EpuronClothControl_.Cloth_.capsuleColliders = array;
		int num7 = component.ClothSphereColliderL.Length;
		num7 /= 2;
		int num8 = component.ClothSphereColliderR.Length;
		num8 /= 2;
		int num9 = num7 + num8;
		ClothSphereColliderPair[] array2 = new ClothSphereColliderPair[num9 + num6];
		for (int n = 0; n < num7; n++)
		{
			SphereCollider component2 = component.ClothSphereColliderL[n * 2].GetComponent<SphereCollider>();
			SphereCollider component3 = component.ClothSphereColliderL[n * 2 + 1].GetComponent<SphereCollider>();
			array2[n] = new ClothSphereColliderPair(component2, component3);
		}
		for (int num10 = 0; num10 < num8; num10++)
		{
			SphereCollider component4 = component.ClothSphereColliderR[num10 * 2].GetComponent<SphereCollider>();
			SphereCollider component5 = component.ClothSphereColliderR[num10 * 2 + 1].GetComponent<SphereCollider>();
			array2[num7 + num10] = new ClothSphereColliderPair(component4, component5);
		}
		for (int num11 = 0; num11 < num6; num11++)
		{
			array2[num9 + num11] = new ClothSphereColliderPair(clothCapsule.ClothSphereColliderL[num11].GetComponent<SphereCollider>(), clothCapsule.ClothSphereColliderR[num11].GetComponent<SphereCollider>());
		}
		EpuronClothControl_.Cloth_.sphereColliders = array2;
		EpuronClothControl_.Cloth_.externalAcceleration = new Vector3(0f, 0f, 0f);
		EpuronClothControl_.Cloth_.randomAcceleration = new Vector3(0f, 0f, 0f);
		EpuronClothControl_.Cloth_.enabled = clothEnable_;
	}

	public void SetClothReset()
	{
		if (null != SkirtClothControl_)
		{
			StartCoroutine(ClothReset(SkirtClothControl_));
		}
	}

	private IEnumerator ClothReset(ClothControl ClothControl_)
	{
		ClothControl_.Cloth_.enabled = false;
		yield return new WaitForSeconds(0.1f);
		ClothControl_.Cloth_.enabled = true;
	}

	public void SetClothEnable(bool clothEnable_)
	{
		if (null != SkirtClothControl_)
		{
			SkirtClothControl_.Cloth_.enabled = clothEnable_;
		}
	}

	public void SetClothExternal(Vector3 ext_)
	{
		if (null != SkirtClothControl_)
		{
			SkirtClothControl_.Cloth_.externalAcceleration = ext_;
		}
	}

	public void SetClothRandom(Vector3 ext_)
	{
		if (null != SkirtClothControl_)
		{
			SkirtClothControl_.Cloth_.randomAcceleration = ext_;
		}
	}
}
