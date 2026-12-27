using System;
using System.Collections.Generic;
using UnityEngine;

public class HelpInfoData : ScriptableObject
{
	[Serializable]
	public class Param
	{
		public int No;

		public string Name;

		public string Text;
	}

	public List<Param> param = new List<Param>();
}
