using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ADVSystem;
using ASA;
using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRKanojoTouch;

namespace VRKanojo
{
	public sealed class InteractiveCommandController : Singleton<InteractiveCommandController>
	{
		public class LookTargetData
		{
			public float checkFrame;

			public string targetName;

			public float lerpTime;

			public int command;
		}

		public InteractiveLookingStatus lookingCheck;

		[Header("---For Items--------------")]
		public ItemMainController ItemMainController_;

		public ItemParentsController ItemParentsController_;

		public MapItemController MapItemController_;

		public InteractiveItemController InteractiveItemController_;

		public InteractiveDistansStatus InteractiveDistans_;

		[Header("---For CameraAssist--------------")]
		public CameraAssist CameraAssist_;

		[Header("---For SE Assets--------------")]
		public Transform[] seTransTargets_;

		[Header("---ExitTimeIcon--------------")]
		public Transform ExitTimeIcon_;

		public GameObject RightHandPf;

		public GameObject LeftHandPf;

		public CaressVoice.TYPE lastVoice;

		public int reActionVoiceDicCount;

		public Dictionary<int, string> reActionVoiceDic_ = new Dictionary<int, string>();

		public int reActionVoiceDoNo_ = -1;

		public string strAssetListBundler = string.Empty;

		public int reActionMotionDicCount;

		public Dictionary<int, string> reActionMotionDic_ = new Dictionary<int, string>();

		public int reActionMotionDoNo_ = -1;

		public ReactionList Interactive_reaction = new ReactionList();

		private bool bReactionTouchCountEventFlag;

		public ReactionData tReactionTouchCountEventData;

		public Dictionary<string, Transform> femaleTransList_ = new Dictionary<string, Transform>();

		public Dictionary<string, float> touchGamePt_ = new Dictionary<string, float>();

		public bool bUseSceneBranchFlag;

		public float fBranchGamePt;

		public string sBranchScene01nextFile;

		public string sBranchScene01nextFileNo;

		public string sBranchScene02nextFile;

		public string sBranchScene02nextFileNo;

		public Dictionary<int, LookTargetData> LookTargetListDic_ = new Dictionary<int, LookTargetData>();

		public LinkedList<LookTargetData> LookTargetTimeListV2_ = new LinkedList<LookTargetData>();

		public int LookTargetTimeListV2_Count;

		private float fLookTargetTimeListV2_Time;

		private int LastEyePtn = -1;

		[Header("---ETC--------------")]
		public bool scenarioCancel;

		public readonly Dictionary<string, InteractiveCommand> commandList = new Dictionary<string, InteractiveCommand>
		{
			{
				CommandTag.tag,
				new CommandTag()
			},
			{
				CommandVKInit.tag,
				new CommandVKInit()
			},
			{
				CommandInteractice.tag,
				new CommandInteractice()
			},
			{
				CommandStartVoice.tag,
				new CommandStartVoice()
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
				CommandSetFacialExpression.tag,
				new CommandSetFacialExpression()
			},
			{
				CommandSetFace.tag,
				new CommandSetFace()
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
				CommandENV.tag,
				new CommandENV()
			},
			{
				CommandENVStop.tag,
				new CommandENVStop()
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
				CommandSetCamRot.tag,
				new CommandSetCamRot()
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
				CommandChangeClothMaterial.tag,
				new CommandChangeClothMaterial()
			},
			{
				CommandSetExitIconPos.tag,
				new CommandSetExitIconPos()
			},
			{
				CommandSetExitIconRot.tag,
				new CommandSetExitIconRot()
			},
			{
				CommandSetMotion.tag,
				new CommandSetMotion()
			},
			{
				CommandSetVoice.tag,
				new CommandSetVoice()
			},
			{
				CommandVoiceAsseet.tag,
				new CommandVoiceAsseet()
			},
			{
				CommandLoadMap.tag,
				new CommandLoadMap()
			},
			{
				CommandSetItemParents.tag,
				new CommandSetItemParents()
			},
			{
				CommandSet_TouchGamePt.tag,
				new CommandSet_TouchGamePt()
			},
			{
				CommandNextSceneBranch.tag,
				new CommandNextSceneBranch()
			},
			{
				CommandReaction_Distance.tag,
				new CommandReaction_Distance()
			},
			{
				CommandReaction_Look.tag,
				new CommandReaction_Look()
			},
			{
				CommandReaction_Touch.tag,
				new CommandReaction_Touch()
			},
			{
				CommandReaction_Shake.tag,
				new CommandReaction_Shake()
			},
			{
				CommandReaction_Tickle.tag,
				new CommandReaction_Tickle()
			},
			{
				CommandReaction_Grip.tag,
				new CommandReaction_Grip()
			},
			{
				CommandReaction_TouchCount.tag,
				new CommandReaction_TouchCount()
			},
			{
				CommandReaction_TouchItem.tag,
				new CommandReaction_TouchItem()
			},
			{
				CommandReaction_Breath.tag,
				new CommandReaction_Breath()
			},
			{
				Command_TimeSceneChange.tag,
				new Command_TimeSceneChange()
			},
			{
				CommandSetSoapBubbles.tag,
				new CommandSetSoapBubbles()
			}
		};

		private List<Dictionary<string, string>> scenario = new List<Dictionary<string, string>>();

		private int courentLine = -1;

		private float interactiveEventTime;

		public TextController TextController_ { get; private set; }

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

		public bool LoadScenario(string _assetbundle, string _file)
		{
			scenario.Clear();
			reActionMotionDicCount = 0;
			reActionMotionDic_.Clear();
			reActionVoiceDicCount = 0;
			reActionVoiceDic_.Clear();
			courentLine = -1;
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
					InteractiveCommand value = null;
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

		public void DoCommand()
		{
			for (int i = 0; i < scenario.Count; i++)
			{
				InteractiveCommand value = null;
				if (commandList.TryGetValue(scenario[i]["Tag"], out value))
				{
					value.Func(scenario[i], courentLine);
				}
			}
		}

		public void Clear()
		{
			scenario.Clear();
			courentLine = -1;
		}

		public void AllStop()
		{
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.BGM);
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.ENV);
			Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.SystemSE);
			Singleton<Voice>.Instance.StopAll();
			scenarioCancel = true;
			Debug.Log("___!!!!!!!scenarioCancel");
			scenario.Clear();
			courentLine = -1;
		}

		protected override void Awake()
		{
			if (CheckInstance())
			{
				TextController_ = GetComponent<TextController>();
				if ((bool)Singleton<Manager.Scene>.Instance && null != CameraAssist_ && null == CameraAssist_.transTarget[0])
				{
					CameraAssist_.transTarget[0] = Singleton<Manager.Scene>.Instance.MainCamera_.transform.FindChild("Look");
				}
			}
		}

		private void Update()
		{
			Update_NoTouchDevice();
			InteractiveTimeEvent();
			IntaractiveLookReaction();
			InteractiveBreathVoice();
			LookTargetTimeListV2Check();
			IntaractiveDistanceReaction();
		}

		private void Update_NoTouchDevice()
		{
		}

		private void CheckGazeTouch()
		{
			if (Manager.Config.IntputData.controlType == 0)
			{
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
			LookTargetTimeListV2_.Clear();
			LookTargetTimeListV2_Count = 0;
			for (int j = 0; j < num; j++)
			{
				LookTargetData lookTargetData = new LookTargetData();
				lookTargetData.checkFrame = float.Parse(data[j, 0]);
				lookTargetData.targetName = data[j, 1];
				lookTargetData.lerpTime = float.Parse(data[j, 2]);
				lookTargetData.command = int.Parse(data[j, 3]);
				LookTargetTimeListV2_.AddLast(lookTargetData);
				LookTargetTimeListV2_Count = LookTargetTimeListV2_.Count;
				fLookTargetTimeListV2_Time = 0f;
			}
			return true;
		}

		private void LookTargetTimeListV2Check()
		{
			if (LookTargetTimeListV2_Count > 0)
			{
				fLookTargetTimeListV2_Time += Time.deltaTime;
				if (LookTargetTimeListV2_.First().checkFrame < fLookTargetTimeListV2_Time)
				{
					EyeControl_Easy(LookTargetTimeListV2_.First().command, LookTargetTimeListV2_.First().targetName);
					LookTargetTimeListV2_.RemoveFirst();
					LookTargetTimeListV2_Count = LookTargetTimeListV2_.Count;
				}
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

		private void InteractiveTimeEvent()
		{
			if (!bReactionTouchCountEventFlag && Interactive_reaction.autoTimeEvent_.bEnable)
			{
				interactiveEventTime += Time.deltaTime * 1000f;
				int num = (int)(Interactive_reaction.autoTimeEvent_.fWaitTime * 1000f);
				if ((float)num < interactiveEventTime)
				{
					Interactive_reaction.autoTimeEvent_.bEnable = false;
					Singleton<ADV>.Instance.interactiveAssetbundle = Interactive_reaction.autoTimeEvent_.sAssetbundle;
					Singleton<ADV>.Instance.interactiveFile = Interactive_reaction.autoTimeEvent_.sFileName;
					Singleton<ADV>.Instance.interactiveFileNo = Interactive_reaction.autoTimeEvent_.sFileNo;
					StartCoroutine("InteractiveChangeScene", Interactive_reaction.autoTimeEvent_.sSceneName);
				}
			}
		}

		public bool InteractiveIsVoiceCheck()
		{
			if (Singleton<Voice>.Instance.IsVoiceCheck())
			{
				if (lastVoice == CaressVoice.TYPE.BREATH)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private void InteractiveBreathVoice()
		{
			if (!Singleton<Voice>.Instance.IsVoiceCheck() && !bReactionTouchCountEventFlag && Interactive_reaction.autoTimeEvent_.bEnable)
			{
				Interactive_reaction.autoTimeVoiceWait_ -= Time.deltaTime;
				if (!(0f < Interactive_reaction.autoTimeVoiceWait_))
				{
					string voiceName = Interactive_reaction.autoTimeVoice_.voiceName;
					InteractivePlayVoice(voiceName, CaressVoice.TYPE.BREATH);
				}
			}
		}

		private bool IntaractiveDistanceReaction()
		{
			if (InteractiveDistans_ == null)
			{
				return false;
			}
			if (Interactive_reaction.reActionDistanceDic_ == null)
			{
				return false;
			}
			if (InteractiveIsVoiceCheck() || bReactionTouchCountEventFlag)
			{
				InteractiveDistans_.ResetStatus();
				return false;
			}
			if (!Interactive_reaction.autoTimeEvent_.bEnable)
			{
				return false;
			}
			if (!InteractiveDistans_.isStatusChange)
			{
				return false;
			}
			string text = null;
			if (InteractiveDistans_.distansStatus == InteractiveDistansStatus.INTERACTIVEDISTANS_TYPE.NONE)
			{
				return false;
			}
			if (InteractiveDistans_.distansStatus == InteractiveDistansStatus.INTERACTIVEDISTANS_TYPE.SHORT)
			{
				text = "short";
			}
			else if (InteractiveDistans_.distansStatus == InteractiveDistansStatus.INTERACTIVEDISTANS_TYPE.MIDDLE)
			{
				text = "middle";
			}
			else
			{
				if (InteractiveDistans_.distansStatus != InteractiveDistansStatus.INTERACTIVEDISTANS_TYPE.LONG)
				{
					return false;
				}
				text = "long";
			}
			ReactionData reactionData = Interactive_reaction.find_Distance(text);
			if (reactionData == null)
			{
				return false;
			}
			if (reactionData.iType == ReactionType.VoiceMotion)
			{
				InteractivePlayVoice(reactionData.playVoice, CaressVoice.TYPE.START);
				InteractivePlayMotion(reactionData.playMotion);
				Interactive_reaction.Set_AutoTimeWait();
			}
			if (reactionData.iType == ReactionType.FadeEvent)
			{
				tReactionTouchCountEventData = reactionData;
				bReactionTouchCountEventFlag = true;
				StartCoroutine("ReactionTouchCountEvent");
				Interactive_reaction.remove_Distance(reactionData);
				Interactive_reaction.Set_AutoTimeWait();
			}
			else if (reactionData.iType == ReactionType.NoFadeEvent)
			{
				tReactionTouchCountEventData = reactionData;
				bReactionTouchCountEventFlag = true;
				StartCoroutine("ReactionTouchCountEvent_noFade");
				Interactive_reaction.remove_Distance(reactionData);
				Interactive_reaction.Set_AutoTimeWait();
			}
			InteractiveDistans_.ResetStatus();
			return true;
		}

		private bool IntaractiveLookReaction()
		{
			if (lookingCheck == null)
			{
				return false;
			}
			if (Interactive_reaction.reActionLookColDic_ == null)
			{
				return false;
			}
			if (lookingCheck.LookingColName == null)
			{
				return false;
			}
			if (bReactionTouchCountEventFlag)
			{
				return false;
			}
			if (!Interactive_reaction.autoTimeEvent_.bEnable)
			{
				return false;
			}
			if (InteractiveIsVoiceCheck())
			{
				return false;
			}
			ReactionData reactionData = Interactive_reaction.find_LookCol(lookingCheck.LookingColName);
			if (reactionData == null)
			{
				return false;
			}
			if (reactionData.iType == ReactionType.VoiceMotion)
			{
				InteractivePlayVoice(reactionData.playVoice, CaressVoice.TYPE.START);
				InteractivePlayMotion(reactionData.playMotion);
				Interactive_reaction.Set_AutoTimeWait();
			}
			if (reactionData.iType == ReactionType.FadeEvent)
			{
				tReactionTouchCountEventData = reactionData;
				bReactionTouchCountEventFlag = true;
				StartCoroutine("ReactionTouchCountEvent");
				Interactive_reaction.remove_LookCol(reactionData);
				Interactive_reaction.Set_AutoTimeWait();
			}
			else if (reactionData.iType == ReactionType.NoFadeEvent)
			{
				tReactionTouchCountEventData = reactionData;
				bReactionTouchCountEventFlag = true;
				StartCoroutine("ReactionTouchCountEvent_noFade");
				Interactive_reaction.remove_LookCol(reactionData);
				Interactive_reaction.Set_AutoTimeWait();
			}
			lookingCheck.ResetGaze();
			return true;
		}

		public void InteractiveProc(string colName, int shake = 0, int tickle = 0, int grip = 0)
		{
			if (!bReactionTouchCountEventFlag && !bChackReactionList(colName, shake, tickle, grip))
			{
				VoiceControl();
				MotionControl();
			}
		}

		public bool bChackReactionList(string colName, int shake = 0, int tickle = 0, int grip = 0)
		{
			if (Interactive_reaction == null)
			{
				return false;
			}
			if (Interactive_reaction.iToucnColDicNum <= 0)
			{
				return false;
			}
			int status = 0;
			if (0 < shake)
			{
				status = 1;
			}
			else if (0 < tickle)
			{
				status = 2;
			}
			else if (0 < grip)
			{
				status = 3;
			}
			ReactionData reactionData = Interactive_reaction.find_TouchCol(colName, status);
			if (reactionData == null)
			{
				return false;
			}
			if (0 < Interactive_reaction.iToucnCountDicNum)
			{
				ReactionData reactionData2 = null;
				reactionData2 = Interactive_reaction.find_TouchCount(colName);
				if (reactionData2 != null)
				{
					tReactionTouchCountEventData = reactionData2;
					bReactionTouchCountEventFlag = true;
					if (tReactionTouchCountEventData.iType == ReactionType.FadeEvent)
					{
						StartCoroutine("ReactionTouchCountEvent");
					}
					if (tReactionTouchCountEventData.iType == ReactionType.NoFadeEvent)
					{
						StartCoroutine("ReactionTouchCountEvent_noFade");
					}
					InteractiveGamePointCheck(tReactionTouchCountEventData.colname);
					return true;
				}
			}
			if (reactionData.iType == ReactionType.VoiceMotion)
			{
				InteractivePlayVoice(reactionData.playVoice, CaressVoice.TYPE.START);
				InteractivePlayMotion(reactionData.playMotion);
				InteractiveGamePointCheck(reactionData.colname);
				Interactive_reaction.Set_AutoTimeWait();
			}
			else if (reactionData.iType == ReactionType.FadeEvent)
			{
				tReactionTouchCountEventData = reactionData;
				bReactionTouchCountEventFlag = true;
				StartCoroutine("ReactionTouchCountEvent");
				Interactive_reaction.remove_TouchCol(reactionData);
				Interactive_reaction.Set_AutoTimeWait();
			}
			else if (reactionData.iType == ReactionType.NoFadeEvent)
			{
				tReactionTouchCountEventData = reactionData;
				bReactionTouchCountEventFlag = true;
				StartCoroutine("ReactionTouchCountEvent_noFade");
				Interactive_reaction.remove_TouchCol(reactionData);
				Interactive_reaction.Set_AutoTimeWait();
			}
			return true;
		}

		public bool bCheckInteractiveItem(string animName)
		{
			if (InteractiveItemController_ == null)
			{
				return false;
			}
			InteractiveItem interactiveItem = InteractiveItemController_.ParentControl_CheckAnim(animName);
			if (interactiveItem != null)
			{
				return true;
			}
			return false;
		}

		public void vInteractiveItemParent(string animName)
		{
			if (InteractiveItemController_ == null)
			{
				return;
			}
			InteractiveItem interactiveItem = InteractiveItemController_.ParentControl_CheckAnim(animName);
			if (interactiveItem == null)
			{
				return;
			}
			GameObject gameObject = null;
			for (int i = 0; i < Singleton<Map>.Instance.TouchHitCollision_.lstObj.Count; i++)
			{
				if (Singleton<Map>.Instance.TouchHitCollision_.lstObj[i].name == interactiveItem.curObj)
				{
					gameObject = Singleton<Map>.Instance.TouchHitCollision_.lstObj[i];
				}
			}
			if (gameObject == null)
			{
				return;
			}
			Collider component = gameObject.GetComponent<Collider>();
			if ((bool)component)
			{
				if ((bool)component.attachedRigidbody)
				{
					component.attachedRigidbody.useGravity = false;
					component.attachedRigidbody.isKinematic = false;
				}
				component.enabled = false;
			}
			if (femaleTransList_.ContainsKey(interactiveItem.target))
			{
				gameObject.transform.parent = femaleTransList_[interactiveItem.target];
			}
			gameObject.transform.localPosition = interactiveItem.pos;
			gameObject.transform.localEulerAngles = interactiveItem.rot;
			gameObject.transform.localScale = interactiveItem.scale;
		}

		public void MotionControl()
		{
			if (reActionMotionDic_ == null || 0 >= reActionMotionDic_.Count)
			{
				return;
			}
			int num = 0;
			if (1 < reActionMotionDic_.Count)
			{
				do
				{
					num = Random.Range(0, reActionMotionDic_.Count);
				}
				while (reActionMotionDoNo_ == num);
				reActionMotionDoNo_ = num;
			}
			if (reActionMotionDic_.ContainsKey(num))
			{
				string playAnime = reActionMotionDic_[num];
				InteractivePlayMotion(playAnime);
			}
			else
			{
				Debug.LogWarning("reActionMotionDic_ がエラー");
			}
		}

		public void VoiceControl()
		{
			if (reActionVoiceDic_ == null || 0 >= reActionVoiceDic_.Count)
			{
				return;
			}
			int num = 0;
			if (1 < reActionVoiceDic_.Count)
			{
				do
				{
					num = Random.Range(0, reActionVoiceDic_.Count);
				}
				while (reActionVoiceDoNo_ == num);
				reActionVoiceDoNo_ = num;
			}
			if (reActionVoiceDic_.ContainsKey(num))
			{
				lastVoice = CaressVoice.TYPE.START;
				string voiceName_ = reActionVoiceDic_[num];
				InteractivePlayVoice(voiceName_, CaressVoice.TYPE.START, false);
			}
			else
			{
				Debug.LogWarning("reActionVoiceDic_ がエラー");
			}
		}

		public void InteractiveGamePointCheck(string colName)
		{
			if (touchGamePt_ == null)
			{
				return;
			}
			if (touchGamePt_.ContainsKey(colName))
			{
				GlobalVRKanojo.fInteractiveGamePt += touchGamePt_[colName];
			}
			if (bUseSceneBranchFlag)
			{
				if (fBranchGamePt <= GlobalVRKanojo.fInteractiveGamePt)
				{
					Singleton<ADV>.Instance.nextFile = sBranchScene01nextFile;
					Singleton<ADV>.Instance.nextFileNo = sBranchScene01nextFileNo;
				}
				else
				{
					Singleton<ADV>.Instance.nextFile = sBranchScene02nextFile;
					Singleton<ADV>.Instance.nextFileNo = sBranchScene02nextFileNo;
				}
				if (Manager.Config.IntputData.controlType == 0)
				{
					Singleton<ADV>.Instance.nextFile = sBranchScene01nextFile;
					Singleton<ADV>.Instance.nextFileNo = sBranchScene01nextFileNo;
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
			}
		}

		public void EyeControl_Easy(int no, string targetName)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			switch (no)
			{
			case 20:
				if (LastEyePtn != no)
				{
					StartCoroutine(EyeOpenCoroutine(female, 0f));
				}
				break;
			case 21:
				if (LastEyePtn != no)
				{
					StartCoroutine(EyeCloseCoroutine(female, 0f));
				}
				break;
			case 0:
				female.ChangeLookEyesPtn(0);
				break;
			case 1:
				female.ChangeLookEyesPtn(1);
				break;
			case 2:
				female.ChangeLookEyesPtn(2);
				break;
			}
			if (targetName.Equals("-"))
			{
				female.ChangeLookEyesPtn(0);
			}
			else if (targetName.Equals("camera"))
			{
				female.ChangeLookEyesTarget(1, VR_Manager.CenterEye);
			}
			else if (CameraAssist.targetDic_.ContainsKey(targetName))
			{
				female.ChangeLookEyesTarget(1, CameraAssist.transTarget[CameraAssist.targetDic_[targetName]]);
			}
			else if (Singleton<Map>.Instance.mapTransInfo_.ContainsKey(targetName))
			{
				female.ChangeLookEyesTarget(1, Singleton<Map>.Instance.mapTransInfo_[targetName]);
			}
			LastEyePtn = no;
		}

		private IEnumerator EyeOpenCoroutine(CharFemale female_, float limit)
		{
			yield return null;
			float time_ = 0f;
			float value_ = 0f;
			while (true)
			{
				time_ += Time.deltaTime * 10f;
				value_ = Mathf.Lerp(0f, 1f, time_);
				female_.ChangeEyesOpen(value_, true);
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
				value_ = Mathf.Lerp(1f, 0f, time_);
				female_.ChangeEyesOpen(value_, true);
				if (1f <= time_)
				{
					break;
				}
				yield return null;
			}
		}

		private IEnumerator ReactionTouchCountEvent()
		{
			float fFeadWait = 1f;
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(fFeadWait, false);
			yield return new WaitForSeconds(fFeadWait);
			if (bCheckInteractiveItem(tReactionTouchCountEventData.playMotion))
			{
				GrabEnd_MapItem();
				yield return new WaitForSeconds(1f);
				vInteractiveItemParent(tReactionTouchCountEventData.playMotion);
			}
			InteractivePlayMotion(tReactionTouchCountEventData.playMotion);
			yield return new WaitForSeconds(tReactionTouchCountEventData.fMotionWaitTime);
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeIn(fFeadWait, false);
			yield return new WaitForSeconds(fFeadWait);
			InteractivePlayVoice(tReactionTouchCountEventData.playVoice, CaressVoice.TYPE.START);
			yield return new WaitForSeconds(tReactionTouchCountEventData.fVoiceWaitTime);
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(fFeadWait, false);
			yield return new WaitForSeconds(fFeadWait);
			ResetMapItemPos();
			InteractivePlayMotion(tReactionTouchCountEventData.curMotion);
			yield return new WaitForSeconds(0.5f);
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeIn(fFeadWait, false);
			yield return new WaitForSeconds(fFeadWait);
			bReactionTouchCountEventFlag = false;
		}

		private IEnumerator ReactionTouchCountEvent_noFade()
		{
			float fFeadWait = 1f;
			InteractivePlayMotion(tReactionTouchCountEventData.playMotion);
			yield return new WaitForSeconds(tReactionTouchCountEventData.fMotionWaitTime);
			InteractivePlayVoice(tReactionTouchCountEventData.playVoice, CaressVoice.TYPE.START);
			yield return new WaitForSeconds(tReactionTouchCountEventData.fVoiceWaitTime);
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeOut(fFeadWait, false);
			yield return new WaitForSeconds(fFeadWait);
			ResetMapItemPos();
			InteractivePlayMotion(tReactionTouchCountEventData.curMotion);
			yield return new WaitForSeconds(0.5f);
			Singleton<Manager.Scene>.Instance.VRCameraFade_.FadeIn(fFeadWait, false);
			yield return new WaitForSeconds(fFeadWait);
			bReactionTouchCountEventFlag = false;
		}

		private IEnumerator InteractiveChangeScene(string scene)
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				yield return StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
				if (Singleton<Map>.IsInstance())
				{
					Singleton<Map>.Instance.ReleaseMap();
				}
				SceneManager.LoadScene(scene, LoadSceneMode.Single);
			}
		}

		private void InteractivePlayVoice(string voiceName_, CaressVoice.TYPE type, bool bUseLookInfo = true)
		{
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			if (!(female != null))
			{
				return;
			}
			if (type == CaressVoice.TYPE.BREATH)
			{
				Singleton<Voice>.Instance.Play(voiceTrans: female.chaBody.objHeadBone.transform, no: 0, assetBundleName: strAssetListBundler, assetName: voiceName_);
				if ((bool)Singleton<InteractiveCommandController>.Instance)
				{
					Singleton<InteractiveCommandController>.Instance.TextController_.SetText(string.Empty);
				}
			}
			else
			{
				Singleton<Voice>.Instance.OnecePlay(voiceTrans: female.chaBody.objHeadBone.transform, no: 0, assetBundleName: strAssetListBundler, assetName: voiceName_);
				if ((bool)Singleton<InteractiveCommandController>.Instance)
				{
					Singleton<InteractiveCommandController>.Instance.TextController_.SetText(voiceName_);
				}
			}
			lastVoice = type;
			female.animFace.Play(voiceName_);
			if (bUseLookInfo)
			{
				string assetbundleFolder = "animationlookinfo/" + Singleton<ADV>.Instance.interactiveAssetbundleVerID + ".unity3d";
				LookTargetInfoLoad(assetbundleFolder, voiceName_, true);
			}
		}

		private void InteractivePlayMotion(string playAnime, float fade = 0.5f)
		{
			InteractiveSpecialEvent(playAnime);
			CharFemale female = Singleton<Character>.Instance.GetFemale(0);
			female.animBody.CrossFade(playAnime, fade);
		}

		private void ResetMapItemPos()
		{
			if (InteractiveItemController_ != null)
			{
				InteractiveItemController_.ParentControl_reset();
			}
			if (!(null != Singleton<Map>.Instance.TouchHitCollision_))
			{
				return;
			}
			GameObject gameObject = null;
			if (0 < Singleton<Map>.Instance.TouchHitCollision_.lstObj.Count)
			{
				for (int i = 0; i < Singleton<Map>.Instance.TouchHitCollision_.lstObj.Count; i++)
				{
					gameObject = Singleton<Map>.Instance.TouchHitCollision_.lstObj[i];
					if (gameObject != null)
					{
						ItemGrabbable itemGrabbable = null;
						itemGrabbable = gameObject.GetComponent<ItemGrabbable>();
						if (itemGrabbable != null)
						{
							itemGrabbable.ResetPosPlay();
						}
					}
				}
			}
			GrabEnd_MapItem();
		}

		private bool GrabEnd_MapItem()
		{
			bool result = true;
			if (LeftHandPf != null)
			{
				Hand component = LeftHandPf.GetComponent<Hand>();
				if (component != null)
				{
					component.GrabbableOff();
				}
			}
			if (RightHandPf != null)
			{
				Hand component2 = RightHandPf.GetComponent<Hand>();
				if (component2 != null)
				{
					component2.GrabbableOff();
				}
			}
			return result;
		}

		private void InteractiveSpecialEvent(string motion)
		{
			if (!Singleton<ADV>.Instance.interactiveFile.Equals("vk_interactive_00_001") || !motion.Equals("vk_01_010_09"))
			{
				return;
			}
			GameObject gameObject = ASA_Utility.FindGameObject(Singleton<Map>.Instance.objMap, "Map02_BathRoomShower");
			if (gameObject != null)
			{
				ParticleSystem particleSystem = null;
				particleSystem = gameObject.GetComponentInChildren<ParticleSystem>();
				if (particleSystem != null)
				{
					particleSystem.Play();
				}
			}
		}
	}
}
