using System;
using System.Collections.Generic;
using UnityEngine;

public class MapInfoData : ScriptableObject
{
	[Serializable]
	public class Param
	{
		public int No;

		public string Name;

		public string assetPath;

		public string file;
	}

	public List<Param> param = new List<Param>();
}
