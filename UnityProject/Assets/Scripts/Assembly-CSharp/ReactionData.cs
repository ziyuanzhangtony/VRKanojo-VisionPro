using System;

[Serializable]
public class ReactionData
{
	public ReactionType iType;

	public bool bUsedFlag;

	public string ABPath = string.Empty;

	public string playName = string.Empty;

	public string playVoice = string.Empty;

	public string playMotion = string.Empty;

	public string curMotion = string.Empty;

	public string colname = string.Empty;

	public int iTouchStatus;

	public int iCount;

	public float fVoiceWaitTime;

	public float fMotionWaitTime;
}
