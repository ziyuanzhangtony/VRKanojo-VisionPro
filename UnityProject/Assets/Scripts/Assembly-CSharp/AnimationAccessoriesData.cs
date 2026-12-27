using System;
using System.Collections.Generic;
using UnityEngine;

public class AnimationAccessoriesData : ScriptableObject
{
	[Serializable]
	public class File
	{
		public string asset = string.Empty;

		public string file = string.Empty;

		public string parent = string.Empty;
	}

	[Serializable]
	public class Info
	{
		public string name = string.Empty;

		public List<File> list = new List<File>();
	}

	public List<Info> param = new List<Info>();
}
