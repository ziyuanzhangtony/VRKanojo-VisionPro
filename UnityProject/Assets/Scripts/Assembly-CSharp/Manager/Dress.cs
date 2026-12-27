using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Manager
{
	public sealed class Dress : Singleton<Dress>
	{
		private const string _Path = "dress";

		private const string _Name = "dress.dat";

		private const int dressVer = 100;

		public Dictionary<int, int> clothIDInfo = new Dictionary<int, int>();

		public Dictionary<int, int> accIDInfo = new Dictionary<int, int>();

		public Dictionary<int, string> accParentKeyInfo = new Dictionary<int, string>();

		public static string DataPath
		{
			get
			{
				return UserData.Path + "dress" + '/' + "dress.dat";
			}
		}

		public void Save()
		{
			string path = UserData.Create("dress") + "dress.dat";
			using (FileStream output = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8))
				{
					binaryWriter.Write(100);
					binaryWriter.Write(clothIDInfo.Count);
					foreach (KeyValuePair<int, int> item in clothIDInfo)
					{
						binaryWriter.Write(item.Key);
						binaryWriter.Write(item.Value);
					}
					binaryWriter.Write(accIDInfo.Count);
					foreach (KeyValuePair<int, int> item2 in accIDInfo)
					{
						binaryWriter.Write(item2.Key);
						binaryWriter.Write(item2.Value);
					}
					binaryWriter.Write(accParentKeyInfo.Count);
					foreach (KeyValuePair<int, string> item3 in accParentKeyInfo)
					{
						binaryWriter.Write(item3.Key);
						binaryWriter.Write(item3.Value);
					}
				}
			}
		}

		public void Load()
		{
			string path = UserData.Path + "dress" + '/' + "dress.dat";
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
					num2 = binaryReader.ReadInt32();
					for (int i = 0; i < num2; i++)
					{
						int key = binaryReader.ReadInt32();
						int value = binaryReader.ReadInt32();
						int value2 = 0;
						if (clothIDInfo.TryGetValue(key, out value2))
						{
							clothIDInfo[key] = value;
						}
						else
						{
							clothIDInfo.Add(key, value);
						}
					}
					num2 = binaryReader.ReadInt32();
					for (int j = 0; j < num2; j++)
					{
						int key2 = binaryReader.ReadInt32();
						int value3 = binaryReader.ReadInt32();
						int value4 = 0;
						if (accIDInfo.TryGetValue(key2, out value4))
						{
							accIDInfo[key2] = value3;
						}
						else
						{
							accIDInfo.Add(key2, value3);
						}
					}
					num2 = binaryReader.ReadInt32();
					for (int k = 0; k < num2; k++)
					{
						int key3 = binaryReader.ReadInt32();
						string value5 = binaryReader.ReadString();
						string value6;
						if (accParentKeyInfo.TryGetValue(key3, out value6))
						{
							accParentKeyInfo[key3] = value5;
						}
						else
						{
							accParentKeyInfo.Add(key3, value5);
						}
					}
				}
			}
		}

		public bool CheckSaveData()
		{
			return File.Exists(DataPath);
		}

		public void InitData()
		{
			if (clothIDInfo == null)
			{
				clothIDInfo = new Dictionary<int, int>();
			}
			else
			{
				clothIDInfo.Clear();
			}
			clothIDInfo[0] = 1;
			clothIDInfo[1] = 1;
			clothIDInfo[2] = 1;
			clothIDInfo[3] = 1;
			clothIDInfo[9] = 6;
			if (accIDInfo == null)
			{
				accIDInfo = new Dictionary<int, int>();
			}
			else
			{
				accIDInfo.Clear();
			}
			accIDInfo[4] = 0;
			accIDInfo[10] = 0;
			if (accParentKeyInfo == null)
			{
				accParentKeyInfo = new Dictionary<int, string>();
			}
			else
			{
				accParentKeyInfo.Clear();
			}
			accParentKeyInfo[4] = "AP_Chest";
			accParentKeyInfo[10] = "AP_Wrist_L";
		}

		protected override void Awake()
		{
			if (CheckInstance())
			{
				Object.DontDestroyOnLoad(base.gameObject);
				InitData();
				Load();
			}
		}

		private void OnApplicationQuit()
		{
			Save();
		}
	}
}
