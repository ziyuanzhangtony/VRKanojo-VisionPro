using System;
using System.Collections.Generic;
using UnityEngine;

public class VK_TSceneFlagCtrl : MonoBehaviour
{
	[Serializable]
	public class VoiceFlag
	{
		[Label("セリフの再生フラグ")]
		public bool playVoice;

		[Label("ショート喘ぎ再生フラグ")]
		public bool playShort;

		[Label("前回何で絶頂したか")]
		[Tooltip("-1=まだ絶頂してない 0=女絶頂 1=中出し 2=外出し 3=同時絶頂 4=汁タレ")]
		public int oldFinish = -1;

		[Tooltip("-1=まだ絶頂してない 0=女絶頂 1=中出し 2=外出し 3=同時絶頂 4=汁タレ")]
		[Label("[呼吸用] 前回何で絶頂したか")]
		public int oldFinishBreath = -1;

		[Tooltip("-1=なし 0=開始時 1=再始動時 2=脱力再始動")]
		[Label("開始もしくは再始動フラグ")]
		public int playStart = -1;

		public List<string> lstUseAsset = new List<string>();
	}

	public readonly string strAssetList = "list/h/00.unity3d";

	public readonly string strAssetListFolder = "list/h/";

	public readonly string strAssetSE = "sound/data/se.unity3d";

	[RangeLabel("スピード弱", 0f, 1f)]
	public float speed_W;

	[RangeLabel("スピード強", 0f, 1f)]
	public float speed_S;

	[RangeLabel("モーション", 0f, 1f)]
	public float motion;

	[Label("モーション変化アニメーションが完了するまでの最小時間")]
	public float changeMotionTimeMin;

	[Label("モーション変化アニメーションが完了するまでの最大時間")]
	public float changeMotionTimeMax;

	[Label("モーション変化量最小値")]
	public float changeMotionMinRate;

	[Label("モーションが変化するまでの最小時間")]
	public float changeAutoMotionTimeMin;

	[Label("モーションが変化するまでの最大時間")]
	public float changeAutoMotionTimeMax;

	[Label("モーション変化アニメーション")]
	public AnimationCurve changeMotionCurve;

	[RangeLabel("女快感値", 0f, 1f)]
	public float feel_f;

	[RangeLabel("男快感値", 0f, 1f)]
	public float feel_m;

	[RangeLabel("快感値上昇変化量", 0f, 1f)]
	public float speedGuageRate = 0.01f;

	[Label("ホイール1回でどれだけ回したことにするか")]
	public float wheelActionCount = 0.05f;

	[Label("中出ししたか")]
	public bool isInsert;

	[Label("女イキそう中")]
	public bool isOrgasmBefore;

	[Label("当たり")]
	public bool isGaugeHit;

	[Tooltip("false:遅い true:速い")]
	[Label("速さ")]
	public bool nowSpeedStateFast;

	[RangeLabel("ツヤ変化値", 0f, 1f)]
	public float rateTuya;

	[RangeLabel("乳首最大変化値", 0f, 1f)]
	public float rateNipMax = 0.3f;

	[RangeLabel("乳首変化値", 0f, 1f)]
	public float rateNip;

	[Tooltip("-1:要望なし 0:中出しキボンヌ 1:外出しキボンヌ")]
	[Label("希望")]
	public int request = -1;

	[Label("希望達成")]
	public bool isAchieveRequest = true;

	[Label("事後評価フラグ")]
	[Tooltip("-1:何もしない 0:フェード開始 1:フェード待ち,終了後に待機移行,音声再生 2:音声待ちで終了")]
	public int evaluate = -1;

	[Tooltip("0:A 1:B")]
	[Label("体位変更フラグ")]
	public int actionPosition;

	public List<int> lstSyncAnimLayer = new List<int>();

	[DisabledGroup("絶頂回数")]
	public int numOrgasm;

	[Tooltip("通常絶頂回数もカウントされます 同時絶頂したら、こいつも+1、絶頂回数も+1、中出しか外出しも+1")]
	[DisabledGroup("同時絶頂回数")]
	public int numSameOrgasm;

	[DisabledGroup("中出し回数")]
	public int numInside;

	[DisabledGroup("外出し回数")]
	public int numOutSide;

	[DisabledGroup("飲んだ回数")]
	public int numDrink;

	[DisabledGroup("吐いた回数")]
	public int numVomit;

	[DisabledGroup("汁タレ回数")]
	public int numDrop;

	[DisabledGroup("OLoopで終了した")]
	public bool isNotCtrl;

	public VoiceFlag voice = new VoiceFlag();

	private void Start()
	{
		isNotCtrl = false;
	}
}
