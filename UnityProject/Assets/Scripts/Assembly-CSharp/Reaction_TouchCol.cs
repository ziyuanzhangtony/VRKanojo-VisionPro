using System;
using System.Collections.Generic;

[Serializable]
public class Reaction_TouchCol
{
	public int dataNum;

	public Dictionary<int, ReactionData> reActionBase_ = new Dictionary<int, ReactionData>();

	public int reActionDoNo_ = -1;
}
