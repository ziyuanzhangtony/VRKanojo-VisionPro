using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ASA;
using IllusionUtility.GetUtility;
using IllusionUtility.SetUtility;
using Manager;
using NameSpace_Caress;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VRKanojo;

public class VK_H_Houshi_Sonyu : VK_SceneBase
{
	public class DeliveryMember
	{
		public VK_H_Houshi_Sonyu houshiSonyu;

		public VK_HPoseCtrl ctrlPose;

		public VK_HSceneFlagCtrl ctrlFlag;

		public CharFemale chaFemale;

		public CharMale chaMale;

		public VK_HVoiceCtrl ctrlVoice;

		public VK_ItemObject ctrlItme;
	}

	[Serializable]
	public class StandbyPtn
	{
		public string srcState;

		public string dstState;
	}

	[Serializable]
	public class AnimationListInfo
	{
		public int id;

		public string assetpathMale;

		public string fileMale;

		public string fileLookAt;

		public string fileMotionNeckMale;

		public string assetpathFemale;

		public string fileFemale;

		public string fileYure;

		public string fileMotionNeckFemale;

		public string fileSe;

		public string fileSiruPaste;

		public int numCtrl = -1;

		public string nameCamera;

		public int numFemaleUpperCloth = -1;

		public int numFemaleLowerCloth = -1;
	}

	[SerializeField]
	protected HeartMarkController HeartMarkController_;

	[SerializeField]
	private RectTransform FeelRect_;

	[SerializeField]
	private RectTransform CommandRect_;

	[SerializeField]
	protected Toggle[] toggleHCommand;

	[Header("---HFinishIconControl--------------")]
	[SerializeField]
	protected HFinishIconControl HFinishIconControl_;

	[SerializeField]
	private VK_HSceneFlagCtrl ctrlFlag;

	[Label("AnimationInfoリストのファイル名")]
	[SerializeField]
	private string loadAnimInfoList = string.Empty;

	[SerializeField]
	[Label("SEスクリプト")]
	private VK_HSeCtrl ctrlSE;

	[Label("音声管理スクリプト")]
	[SerializeField]
	private VK_HVoiceCtrl ctrlVoice;

	[SerializeField]
	[Label("ポーズ変更管理スクリプト")]
	private VK_HPoseCtrl ctrlPose;

	[Label("FaceAnimation変更管理スクリプト")]
	[SerializeField]
	private VK_HFaceCtrl ctrlFace;

	[SerializeField]
	private AnimationListInfo AnimListInfo = new AnimationListInfo();

	[Label("男根先管理スクリプト")]
	[SerializeField]
	private H_Lookat_dan ctrlLookAt;

	[SerializeField]
	[Label("揺れ制御スクリプト")]
	private VK_YureCtrl ctrlYure;

	[SerializeField]
	[Label("汁貼りスクリプト")]
	private SiruPasteCtrl ctrlSiru;

	[SerializeField]
	[Label("アイテムスクリプト")]
	private VK_ItemObject ctrlItem;

	[SerializeField]
	[Label("女首制御スクリプト")]
	private VK_HMotionEyeNeckFemale ctrlFemaleEyeNeck;

	[SerializeField]
	[DisabledGroup("初回フラグ")]
	private bool isFirst;

	[SerializeField]
	[DisabledGroup("待機モーション移行リスト")]
	private List<StandbyPtn> lstStandby = new List<StandbyPtn>();

	private CharFemale chaFemale;

	private CharMale chaMale;

	private VK_H_ProcBase proc;

	private int modeCtrl = -1;

	private int action;

	private int InitClothResetCount;

	private bool InitClothResetFlag;

	[SerializeField]
	[Label("汁垂れオブジェクト")]
	private GameObject dropLiquid;

	private float SPERM_HIT_INTERVAL = 5f;

	private float[] spermHitTimer = new float[Enum.GetValues(typeof(CharDefine.SiruParts)).Length];

	protected GameObject vomitLiquid;

	[Label("おさわり")]
	[SerializeField]
	public BodyTouchManager bodyTouchMgr;

	[Label("揺らし")]
	[SerializeField]
	public TouchShakeSetup shake;

	private float[] reactionTimer = new float[5];

	private float reactionInterval = 0.25f;

	private float reactionThreshold = 0.25f;

	private float reactChangeSpeed = 0.25f;

	private float touchFeelTimer;

	private float touchFeelMax = 3f;

	private float touchFeelMin = 1f;

	private EjaculationEmitter ejaEmitter;

	private EjaculationEmitter_Free ejaculationFree;

	private TinPosi tinposi;

	public static int HCommandNo { get; set; }

	public H_Lookat_dan CtrlLookAt
	{
		get
		{
			return ctrlLookAt;
		}
	}

	public EjaculationEmitter EjaEmitter
	{
		get
		{
			return ejaEmitter;
		}
	}

	public EjaculationEmitter_Free EjaculationFree
	{
		get
		{
			return ejaculationFree;
		}
	}

	public TinPosi Tinposi
	{
		get
		{
			return tinposi;
		}
	}

	private new void Start()
	{
		base.Start();
		CommandRect_.gameObject.SetActive(false);
		Singleton<HSceneManager>.Instance.hashUseAssetBundle.Clear();
		isFirst = Singleton<Game>.Instance.isFirst;
		if (null != Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_)
		{
			Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = true;
		}
		GlobalVRKanojo.IsFemalePrefabMocapData_ = false;
		chaFemale = Singleton<Character>.Instance.GetFemale(0);
		if (chaFemale == null)
		{
			chaFemale = Singleton<Character>.Instance.CreateFemale(Singleton<Manager.Scene>.Instance.commonSpace, 0);
			chaFemale.Load();
		}
		if (null != chaFemale)
		{
			chaFemale.animBody.applyRootMotion = false;
			chaFemale.animBody.transform.localPosition = Vector3.zero;
			if (null != chaFemale.chaBody.DrawTargetObject_ && !chaFemale.chaBody.DrawTargetObject_.enabled)
			{
				chaFemale.chaBody.DrawTargetObject_.enabled = true;
			}
			chaFemale.SetHeadLookController();
			chaFemale.SetClothSimulator(true);
			Manager.Config.EtcData.ALLClothChange(chaFemale);
			Manager.Config.EtcData.ALLAccessoryChange(chaFemale);
		}
		chaMale = Singleton<Character>.Instance.CreateMale(Singleton<Manager.Scene>.Instance.commonSpace);
		chaMale.Load();
		if ((bool)chaMale)
		{
			chaMale.maleClothes.SetClothesStateAll(2);
			chaMale.maleClothes.SetAccessoryStateAll(false);
		}
		DeliveryMember deliveryMember = new DeliveryMember();
		deliveryMember.houshiSonyu = this;
		deliveryMember.ctrlPose = ctrlPose;
		deliveryMember.ctrlFlag = ctrlFlag;
		deliveryMember.chaMale = chaMale;
		deliveryMember.chaFemale = chaFemale;
		deliveryMember.ctrlVoice = ctrlVoice;
		deliveryMember.ctrlItme = ctrlItem;
		if (loadAnimInfoList == "houshi")
		{
			HeartMarkController_.SetActiveMode(false);
			proc = new VK_H_Houshi(deliveryMember);
			action = 2;
			GlobalVRKanojo.GomuSonFlag_ = false;
		}
		else
		{
			HeartMarkController_.SetActiveMode(!isFirst);
			proc = new VK_H_Sonyu(deliveryMember);
			action = 3;
			GlobalVRKanojo.GomuSonFlag_ = Singleton<Game>.Instance.isFirst;
		}
		if ((bool)ctrlLookAt)
		{
			ctrlLookAt.Init(chaMale, chaFemale);
		}
		if ((bool)ctrlYure)
		{
			ctrlYure.Init(chaMale, chaFemale);
		}
		if ((bool)ctrlSiru)
		{
			ctrlSiru.Init(chaFemale);
		}
		if ((bool)ctrlFemaleEyeNeck)
		{
			ctrlFemaleEyeNeck.Init(chaFemale);
		}
		LoadAnimationListInfo(loadAnimInfoList, Singleton<Game>.Instance.beforeAction);
		ChangeAnimation();
		ctrlVoice.Init(action, AnimListInfo.id);
		ctrlVoice.LoadVoicePlayAnimationList(ctrlFlag.strAssetListFolder, action);
		ctrlVoice.SetVoiceList();
		ctrlPose.Init(chaFemale, chaMale, action, AnimListInfo.id);
		if (null != ctrlFace)
		{
			ctrlFace.Init(chaFemale, action, AnimListInfo.id);
		}
		if (action == 2)
		{
			toggleHCommand[3].gameObject.SetActive(false);
			if (AnimListInfo.id < 2)
			{
				Debug.Log("初回フラグの確認" + AnimListInfo.id);
			}
		}
		else if (AnimListInfo.id < 3)
		{
			Debug.Log("初回フラグの確認" + AnimListInfo.id);
		}
		ctrlFlag.request = -1;
		if (!isFirst && ((loadAnimInfoList == "houshi" && AnimListInfo.numCtrl == 1) || loadAnimInfoList == "sonyu"))
		{
			ctrlFlag.request = UnityEngine.Random.Range(0, 3) - 1;
		}
		ctrlFlag.isAchieveRequest = ctrlFlag.request == -1;
		if ((bool)chaFemale.femaleBody && chaFemale.femaleBody.dictDynamicBone != null)
		{
			chaFemale.InitDynamicBone();
		}
		ejaEmitter = UnityEngine.Object.FindObjectOfType<EjaculationEmitter>();
		Transform parent = ASA_Utility.FindTransform(chaMale.transform, "cm_J_dan109_00");
		ejaEmitter.transform.SetParent(parent);
		ejaEmitter.transform.localPosition = Vector3.zero;
		ejaEmitter.transform.localRotation = Quaternion.identity;
		ejaEmitter.transform.localScale = Vector3.one;
		tinposi = UnityEngine.Object.FindObjectOfType<TinPosi>();
		Transform tinRoot = ASA_Utility.FindTransform(chaMale.transform, "cm_J_dan100_00");
		tinposi.Setup(tinRoot);
		ejaculationFree = UnityEngine.Object.FindObjectOfType<EjaculationEmitter_Free>();
		ejaculationFree.transform.SetParent(Singleton<Manager.Scene>.Instance.MainCamera_.transform);
		ejaculationFree.transform.localPosition = new Vector3(0f, -0.2f, 0.15f);
		ejaculationFree.transform.localRotation = Quaternion.Euler(-30f, 0f, 0f);
		ejaculationFree.transform.localScale = Vector3.one;
		ejaculationFree.enabled = false;
		bodyTouchMgr.Setup(chaFemale, null, null, HandHit);
		shake.Setup(chaFemale);
		vSettingItem();
		HFinishIconControl_.OnClick += GoToFinish;
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.AddListener(() =>
			{
				GoToFinish();
			});
		}
		FadeIn(false);
	}

	private void Update()
	{
		if (!InitClothResetFlag)
		{
			InitClothResetCount++;
			if (null != chaFemale)
			{
				chaFemale.SetClothEnable(false);
				chaFemale.SetClothEnable(true);
			}
			if (4 < InitClothResetCount)
			{
				InitClothResetFlag = true;
			}
		}
		if (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			return;
		}
		if (!Evaluate())
		{
			proc.Proc(modeCtrl, AnimListInfo);
		}
		AnimatorStateInfo animatorStateInfo = chaFemale.getAnimatorStateInfo(0);
		ctrlSE.Proc(animatorStateInfo, chaFemale, chaMale);
		ctrlVoice.Proc(animatorStateInfo, chaFemale, isFirst);
		ctrlPose.Proc(animatorStateInfo, chaFemale, chaMale);
		if (null != ctrlFace)
		{
			ctrlFace.Proc(animatorStateInfo, chaFemale, ctrlVoice.nowVoice.state_);
		}
		if ((bool)ctrlSiru)
		{
			ctrlSiru.Proc(animatorStateInfo, chaFemale);
		}
		if ((bool)ctrlFemaleEyeNeck)
		{
			ctrlFemaleEyeNeck.Proc(animatorStateInfo, chaFemale, ctrlVoice.nowVoice.Face);
		}
		float addXTC = 0f;
		bool xtcEnable = false;
		float asokoMove = 0f;
		bodyTouchMgr.UpdateGrabbed(ref addXTC, ref xtcEnable, ref asokoMove);
		Update_ReactionTimer();
		ShortcutKey();
		Update_SpermHitTimer();
		HeartMarkController_.ChangeValue(ctrlFlag.feel_f);
		for (int i = 0; i < toggleHCommand.Length; i++)
		{
			if (toggleHCommand[i].isOn)
			{
				HCommandNo = i;
				break;
			}
		}
	}

	private void LateUpdate()
	{
	}

	private void OnDestroy()
	{
		HFinishIconControl_.OnClick -= GoToFinish;
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
			{
				GoToFinish();
			});
		}
		if (Singleton<Voice>.IsInstance())
		{
			Singleton<Voice>.Instance.StopAll();
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
		}
		if (Singleton<HSceneManager>.IsInstance())
		{
			foreach (string item in Singleton<HSceneManager>.Instance.hashUseAssetBundle)
			{
				AssetBundleManager.UnloadAssetBundle(item);
			}
		}
		Singleton<Map>.Instance.ReleaseMap();
		if (Singleton<Character>.IsInstance())
		{
			Singleton<Character>.Instance.DeleteFemaleAll();
		}
		if (Singleton<Character>.IsInstance())
		{
			Singleton<Character>.Instance.DeleteMaleAll();
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D);
		}
		if (ejaculationFree != null)
		{
			UnityEngine.Object.Destroy(ejaculationFree);
		}
	}

	private bool Evaluate()
	{
		switch (ctrlFlag.evaluate)
		{
		case 0:
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(false);
			ctrlFlag.evaluate = 1;
			break;
		case 1:
		{
			if (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				break;
			}
			string standbyMotion = GetStandbyMotion(chaFemale.getAnimatorStateInfo(0), chaFemale);
			Debug.Log("strIdle:" + standbyMotion);
			if (standbyMotion != string.Empty)
			{
				chaFemale.setPlay(standbyMotion, 0, false);
				chaMale.setPlay(standbyMotion, 0, false);
				if (action == 2 && AnimListInfo.id == 1)
				{
					chaFemale.animFace.SetLayerWeight(2, 0f);
				}
			}
			ctrlFlag.voice.playVoice = true;
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeIn(false);
			ctrlFlag.evaluate = 2;
			break;
		}
		case 2:
			if (ctrlVoice.nowVoice.state_ != VK_HVoiceCtrl.VoiceKind.voice)
			{
				ctrlFlag.evaluate = 3;
			}
			break;
		case 3:
			if (BonusContentsCheck())
			{
				Singleton<Game>.Instance.PlusSetHFlag();
				ctrlFlag.evaluate = 4;
				Singleton<ADV>.Instance.assetbundle = "command/01.unity3d";
				Singleton<ADV>.Instance.file = "vk_adv_00_001";
				Singleton<ADV>.Instance.fileNo = "00";
				StartCoroutine(ActivateButton("VK_Adv_Bathroom"));
			}
			else if (ctrlFlag.voice.oldFinishBreath == -1)
			{
				Singleton<Game>.Instance.PlusSetHFlag();
				ctrlFlag.evaluate = 4;
				StartCoroutine(ActivateButton("TrueLesson"));
			}
			break;
		default:
			return false;
		case 4:
			break;
		}
		return true;
	}

	private void SyncAnimation()
	{
		if (!(chaFemale.animBody == null) && !(chaFemale.animBody.runtimeAnimatorController == null))
		{
		}
	}

	private void SetPositionRotation(Vector3 _pos, Vector3 _rot)
	{
		CharInfo[] array = new CharInfo[2] { chaFemale, chaMale };
		CharInfo[] array2 = array;
		foreach (CharInfo charInfo in array2)
		{
			charInfo.SetPosition(_pos);
			charInfo.SetRotation(_rot);
		}
	}

	private void SetPositionRotation(Transform _trans)
	{
		CharInfo[] array = new CharInfo[2] { chaFemale, chaMale };
		CharInfo[] array2 = array;
		foreach (CharInfo charInfo in array2)
		{
			charInfo.SetTransform(_trans);
		}
	}

	private void LoadAnimationListInfo(string _loadFile, int _loadAnimID)
	{
		string text = GlobalMethod.LoadAllListText(ctrlFlag.strAssetListFolder, "AnimationInfo_" + _loadFile);
		AnimListInfo = new AnimationListInfo();
		if (text == string.Empty)
		{
			return;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			if (_loadAnimID == i)
			{
				int num = 0;
				int.TryParse(data[i, num++], out AnimListInfo.id);
				AnimListInfo.assetpathMale = data[i, num++];
				AnimListInfo.fileMale = data[i, num++];
				AnimListInfo.fileLookAt = data[i, num++];
				AnimListInfo.fileMotionNeckMale = data[i, num++];
				AnimListInfo.assetpathFemale = data[i, num++];
				AnimListInfo.fileFemale = data[i, num++];
				AnimListInfo.fileYure = data[i, num++];
				AnimListInfo.fileMotionNeckFemale = data[i, num++];
				AnimListInfo.fileSe = data[i, num++];
				AnimListInfo.fileSiruPaste = data[i, num++];
				int.TryParse(data[i, num++], out AnimListInfo.numCtrl);
				AnimListInfo.nameCamera = data[i, num++];
				AnimListInfo.numFemaleUpperCloth = GlobalMethod.GetIntTryParse(data[i, num++]);
				AnimListInfo.numFemaleLowerCloth = GlobalMethod.GetIntTryParse(data[i, num++]);
				break;
			}
		}
	}

	private bool ChangeAnimation()
	{
		modeCtrl = AnimListInfo.numCtrl;
		chaMale.LoadAnimation(AnimListInfo.assetpathMale, AnimListInfo.fileMale);
		AssetBundleManager.UnloadAssetBundle(AnimListInfo.assetpathMale, false);
		chaMale.loadAnimeIKCtrlList(ctrlFlag.strAssetListFolder, "AnimeIKInfo_" + AnimListInfo.fileMale);
		chaFemale.LoadAnimation(AnimListInfo.assetpathFemale, AnimListInfo.fileFemale);
		AssetBundleManager.UnloadAssetBundle(AnimListInfo.assetpathFemale, false);
		chaFemale.loadAnimeIKCtrlList(ctrlFlag.strAssetListFolder, "AnimeIKInfo_" + AnimListInfo.fileFemale);
		chaMale.setAnimeIKCtrlPartnerObject(chaFemale.chaBody.objBone);
		chaMale.setcharCustomPartnerForAnimeIK(chaFemale.chaCustom);
		chaFemale.setAnimeIKCtrlPartnerObject(chaMale.chaBody.objBone);
		chaFemale.setcharCustomPartnerForAnimeIK(chaMale.chaCustom);
		if ((bool)ctrlYure)
		{
			ctrlYure.LoadText(ctrlFlag.strAssetListFolder, AnimListInfo.fileYure);
		}
		if ((bool)ctrlLookAt)
		{
			ctrlLookAt.LoadList(ctrlFlag.strAssetListFolder, AnimListInfo.fileLookAt);
		}
		if ((bool)ctrlSE)
		{
			ctrlSE.Load(ctrlFlag.strAssetListFolder, AnimListInfo.fileSe);
		}
		if ((bool)ctrlVoice)
		{
			ctrlVoice.SetVoiceList();
		}
		if ((bool)ctrlFemaleEyeNeck)
		{
			ctrlFemaleEyeNeck.SetPartner(chaMale.chaBody.objBone);
			ctrlFemaleEyeNeck.Load(ctrlFlag.strAssetListFolder, AnimListInfo.fileMotionNeckFemale);
		}
		if ((bool)ctrlSiru)
		{
			ctrlSiru.Load(ctrlFlag.strAssetListFolder, AnimListInfo.fileSiruPaste);
		}
		if ((bool)ctrlItem)
		{
			ctrlItem.Init(action, AnimListInfo.id);
			ctrlItem.LoadItem(chaMale.chaBody.objBone, chaFemale.chaBody.objBone, null);
		}
		chaFemale.femaleBody.resetupDynamicBoneBust = true;
		chaFemale.femaleBody.resetDynamicBone = true;
		chaMale.maleBody.resetDynamicBone = true;
		LoadStandbyMotion(action, AnimListInfo.id);
		List<GameObject> list = new List<GameObject>();
		list.Add(chaFemale.chaBody.objTop);
		list.Add(chaMale.chaBody.objTop);
		List<GameObject> list2 = list;
		if ((bool)Singleton<Manager.Scene>.Instance.CameraRig_.transform && (bool)Singleton<Manager.Scene>.Instance.CameraRig_.transform.parent)
		{
			list2.Add(Singleton<Manager.Scene>.Instance.CameraRig_.transform.parent.gameObject);
		}
		LoadCharaPosition(AnimListInfo.fileFemale, list2);
		proc.Init(modeCtrl);
		proc.SetStartMotion(isFirst);
		VRCameraLoad(ctrlFlag.strAssetListFolder, AnimListInfo.nameCamera);
		Resources.UnloadUnusedAssets();
		return true;
	}

	private bool ShortcutKey()
	{
		return true;
	}

	private void VRCameraSave(string _strCreateAssetPath, string _strFile)
	{
		if (!Singleton<Manager.Scene>.Instance.CameraRig_.transform)
		{
			return;
		}
		FileData fileData = new FileData(string.Empty);
		string text = fileData.Create(_strCreateAssetPath) + _strFile + ".txt";
		Debug.Log(text);
		using (StreamWriter streamWriter = new StreamWriter(text, false, Encoding.GetEncoding("UTF-8")))
		{
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localPosition.x);
			streamWriter.Write('\n');
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localPosition.y);
			streamWriter.Write('\n');
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localPosition.z);
			streamWriter.Write('\n');
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localRotation.x);
			streamWriter.Write('\n');
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localRotation.y);
			streamWriter.Write('\n');
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localRotation.z);
			streamWriter.Write('\n');
			streamWriter.Write(Singleton<Manager.Scene>.Instance.CameraRig_.transform.localRotation.w);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localPosition.x);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localPosition.y);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localPosition.z);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localRotation.x);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localRotation.y);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localRotation.z);
			streamWriter.Write('\n');
			streamWriter.Write(FeelRect_.localRotation.w);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localPosition.x);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localPosition.y);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localPosition.z);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localRotation.x);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localRotation.y);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localRotation.z);
			streamWriter.Write('\n');
			streamWriter.Write(CommandRect_.localRotation.w);
			streamWriter.Write('\n');
		}
	}

	private bool VRCameraLoad(string _assetbundleFolder, string _strFile, bool _isDirect = false)
	{
		if (!Singleton<Manager.Scene>.Instance.CameraRig_.transform)
		{
			return false;
		}
		string text = string.Empty;
		if (!_isDirect)
		{
			text = GlobalMethod.LoadAllListText(_assetbundleFolder, _strFile);
		}
		else
		{
			TextAsset textAsset = CommonLib.LoadAsset<TextAsset>(_assetbundleFolder, _strFile, false, string.Empty);
			AssetBundleManager.UnloadAssetBundle(_assetbundleFolder);
			if ((bool)textAsset)
			{
				text = textAsset.text;
			}
		}
		if (text == string.Empty)
		{
			GlobalMethod.DebugLog("cameraファイル読み込めません [_assetbundleFolder:" + _assetbundleFolder + "] [_strFile:" + _strFile + "]", 1);
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		Singleton<Manager.Scene>.Instance.SetCameraRigPos(new Vector3(float.Parse(data[0, 0]), float.Parse(data[1, 0]), float.Parse(data[2, 0])));
		Singleton<Manager.Scene>.Instance.SetCameraRigRot(new Quaternion(float.Parse(data[3, 0]), float.Parse(data[4, 0]), float.Parse(data[5, 0]), float.Parse(data[6, 0])));
		FeelRect_.localPosition = new Vector3(float.Parse(data[7, 0]), float.Parse(data[8, 0]), float.Parse(data[9, 0]));
		FeelRect_.localRotation = new Quaternion(float.Parse(data[10, 0]), float.Parse(data[11, 0]), float.Parse(data[12, 0]), float.Parse(data[13, 0]));
		CommandRect_.localPosition = new Vector3(float.Parse(data[14, 0]), float.Parse(data[15, 0]), float.Parse(data[16, 0]));
		CommandRect_.localRotation = new Quaternion(float.Parse(data[17, 0]), float.Parse(data[18, 0]), float.Parse(data[19, 0]), float.Parse(data[20, 0]));
		if (Singleton<Game>.Instance.isFirst)
		{
			FeelRect_.localScale = Vector3.zero;
		}
		return true;
	}

	private bool LoadCharaPosition(string _nameFind, List<GameObject> _lstDstObj)
	{
		List<GameObject> list = GlobalMethod.LoadAllFolder<GameObject>("h/obj/", "position");
		foreach (GameObject item in list)
		{
			if (!item)
			{
				continue;
			}
			GameObject gameObject = item.transform.FindLoop(_nameFind);
			if (!gameObject)
			{
				continue;
			}
			foreach (GameObject item2 in _lstDstObj)
			{
				item2.transform.CopyPosRotScl(gameObject.transform);
			}
			break;
		}
		return true;
	}

	private bool LoadStandbyMotion(int _action, int _id)
	{
		lstStandby.Clear();
		string text = GlobalMethod.LoadAllListText(ctrlFlag.strAssetListFolder, "standby_" + _action.ToString("00") + "_" + _id.ToString("00"));
		if (text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			lstStandby.Add(new StandbyPtn
			{
				srcState = data[i, 0],
				dstState = data[i, 1]
			});
		}
		return true;
	}

	private string GetStandbyMotion(AnimatorStateInfo _ai, CharFemale _female)
	{
		foreach (StandbyPtn item in lstStandby)
		{
			if (!_female.nowMotionName.Equals(item.srcState))
			{
				continue;
			}
			return (!(item.dstState != item.srcState)) ? string.Empty : item.dstState;
		}
		return string.Empty;
	}

	public void DropLiquid()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(dropLiquid);
		Transform transform = ASA_Utility.FindTransform(chaFemale.chaBody.transform, "cf_J_Kokan");
		int layerMask = 2048;
		Vector3 position = transform.position;
		Vector3 position2 = position;
		Ray ray = new Ray(position, Vector3.down);
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo, 2f, layerMask))
		{
			position2.y = hitInfo.point.y;
		}
		float num = position.y - position2.y;
		float y = UnityEngine.Random.Range(0f, 360f);
		gameObject.transform.position = position2;
		gameObject.transform.rotation = Quaternion.Euler(0f, y, 0f);
		Animator component = gameObject.GetComponent<Animator>();
		string stateName = ((!(num < 0.4f)) ? "Long" : "Short");
		component.Play(stateName);
	}

	public void VomitLiquid(float time)
	{
		Invoke("VomitLiquid", time);
	}

	public void VomitLiquid()
	{
		if (vomitLiquid != null)
		{
			DeleteVomitLiquid();
		}
		vomitLiquid = UnityEngine.Object.Instantiate(dropLiquid);
		Transform parent = ASA_Utility.FindTransform(chaFemale.animBody.transform, "cf_J_Hand_R");
		vomitLiquid.transform.SetParent(parent, false);
		vomitLiquid.transform.localPosition = new Vector3(0.0697f, -0.0218f, -0.0327f);
		vomitLiquid.transform.localRotation = Quaternion.Euler(188.213f, 138.917f, 4.286987f);
		vomitLiquid.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
		Animator component = vomitLiquid.GetComponent<Animator>();
		component.Play("Short");
	}

	public void DeleteVomitLiquid()
	{
		if (vomitLiquid != null)
		{
			UnityEngine.Object.Destroy(vomitLiquid);
			vomitLiquid = null;
		}
	}

	public void HitSperm(string collisionName, Vector3 v)
	{
		CharDefine.SiruParts siruParts;
		if (collisionName.IndexOf("head") != -1 || collisionName.IndexOf("neck") != -1)
		{
			siruParts = CharDefine.SiruParts.SiruFace;
		}
		else if (collisionName.IndexOf("Mune") != -1 || collisionName.IndexOf("Spine03") != -1)
		{
			siruParts = CharDefine.SiruParts.SiruMune;
		}
		else if (collisionName.IndexOf("Spine02") != -1)
		{
			siruParts = CharDefine.SiruParts.SiruHara;
		}
		else if (collisionName.IndexOf("Spine01") != -1 || collisionName.IndexOf("kosi") != -1)
		{
			siruParts = CharDefine.SiruParts.SiruKokan;
		}
		else if (collisionName.IndexOf("Hand") != -1 || collisionName.IndexOf("Arm") != -1 || collisionName.IndexOf("Shoulder") != -1)
		{
			siruParts = ((collisionName.IndexOf("_L") == -1) ? CharDefine.SiruParts.SiruHandR : CharDefine.SiruParts.SiruHandL);
		}
		else
		{
			if (collisionName.IndexOf("Foot") == -1 && collisionName.IndexOf("Leg") == -1)
			{
				return;
			}
			siruParts = ((collisionName.IndexOf("_L") == -1) ? CharDefine.SiruParts.SiruLegR : CharDefine.SiruParts.SiruLegL);
		}
		if ((double)v.z > 0.0)
		{
			switch (siruParts)
			{
			case CharDefine.SiruParts.SiruMune:
			case CharDefine.SiruParts.SiruHara:
				siruParts = CharDefine.SiruParts.SiruSenaka;
				break;
			case CharDefine.SiruParts.SiruKokan:
				siruParts = CharDefine.SiruParts.SiruHip;
				break;
			}
		}
		if (spermHitTimer[(int)siruParts] <= 0f)
		{
			byte lv = (byte)Mathf.Min(chaFemale.GetSiruFlags(siruParts) + 1, 2);
			chaFemale.SetSiruFlags(siruParts, lv);
		}
		spermHitTimer[(int)siruParts] = SPERM_HIT_INTERVAL;
	}

	private void Update_SpermHitTimer()
	{
		for (int i = 0; i < spermHitTimer.Length; i++)
		{
			if (spermHitTimer[i] > 0f)
			{
				spermHitTimer[i] -= Time.deltaTime;
			}
		}
	}

	public void HandHit(BodyTouch.REACTION hitPos, Vector3 boneVec)
	{
		if (hitPos != BodyTouch.REACTION.NONE && !(reactionTimer[(int)hitPos] > 0f))
		{
			reactionTimer[(int)hitPos] = reactionInterval;
			if (boneVec.magnitude >= reactionThreshold)
			{
				bodyTouchMgr.Reaction(hitPos, boneVec, reactChangeSpeed);
			}
		}
	}

	private void Update_ReactionTimer()
	{
		for (int i = 0; i < reactionTimer.Length; i++)
		{
			if (reactionTimer[i] > 0f)
			{
				reactionTimer[i] -= Time.deltaTime;
			}
		}
		if (touchFeelTimer <= 0f)
		{
			TouchFeel();
		}
		else
		{
			touchFeelTimer -= Time.deltaTime;
		}
	}

	private void TouchFeel()
	{
		TouchData grabbedData = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.HAND_L);
		TouchData grabbedData2 = bodyTouchMgr.GetGrabbedData(BodyTouch.USE.HAND_R);
		if (grabbedData == null && grabbedData2 == null)
		{
			return;
		}
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			if (ctrlFlag.nowSpeedStateFast)
			{
				bodyTouchMgr.ReactionHi(reactChangeSpeed);
			}
			else
			{
				bodyTouchMgr.ReactionLo(reactChangeSpeed);
			}
		}
		else
		{
			BodyTouch.PART pART = BodyTouch.PART.ASOKO;
			BodyTouch.SIDE sIDE = BodyTouch.SIDE.NONE;
			if (grabbedData != null && grabbedData2 != null && grabbedData.bodyType == grabbedData2.bodyType)
			{
				pART = grabbedData.bodyType;
				sIDE = BodyTouch.SIDE.NONE;
			}
			else
			{
				List<BodyTouch.PART> list = new List<BodyTouch.PART>();
				List<BodyTouch.SIDE> list2 = new List<BodyTouch.SIDE>();
				for (BodyTouch.USE uSE = BodyTouch.USE.HAND_L; uSE < BodyTouch.USE.NUM; uSE++)
				{
					TouchData grabbedData3 = bodyTouchMgr.GetGrabbedData(uSE);
					if (grabbedData3 != null)
					{
						list.Add(grabbedData3.bodyType);
						list2.Add(grabbedData3.bodySide);
					}
				}
				int index = UnityEngine.Random.Range(0, list.Count);
				pART = list[index];
				sIDE = list2[index];
			}
			bodyTouchMgr.Reaction(pART, sIDE, reactChangeSpeed);
		}
		touchFeelTimer = UnityEngine.Random.Range(touchFeelMin, touchFeelMax);
	}

	private IEnumerator ActivateButton(string sceneName)
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
			SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
		}
	}

	public void GoToFinish()
	{
		OVRInspector.instance.Hide();
		if (Singleton<Game>.Instance.isFirst)
		{
			StartCoroutine(ActivateButton("TrueLesson"));
			return;
		}
		if (chaFemale.nowMotionName.Equals("OLoop"))
		{
			ctrlFlag.isNotCtrl = true;
		}
		ctrlFlag.evaluate = 0;
	}

	private bool BonusContentsCheck()
	{
		if (loadAnimInfoList != "sonyu")
		{
			return false;
		}
		if (Singleton<Game>.Instance.storyPlayDict_.ContainsKey("vk_adv_00_001_00"))
		{
			return false;
		}
		if (0 < ctrlFlag.numOutSide)
		{
			GlobalVRKanojo.isOmakeModePlay_ = false;
			return true;
		}
		return false;
	}

	private void vSettingItem()
	{
		if (GlobalVRKanojo.iSelectedMap_ == 3 && action == 2 && Singleton<Game>.Instance.beforeAction == 2)
		{
			GameObject gameObject = GameObject.Find("P_isu");
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
	}
}
