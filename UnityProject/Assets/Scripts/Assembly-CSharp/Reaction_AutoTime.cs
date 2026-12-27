using System;
using System.Collections.Generic;

[Serializable]
public class Reaction_AutoTime
{
	public float fTime;

	public int iType;

	public int dataNum;

	public Dictionary<int, ReactionData> reActionBase_ = new Dictionary<int, ReactionData>();
}
