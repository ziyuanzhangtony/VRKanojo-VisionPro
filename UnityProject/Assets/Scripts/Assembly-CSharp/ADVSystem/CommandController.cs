using System.Collections;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.UI;
using VRKanojo;

namespace ADVSystem
{
	[RequireComponent(typeof(VRLookSelectController))]
	[RequireComponent(typeof(SelectController))]
	[RequireComponent(typeof(VREventController))]
	[RequireComponent(typeof(TextController))]
	public sealed class CommandController : Singleton<CommandController>
	{
		public class LookTargetData
		{
			public float checkFrame;

			public string targetName;

			public float lerpTime;

			public int command;
		}

		[Header("---For Look--------------")]
		public LookController LookController_;

		[Header("---For Items--------------")]
		public ItemMainController ItemMainController_;

		public ItemParentsController ItemParentsController_;

		public MapItemController MapItemController_;

		[Header("---For CameraAssist--------------")]
		public CameraAssist CameraAssist_;

		[Header("---Title Canvas--------------")]
		public Canvas TitleCanvas_;

		[Header("---For Release--------------")]
		public GameObject PlaygroundManager_;

		[Header("---For SE Assets--------------")]
		public Dictionary<string, string> seAssetDic_ = new Dictionary<string, string>();

		public Dictionary<string, Transform> seTransDic_ = new Dictionary<string, Transform>();

		public Transform[] seTransTargets_;

		public Dictionary<string, Transform> sePositionsDic_ = new Dictionary<string, Transform>();

		[Header("---For Seifuku Material Change----")]
		public Material changeMaterialForSeifuku_;

		public Dictionary<int, LookTargetData> LookTargetListDic_ = new Dictionary<int, LookTargetData>();

		[Header("---ETC--------------")]
		public bool scenarioCancel;

		public bool allCanvasFlag;

		[Header("---For Skip--------------")]
		public bool skipFlag;

		public string skipAreaName = string.Empty;

		[Header("---For scenarioFileName--------------")]
		public string scenarioFileName = string.Empty;

		public string soundFileName = string.Empty;

		[SerializeField]
		[Header("---For Ending--------------")]
		private Sprite[] Sprite_;

		[SerializeField]
		private Image EndingImage_;

		[SerializeField]
		private Text[] EndingTexts_;

		private int nowEndingTextNo_;

		public readonly Dictionary<string, Command> commandList = new Dictionary<string, Command>
		{
			{
				CommandTag.tag,
				new CommandTag()
			},
			{
				CommandText.tag,
				new CommandText()
			},
			{
				CommandVoice.tag,
				new CommandVoice()
			},
			{
				CommandVoiceAdd.tag,
				new CommandVoiceAdd()
			},
			{
				CommandVoiceEnd.tag,
				new CommandVoiceEnd()
			},
			{
				CommandHVoice.tag,
				new CommandHVoice()
			},
			{
				CommandSelect.tag,
				new CommandSelect()
			},
			{
				CommandVRLookSelect.tag,
				new CommandVRLookSelect()
			},
			{
				CommandJump.tag,
				new CommandJump()
			},
			{
				CommandScene.tag,
				new CommandScene()
			},
			{
				CommandNext.tag,
				new CommandNext()
			},
			{
				CommandEnd.tag,
				new CommandEnd()
			},
			{
				CommandSetAnime.tag,
				new CommandSetAnime()
			},
			{
				CommandSetSkirtCloth.tag,
				new CommandSetSkirtCloth()
			},
			{
				CommandInitItemAnime.tag,
				new CommandInitItemAnime()
			},
			{
				CommandSetItemAnime.tag,
				new CommandSetItemAnime()
			},
			{
				CommandPlayItemAnime.tag,
				new CommandPlayItemAnime()
			},
			{
				CommandSetMapItemAnime.tag,
				new CommandSetMapItemAnime()
			},
			{
				CommandFaceAnimation.tag,
				new CommandFaceAnimation()
			},
			{
				CommandEvent.tag,
				new CommandEvent()
			},
			{
				CommandInteractiveEvent.tag,
				new CommandInteractiveEvent()
			},
			{
				CommandSetMap.tag,
				new CommandSetMap()
			},
			{
				CommandFadeIn.tag,
				new CommandFadeIn()
			},
			{
				CommandFadeOut.tag,
				new CommandFadeOut()
			},
			{
				CommandWait.tag,
				new CommandWait()
			},
			{
				CommandEndADV.tag,
				new CommandEndADV()
			},
			{
				CommandSE.tag,
				new CommandSE()
			},
			{
				CommandSEEnd.tag,
				new CommandSEEnd()
			},
			{
				CommandRandomSelect.tag,
				new CommandRandomSelect()
			},
			{
				CommandSetFemaleVisible.tag,
				new CommandSetFemaleVisible()
			},
			{
				CommandConditionsHResult.tag,
				new CommandConditionsHResult()
			},
			{
				CommandRandomGenericVoice.tag,
				new CommandRandomGenericVoice()
			},
			{
				CommandLoadTransformChara.tag,
				new CommandLoadTransformChara()
			},
			{
				CommandSetFacialExpression.tag,
				new CommandSetFacialExpression()
			},
			{
				CommandSetFace.tag,
				new CommandSetFace()
			},
			{
				CommandBGMPlay.tag,
				new CommandBGMPlay()
			},
			{
				CommandBGMLoad.tag,
				new CommandBGMLoad()
			},
			{
				CommandBGM.tag,
				new CommandBGM()
			},
			{
				CommandBGMStop.tag,
				new CommandBGMStop()
			},
			{
				CommandChangeClothes.tag,
				new CommandChangeClothes()
			},
			{
				CommandChangeClothesParts.tag,
				new CommandChangeClothesParts()
			},
			{
				CommandCrossFade.tag,
				new CommandCrossFade()
			},
			{
				CommandENV.tag,
				new CommandENV()
			},
			{
				CommandENVStop.tag,
				new CommandENVStop()
			},
			{
				CommandStopVoice.tag,
				new CommandStopVoice()
			},
			{
				CommandSetPos.tag,
				new CommandSetPos()
			},
			{
				CommandSetCamPos.tag,
				new CommandSetCamPos()
			},
			{
				CommandReleaseInit.tag,
				new CommandReleaseInit()
			},
			{
				CommandReleaseStart.tag,
				new CommandReleaseStart()
			},
			{
				CommandReleaseEnd.tag,
				new CommandReleaseEnd()
			},
			{
				CommandReleaseFlag.tag,
				new CommandReleaseFlag()
			},
			{
				CommandBenchMarkInit.tag,
				new CommandBenchMarkInit()
			},
			{
				CommandBenchMarkStart.tag,
				new CommandBenchMarkStart()
			},
			{
				CommandBenchMarkEnd.tag,
				new CommandBenchMarkEnd()
			},
			{
				CommandFanInit.tag,
				new CommandFanInit()
			},
			{
				CommandFanStart.tag,
				new CommandFanStart()
			},
			{
				CommandFanEnd.tag,
				new CommandFanEnd()
			},
			{
				CommandClothesState.tag,
				new CommandClothesState()
			},
			{
				CommandHeadLookController.tag,
				new CommandHeadLookController()
			},
			{
				CommandMoveMapItem.tag,
				new CommandMoveMapItem()
			},
			{
				CommandVKInit.tag,
				new CommandVKInit()
			},
			{
				CommandVKEnd.tag,
				new CommandVKEnd()
			},
			{
				CommandSetCameraLight.tag,
				new CommandSetCameraLight()
			},
			{
				CommandHSceneInit.tag,
				new CommandHSceneInit()
			},
			{
				CommandHAnimeSpeedChange.tag,
				new CommandHAnimeSpeedChange()
			},
			{
				CommandFireSemen.tag,
				new CommandFireSemen()
			},
			{
				CommandSiruController.tag,
				new CommandSiruController()
			},
			{
				CommandShadowSet.tag,
				new CommandShadowSet()
			},
			{
				CommandXMasInit.tag,
				new CommandXMasInit()
			},
			{
				CommandXMasStart.tag,
				new CommandXMasStart()
			},
			{
				CommandXMasEnd.tag,
				new CommandXMasEnd()
			},
			{
				CommandMassageInit.tag,
				new CommandMassageInit()
			},
			{
				CommandMassageEvent.tag,
				new CommandMassageEvent()
			},
			{
				CommandMassageStart.tag,
				new CommandMassageStart()
			},
			{
				CommandMassageEnd.tag,
				new CommandMassageEnd()
			},
			{
				CommandTrueLessonInit.tag,
				new CommandTrueLessonInit()
			},
			{
				CommandSceneChange.tag,
				new CommandSceneChange()
			},
			{
				CommandChangeClothMaterial.tag,
				new CommandChangeClothMaterial()
			},
			{
				CommandDynamicBonePtn.tag,
				new CommandDynamicBonePtn()
			},
			{
				CommandSkipArea.tag,
				new CommandSkipArea()
			},
			{
				CommandMainTutorialInit.tag,
				new CommandMainTutorialInit()
			},
			{
				CommandMainTutorialEnd.tag,
				new CommandMainTutorialEnd()
			},
			{
				CommandEndingInit.tag,
				new CommandEndingInit()
			},
			{
				CommandEndingEnd.tag,
				new CommandEndingEnd()
			},
			{
				CommandEndingImage.tag,
				new CommandEndingImage()
			},
			{
				CommandEndingText.tag,
				new CommandEndingText()
			},
			{
				CommandLoadMap.tag,
				new CommandLoadMap()
			},
			{
				CommandSetSoapBubbles.tag,
				new CommandSetSoapBubbles()
			}
		};

		private List<Dictionary<string, string>> scenario = new List<Dictionary<string, string>>();

		private int courentLine = -1;

		private float waitTime = 1f;

		private float elapsedTime;

		private bool isInputCancel;

		public TextController TextController_ { get; private set; }

		public SelectController SelectController_ { get; private set; }

		public VRLookSelectController VRLookSelectController_ { get; private set; }

		public VREventController VREventController_ { get; private set; }

		public VRMassageController VRMassageController_ { get; private set; }

		public bool IsCommandEnd { get; set; }

		public bool IsScenarioEnd
		{
			get
			{
				return courentLine >= scenario.Count && IsCommandEnd;
			}
		}

		public CameraAssist CameraAssist
		{
			get
			{
				return CameraAssist_;
			}
		}

		public int ScenarioCount
		{
			get
			{
				return scenario.Count;
			}
		}

		public int CourentLine
		{
			get
			{
				return courentLine;
			}
			set
			{
				courentLine = value;
			}
		}

		public void CheckAllCanvas()
		{
			Canvas[] array = Object.FindObjectsOfType(typeof(Canvas)) as Canvas[];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = allCanvasFlag;
			}
		}

		public bool LoadScenario(string _assetbundle, string _file)
		{
			scenarioFileName = _file;
			string[] array = scenarioFileName.Split("_"[0]);
			if (4 < array.Length)
			{
				if (5 < array.Length)
				{
					soundFileName = "sound/data/pcm/vk/" + array[2] + "/" + array[3] + "/" + array[4] + "_" + array[5] + ".unity3d";
				}
				else
				{
					soundFileName = "sound/data/pcm/vk/" + array[2] + "/" + array[3] + "/" + array[4] + ".unity3d";
				}
			}
			scenario.Clear();
			courentLine = -1;
			if (Singleton<Manager.Sound>.IsInstance())
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D);
			}
			seAssetDic_.Clear();
			AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = KK_Lib.LoadFile<ExcelData>(_assetbundle, _file, string.Empty);
			if (assetBundleLoadAssetOperation == null)
			{
				Debug.Log("LoadScenario:" + _assetbundle + " :" + _file);
				return false;
			}
			ExcelData asset = assetBundleLoadAssetOperation.GetAsset<ExcelData>();
			if (null == asset)
			{
				Debug.LogError("ありえない");
				return false;
			}
			int count = asset.list.Count;
			for (int i = 0; i < count; i++)
			{
				ExcelData.Param param = asset.list[i];
				if (param.list.Count == 0)
				{
					continue;
				}
				string text = param.list[0];
				if (text.Length != 0 && param.list[0][0] == '@')
				{
					string text2 = param.list[0].Replace("@", string.Empty);
					Command value = null;
					if (!commandList.TryGetValue(text2, out value))
					{
						Debug.LogWarning("未実装のコマンド : " + text2);
					}
					else if (value.IsBefore)
					{
						value.Func(value.Analysis(param.list), -1);
					}
					else
					{
						scenario.Add(value.Analysis(param.list));
					}
				}
			}
			courentLine = -1;
			return scenario.Count != 0;
		}

		public void JumpToTag(string _tag)
		{
			int num = scenario.FindIndex((Dictionary<string, string> d) => d["Tag"] == "tag" && d["name"] == _tag);
			if (num >= 0)
			{
				courentLine = num;
			}
			else
			{
				Debug.Log("そんなタグは無い " + _tag);
			}
			IsCommandEnd = true;
		}

		public void LookSelectJumpToTag(string _tag)
		{
			int num = scenario.FindIndex((Dictionary<string, string> d) => d["Tag"] == "tag" && d["name"] == _tag);
			if (num >= 0)
			{
				courentLine = num;
			}
			else
			{
				Debug.Log("そんなタグは無い " + _tag);
			}
			if (null != VRLookSelectController_)
			{
				VRLookSelectController_.LookEventEnd();
			}
			IsCommandEnd = true;
		}

		public void SkipJumpToTag()
		{
			if (skipFlag && !Singleton<Scene>.Instance.VRCameraFade_.IsFading && !skipAreaName.Equals(string.Empty))
			{
				int num = scenario.FindIndex((Dictionary<string, string> d) => d["Tag"] == "tag" && d["name"] == skipAreaName);
				if (num >= 0)
				{
					courentLine = num;
				}
				else
				{
					Debug.Log("そんなタグは無い " + skipAreaName);
				}
				skipFlag = false;
				skipAreaName = string.Empty;
			}
		}

		public void SetNextLine()
		{
			bool flag = true;
			while (flag)
			{
				courentLine++;
				if (courentLine >= scenario.Count)
				{
					break;
				}
				Command value = null;
				if (commandList.TryGetValue(scenario[courentLine]["Tag"], out value))
				{
					flag = value.Func(scenario[courentLine], courentLine);
				}
				if (!flag)
				{
					break;
				}
			}
			if (scenario.Count != 0)
			{
				IsCommandEnd = false;
			}
		}

		public void Clear()
		{
			scenario.Clear();
			courentLine = -1;
			IsCommandEnd = true;
		}

		public void AllStop()
		{
			foreach (string key in seTransDic_.Keys)
			{
				Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D, seTransDic_[key]);
			}
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.BGM);
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.SystemSE);
			Singleton<Voice>.Instance.StopAll();
			scenarioCancel = true;
			Debug.Log("___!!!!!!!scenarioCancel");
			scenario.Clear();
			courentLine = -1;
		}

		public void SetFadeWait()
		{
			StartCoroutine("SetFadeWaitCoroutine");
		}

		private IEnumerator SetFadeWaitCoroutine()
		{
			yield return null;
			while (Singleton<Scene>.Instance.VRCameraFade_.IsFading)
			{
				if (scenarioCancel)
				{
					Debug.Log("___!!scenarioCancel:" + scenarioCancel);
					break;
				}
				yield return null;
			}
			IsCommandEnd = true;
		}

		public void SetWait(float _wait, bool _input = false)
		{
			waitTime = _wait;
			elapsedTime = 0f;
			isInputCancel = _input;
			StartCoroutine("SetWaitCoroutine");
		}

		private IEnumerator SetWaitCoroutine()
		{
			while (waitTime > elapsedTime)
			{
				yield return null;
				elapsedTime += Time.deltaTime;
				if (!isInputCancel || !scenarioCancel)
				{
					continue;
				}
				Debug.Log("___!!scenarioCancel:" + scenarioCancel);
				break;
			}
			IsCommandEnd = true;
		}

		public void AddSceneEndWait()
		{
			StartCoroutine("AddSceneEndWaitCoroutine");
		}

		private IEnumerator AddSceneEndWaitCoroutine()
		{
			yield return null;
			while (true)
			{
				string sceneName = Singleton<Scene>.Instance.AddSceneName;
				if (sceneName.IsNullOrEmpty() || sceneName == "VK_Adv")
				{
					break;
				}
				if (scenarioCancel)
				{
					Debug.Log("___!!scenarioCancel:" + scenarioCancel);
					break;
				}
				yield return null;
			}
			IsCommandEnd = true;
			Debug.Log("IsCommandEnd " + IsCommandEnd);
		}

		protected override void Awake()
		{
			if (!CheckInstance())
			{
				return;
			}
			TextController_ = GetComponent<TextController>();
			SelectController_ = GetComponent<SelectController>();
			VRLookSelectController_ = GetComponent<VRLookSelectController>();
			VREventController_ = GetComponent<VREventController>();
			VRMassageController_ = GetComponent<VRMassageController>();
			if ((bool)Singleton<Scene>.Instance && null != CameraAssist_ && null == CameraAssist_.transTarget[0])
			{
				CameraAssist_.transTarget[0] = Singleton<Scene>.Instance.MainCamera_.transform.FindChild("Look");
			}
			Singleton<Scene>.Instance.SetCameraRig();
			IsCommandEnd = false;
			sePositionsDic_.Clear();
			GameObject gameObject = GameObject.Find("SEPositions");
			if (null != gameObject)
			{
				Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					sePositionsDic_[componentsInChildren[i].name] = componentsInChildren[i];
				}
			}
		}

		private void Update()
		{
			if (!IsScenarioEnd)
			{
				if (VK_Input.DecisionDown)
				{
					SkipJumpToTag();
				}
				if (IsCommandEnd)
				{
					SetNextLine();
				}
			}
		}

		public bool LookTargetInfoLoad(string _assetbundleFolder, string _strFile, bool _isDirect = false)
		{
			LookTargetListDic_.Clear();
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
				GlobalMethod.DebugLog("Animation Look Infoファイル読み込めません [_assetbundleFolder:" + _assetbundleFolder + "] [_strFile:" + _strFile + "]", 1);
				return false;
			}
			string[,] data;
			GlobalMethod.GetListString(text, out data);
			int num = data.Length / 4;
			for (int i = 0; i < num; i++)
			{
				LookTargetListDic_[i] = new LookTargetData();
				LookTargetListDic_[i].checkFrame = float.Parse(data[i, 0]);
				LookTargetListDic_[i].targetName = data[i, 1];
				LookTargetListDic_[i].lerpTime = float.Parse(data[i, 2]);
				LookTargetListDic_[i].command = int.Parse(data[i, 3]);
			}
			return true;
		}

		public bool LookTargetControlLoad(string _assetbundleFolder, string _strFile)
		{
			RuntimeAnimatorController runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(_assetbundleFolder, _strFile, false, string.Empty);
			if (null == runtimeAnimatorController)
			{
				return false;
			}
			LookController_.animator_.runtimeAnimatorController = runtimeAnimatorController;
			AssetBundleManager.UnloadAssetBundle(_assetbundleFolder);
			return true;
		}

		public void LookTargetAnimPlay(string _animFile)
		{
			if (null != LookController_)
			{
				LookController_.animator_.Play(_animFile);
			}
		}

		public void ChangeClothesParts(int typeId, int cno, bool shadowInitFlag_ = true)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (shadowInitFlag_)
			{
				female.femaleBody.DestoryShadowProjectorOBJ();
			}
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
			if (shadowInitFlag_)
			{
				StartCoroutine(female.femaleBody.SetShadowProjector(false));
			}
		}

		public void ChangeClothControl()
		{
			if ((bool)Singleton<Dress>.Instance)
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				female.femaleBody.DestoryShadowProjectorOBJ();
				if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(0))
				{
					ChangeClothesParts(0, Singleton<Dress>.Instance.clothIDInfo[0], false);
				}
				else
				{
					ChangeClothesParts(0, 1, false);
				}
				if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(1))
				{
					ChangeClothesParts(1, Singleton<Dress>.Instance.clothIDInfo[1], false);
				}
				else
				{
					ChangeClothesParts(1, 1, false);
				}
				if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(8))
				{
					ChangeClothesParts(8, Singleton<Dress>.Instance.clothIDInfo[8], false);
				}
				else
				{
					ChangeClothesParts(8, 0, false);
				}
				if (Singleton<Dress>.Instance.clothIDInfo.ContainsKey(9))
				{
					ChangeClothesParts(9, Singleton<Dress>.Instance.clothIDInfo[9], false);
				}
				else
				{
					ChangeClothesParts(9, 5, false);
				}
				StartCoroutine(female.femaleBody.SetShadowProjector(false));
			}
		}

		public void SetEndingImage(int no_)
		{
			if (null != EndingImage_)
			{
				StartCoroutine(EndImageCoroutine(no_));
			}
		}

		private IEnumerator EndImageCoroutine(int no_)
		{
			yield return null;
			Color cc_ = EndingImage_.color;
			while (true)
			{
				cc_.a -= Time.deltaTime;
				EndingImage_.color = cc_;
				if (EndingImage_.color.a <= 0f)
				{
					break;
				}
				yield return null;
			}
			EndingImage_.sprite = Sprite_[no_];
			while (true)
			{
				cc_.a += Time.deltaTime;
				EndingImage_.color = cc_;
				if (1f <= EndingImage_.color.a)
				{
					break;
				}
				yield return null;
			}
		}

		public void SetEndingText(string text_)
		{
			if (null != EndingTexts_[nowEndingTextNo_])
			{
				EndingTexts_[nowEndingTextNo_].text = text_;
				nowEndingTextNo_++;
				if (EndingTexts_.Length - 1 < nowEndingTextNo_)
				{
					nowEndingTextNo_ = 0;
				}
			}
		}

		public void EyeControl(int no)
		{
			if (0 < LookTargetListDic_.Count && LookTargetListDic_.ContainsKey(no))
			{
				CharFemale female = Singleton<Character>.Instance.GetFemale(0);
				if (LookTargetListDic_[no].command == 20)
				{
					StartCoroutine(EyeOpenCoroutine(female, 0f));
				}
				else if (LookTargetListDic_[no].command == 21)
				{
					StartCoroutine(EyeCloseCoroutine(female, 0f));
				}
				else if (LookTargetListDic_[no].command == 0)
				{
					female.ChangeLookEyesPtn(0);
				}
				else if (LookTargetListDic_[no].command == 1)
				{
					female.ChangeLookEyesPtn(1);
				}
				else if (LookTargetListDic_[no].command == 2)
				{
					female.ChangeLookEyesPtn(2);
				}
				if (LookTargetListDic_[no].targetName.Equals("-"))
				{
					female.ChangeLookEyesPtn(0);
				}
				else if (LookTargetListDic_[no].targetName.Equals("camera"))
				{
					female.ChangeLookEyesTarget(1, VR_Manager.CenterEye);
				}
				else if (CameraAssist.targetDic_.ContainsKey(LookTargetListDic_[no].targetName))
				{
					female.ChangeLookEyesTarget(1, CameraAssist.transTarget[CameraAssist.targetDic_[LookTargetListDic_[no].targetName]]);
				}
				else if (Singleton<Map>.Instance.mapTransInfo_.ContainsKey(LookTargetListDic_[no].targetName))
				{
					female.ChangeLookEyesTarget(1, Singleton<Map>.Instance.mapTransInfo_[LookTargetListDic_[no].targetName]);
				}
			}
		}

		private IEnumerator EyeOpenCoroutine(CharFemale female_, float limit)
		{
			yield return null;
			float time_ = 0f;
			float value_ = 0f;
			while (true)
			{
				time_ += Time.deltaTime * 10f;
				value_ = Mathf.Lerp(female_.chaBody.eyesCtrl.OpenMax, 1f, time_);
				female_.ChangeEyesOpen(value_);
				if (1f <= time_)
				{
					break;
				}
				yield return null;
			}
			female_.ChangeEyesOpen(value_);
		}

		private IEnumerator EyeCloseCoroutine(CharFemale female_, float limit)
		{
			yield return null;
			float time_ = 0f;
			float value_ = 1f;
			while (true)
			{
				time_ += Time.deltaTime * 10f;
				value_ = Mathf.Lerp(female_.chaBody.eyesCtrl.OpenMax, 0f, time_);
				female_.ChangeEyesOpen(value_);
				if (1f <= time_)
				{
					break;
				}
				yield return null;
			}
		}
	}
}
