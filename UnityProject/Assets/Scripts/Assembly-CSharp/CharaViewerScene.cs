using System.Collections;
using IllusionUtility.GetUtility;
using Manager;
using RootMotion.FinalIK;
using UnityEngine;
using VRKanojo.tool;

public class CharaViewerScene : VK_SceneBase
{
	public enum ClothStage
	{
		ALL = 0,
		Hannuge = 1,
		Zenra = 2
	}

	[Header("---Init Position--------------")]
	[SerializeField]
	private Transform cameraInitPos;

	[SerializeField]
	private Transform femaleInitPos;

	[SerializeField]
	private ClothStage ClothStage_;

	[SerializeField]
	private RuntimeAnimatorController edit_f_motion_;

	[SerializeField]
	private CameraTarget CameraTarget_;

	private CharFemale chaFemale;

	[SerializeField]
	private string FaceAssetPath__ = string.Empty;

	[SerializeField]
	private string FaceController_ = string.Empty;

	[SerializeField]
	private string FaceFile_ = "h_k_05_001_00";

	private int nowMotionNo;

	private string[] edit_f_motionName = new string[23]
	{
		"tachi_pose_00", "tachi_pose_01", "tachi_pose_02", "tachi_pose_03", "tachi_pose_04", "tachi_pose_05", "tachi_pose_06", "tachi_pose_07", "tachi_pose_08", "tachi_pose_09",
		"tachi_pose_10", "tachi_pose_11", "tachi_pose_12", "tachi_pose_13", "tachi_pose_14", "tachi_pose_15", "tachi_pose_16", "tachi_pose_17", "tachi_pose_18", "suwari_pose_00",
		"suwari_pose_01", "suwari_pose_02", "ne_pose_00"
	};

	private YieldInstruction fadeInstruction = new WaitForEndOfFrame();

	private void Awake()
	{
		if ((bool)Singleton<Scene>.Instance && null != CameraTarget_)
		{
			CameraTarget_.cam = Singleton<Scene>.Instance.MainCamera_;
			IllusionCamera illusionCamera = Singleton<Scene>.Instance.CameraRig_.AddComponent<IllusionCamera>();
			illusionCamera.Target = CameraTarget_;
		}
	}

	private new void Start()
	{
		base.Start();
		chaFemale = Singleton<Character>.Instance.GetFemale(0);
		if (chaFemale == null)
		{
			chaFemale = Singleton<Character>.Instance.CreateFemale(Singleton<Scene>.Instance.commonSpace, 0);
			chaFemale.Load();
		}
		if (null != chaFemale)
		{
			chaFemale.transform.localPosition = femaleInitPos.localPosition;
			chaFemale.transform.localRotation = femaleInitPos.localRotation;
			chaFemale.SetPosition(Vector3.zero);
			chaFemale.SetRotation(new Vector3(0f, 180f, 0f));
			chaFemale.animBody.applyRootMotion = false;
			chaFemale.animBody.transform.localPosition = Vector3.zero;
			if (null != edit_f_motion_)
			{
				chaFemale.animBody.runtimeAnimatorController = edit_f_motion_;
				chaFemale.animBody.Play(edit_f_motionName[nowMotionNo], 0);
			}
			chaFemale.chaBody.LoadFaceAnimation(FaceAssetPath__, FaceController_);
			if (null != chaFemale.chaBody.DrawTargetObject_ && !chaFemale.chaBody.DrawTargetObject_.enabled)
			{
				chaFemale.chaBody.DrawTargetObject_.enabled = true;
			}
			if ((bool)chaFemale.femaleBody && chaFemale.femaleBody.dictDynamicBone != null)
			{
				chaFemale.InitDynamicBone();
			}
			chaFemale.animBody.GetComponent<HeadLookController>().Target_ = Singleton<Scene>.Instance.MainCamera_.transform;
			chaFemale.animBody.GetComponent<FullBodyBipedIK>().enabled = false;
			chaFemale.ChangeLookNeckPtn(3);
			ChangeClothType();
			chaFemale.chaBody.animFace.Play(FaceFile_);
		}
		Singleton<Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
		Singleton<Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation);
		FadeIn(true);
	}

	private void ChangeClothType()
	{
		switch (ClothStage_)
		{
		case ClothStage.ALL:
			chaFemale.femaleClothes.SetClothesStateAll(0);
			chaFemale.femaleClothes.SetAccessoryStateAll(false);
			chaFemale.SetClothSimulator(true);
			break;
		case ClothStage.Hannuge:
			chaFemale.femaleClothes.SetClothesStateAll(1);
			chaFemale.femaleClothes.SetAccessoryStateAll(false);
			break;
		case ClothStage.Zenra:
			chaFemale.femaleClothes.SetClothesStateAll(2);
			chaFemale.femaleClothes.SetAccessoryStateAll(false);
			break;
		}
	}

	private void Update()
	{
		if (!(null != chaFemale))
		{
			return;
		}
		if (Input.GetKey(KeyCode.F))
		{
			LoadFaceSetting("FaceKiss00");
		}
		if (Input.GetKey(KeyCode.P))
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				nowMotionNo++;
				if (edit_f_motionName.Length <= nowMotionNo)
				{
					nowMotionNo = 0;
				}
				chaFemale.animBody.Play(edit_f_motionName[nowMotionNo], 0);
				chaFemale.SetClothReset();
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				nowMotionNo--;
				if (nowMotionNo < 0)
				{
					nowMotionNo = edit_f_motionName.Length - 1;
				}
				chaFemale.animBody.Play(edit_f_motionName[nowMotionNo], 0);
				chaFemale.SetClothReset();
			}
		}
		if (Input.GetKey(KeyCode.C))
		{
			if (Input.GetKeyDown(KeyCode.Keypad1))
			{
				ChangeClothesParts(0, 4);
			}
			if (Input.GetKeyDown(KeyCode.Keypad2))
			{
				ChangeClothesParts(0, 69);
			}
			if (Input.GetKeyDown(KeyCode.Keypad4))
			{
				ChangeClothesParts(9, 0);
			}
			if (Input.GetKeyDown(KeyCode.Keypad5))
			{
				ChangeClothesParts(9, 1);
			}
			if (Input.GetKeyDown(KeyCode.Keypad6))
			{
				ChangeClothesParts(9, 5);
			}
			if (Input.GetKeyDown(KeyCode.Keypad7))
			{
				ChangeClothesParts(9, 100);
			}
			if (Input.GetKeyDown(KeyCode.Keypad8))
			{
				ChangeClothesParts(9, 101);
			}
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			chaFemale.SetVoice(Singleton<Voice>.Instance.OnecePlayChara(voiceTrans: chaFemale.chaBody.objHeadBone.transform, no: 0, assetBundleName: "sound/data/pcm/h/00.unity3d", assetName: FaceFile_));
			chaFemale.animFace.SetLayerWeight(3, 1f);
			chaFemale.chaBody.animFace.CrossFadeInFixedTime(FaceFile_, 0.5f, 3);
		}
	}

	public void ChangeClothesParts(int typeId, int cno)
	{
		CharFemale female = Singleton<Character>.Instance.GetFemale(0);
		female.femaleBody.DestoryShadowProjectorOBJ();
		switch (typeId)
		{
		case 0:
			female.femaleBody.ChangeClothesTop(cno);
			break;
		case 1:
			female.femaleBody.ChangeClothesBot(cno);
			break;
		case 2:
			female.femaleBody.ChangeClothesBra(cno);
			break;
		case 3:
			female.femaleBody.ChangeClothesShorts(cno);
			break;
		case 7:
			female.femaleBody.ChangeClothesGloves(cno);
			break;
		case 8:
			female.femaleBody.ChangeClothesPanst(cno);
			break;
		case 9:
			female.femaleBody.ChangeClothesSocks(cno);
			break;
		case 10:
			female.femaleBody.ChangeClothesShoes(cno);
			break;
		case 5:
			female.femaleBody.ChangeClothesSwimTop(cno);
			break;
		case 6:
			female.femaleBody.ChangeClothesSwimBot(cno);
			break;
		}
		StartCoroutine(female.femaleBody.SetShadowProjector(false));
		chaFemale.SetClothReset();
	}

	private void LoadFaceSetting(string assetName)
	{
		FaceInfoData faceInfoData = CommonLib.LoadAsset<FaceInfoData>("face/00.unity3d", assetName, false, string.Empty);
		if (!(null == faceInfoData))
		{
			StartCoroutine(SetLeapFace(faceInfoData));
		}
	}

	private IEnumerator SetLeapFace(FaceInfoData data)
	{
		float limit = 1f;
		float elapsedTime = 0f;
		int max = data.SkinMeshData_.Length;
		SkinnedMeshRenderer FaceSkin_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("P_face").GetComponent<SkinnedMeshRenderer>();
		Material hohoAkaMate = FaceSkin_.materials[0];
		Color HohoAkaColor_ = hohoAkaMate.GetColor("_Color");
		Material Namida_tare_Mate = FaceSkin_.materials[1];
		Color Namida_tare_Color_ = Namida_tare_Mate.GetColor("_Color");
		MeshRenderer NamidaMesh_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("P_namida").GetComponent<MeshRenderer>();
		Material NamidaMate = NamidaMesh_.materials[0];
		Color NamidaColor_ = NamidaMate.GetColor("_Color");
		SkinnedMeshRenderer HaSkin_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("P_ha").GetComponent<SkinnedMeshRenderer>();
		SkinnedMeshRenderer BeroSkin_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("P_bero").GetComponent<SkinnedMeshRenderer>();
		SkinnedMeshRenderer MatsugeSkin_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("P_matuge").GetComponent<SkinnedMeshRenderer>();
		SkinnedMeshRenderer MayugeSkin_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("p_mayuge").GetComponent<SkinnedMeshRenderer>();
		Transform DontMove_ = chaFemale.chaBody.objHeadBone.transform.FindLoop("DontMove").GetComponent<Transform>();
		Transform mayuge_core = chaFemale.chaBody.objHeadBone.transform.FindLoop("J_mayuge_core").GetComponent<Transform>();
		Transform mayuge_L_core = chaFemale.chaBody.objHeadBone.transform.FindLoop("J_mayu_L_core").GetComponent<Transform>();
		Transform mayuge_R_core = chaFemale.chaBody.objHeadBone.transform.FindLoop("J_mayu_R_core").GetComponent<Transform>();
		Transform mayuge_L_mabataki = chaFemale.chaBody.objHeadBone.transform.FindLoop("J_mayu_L_mabataki").GetComponent<Transform>();
		Transform mayuge_R_mabataki = chaFemale.chaBody.objHeadBone.transform.FindLoop("J_mayu_R_mabataki").GetComponent<Transform>();
		Transform eye_Hi_L_light = chaFemale.chaBody.objHeadBone.transform.FindLoop("N_eye_hi_L").GetComponent<Transform>();
		Transform eye_Hi_R_light = chaFemale.chaBody.objHeadBone.transform.FindLoop("N_eye_hi_R").GetComponent<Transform>();
		float[] before_FaceSW = new float[max];
		for (int i = 0; i < max; i++)
		{
			before_FaceSW[i] = FaceSkin_.GetBlendShapeWeight(i);
		}
		float[] before_HaSW = new float[data.HaMeshData_.Length];
		for (int j = 0; j < data.HaMeshData_.Length; j++)
		{
			before_HaSW[j] = HaSkin_.GetBlendShapeWeight(j);
		}
		float[] before_BeroSW = new float[data.BeroMeshData_.Length];
		for (int k = 0; k < data.BeroMeshData_.Length; k++)
		{
			before_BeroSW[k] = BeroSkin_.GetBlendShapeWeight(k);
		}
		float[] before_MayugeSW = new float[data.MayugeMeshData_.Length];
		for (int l = 0; l < data.MayugeMeshData_.Length; l++)
		{
			before_MayugeSW[l] = MayugeSkin_.GetBlendShapeWeight(l);
		}
		float[] before_MatsugeSW = new float[data.MatsugeMeshData_.Length];
		for (int m = 0; m < data.MatsugeMeshData_.Length; m++)
		{
			before_MatsugeSW[m] = MatsugeSkin_.GetBlendShapeWeight(m);
		}
		float before_HohoAkaColor_ = HohoAkaColor_.a;
		float before_Namida_tare_Color_ = Namida_tare_Color_.a;
		float before_NamidaColor_ = NamidaColor_.a;
		float before_leftHilighValue = eye_Hi_L_light.localPosition.y;
		float leftHilighValue = Mathf.Lerp(-0.0017f, -0.0075f, (float)data.leftHilighValue * 0.01f);
		float before_rightHilighValue = eye_Hi_R_light.localPosition.y;
		float rightHilighValue = Mathf.Lerp(-0.0017f, -0.0075f, (float)data.rightHilighValue * 0.01f);
		float before_mabataki_L_Y = mayuge_L_mabataki.localPosition.y;
		float mabataki_L_Y = Mathf.Lerp(0f, -0.008f, data.mabataki_L_Y * 0.01f);
		float before_mabataki_R_Y = mayuge_R_mabataki.localPosition.y;
		float mabataki_R_Y = Mathf.Lerp(0f, -0.008f, data.mabataki_R_Y * 0.01f);
		float before_mayuge_L_core_Y = mayuge_L_core.localPosition.y;
		float mayuge_L_core_Y = Mathf.Lerp(0.0077f, 0.0017f, data.mayuge_L_core_Y * 0.01f);
		float before_mayuge_R_core_Y = mayuge_R_core.localPosition.y;
		float mayuge_R_core_Y = Mathf.Lerp(0.0077f, 0.0017f, data.mayuge_R_core_Y * 0.01f);
		float before_agoX = DontMove_.localEulerAngles.x;
		float agoX = Mathf.Lerp(0f, 6f, data.agoX * 0.01f);
		float before_mayuge_core_Y = mayuge_core.localPosition.y;
		float mayuge_core_Y = Mathf.Lerp(0.0796f, 0.076f, data.mayuge_core_Y * 0.01f);
		while (elapsedTime < limit)
		{
			yield return fadeInstruction;
			elapsedTime += Time.deltaTime;
			float lerpValue = elapsedTime / limit;
			for (int n = 0; n < max; n++)
			{
				if (before_FaceSW[n] != data.SkinMeshData_[n].value)
				{
					FaceSkin_.SetBlendShapeWeight(n, Mathf.Lerp(before_FaceSW[n], data.SkinMeshData_[n].value, lerpValue));
				}
			}
			for (int num = 0; num < data.HaMeshData_.Length; num++)
			{
				if (before_HaSW[num] != data.HaMeshData_[num].value)
				{
					HaSkin_.SetBlendShapeWeight(num, Mathf.Lerp(before_HaSW[num], data.HaMeshData_[num].value, lerpValue));
				}
			}
			for (int num2 = 0; num2 < data.BeroMeshData_.Length; num2++)
			{
				if (before_BeroSW[num2] != data.BeroMeshData_[num2].value)
				{
					BeroSkin_.SetBlendShapeWeight(num2, Mathf.Lerp(before_BeroSW[num2], data.BeroMeshData_[num2].value, lerpValue));
				}
			}
			for (int num3 = 0; num3 < data.MayugeMeshData_.Length; num3++)
			{
				if (before_MayugeSW[num3] != data.MayugeMeshData_[num3].value)
				{
					MayugeSkin_.SetBlendShapeWeight(num3, Mathf.Lerp(before_MayugeSW[num3], data.MayugeMeshData_[num3].value, lerpValue));
				}
			}
			for (int num4 = 0; num4 < data.MatsugeMeshData_.Length; num4++)
			{
				if (before_MatsugeSW[num4] != data.MatsugeMeshData_[num4].value)
				{
					MatsugeSkin_.SetBlendShapeWeight(num4, Mathf.Lerp(before_MatsugeSW[num4], data.MatsugeMeshData_[num4].value, lerpValue));
				}
			}
			if (before_HohoAkaColor_ != data.HohoAka_)
			{
				HohoAkaColor_.a = Mathf.Lerp(before_HohoAkaColor_, data.HohoAka_, lerpValue);
				hohoAkaMate.SetColor("_Color", HohoAkaColor_);
			}
			if (before_Namida_tare_Color_ != data.Namida_tare_)
			{
				Namida_tare_Color_.a = Mathf.Lerp(before_Namida_tare_Color_, data.Namida_tare_, lerpValue);
				Namida_tare_Mate.SetColor("_Color", Namida_tare_Color_);
			}
			if (before_NamidaColor_ != data.Namida_)
			{
				NamidaColor_.a = Mathf.Lerp(before_NamidaColor_, data.Namida_, lerpValue);
				NamidaMate.SetColor("_Color", NamidaColor_);
			}
			if (eye_Hi_L_light.localPosition.y != leftHilighValue)
			{
				eye_Hi_L_light.localPosition = new Vector3(eye_Hi_L_light.localPosition.x, Mathf.Lerp(before_leftHilighValue, leftHilighValue, lerpValue), eye_Hi_L_light.localPosition.z);
			}
			if (eye_Hi_R_light.localPosition.y != rightHilighValue)
			{
				eye_Hi_R_light.localPosition = new Vector3(eye_Hi_R_light.localPosition.x, Mathf.Lerp(before_rightHilighValue, rightHilighValue, lerpValue), eye_Hi_L_light.localPosition.z);
			}
			if (mayuge_L_mabataki.localPosition.y != mabataki_L_Y)
			{
				mayuge_L_mabataki.localPosition = new Vector3(mayuge_L_mabataki.localPosition.x, Mathf.Lerp(before_mabataki_L_Y, mabataki_L_Y, lerpValue), mayuge_L_mabataki.localPosition.z);
			}
			if (mayuge_R_mabataki.localPosition.y != mabataki_R_Y)
			{
				mayuge_R_mabataki.localPosition = new Vector3(mayuge_R_mabataki.localPosition.x, Mathf.Lerp(before_mabataki_R_Y, mabataki_R_Y, lerpValue), mayuge_R_mabataki.localPosition.z);
			}
			if (mayuge_L_core.localPosition.y != mayuge_L_core_Y)
			{
				mayuge_L_core.localPosition = new Vector3(mayuge_L_core.localPosition.x, Mathf.Lerp(before_mayuge_L_core_Y, mayuge_L_core_Y, lerpValue), mayuge_L_core.localPosition.z);
			}
			if (mayuge_R_core.localPosition.y != mayuge_R_core_Y)
			{
				mayuge_R_core.localPosition = new Vector3(mayuge_R_core.localPosition.x, Mathf.Lerp(before_mayuge_R_core_Y, mayuge_R_core_Y, lerpValue), mayuge_R_core.localPosition.z);
			}
			if (DontMove_.localPosition.x != agoX)
			{
				DontMove_.localEulerAngles = new Vector3(Mathf.Lerp(before_agoX, agoX, lerpValue), DontMove_.localEulerAngles.y, DontMove_.localEulerAngles.z);
			}
			if (mayuge_core.localPosition.y != mayuge_core_Y)
			{
				mayuge_core.localPosition = new Vector3(mayuge_core.localPosition.x, Mathf.Lerp(before_mayuge_core_Y, mayuge_core_Y, lerpValue), mayuge_core.localPosition.z);
			}
		}
		data = null;
	}

	private void OnDestroy()
	{
		if (Singleton<Voice>.IsInstance())
		{
			Singleton<Voice>.Instance.StopAll();
		}
		if (Singleton<Map>.IsInstance())
		{
			Singleton<Map>.Instance.ReleaseMap();
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
		}
	}
}
