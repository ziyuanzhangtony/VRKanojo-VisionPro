using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace GmaeManager
{
	public sealed class Game : Singleton<Game>
	{
		public class LessonInfo
		{
			public string lessonName;

			public int category_;

			public int no_;

			public string apath_;

			public string afile_;
		}

		public class StoryList
		{
			public int no;

			public string assetPath;

			public string fileName;

			public string fileNo;

			public string title;

			public float posX;

			public float posY;
		}

		public struct CustomSceneInfo
		{
			public string prevScene;

			public byte type;

			public bool isFemale;

			public string file;
		}

		private const string savePath = "save";

		private const string saveName = "save.dat";

		private const int saveVer = 100;

		public int playCount;

		private string playDateTime;

		public bool isHintMode;

		public bool isStartMainFlag;

		public bool isEnding;

		public bool isEndingMode = true;

		public int changeClothCount;

		public int yesCount;

		public int noCount;

		public Dictionary<int, int> allHInfo = new Dictionary<int, int>();

		public int kissCount;

		public int outSonyuCount;

		public int inSonyuCount;

		public int sameSonyuCount;

		public int femaleSonyuCount;

		public int outHoushiCount;

		public int inHoushiCount;

		public int inOutHoushiCount;

		public int femaleAibuCount;

		public int touchOppaiCount;

		public int touchHipCount;

		public int touchFaceCount;

		public bool isFirst = true;

		public bool isKiss;

		public bool isAibu;

		public bool isHoushi;

		public bool isSonyu;

		public int beforeCategory;

		public int beforeAction;

		public int sameHPlayCount;

		public int beforeFinishStatus;

		public int beforePeakPoint;

		public bool isFan;

		public Dictionary<string, byte> storyPlayDict_ = new Dictionary<string, byte>();

		public Dictionary<string, byte> interactivePlayDict_ = new Dictionary<string, byte>();

		public Dictionary<int, List<LessonInfo>> lessonDict_ = new Dictionary<int, List<LessonInfo>>();

		public int pageMax;

		public Dictionary<int, StoryList> storyListDict_ = new Dictionary<int, StoryList>();

		public Dictionary<int, StoryList> interactiveListDict_ = new Dictionary<int, StoryList>();

		public Dictionary<int, byte> customIDInfo = new Dictionary<int, byte>();

		public CustomSceneInfo customSceneInfo;

		public static string DataPath
		{
			get
			{
				return UserData.Path + "save" + '/' + "save.dat";
			}
		}

		public string MalePath
		{
			get
			{
				return UserData.Path + "chara/male/ill_male.png";
			}
		}

		public static string SaveDataPath
		{
			get
			{
				return UserData.Path + "save" + '/' + "save.dat";
			}
		}

		public void AddCustomID(string IDStr, byte flags = 1)
		{
			string[] array = IDStr.Split('/');
			string[] array2 = array;
			foreach (string s in array2)
			{
				int key = int.Parse(s);
				byte value = 0;
				if (customIDInfo.TryGetValue(key, out value))
				{
					if (value < flags)
					{
						customIDInfo[key] = flags;
					}
				}
				else
				{
					customIDInfo.Add(key, flags);
				}
			}
		}

		public void AddCustomID(int id, byte flags = 1)
		{
			byte value = 0;
			if (customIDInfo.TryGetValue(id, out value))
			{
				if (value < flags)
				{
					customIDInfo[id] = flags;
				}
			}
			else
			{
				customIDInfo.Add(id, flags);
			}
		}

		public byte CheckCustomID(int id)
		{
			byte value = 0;
			customIDInfo.TryGetValue(id, out value);
			return value;
		}

		public void SetCustomSceneInfo(string _prev, byte _type, bool _isFemale, string _file)
		{
			customSceneInfo.prevScene = _prev;
			customSceneInfo.type = _type;
			customSceneInfo.isFemale = _isFemale;
			customSceneInfo.file = _file;
		}

		public string CheckDateTime()
		{
			string empty = string.Empty;
			empty = DateTime.Now.Year.ToString("0000");
			empty += DateTime.Now.Month.ToString("00");
			empty += DateTime.Now.Day.ToString("00");
			empty += DateTime.Now.Hour.ToString("00");
			empty += DateTime.Now.Minute.ToString("00");
			return empty + DateTime.Now.Second.ToString("00");
		}

		public void Save()
		{
			string path = UserData.Create("save") + "save.dat";
			using (FileStream output = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8))
				{
					binaryWriter.Write(100);
					binaryWriter.Write(playCount);
					binaryWriter.Write(playDateTime);
					binaryWriter.Write(isHintMode);
					binaryWriter.Write(isStartMainFlag);
					binaryWriter.Write(isEnding);
					binaryWriter.Write(isEndingMode);
					binaryWriter.Write(changeClothCount);
					binaryWriter.Write(yesCount);
					binaryWriter.Write(noCount);
					binaryWriter.Write(kissCount);
					binaryWriter.Write(outSonyuCount);
					binaryWriter.Write(inSonyuCount);
					binaryWriter.Write(sameSonyuCount);
					binaryWriter.Write(femaleSonyuCount);
					binaryWriter.Write(outHoushiCount);
					binaryWriter.Write(inHoushiCount);
					binaryWriter.Write(inOutHoushiCount);
					binaryWriter.Write(femaleAibuCount);
					binaryWriter.Write(touchOppaiCount);
					binaryWriter.Write(touchHipCount);
					binaryWriter.Write(touchFaceCount);
					binaryWriter.Write(isFirst);
					binaryWriter.Write(isKiss);
					binaryWriter.Write(isAibu);
					binaryWriter.Write(isHoushi);
					binaryWriter.Write(isSonyu);
					binaryWriter.Write(beforeCategory);
					binaryWriter.Write(beforeAction);
					binaryWriter.Write(sameHPlayCount);
					binaryWriter.Write(allHInfo.Count);
					foreach (KeyValuePair<int, int> item in allHInfo)
					{
						binaryWriter.Write(item.Key);
						binaryWriter.Write(item.Value);
					}
					binaryWriter.Write(storyPlayDict_.Count);
					foreach (KeyValuePair<string, byte> item2 in storyPlayDict_)
					{
						binaryWriter.Write(item2.Key);
						binaryWriter.Write(item2.Value);
					}
					binaryWriter.Write(interactivePlayDict_.Count);
					foreach (KeyValuePair<string, byte> item3 in interactivePlayDict_)
					{
						binaryWriter.Write(item3.Key);
						binaryWriter.Write(item3.Value);
					}
					binaryWriter.Write(customIDInfo.Count);
					foreach (KeyValuePair<int, byte> item4 in customIDInfo)
					{
						binaryWriter.Write(item4.Key);
						binaryWriter.Write(item4.Value);
					}
				}
			}
		}

		public void Load()
		{
			string path = UserData.Path + "save" + '/' + "save.dat";
			if (!File.Exists(path))
			{
				return;
			}
			using (FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using (BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8))
				{
					int num = binaryReader.ReadInt32();
					int num2 = 0;
					playCount = binaryReader.ReadInt32();
					playDateTime = binaryReader.ReadString();
					isHintMode = binaryReader.ReadBoolean();
					isStartMainFlag = binaryReader.ReadBoolean();
					isEnding = binaryReader.ReadBoolean();
					isEndingMode = binaryReader.ReadBoolean();
					changeClothCount = binaryReader.ReadInt32();
					yesCount = binaryReader.ReadInt32();
					noCount = binaryReader.ReadInt32();
					kissCount = binaryReader.ReadInt32();
					outSonyuCount = binaryReader.ReadInt32();
					inSonyuCount = binaryReader.ReadInt32();
					sameSonyuCount = binaryReader.ReadInt32();
					femaleSonyuCount = binaryReader.ReadInt32();
					outHoushiCount = binaryReader.ReadInt32();
					inHoushiCount = binaryReader.ReadInt32();
					inOutHoushiCount = binaryReader.ReadInt32();
					femaleAibuCount = binaryReader.ReadInt32();
					touchOppaiCount = binaryReader.ReadInt32();
					touchHipCount = binaryReader.ReadInt32();
					touchFaceCount = binaryReader.ReadInt32();
					isFirst = binaryReader.ReadBoolean();
					isKiss = binaryReader.ReadBoolean();
					isAibu = binaryReader.ReadBoolean();
					isHoushi = binaryReader.ReadBoolean();
					isSonyu = binaryReader.ReadBoolean();
					beforeCategory = binaryReader.ReadInt32();
					beforeAction = binaryReader.ReadInt32();
					sameHPlayCount = binaryReader.ReadInt32();
					num2 = binaryReader.ReadInt32();
					for (int i = 0; i < num2; i++)
					{
						int key = binaryReader.ReadInt32();
						int num3 = binaryReader.ReadInt32();
						int value = 0;
						if (allHInfo.TryGetValue(key, out value))
						{
							if (value < num3)
							{
								allHInfo[key] = num3;
							}
						}
						else
						{
							allHInfo.Add(key, num3);
						}
					}
					num2 = binaryReader.ReadInt32();
					for (int j = 0; j < num2; j++)
					{
						string key2 = binaryReader.ReadString();
						byte b = binaryReader.ReadByte();
						byte value2 = 0;
						if (storyPlayDict_.TryGetValue(key2, out value2))
						{
							if (value2 < b)
							{
								storyPlayDict_[key2] = b;
							}
						}
						else
						{
							storyPlayDict_.Add(key2, b);
						}
					}
					num2 = binaryReader.ReadInt32();
					for (int k = 0; k < num2; k++)
					{
						string key3 = binaryReader.ReadString();
						byte b2 = binaryReader.ReadByte();
						byte value3 = 0;
						if (interactivePlayDict_.TryGetValue(key3, out value3))
						{
							if (value3 < b2)
							{
								interactivePlayDict_[key3] = b2;
							}
						}
						else
						{
							interactivePlayDict_.Add(key3, b2);
						}
					}
					if (100 > num)
					{
						return;
					}
					num2 = binaryReader.ReadInt32();
					for (int l = 0; l < num2; l++)
					{
						int key4 = binaryReader.ReadInt32();
						byte b3 = binaryReader.ReadByte();
						byte value4 = 0;
						if (customIDInfo.TryGetValue(key4, out value4))
						{
							if (value4 < b3)
							{
								customIDInfo[key4] = b3;
							}
						}
						else
						{
							customIDInfo.Add(key4, b3);
						}
					}
				}
			}
		}

		public bool CheckSaveData()
		{
			return File.Exists(SaveDataPath);
		}

		public void InitData()
		{
			if (customIDInfo == null)
			{
				customIDInfo = new Dictionary<int, byte>();
			}
			else
			{
				customIDInfo.Clear();
			}
			if (allHInfo == null)
			{
				allHInfo = new Dictionary<int, int>();
			}
			else
			{
				allHInfo.Clear();
			}
			if (storyPlayDict_ == null)
			{
				storyPlayDict_ = new Dictionary<string, byte>();
			}
			else
			{
				storyPlayDict_.Clear();
			}
			if (interactivePlayDict_ == null)
			{
				interactivePlayDict_ = new Dictionary<string, byte>();
			}
			else
			{
				interactivePlayDict_.Clear();
			}
			playCount = 0;
			playDateTime = string.Empty;
			isHintMode = false;
			isStartMainFlag = false;
			isEnding = false;
			isEndingMode = true;
			changeClothCount = 0;
			yesCount = 0;
			noCount = 0;
			kissCount = 0;
			outSonyuCount = 0;
			inSonyuCount = 0;
			sameSonyuCount = 0;
			femaleSonyuCount = 0;
			outHoushiCount = 0;
			inHoushiCount = 0;
			inOutHoushiCount = 0;
			femaleAibuCount = 0;
			touchOppaiCount = 0;
			touchHipCount = 0;
			touchFaceCount = 0;
			isFirst = true;
			isKiss = false;
			isAibu = false;
			isHoushi = false;
			isSonyu = false;
			beforeCategory = -1;
			beforeAction = -1;
			sameHPlayCount = 0;
			beforeFinishStatus = 0;
			beforePeakPoint = 0;
			isFan = false;
			StoryListLoad();
			InteractiveListLoad();
			LoadLessonList();
		}

		public void ALLClearData()
		{
			isStartMainFlag = true;
			isEnding = true;
			kissCount = 0;
			outSonyuCount = 0;
			inSonyuCount = 0;
			sameSonyuCount = 0;
			femaleSonyuCount = 0;
			outHoushiCount = 0;
			inHoushiCount = 0;
			inOutHoushiCount = 0;
			femaleAibuCount = 0;
			touchOppaiCount = 0;
			touchHipCount = 0;
			touchFaceCount = 0;
			isFirst = false;
			isKiss = true;
			isAibu = true;
			isHoushi = true;
			isSonyu = true;
			foreach (KeyValuePair<int, StoryList> item in storyListDict_)
			{
				string key = item.Value.fileName + "_" + item.Value.fileNo;
				storyPlayDict_[key] = 1;
			}
			foreach (KeyValuePair<int, StoryList> item2 in interactiveListDict_)
			{
				string key2 = item2.Value.fileName + "_" + item2.Value.fileNo;
				interactivePlayDict_[key2] = 1;
			}
			if (allHInfo == null)
			{
				allHInfo = new Dictionary<int, int>();
			}
			else
			{
				allHInfo.Clear();
			}
			foreach (KeyValuePair<int, List<LessonInfo>> item3 in lessonDict_)
			{
				for (int i = 0; i < item3.Value.Count; i++)
				{
					int key3 = item3.Value[i].category_ * 10 + item3.Value[i].no_;
					allHInfo[key3] = 1;
				}
			}
		}

		public void ALLScenarioData()
		{
			foreach (KeyValuePair<int, StoryList> item in storyListDict_)
			{
				string key = item.Value.fileName + "_" + item.Value.fileNo;
				storyPlayDict_[key] = 1;
			}
		}

		public void ALLInteraciveData()
		{
			foreach (KeyValuePair<int, StoryList> item in interactiveListDict_)
			{
				string key = item.Value.fileName + "_" + item.Value.fileNo;
				interactivePlayDict_[key] = 1;
			}
		}

		public void HCountChangeData()
		{
			foreach (KeyValuePair<int, List<LessonInfo>> item in lessonDict_)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					int num = item.Value[i].category_ * 10 + item.Value[i].no_;
					Dictionary<int, int> dictionary2;
					Dictionary<int, int> dictionary = (dictionary2 = allHInfo);
					int key2;
					int key = (key2 = num);
					key2 = dictionary2[key2];
					dictionary[key] = key2 + 1;
					if (2 < allHInfo[num])
					{
						allHInfo[num] = 0;
					}
				}
			}
		}

		public void PlusSetHFlag()
		{
			if (beforeCategory != -1)
			{
				int num = beforeCategory * 10 + beforeAction;
				if (allHInfo.ContainsKey(num))
				{
					Dictionary<int, int> dictionary2;
					Dictionary<int, int> dictionary = (dictionary2 = allHInfo);
					int key2;
					int key = (key2 = num);
					key2 = dictionary2[key2];
					dictionary[key] = key2 + 1;
				}
				else
				{
					allHInfo[num] = 1;
				}
			}
		}

		private void LoadLessonList()
		{
			List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("list/lesson/");
			for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
			{
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset(assetBundleNameListFromPath[i], typeof(TextAsset));
				if (assetBundleLoadAssetOperation == null)
				{
					string message = "読み込みエラー\r\nassetBundleName：" + assetBundleNameListFromPath[i];
					Debug.LogWarning(message);
				}
				else
				{
					if (assetBundleLoadAssetOperation.IsEmpty())
					{
						continue;
					}
					TextAsset[] allAssets = assetBundleLoadAssetOperation.GetAllAssets<TextAsset>();
					if (allAssets == null || allAssets.Length == 0)
					{
						string message2 = "リストがない\r\nassetBundleName：" + assetBundleNameListFromPath[i];
						Debug.LogWarning(message2);
						continue;
					}
					int num = 0;
					lessonDict_[num] = new List<LessonInfo>();
					TextAsset[] array = allAssets;
					foreach (TextAsset textAsset in array)
					{
						string[,] data;
						YS_Assist.GetListString(textAsset.text, out data);
						int length = data.GetLength(0);
						int length2 = data.GetLength(1);
						if (length != 0 && length2 != 0)
						{
							LessonInfo lessonInfo = new LessonInfo();
							lessonInfo.lessonName = data[0, 0];
							int.TryParse(data[0, 1], out lessonInfo.category_);
							int.TryParse(data[0, 2], out lessonInfo.no_);
							lessonInfo.apath_ = data[0, 3];
							lessonInfo.afile_ = data[0, 4];
							lessonDict_[num].Add(lessonInfo);
							if (0 < lessonDict_[num].Count)
							{
								num++;
								lessonDict_[num] = new List<LessonInfo>();
							}
						}
					}
					pageMax = num;
				}
			}
			foreach (KeyValuePair<int, List<LessonInfo>> item in lessonDict_)
			{
				for (int k = 0; k < item.Value.Count; k++)
				{
					int key = item.Value[k].category_ * 10 + item.Value[k].no_;
					allHInfo[key] = 0;
				}
			}
		}

		private void StoryListLoad()
		{
			if (storyListDict_ == null)
			{
				storyListDict_ = new Dictionary<int, StoryList>();
			}
			else
			{
				storyListDict_.Clear();
			}
			List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("list/vk/");
			for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
			{
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset(assetBundleNameListFromPath[i], typeof(TextAsset));
				if (assetBundleLoadAssetOperation == null)
				{
					string message = "読み込みエラー\r\nassetBundleName：" + assetBundleNameListFromPath[i];
					Debug.LogWarning(message);
				}
				else
				{
					if (assetBundleLoadAssetOperation.IsEmpty())
					{
						continue;
					}
					TextAsset[] allAssets = assetBundleLoadAssetOperation.GetAllAssets<TextAsset>();
					if (allAssets == null || allAssets.Length == 0)
					{
						string message2 = "リストがない\r\nassetBundleName：" + assetBundleNameListFromPath[i];
						Debug.LogWarning(message2);
						continue;
					}
					TextAsset[] array = allAssets;
					foreach (TextAsset textAsset in array)
					{
						if (textAsset.name.Contains("vk_storylist_"))
						{
							if (textAsset.text == string.Empty)
							{
								return;
							}
							string[,] data;
							GlobalMethod.GetListString(textAsset.text, out data);
							int num = data.Length / 7;
							for (int k = 0; k < num; k++)
							{
								int num2 = int.Parse(data[k, 0]);
								storyListDict_[num2] = new StoryList();
								storyListDict_[num2].no = num2;
								storyListDict_[num2].assetPath = data[k, 1];
								storyListDict_[num2].fileName = data[k, 2];
								storyListDict_[num2].fileNo = data[k, 3];
								storyListDict_[num2].title = data[k, 4];
								storyListDict_[num2].posX = float.Parse(data[k, 5]);
								storyListDict_[num2].posY = float.Parse(data[k, 6]);
							}
						}
					}
					AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
				}
			}
			foreach (KeyValuePair<int, StoryList> item in storyListDict_)
			{
				string key = item.Value.fileName + "_" + item.Value.fileNo;
				storyPlayDict_[key] = 0;
			}
		}

		private void InteractiveListLoad()
		{
			if (interactiveListDict_ == null)
			{
				interactiveListDict_ = new Dictionary<int, StoryList>();
			}
			else
			{
				interactiveListDict_.Clear();
			}
			List<string> assetBundleNameListFromPath = CommonLib.GetAssetBundleNameListFromPath("list/vk/");
			for (int i = 0; i < assetBundleNameListFromPath.Count; i++)
			{
				AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = AssetBundleManager.LoadAllAsset(assetBundleNameListFromPath[i], typeof(TextAsset));
				if (assetBundleLoadAssetOperation == null)
				{
					string message = "読み込みエラー\r\nassetBundleName：" + assetBundleNameListFromPath[i];
					Debug.LogWarning(message);
				}
				else
				{
					if (assetBundleLoadAssetOperation.IsEmpty())
					{
						continue;
					}
					TextAsset[] allAssets = assetBundleLoadAssetOperation.GetAllAssets<TextAsset>();
					if (allAssets == null || allAssets.Length == 0)
					{
						string message2 = "リストがない\r\nassetBundleName：" + assetBundleNameListFromPath[i];
						Debug.LogWarning(message2);
						continue;
					}
					TextAsset[] array = allAssets;
					foreach (TextAsset textAsset in array)
					{
						if (textAsset.name.Contains("vk_interactivelist_"))
						{
							if (textAsset.text == string.Empty)
							{
								return;
							}
							string[,] data;
							GlobalMethod.GetListString(textAsset.text, out data);
							int num = data.Length / 7;
							for (int k = 0; k < num; k++)
							{
								int num2 = int.Parse(data[k, 0]);
								interactiveListDict_[num2] = new StoryList();
								interactiveListDict_[num2].no = num2;
								interactiveListDict_[num2].assetPath = data[k, 1];
								interactiveListDict_[num2].fileName = data[k, 2];
								interactiveListDict_[num2].fileNo = data[k, 3];
								interactiveListDict_[num2].title = data[k, 4];
								interactiveListDict_[num2].posX = float.Parse(data[k, 5]);
								interactiveListDict_[num2].posY = float.Parse(data[k, 6]);
							}
						}
					}
					AssetBundleManager.UnloadAssetBundle(assetBundleNameListFromPath[i]);
				}
			}
			foreach (KeyValuePair<int, StoryList> item in interactiveListDict_)
			{
				string key = item.Value.fileName + "_" + item.Value.fileNo;
				interactivePlayDict_[key] = 0;
			}
		}

		protected override void Awake()
		{
			if (CheckInstance())
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				InitData();
				Load();
				playDateTime = CheckDateTime();
			}
		}

		private void OnApplicationQuit()
		{
			Save();
		}
	}
}
