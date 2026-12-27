using System;
using System.Collections.Generic;
using UnityEngine;

public class EasySettingData : ScriptableObject
{
	[Serializable]
	public class Param
	{
		public int No;

		public bool[] Effect;

		public Param(int _no)
		{
			No = _no;
			Effect = new bool[13];
		}
	}

	public List<Param> param = new List<Param>();
}
