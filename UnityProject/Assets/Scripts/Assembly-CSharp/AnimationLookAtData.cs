using System;
using System.Collections.Generic;
using UnityEngine;

public class AnimationLookAtData : ScriptableObject
{
	[Serializable]
	public class Info
	{
		public string name = string.Empty;

		public int eyes;

		public int neck;
	}

	public List<Info> param = new List<Info>();
}
