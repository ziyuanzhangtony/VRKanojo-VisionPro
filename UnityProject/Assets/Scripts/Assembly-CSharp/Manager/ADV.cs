using System;
using System.Collections.Generic;
using UnityEngine;

namespace Manager
{
	public sealed class ADV : Singleton<ADV>
	{
		public class FileInfo
		{
			public string assetbundle = string.Empty;

			public string file = string.Empty;

			public void Empty()
			{
				assetbundle = string.Empty;
				file = string.Empty;
			}
		}

		public enum GenerationTiming
		{
			GT_BEFORE = 0,
			GT_SELECT = 1,
			GT_AFTER = 2,
			GT_ASK = 3
		}

		public class EventConditionInfo
		{
			public int no;

			public string name;

			public GenerationTiming timing;

			public bool getawayAfter;

			public int isFirst;

			public int[] micturition;

			public int[] sleepiness;

			public int[] dirt;

			public int[] frustration;

			public int[][] state = new int[5][];

			public int eventProbability;

			public int eventNo;

			public int fade;

			public int priority;

			public FileInfo camera = new FileInfo();

			public FileInfo bgm = new FileInfo();
		}

		public class AnimeInfo : FileInfo
		{
			public int no;
		}

		public class AccessoriesInfo : FileInfo
		{
			public string parent = string.Empty;
		}

		public class ScenarioInfo : FileInfo
		{
		}

		public class PositionInfo
		{
			public FileInfo camera = new FileInfo();

			public FileInfo chara = new FileInfo();
		}

		[Serializable]
		public class FacialExpressionInfo
		{
			public int eyes;

			public float eyesWidth = 1f;

			public int mouth;

			public int tearsLv;

			public float cheek;

			public bool highlight = true;
		}

		[Serializable]
		public class AnimeLookAtInfo
		{
			public int eyes;

			public int neck;
		}

		public string assetbundleBaseNo = "00";

		public string assetbundle = string.Empty;

		public string file = string.Empty;

		public string fileNo = string.Empty;

		public string nextAssetbundle = string.Empty;

		public string nextFile = string.Empty;

		public string nextFileNo = string.Empty;

		public string interactiveAssetbundleVerID = "00";

		public string interactiveAssetbundle = string.Empty;

		public string interactiveFile = string.Empty;

		public string interactiveFileNo = string.Empty;

		public string charFile = string.Empty;

		public bool isCharaLoad = true;

		public int charType = -1;

		public float voicePitch = 1f;

		public string charName = string.Empty;

		public FileInfo designatedBGM = new FileInfo();

		public bool isBGMUse = true;

		public bool isContinuity;

		public int continuityFade = 1;

		public bool isPrivateEvents;

		public bool isResetInternalParameter;

		public List<EventConditionInfo> eventConditionInfo = new List<EventConditionInfo>();

		public Dictionary<int, AnimeInfo> animeInfo = new Dictionary<int, AnimeInfo>();

		public Dictionary<int, Dictionary<string, List<AccessoriesInfo>>> accessoriesInfo = new Dictionary<int, Dictionary<string, List<AccessoriesInfo>>>();

		public Dictionary<int, Dictionary<int, ScenarioInfo>> scenarioInfo = new Dictionary<int, Dictionary<int, ScenarioInfo>>();

		public Dictionary<int, ScenarioInfo> naviScenarioInfo = new Dictionary<int, ScenarioInfo>();

		public Dictionary<int, PositionInfo> positionInfo = new Dictionary<int, PositionInfo>();

		public Dictionary<int, FileInfo> cameraInfo = new Dictionary<int, FileInfo>();

		public Dictionary<int, Dictionary<string, AnimeLookAtInfo>> animeLookAtInfo = new Dictionary<int, Dictionary<string, AnimeLookAtInfo>>();

		protected override void Awake()
		{
			if (CheckInstance())
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}
	}
}
