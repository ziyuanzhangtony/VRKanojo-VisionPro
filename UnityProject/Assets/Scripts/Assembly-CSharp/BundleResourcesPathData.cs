using System;
using System.Collections.Generic;
using UnityEngine;

public class BundleResourcesPathData : ScriptableObject
{
	[Serializable]
	public class Param
	{
		public int No;

		public string AssetBundlePath;

		public string ResourcesPath;
	}

	public List<Param> param = new List<Param>();
}
