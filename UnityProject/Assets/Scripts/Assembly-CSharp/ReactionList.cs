using System;
using System.Collections.Generic;
using UnityEngine;

public class ReactionList
{
	public int iDistanceDicNum;

	public Dictionary<string, Reaction_Distance> reActionDistanceDic_ = new Dictionary<string, Reaction_Distance>();

	public int iLookColDicNum;

	public Dictionary<string, Reaction_LookCol> reActionLookColDic_ = new Dictionary<string, Reaction_LookCol>();

	public int iToucnColDicNum;

	public Dictionary<string, Reaction_TouchCol> reActionTouchColDic_ = new Dictionary<string, Reaction_TouchCol>();

	public int iToucnCountDicNum;

	public Dictionary<string, Reaction_TouchCount> reActionTouchCountDic_ = new Dictionary<string, Reaction_TouchCount>();

	public float autoTimeVoiceWait_ = 1f;

	public Reaction_Breath autoTimeVoice_ = new Reaction_Breath();

	public AutoTimeSceneChangeData autoTimeEvent_ = new AutoTimeSceneChangeData();

	public void Add_Distance(string eventType, string assetbundleName, string dicName, string voice, string voiceWait, string motion, string motionWait, string reMotion)
	{
		Reaction_Distance reaction_Distance = new Reaction_Distance();
		ReactionData reactionData = new ReactionData();
		int key = 0;
		if (reActionDistanceDic_ == null)
		{
			reaction_Distance.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_Distance.reActionDoNo_ = -1;
			reaction_Distance.dataNum = 1;
			reActionDistanceDic_.Add(dicName, reaction_Distance);
		}
		else if (!reActionDistanceDic_.ContainsKey(dicName))
		{
			reaction_Distance.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_Distance.reActionDoNo_ = -1;
			reaction_Distance.dataNum = 1;
			reActionDistanceDic_.Add(dicName, reaction_Distance);
			key = 0;
		}
		else
		{
			key = reActionDistanceDic_[dicName].reActionBase_.Count;
		}
		reactionData.iType = (ReactionType)Convert.ToInt32(eventType);
		reactionData.ABPath = assetbundleName;
		reactionData.playVoice = voice;
		reactionData.playMotion = motion;
		reactionData.curMotion = reMotion;
		reactionData.colname = dicName;
		reactionData.fVoiceWaitTime = Convert.ToSingle(voiceWait);
		reactionData.fMotionWaitTime = Convert.ToSingle(motionWait);
		reActionDistanceDic_[dicName].reActionBase_.Add(key, reactionData);
		iDistanceDicNum = reActionDistanceDic_.Count;
	}

	public void Add_LookCol(string eventType, string assetbundleName, string colName, string voice, string voiceWait, string motion, string motionWait, string reMotion)
	{
		Reaction_LookCol reaction_LookCol = new Reaction_LookCol();
		ReactionData reactionData = new ReactionData();
		int key = 0;
		if (reActionLookColDic_ == null)
		{
			reaction_LookCol.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_LookCol.reActionDoNo_ = -1;
			reaction_LookCol.dataNum = 1;
			reActionLookColDic_.Add(colName, reaction_LookCol);
		}
		else if (!reActionLookColDic_.ContainsKey(colName))
		{
			reaction_LookCol.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_LookCol.reActionDoNo_ = -1;
			reaction_LookCol.dataNum = 1;
			reActionLookColDic_.Add(colName, reaction_LookCol);
			key = 0;
		}
		else
		{
			key = reActionLookColDic_[colName].reActionBase_.Count;
		}
		reactionData.iType = (ReactionType)Convert.ToInt32(eventType);
		reactionData.ABPath = assetbundleName;
		reactionData.playVoice = voice;
		reactionData.playMotion = motion;
		reactionData.curMotion = reMotion;
		reactionData.colname = colName;
		reactionData.fVoiceWaitTime = Convert.ToSingle(voiceWait);
		reactionData.fMotionWaitTime = Convert.ToSingle(motionWait);
		reActionLookColDic_[colName].reActionBase_.Add(key, reactionData);
		iLookColDicNum = reActionLookColDic_.Count;
	}

	public void Add_TouchCol(ReactionType type, string assetbundleName, string colName, string voice, string motion, int iStatus = 0)
	{
		Reaction_TouchCol reaction_TouchCol = new Reaction_TouchCol();
		ReactionData reactionData = new ReactionData();
		int num = 0;
		if (reActionTouchColDic_ == null)
		{
			reaction_TouchCol.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_TouchCol.reActionDoNo_ = -1;
			reaction_TouchCol.dataNum = 1;
			reActionTouchColDic_.Add(colName, reaction_TouchCol);
			num = 0;
		}
		else if (!reActionTouchColDic_.ContainsKey(colName))
		{
			reaction_TouchCol.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_TouchCol.reActionDoNo_ = -1;
			reaction_TouchCol.dataNum = 1;
			reActionTouchColDic_.Add(colName, reaction_TouchCol);
			num = 0;
		}
		else
		{
			num = reActionTouchColDic_[colName].reActionBase_.Count;
		}
		reactionData.iType = type;
		reactionData.ABPath = assetbundleName;
		reactionData.playVoice = voice;
		reactionData.playMotion = motion;
		reactionData.curMotion = string.Empty;
		reactionData.colname = colName;
		reactionData.iTouchStatus = iStatus;
		reActionTouchColDic_[colName].reActionBase_.Add(num, reactionData);
		iToucnColDicNum = reActionTouchColDic_.Count;
	}

	public void Add_TouchColEvent(string eventType, string assetbundleName, string colName, string voice, string voiceWait, string motion, string motionWait, string reMotion)
	{
		Reaction_TouchCol reaction_TouchCol = new Reaction_TouchCol();
		ReactionData reactionData = new ReactionData();
		int num = 0;
		if (reActionTouchColDic_ == null)
		{
			reaction_TouchCol.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_TouchCol.reActionDoNo_ = -1;
			reaction_TouchCol.dataNum = 1;
			reActionTouchColDic_.Add(colName, reaction_TouchCol);
			num = 0;
		}
		else if (!reActionTouchColDic_.ContainsKey(colName))
		{
			reaction_TouchCol.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_TouchCol.reActionDoNo_ = -1;
			reaction_TouchCol.dataNum = 1;
			reActionTouchColDic_.Add(colName, reaction_TouchCol);
			num = 0;
		}
		else
		{
			num = reActionTouchCountDic_[colName].reActionBase_.Count;
		}
		reactionData.iType = (ReactionType)Convert.ToInt32(eventType);
		reactionData.ABPath = assetbundleName;
		reactionData.playVoice = voice;
		reactionData.playMotion = motion;
		reactionData.curMotion = reMotion;
		reactionData.colname = colName;
		reactionData.fVoiceWaitTime = Convert.ToSingle(voiceWait);
		reactionData.fMotionWaitTime = Convert.ToSingle(motionWait);
		reActionTouchColDic_[colName].reActionBase_.Add(num, reactionData);
		iToucnColDicNum = reActionTouchColDic_.Count;
	}

	public void Add_TouchCount(string eventType, string assetbundleName, string colName, string count, string voice, string voiceWait, string motion, string motionWait, string reMotion)
	{
		Reaction_TouchCount reaction_TouchCount = new Reaction_TouchCount();
		ReactionData reactionData = new ReactionData();
		int num = 0;
		if (reActionTouchCountDic_ == null)
		{
			reaction_TouchCount.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_TouchCount.reActionDoNo_ = -1;
			reaction_TouchCount.dataNum = 1;
			reActionTouchCountDic_.Add(colName, reaction_TouchCount);
			num = 0;
		}
		else if (!reActionTouchCountDic_.ContainsKey(colName))
		{
			reaction_TouchCount.reActionBase_ = new Dictionary<int, ReactionData>();
			reaction_TouchCount.reActionDoNo_ = -1;
			reaction_TouchCount.dataNum = 1;
			reActionTouchCountDic_.Add(colName, reaction_TouchCount);
			num = 0;
		}
		else
		{
			num = reActionTouchCountDic_[colName].reActionBase_.Count;
		}
		reactionData.iType = (ReactionType)Convert.ToInt32(eventType);
		reactionData.ABPath = assetbundleName;
		reactionData.playVoice = voice;
		reactionData.playMotion = motion;
		reactionData.curMotion = reMotion;
		reactionData.colname = colName;
		reactionData.fVoiceWaitTime = Convert.ToSingle(voiceWait);
		reactionData.fMotionWaitTime = Convert.ToSingle(motionWait);
		reactionData.iCount = int.Parse(count);
		reActionTouchCountDic_[colName].reActionBase_.Add(num, reactionData);
		iToucnCountDicNum = reActionTouchCountDic_.Count;
	}

	public void Add_AutoVoice(string voice)
	{
		autoTimeVoice_.voiceName = voice;
	}

	public void Add_AutoTimeEvent(string sceneName, string time, string assetbundleName, string fileName, string count)
	{
		autoTimeEvent_.sSceneName = sceneName;
		autoTimeEvent_.fWaitTime = Convert.ToSingle(time);
		autoTimeEvent_.sAssetbundle = assetbundleName;
		autoTimeEvent_.sFileName = fileName;
		autoTimeEvent_.sFileNo = count;
		autoTimeEvent_.bEnable = true;
	}

	public void Set_AutoTimeWait()
	{
		float num = UnityEngine.Random.Range(2000, 3000);
		autoTimeVoiceWait_ = num / 1000f;
	}

	public ReactionData find_Distance(string colName)
	{
		if (reActionDistanceDic_ == null)
		{
			return null;
		}
		if (!reActionDistanceDic_.ContainsKey(colName))
		{
			return null;
		}
		int count = reActionDistanceDic_[colName].reActionBase_.Count;
		if (count < 1)
		{
			return null;
		}
		return reActionDistanceDic_[colName].reActionBase_[0];
	}

	public ReactionData find_LookCol(string colName)
	{
		if (reActionLookColDic_ == null)
		{
			return null;
		}
		if (!reActionLookColDic_.ContainsKey(colName))
		{
			return null;
		}
		int count = reActionLookColDic_[colName].reActionBase_.Count;
		if (count < 1)
		{
			return null;
		}
		return reActionLookColDic_[colName].reActionBase_[0];
	}

	public ReactionData find_TouchCol(string colName, string curAnimeName)
	{
		if (reActionTouchColDic_ == null)
		{
			return null;
		}
		if (!reActionTouchColDic_.ContainsKey(colName))
		{
			return null;
		}
		int count = reActionTouchColDic_[colName].reActionBase_.Count;
		int num = UnityEngine.Random.Range(0, count);
		int num2 = 0;
		while (num2 < count)
		{
			if (num == reActionTouchColDic_[colName].reActionDoNo_)
			{
				num++;
			}
			if (count <= num)
			{
				num = 0;
			}
			if (!(reActionTouchColDic_[colName].reActionBase_[num].curMotion != string.Empty) || !(reActionTouchColDic_[colName].reActionBase_[num].curMotion != curAnimeName))
			{
				reActionTouchColDic_[colName].reActionDoNo_ = num;
				return reActionTouchColDic_[colName].reActionBase_[num];
			}
			num2++;
			num++;
		}
		return null;
	}

	public ReactionData find_TouchCol(string colName, int status)
	{
		if (reActionTouchColDic_ == null)
		{
			return null;
		}
		if (!reActionTouchColDic_.ContainsKey(colName))
		{
			return null;
		}
		int count = reActionTouchColDic_[colName].reActionBase_.Count;
		int num = UnityEngine.Random.Range(0, count);
		int num2 = 0;
		while (num2 < count)
		{
			if (num == reActionTouchColDic_[colName].reActionDoNo_)
			{
				num++;
			}
			if (count <= num)
			{
				num = 0;
			}
			if (0 >= reActionTouchColDic_[colName].reActionBase_[num].iTouchStatus || reActionTouchColDic_[colName].reActionBase_[num].iTouchStatus == status)
			{
				reActionTouchColDic_[colName].reActionDoNo_ = num;
				return reActionTouchColDic_[colName].reActionBase_[num];
			}
			num2++;
			num++;
		}
		return null;
	}

	public ReactionData find_TouchCount(string colName)
	{
		if (reActionTouchCountDic_ == null)
		{
			return null;
		}
		if (!reActionTouchCountDic_.ContainsKey(colName))
		{
			return null;
		}
		int count = reActionTouchColDic_[colName].reActionBase_.Count;
		if (count < 1)
		{
			return null;
		}
		reActionTouchCountDic_[colName].iCount++;
		if (reActionTouchCountDic_[colName].reActionBase_[0].iCount == reActionTouchCountDic_[colName].iCount)
		{
			return reActionTouchCountDic_[colName].reActionBase_[0];
		}
		return null;
	}

	public void remove_TouchCol(ReactionData tData)
	{
		if (reActionTouchColDic_ == null || !reActionTouchColDic_.ContainsKey(tData.colname))
		{
			return;
		}
		int count = reActionTouchColDic_[tData.colname].reActionBase_.Count;
		for (int i = 0; i < count; i++)
		{
			if (reActionTouchColDic_[tData.colname].reActionBase_[i] == tData)
			{
				reActionTouchColDic_[tData.colname].reActionBase_.Remove(i);
				if (reActionTouchColDic_[tData.colname].reActionBase_.Count <= 0)
				{
					reActionTouchColDic_.Remove(tData.colname);
				}
				break;
			}
		}
	}

	public void remove_LookCol(ReactionData tData)
	{
		if (reActionLookColDic_ == null || !reActionLookColDic_.ContainsKey(tData.colname))
		{
			return;
		}
		int count = reActionLookColDic_[tData.colname].reActionBase_.Count;
		for (int i = 0; i < count; i++)
		{
			if (reActionLookColDic_[tData.colname].reActionBase_[i] == tData)
			{
				reActionLookColDic_[tData.colname].reActionBase_.Remove(i);
				if (reActionLookColDic_[tData.colname].reActionBase_.Count <= 0)
				{
					reActionLookColDic_.Remove(tData.colname);
				}
				break;
			}
		}
	}

	public void remove_Distance(ReactionData tData)
	{
		if (reActionDistanceDic_ == null || !reActionDistanceDic_.ContainsKey(tData.colname))
		{
			return;
		}
		int count = reActionDistanceDic_[tData.colname].reActionBase_.Count;
		for (int i = 0; i < count; i++)
		{
			if (reActionDistanceDic_[tData.colname].reActionBase_[i] == tData)
			{
				reActionDistanceDic_[tData.colname].reActionBase_.Remove(i);
				if (reActionDistanceDic_[tData.colname].reActionBase_.Count <= 0)
				{
					reActionDistanceDic_.Remove(tData.colname);
				}
				break;
			}
		}
	}
}
