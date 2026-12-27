using System;
using System.Collections.Generic;

[Serializable]
public class Reaction_TouchCount
{
	public int dataNum;

	public int iCount;

	public Dictionary<int, ReactionData> reActionBase_ = new Dictionary<int, ReactionData>();

	public int reActionDoNo_ = -1;
}
