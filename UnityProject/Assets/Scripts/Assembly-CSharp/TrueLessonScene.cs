using System;
using System.Collections;
using System.Collections.Generic;
using Manager;
using UIWidgets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VRKanojo;

public class TrueLessonScene : VK_SceneBase
{
	[SerializeField]
	[Header("---Init Position--------------")]
	private Transform cameraInitPos;

	[SerializeField]
	private Transform femaleInitPos;

	[Header("---OVRRaycaster--------------")]
	[SerializeField]
	private OVRRaycaster OVRRaycaster_;

	[Header("---Lesson Pad--------------")]
	[SerializeField]
	private GameObject padOBJ_;

	[SerializeField]
	private Transform padRoot_;

	[SerializeField]
	private Button prevButton;

	[SerializeField]
	private Button nextButton;

	[SerializeField]
	private Text countText;

	[SerializeField]
	private Sprite[] padSprites_;

	[SerializeField]
	private Switch DayOrNightSwitch_;

	[SerializeField]
	[Header("---LocalizeController--------------")]
	private LocalizeController LocalizeController_;

	private CharFemale chaFemale;

	private CharMale chaMale;

	private int padSlideCount;

	private float padViewTime;

	private bool padViewFlag;

	private int pageNow;

	private List<Game.LessonInfo> LessonInfoList_ = new List<Game.LessonInfo>();

	private Transform voiceTrans;

	private int nowIndex;

	private int prevIndex = -1;

	private int InitClothResetCount;

	private bool InitClothResetFlag;

	public int SelectMap;

	private new void Start()
	{
		SelectMap = 0;
		GlobalVRKanojo.iSelectedMap_ = -1;
		base.Start();
		if ((bool)Singleton<Manager.Scene>.Instance)
		{
			Singleton<Manager.Scene>.Instance.SetCameraRigPos(cameraInitPos.position);
			Singleton<Manager.Scene>.Instance.SetCameraRigRot(cameraInitPos.rotation.eulerAngles);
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
			chaFemale.transform.localPosition = Vector3.zero;
			chaFemale.transform.localRotation = Quaternion.identity;
			chaFemale.animBody.applyRootMotion = false;
			chaFemale.animBody.transform.localPosition = Vector3.zero;
			chaFemale.LoadAnimation("animator/female/vl/00.unity3d", "vl_motion");
			chaFemale.SetPosition(femaleInitPos.position);
			chaFemale.SetRotation(femaleInitPos.rotation.eulerAngles);
			Manager.Config.EtcData.ALLClothChange(chaFemale);
			Manager.Config.EtcData.ALLAccessoryChange(chaFemale);
			chaFemale.ChangeLookNeckTarget(1, padOBJ_.transform);
			chaFemale.ChangeLookEyesTarget(1, padOBJ_.transform);
			chaFemale.SetHeadLookController();
			chaFemale.SetClothSimulator(true);
			LoadFaceAnimationInfo(chaFemale);
		}
		chaMale = Singleton<Character>.Instance.CreateMale(Singleton<Manager.Scene>.Instance.commonSpace);
		chaMale.Load();
		if (null != chaMale)
		{
			chaMale.maleStatusInfo.visibleSonAlways = false;
			chaMale.maleStatusInfo.visibleBodyAlways = 0;
			chaMale.SetPosition(femaleInitPos.position);
			chaMale.SetRotation(femaleInitPos.rotation.eulerAngles);
			chaMale.LoadAnimation("animator/male/vl/00.unity3d", "vl_motion");
			chaMale.maleStatusInfo.visibleSon = false;
		}
		if (Singleton<Manager.Sound>.IsInstance())
		{
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.ENV, "sound/data/env.unity3d", "env_release", 0.5f);
		}
		pageNow = GlobalVRKanojo.SelectedPageNow_;
		if (null != Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_)
		{
			Singleton<Manager.Scene>.Instance.VRKanojoCommandControl_.Event_TextCanvas_.enabled = true;
		}
		CreateLessonList();
		if (pageNow == 0)
		{
			if (null != prevButton)
			{
				prevButton.interactable = false;
			}
		}
		else if (Singleton<Game>.Instance.pageMax - 1 <= pageNow && null != nextButton)
		{
			nextButton.interactable = false;
		}
		DayOrNightSwitch_.OnValueChanged.AddListener(OnValueChangeDayNight);
		DayOrNightSwitch_.IsOn = GlobalVRKanojo.NightMapFlag_;
		Check_NightSceneConditions();
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.AddListener(() =>
			{
				OnGoToTitle();
			});
		}
		FadeIn(false);
	}

	private void OnValueChangeDayNight(bool value_)
	{
		GlobalVRKanojo.NightMapFlag_ = value_;
		Check_NightSceneConditions();
	}

	private void CreateLessonList()
	{
		if (!Singleton<Game>.Instance.lessonDict_.ContainsKey(pageNow))
		{
			return;
		}
		LessonInfoList_.Clear();
		foreach (Game.LessonInfo item in Singleton<Game>.Instance.lessonDict_[pageNow])
		{
			Game.LessonInfo lessonInfo = new Game.LessonInfo();
			lessonInfo.lessonName = item.lessonName;
			lessonInfo.category_ = item.category_;
			lessonInfo.no_ = item.no_;
			lessonInfo.apath_ = item.apath_;
			lessonInfo.afile_ = item.afile_;
			LessonInfoList_.Add(lessonInfo);
		}
		bool interactable = true;
		for (int i = 0; i < LessonInfoList_.Count; i++)
		{
			GameObject gameObject = CommonLib.LoadAsset<GameObject>("lesson/00.unity3d", "LessunButton", false, string.Empty);
			if (!(null != gameObject))
			{
				continue;
			}
			GameObject obj_ = UnityEngine.Object.Instantiate(gameObject);
			obj_.transform.SetParent(padRoot_);
			obj_.name = i.ToString("000");
			obj_.GetComponent<Image>().sprite = padSprites_[pageNow];
			obj_.transform.FindChild("Image Cover").GetComponent<Image>().sprite = padSprites_[pageNow];
			RectTransform component = obj_.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.localRotation = Quaternion.identity;
			component.localScale = Vector3.one;
			GameSceneNode component2 = obj_.GetComponent<GameSceneNode>();
			if (!(null != component2))
			{
				continue;
			}
			if (0 < pageNow)
			{
				int num = LessonInfoList_[i].category_ * 10 + LessonInfoList_[i].no_;
				foreach (KeyValuePair<int, int> item2 in Singleton<Game>.Instance.allHInfo)
				{
					if (item2.Key == num)
					{
						break;
					}
					if (item2.Value == 0)
					{
						interactable = false;
					}
				}
				if (num == 22 || num == 33)
				{
					interactable = (Singleton<Game>.Instance.storyPlayDict_.ContainsKey("vk_adv_00_001_02") ? true : false);
				}
			}
			component2.interactable = interactable;
			component2.LockImage = !component2.interactable;
			component2.M_Localize.SetTerm(LessonInfoList_[i].lessonName);
			component2.HNo_ = i;
			component2.AddActionToButton(() =>
			{
				OnGoToHScene(obj_);
			});
		}
		padViewFlag = false;
		padViewTime = 0f;
		padSlideCount++;
		if (4 < padSlideCount)
		{
			padSlideCount = 0;
			SetVoice(chaFemale, "sound/data/pcm/hs/00.unity3d", "h_s_03_001_00");
		}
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
		if (null != countText)
		{
			countText.text = (pageNow + 1).ToString("00") + " / " + Singleton<Game>.Instance.pageMax.ToString("00");
		}
		if (!padViewFlag && !Singleton<Voice>.Instance.IsVoiceCheck())
		{
			padViewTime += Time.deltaTime;
			if (5f < padViewTime)
			{
				padViewTime = 0f;
				padViewFlag = true;
				SetVoice(chaFemale, "sound/data/pcm/hs/00.unity3d", "h_s_03_000_00");
			}
		}
		if (GlobalVRKanojo.nipTouchFlag_)
		{
			GlobalVRKanojo.nipTouchFlag_ = false;
			chaFemale.femaleBody.Nip.SetValue(1f);
		}
	}

	private void OnGoToTitle()
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			OVRInspector.instance.Hide();
			Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, "sound/data/systemse.unity3d", "MenuLoad", 0f, base.transform);
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			StartCoroutine(ActivateButton("Title"));
		}
	}

	public void OnGoToHScene(GameObject obj_)
	{
		if (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			return;
		}
		GameSceneNode component = obj_.GetComponent<GameSceneNode>();
		if (null != component)
		{
			int hNo_ = component.HNo_;
			OVRRaycaster_.enabled = false;
			GlobalVRKanojo.SelectedPageNow_ = pageNow;
			GlobalVRKanojo.iSelectedMap_ = SelectMap;
			if (GlobalVRKanojo.SelectedPageNow_ == 7 || GlobalVRKanojo.SelectedPageNow_ == 8)
			{
				GlobalVRKanojo.iSelectedMap_ = 3;
			}
			StartCoroutine(ActivateButton(hNo_));
		}
	}

	public void OnGoToNext()
	{
		if (pageNow < Singleton<Game>.Instance.pageMax)
		{
			pageNow++;
			Transform[] componentsInChildren = padRoot_.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!componentsInChildren[i].gameObject.name.Equals(padRoot_.name))
				{
					UnityEngine.Object.Destroy(componentsInChildren[i].gameObject);
				}
			}
			CreateLessonList();
			if (null != prevButton)
			{
				prevButton.interactable = true;
			}
			if (Singleton<Game>.Instance.pageMax - 1 <= pageNow && null != nextButton)
			{
				nextButton.interactable = false;
			}
		}
		Check_NightSceneConditions();
	}

	public void OnGoToPrev()
	{
		if (0 < pageNow)
		{
			pageNow--;
			Transform[] componentsInChildren = padRoot_.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!componentsInChildren[i].gameObject.name.Equals(padRoot_.name))
				{
					UnityEngine.Object.Destroy(componentsInChildren[i].gameObject);
				}
			}
			CreateLessonList();
			if (pageNow <= 0 && null != prevButton)
			{
				prevButton.interactable = false;
			}
			if (null != nextButton)
			{
				nextButton.interactable = true;
			}
		}
		Check_NightSceneConditions();
	}

	private IEnumerator ActivateButton(int no_)
	{
		chaFemale.ChangeLookNeckTarget(1, Singleton<Manager.Scene>.Instance.MainCamera_.transform);
		chaFemale.ChangeLookEyesTarget(1, Singleton<Manager.Scene>.Instance.MainCamera_.transform);
		int category_ = LessonInfoList_[no_].category_;
		int action_ = LessonInfoList_[no_].no_;
		string apath_ = LessonInfoList_[no_].apath_;
		string afile_ = LessonInfoList_[no_].afile_;
		int totalNo = category_ * 10 + action_;
		if (Singleton<Game>.IsInstance())
		{
			if (!Singleton<Game>.Instance.allHInfo.ContainsKey(totalNo))
			{
				Singleton<Game>.Instance.isFirst = true;
			}
			else if (Singleton<Game>.Instance.allHInfo[totalNo] == 0)
			{
				Singleton<Game>.Instance.isFirst = true;
			}
			else
			{
				Singleton<Game>.Instance.isFirst = false;
			}
			if (category_ == 2 && action_ == 2)
			{
				Singleton<Game>.Instance.isFirst = false;
			}
			if (category_ == 3 && action_ == 3)
			{
				Singleton<Game>.Instance.isFirst = false;
			}
			if (Singleton<Game>.Instance.isFirst)
			{
				SetVoice(chaFemale, apath_, afile_);
			}
			else
			{
				string loadVoiceName = string.Empty;
				if (loadVoiceName.Equals(string.Empty) && category_ == 0 && Singleton<Game>.Instance.beforeFinishStatus == 4)
				{
					loadVoiceName = "h_s_02_002_00";
				}
				if (loadVoiceName.Equals(string.Empty) && Singleton<Game>.Instance.beforeFinishStatus != 0)
				{
					loadVoiceName = "h_s_02_003_00";
				}
				if (loadVoiceName.Equals(string.Empty) && category_ == 1 && Singleton<Game>.Instance.beforeFinishStatus == 2)
				{
					loadVoiceName = "h_s_02_004_00";
				}
				if (loadVoiceName.Equals(string.Empty) && category_ == 1 && Singleton<Game>.Instance.beforeCategory == 2)
				{
					loadVoiceName = "h_s_02_007_00";
				}
				if (Singleton<Game>.Instance.beforeCategory == category_ && Singleton<Game>.Instance.beforeAction == action_)
				{
					Singleton<Game>.Instance.sameHPlayCount++;
					if (3 <= Singleton<Game>.Instance.sameHPlayCount)
					{
						Singleton<Game>.Instance.sameHPlayCount = 0;
						loadVoiceName = "h_s_02_001_00";
					}
					else
					{
						loadVoiceName = "h_s_02_000_00";
					}
				}
				else
				{
					Singleton<Game>.Instance.sameHPlayCount = 0;
					if (category_ == 0)
					{
						GetRandam(3);
						loadVoiceName = "h_s_01_" + nowIndex.ToString("000") + "_00";
					}
					if (category_ == 2)
					{
						loadVoiceName = "h_s_01_000_01";
					}
					if (category_ == 1 || category_ == 3)
					{
						GetRandam(3);
						loadVoiceName = "h_s_01_" + nowIndex.ToString("000") + "_01";
					}
				}
				if (!loadVoiceName.Equals(string.Empty))
				{
					SetVoice(chaFemale, "sound/data/pcm/hs/00.unity3d", loadVoiceName);
				}
			}
			Singleton<Game>.Instance.beforeCategory = category_;
			Singleton<Game>.Instance.beforeAction = action_;
		}
		do
		{
			yield return new WaitForSeconds(0.01f);
		}
		while (!(voiceTrans == null));
		yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
		GlobalVRKanojo.isSceneDebug_ = false;
		GlobalVRKanojo.isOmakeModePlay_ = true;
		Check_NightSceneConditions(true);
		switch (category_)
		{
		case 0:
			SceneManager.LoadScene("beforeKiss", LoadSceneMode.Single);
			break;
		case 1:
			SceneManager.LoadScene("beforeAibu", LoadSceneMode.Single);
			break;
		case 2:
			SceneManager.LoadScene("beforeHoushi", LoadSceneMode.Single);
			break;
		case 3:
			SceneManager.LoadScene("beforeSonyu", LoadSceneMode.Single);
			break;
		}
	}

	private void GetRandam(int count_)
	{
		do
		{
			System.Random random = new System.Random();
			prevIndex = nowIndex;
			nowIndex = random.Next(count_);
		}
		while (prevIndex == nowIndex);
	}

	private IEnumerator ActivateButton(string sceneName_)
	{
		if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
		{
			yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
			SceneManager.LoadScene(sceneName_, LoadSceneMode.Single);
		}
	}

	private bool SetVoice(CharFemale _female, string pathAsset, string file)
	{
		Voice instance = Singleton<Voice>.Instance;
		Transform transform = _female.chaBody.objHeadBone.transform;
		voiceTrans = instance.OnecePlayChara(0, pathAsset, file, 1f, 0f, true, transform);
		float transitionDuration = 0.5f;
		_female.chaBody.animFace.CrossFadeInFixedTime(file, transitionDuration, 0);
		if (null != LocalizeController_)
		{
			LocalizeController_.SetLocalizeText(file);
		}
		return true;
	}

	private void LoadFaceAnimationInfo(CharFemale _female)
	{
		string assetBundleName = "animator/female/face/00.unity3d";
		string assetName = "vk_lesson_00_000_00_face";
		_female.chaBody.LoadFaceAnimation(assetBundleName, assetName);
	}

	private void Check_NightSceneConditions(bool bChangedFlag = false)
	{
		if (pageNow == 7 || pageNow == 8)
		{
			if (bChangedFlag)
			{
				GlobalVRKanojo.NightMapFlag_ = false;
				DayOrNightSwitch_.IsOn = false;
			}
			DayOrNightSwitch_.gameObject.SetActive(false);
		}
		else
		{
			DayOrNightSwitch_.gameObject.SetActive(true);
		}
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
		if (null != LocalizeController_)
		{
			LocalizeController_.SetActive_(false);
		}
		if (null != OVRInspector.instance.ModeEndButton_)
		{
			OVRInspector.instance.ModeEndButton_.onClick.RemoveListener(() =>
			{
				OnGoToTitle();
			});
		}
	}
}
