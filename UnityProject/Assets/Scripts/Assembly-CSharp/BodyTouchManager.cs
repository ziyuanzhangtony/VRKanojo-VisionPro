using System.Xml;
using Manager;
using NameSpace_Caress;
using UnityEngine;
using VRKanojo.Utils;
using VRKanojoTouch;

public class BodyTouchManager : MonoBehaviour
{
	public delegate void TouchDelegate(TouchData useData);

	public delegate void DetachDelegate();

	public delegate void HandHitDelegate(BodyTouch.REACTION hitPos, Vector3 boneVec);

	private const string REACTION_No = "No";

	private const string REACTION_Lo = "Lo";

	private const string REACTION_Hi = "Hi";

	private const string reactionLayerName = "Biku";

	private const string reactionLayerAnime_Bust = "Bust";

	private const string reactionLayerAnime_Hip = "Hip";

	private const string reactionLayerAnime_L = "L";

	private const string reactionLayerAnime_R = "R";

	private const string reactionLayerAnime_W = "W";

	public TextAsset xmlData;

	public AttachAnimeObj handL;

	public AttachAnimeObj handR;

	public AttachAnimeObj tongue;

	public TouchData[] datas;

	private HandGrabbed[] grabbed = new HandGrabbed[3];

	private BodyCaressGrabbable[] useHand = new BodyCaressGrabbable[2];

	[SerializeField]
	private BodyCaressGrabbable[] bodyCaress;

	[SerializeField]
	private string bustColBaseName = "cf_J_Mune00";

	private Transform bustColBase;

	[SerializeField]
	private string hipColBaseName = "cf_J_Kosi02";

	private Transform hipColBase;

	[SerializeField]
	private float hipColZ = 0.125f;

	private float[] shakeTimer = new float[5];

	private int reactionAnimeLayer;

	private CharFemale chaFemale;

	private Animator femaleAnimator;

	private TouchDelegate touchDelegate;

	private DetachDelegate detachDelegate;

	private HandHitDelegate handHitDelegate;

	private Transform camTrans;

	[SerializeField]
	private bool enableGaze;

	public void Setup(CharFemale chaFemale, TouchDelegate touchDelegate, DetachDelegate detouchDelegate, HandHitDelegate handHitDelegate)
	{
		this.chaFemale = chaFemale;
		femaleAnimator = chaFemale.animBody;
		this.touchDelegate = touchDelegate;
		detachDelegate = detouchDelegate;
		this.handHitDelegate = handHitDelegate;
		LoadData();
		TouchData[] array = datas;
		foreach (TouchData touchData in array)
		{
			touchData.Setup();
			femaleAnimator.SetFloat(touchData.moveNo, 1f);
			femaleAnimator.SetFloat(touchData.moveUp, 0f);
			femaleAnimator.SetFloat(touchData.moveDown, 0f);
			femaleAnimator.SetFloat(touchData.moveLeft, 0f);
			femaleAnimator.SetFloat(touchData.moveRight, 0f);
			femaleAnimator.SetFloat(touchData.moveForward, 0f);
			femaleAnimator.SetFloat(touchData.moveBack, 0f);
		}
		BodyCaressGrabbable[] array2 = bodyCaress;
		foreach (BodyCaressGrabbable bodyCaressGrabbable in array2)
		{
			bodyCaressGrabbable.Setup(this, chaFemale);
		}
		SceneException();
		if (chaFemale.femaleBody.dictTransBone.ContainsKey(hipColBaseName))
		{
			hipColBase = chaFemale.femaleBody.dictTransBone[hipColBaseName];
		}
		if (chaFemale.femaleBody.dictTransBone.ContainsKey(bustColBaseName))
		{
			bustColBase = chaFemale.femaleBody.dictTransBone[bustColBaseName];
		}
		reactionAnimeLayer = chaFemale.animBody.GetLayerIndex("Biku");
		camTrans = Singleton<Scene>.Instance.MainCamera_.gameObject.GetComponentInChildren<VREyeRaycaster>().M_Camera;
	}

	private void LoadData()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xmlData.text);
		int num = 0;
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Data")
			{
				num++;
			}
		}
		datas = new TouchData[num];
		num = 0;
		foreach (XmlNode childNode2 in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode2.Name == "Data")
			{
				TouchData touchData = new TouchData();
				XML_Utility.GetAttribute(ref touchData.name, childNode2, "Name");
				string val = string.Empty;
				XML_Utility.GetAttribute(ref val, childNode2, "BodyType");
				switch (val)
				{
				case "Bust":
					touchData.bodyType = BodyTouch.PART.BUST;
					break;
				case "Asoko":
					touchData.bodyType = BodyTouch.PART.ASOKO;
					break;
				case "Hip":
					touchData.bodyType = BodyTouch.PART.HIP;
					break;
				default:
					Debug.LogError("不明なボディタイプ：" + touchData.bodyType);
					break;
				}
				string val2 = string.Empty;
				XML_Utility.GetAttribute(ref val2, childNode2, "BodySide");
				if (val2 == "L")
				{
					touchData.bodySide = BodyTouch.SIDE.L;
				}
				else if (val2 == "R")
				{
					touchData.bodySide = BodyTouch.SIDE.R;
				}
				else
				{
					touchData.bodySide = BodyTouch.SIDE.NONE;
				}
				XML_Utility.GetAttribute(ref touchData.technique, childNode2, "Technique");
				XML_Utility.GetAttribute(ref touchData.animeName, childNode2, "AnimeName");
				XML_Utility.GetAttribute(ref touchData.bodyLayerName, childNode2, "BodyLayerName");
				XML_Utility.GetAttribute(ref touchData.movePrefix, childNode2, "MovePrefix");
				XML_Utility.GetAttribute(ref touchData.moveRate, childNode2, "MoveRate");
				XML_Utility.GetAttribute(ref touchData.xtcRate, childNode2, "XtcRate");
				XML_Utility.GetAttribute(ref touchData.xtcEnable, childNode2, "XtcEnable");
				XML_Utility.GetAttribute(ref touchData.attachNullL, childNode2, "AttachNullL");
				XML_Utility.GetAttribute(ref touchData.attachNullR, childNode2, "AttachNullR");
				XML_Utility.GetAttribute(ref touchData.item, childNode2, "Item");
				datas[num] = touchData;
				num++;
			}
		}
	}

	private void Update()
	{
		for (int i = 0; i < shakeTimer.Length; i++)
		{
			if (shakeTimer[i] > 0f)
			{
				shakeTimer[i] -= Time.deltaTime;
			}
		}
		Update_GazeCaress();
	}

	private void Update_GazeCaress()
	{
		if (enableGaze && Manager.Config.IntputData.controlType == 0)
		{
			if (!useHand[0] && VK_Input.GazeTouchIn_L())
			{
				CheckGazeTouch(Hand.HANDEDNESS.L);
			}
			else if ((bool)useHand[0] && VK_Input.GazeTouchOut_L())
			{
				useHand[0].GrabEnd();
			}
			if (!useHand[1] && VK_Input.GazeTouchIn_R())
			{
				CheckGazeTouch(Hand.HANDEDNESS.R);
			}
			else if ((bool)useHand[1] && VK_Input.GazeTouchOut_R())
			{
				useHand[1].GrabEnd();
			}
		}
	}

	private void CheckGazeTouch(Hand.HANDEDNESS handedness)
	{
		if (Manager.Config.IntputData.controlType != 0)
		{
			return;
		}
		Vector3 position = camTrans.position;
		Vector3 direction = camTrans.rotation * Vector3.forward;
		Ray ray = new Ray(position, direction);
		float num = 1.5f;
		BodyCaressGrabbable bodyCaressGrabbable = null;
		float num2 = num;
		BodyCaressGrabbable[] array = bodyCaress;
		foreach (BodyCaressGrabbable bodyCaressGrabbable2 in array)
		{
			RaycastHit hitInfo;
			if (!bodyCaressGrabbable2.IsGrabbed && bodyCaressGrabbable2.GrabCollider.Raycast(ray, out hitInfo, num) && hitInfo.distance <= num2)
			{
				bodyCaressGrabbable = bodyCaressGrabbable2;
				num2 = hitInfo.distance;
			}
		}
		if (bodyCaressGrabbable != null)
		{
			bodyCaressGrabbable.GrabBegin(handedness);
		}
	}

	public void HandForceRelease(Hand.HANDEDNESS handedness)
	{
		BodyCaressGrabbable bodyCaressGrabbable = useHand[(int)handedness];
		if (bodyCaressGrabbable != null)
		{
			bodyCaressGrabbable.GrabEnd();
		}
		useHand[(int)handedness] = null;
	}

	public void UpdateGrabbed(ref float addXTC, ref bool xtcEnable, ref float asokoMove)
	{
		for (int i = 0; i < grabbed.Length; i++)
		{
			if (grabbed[i] != null)
			{
				grabbed[i].Update(ref addXTC, ref xtcEnable, ref asokoMove);
			}
		}
	}

	private void OnDestroy()
	{
		BodyCaressGrabbable[] array = bodyCaress;
		foreach (BodyCaressGrabbable bodyCaressGrabbable in array)
		{
			if (bodyCaressGrabbable != null)
			{
				Object.Destroy(bodyCaressGrabbable.gameObject);
			}
		}
	}

	public bool Touch(Hand hand, Hand.HANDEDNESS handedness, BodyCaressGrabbable body, BodyTouch.USE use, int technique)
	{
		TouchData touchData = null;
		TouchData[] array = datas;
		foreach (TouchData touchData2 in array)
		{
			if (touchData2.bodyType == body.Part && touchData2.bodySide == body.Side && touchData2.technique == technique)
			{
				touchData = touchData2;
			}
		}
		if (touchData == null)
		{
			MonoBehaviour.print("できるおさわり行為がない");
			return false;
		}
		if (grabbed[(int)use] != null)
		{
			MonoBehaviour.print("既に使われていた");
		}
		AttachAnimeObj attach = null;
		switch (use)
		{
		case BodyTouch.USE.HAND_L:
			attach = handL;
			break;
		case BodyTouch.USE.HAND_R:
			attach = handR;
			break;
		case BodyTouch.USE.TOUNGUE:
			attach = tongue;
			break;
		}
		HandGrabbed handGrabbed = null;
		handGrabbed = ((!(hand != null)) ? new HandGrabbed(femaleAnimator, attach, handedness, body.BaseTrans, touchData) : new HandGrabbed(femaleAnimator, attach, hand, body.BaseTrans, touchData));
		grabbed[(int)use] = handGrabbed;
		useHand[(int)handedness] = body;
		if (touchData.bodyType == BodyTouch.PART.BUST)
		{
			NipControl.FLAG fLAG = NipControl.FLAG.NONE;
			if (touchData.bodySide == BodyTouch.SIDE.L)
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.BreastL, false);
				fLAG = NipControl.FLAG.L;
			}
			else
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.BreastR, false);
				fLAG = NipControl.FLAG.R;
			}
			if (technique == 1)
			{
				chaFemale.femaleBody.Nip.SetValue(1f, fLAG);
				chaFemale.femaleBody.Nip.SetCalc(false, fLAG);
			}
		}
		else if (touchData.bodyType == BodyTouch.PART.HIP)
		{
			if (touchData.bodySide == BodyTouch.SIDE.L)
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.HipL, false);
			}
			else
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.HipR, false);
			}
		}
		if (touchDelegate != null)
		{
			touchDelegate(touchData);
		}
		return true;
	}

	public void Detach(BodyCaressGrabbable body, Hand.HANDEDNESS handedness, BodyTouch.USE use)
	{
		if (grabbed[(int)use] == null)
		{
			return;
		}
		grabbed[(int)use].Detach();
		grabbed[(int)use] = null;
		useHand[(int)handedness] = null;
		if (body.Part == BodyTouch.PART.BUST)
		{
			if (body.Side == BodyTouch.SIDE.L)
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.BreastL, true);
				chaFemale.femaleBody.Nip.SetCalc(true, NipControl.FLAG.L);
			}
			else
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.BreastR, true);
				chaFemale.femaleBody.Nip.SetCalc(true, NipControl.FLAG.R);
			}
		}
		else if (body.Part == BodyTouch.PART.HIP)
		{
			if (body.Side == BodyTouch.SIDE.L)
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.HipL, true);
			}
			else
			{
				chaFemale.playYure(CharFemaleBody.DynamicBoneKind.HipR, true);
			}
		}
		if (detachDelegate != null)
		{
			detachDelegate();
		}
	}

	public void HandHit(TouchShakeReaction.PART part, TouchShakeHand hand, Vector3 pos, Vector3 vec)
	{
		BodyTouch.REACTION rEACTION = BodyTouch.REACTION.NONE;
		Transform transform = null;
		switch (part)
		{
		case TouchShakeReaction.PART.BUST_L:
			transform = bustColBase;
			rEACTION = BodyTouch.REACTION.BUST_L;
			break;
		case TouchShakeReaction.PART.BUST_R:
			transform = bustColBase;
			rEACTION = BodyTouch.REACTION.BUST_R;
			break;
		case TouchShakeReaction.PART.HIPS:
			transform = hipColBase;
			pos = hipColBase.InverseTransformPoint(pos);
			rEACTION = ((!(pos.z <= hipColZ)) ? BodyTouch.REACTION.ASOKO : ((!(pos.x < 0f)) ? BodyTouch.REACTION.HIP_R : BodyTouch.REACTION.HIP_L));
			break;
		}
		if (rEACTION != BodyTouch.REACTION.NONE)
		{
			Vector3 boneVec = transform.InverseTransformVector(vec);
			if (handHitDelegate != null)
			{
				handHitDelegate(rEACTION, boneVec);
			}
		}
	}

	public void Reaction(BodyTouch.REACTION pos, Vector3 boneVec, float reactionChangeSpeed)
	{
		bool flag = boneVec.x >= 0f;
		string stateName = string.Empty;
		switch (pos)
		{
		case BodyTouch.REACTION.BUST_L:
		case BodyTouch.REACTION.BUST_R:
			stateName = "Bust" + ((!flag) ? "L" : "R");
			break;
		case BodyTouch.REACTION.HIP_L:
		case BodyTouch.REACTION.HIP_R:
			stateName = "Hip" + ((!flag) ? "L" : "R");
			break;
		case BodyTouch.REACTION.ASOKO:
			stateName = "HipW";
			break;
		}
		chaFemale.animBody.CrossFadeInFixedTime(stateName, reactionChangeSpeed, reactionAnimeLayer);
	}

	public void Reaction(BodyTouch.PART body, BodyTouch.SIDE side, float reactionChangeSpeed)
	{
		string stateName = "No";
		switch (body)
		{
		case BodyTouch.PART.BUST:
			switch (side)
			{
			case BodyTouch.SIDE.L:
				stateName = "BustL";
				break;
			case BodyTouch.SIDE.R:
				stateName = "BustR";
				break;
			default:
				stateName = "BustW";
				break;
			}
			break;
		case BodyTouch.PART.ASOKO:
		case BodyTouch.PART.HIP:
			switch (side)
			{
			case BodyTouch.SIDE.L:
				stateName = "HipL";
				break;
			case BodyTouch.SIDE.R:
				stateName = "HipR";
				break;
			default:
				stateName = "HipW";
				break;
			}
			break;
		}
		femaleAnimator.CrossFadeInFixedTime(stateName, reactionChangeSpeed, reactionAnimeLayer, 0f);
	}

	public void ReactionLo(float reactionChangeSpeed)
	{
		chaFemale.animBody.CrossFadeInFixedTime("Lo", reactionChangeSpeed, reactionAnimeLayer);
	}

	public void ReactionHi(float reactionChangeSpeed)
	{
		chaFemale.animBody.CrossFadeInFixedTime("Hi", reactionChangeSpeed, reactionAnimeLayer);
	}

	private void DynamicBoneShake(DynamicBone_Ver02 dynamicBone, Vector3 v)
	{
		int particleCount = dynamicBone.getParticleCount();
		for (int i = 0; i < particleCount; i++)
		{
			DynamicBone_Ver02.Particle particle = dynamicBone.getParticle(i);
			particle.Position += v * Time.deltaTime;
		}
	}

	public TouchData GetGrabbedData(BodyTouch.USE use)
	{
		HandGrabbed handGrabbed = grabbed[(int)use];
		if (handGrabbed == null)
		{
			return null;
		}
		return handGrabbed.Data;
	}

	private void SceneException()
	{
		if (Singleton<Game>.Instance.beforeCategory == 2 && Singleton<Game>.Instance.beforeAction == 2 && bodyCaress != null)
		{
			if (bodyCaress[0] != null)
			{
				bodyCaress[0].gameObject.SetActive(false);
			}
			if (bodyCaress[1] != null)
			{
				bodyCaress[1].gameObject.SetActive(false);
			}
		}
	}
}
