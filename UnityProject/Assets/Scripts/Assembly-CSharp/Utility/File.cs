using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;

namespace Utility
{
	public static class File
	{
		public static string[] Gets(string filePath, string searchFile)
		{
			List<string> list = new List<string>();
			if (Directory.Exists(filePath))
			{
				string[] directories = Directory.GetDirectories(filePath);
				foreach (string path in directories)
				{
					list.AddRange(Directory.GetFiles(path, searchFile));
				}
			}
			return list.ToArray();
		}

		public static void GetAllFiles(string folder, string searchPattern, ref List<string> files)
		{
			files.AddRange(Directory.GetFiles(folder, searchPattern));
			string[] directories = Directory.GetDirectories(folder);
			foreach (string folder2 in directories)
			{
				GetAllFiles(folder2, searchPattern, ref files);
			}
		}

		public static string ConvertPath(string path)
		{
			return path.Replace("\\", "/");
		}

		public static object LoadFromBinaryFile(string path)
		{
			object obj = null;
			using (FileStream serializationStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				return binaryFormatter.Deserialize(serializationStream);
			}
		}

		public static void SaveToBinaryFile(object obj, string path)
		{
			using (FileStream serializationStream = new FileStream(path, FileMode.Create, FileAccess.Write))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(serializationStream, obj);
			}
		}

		public static bool OpenRead(string filePath, Action<FileStream> act)
		{
			if (!System.IO.File.Exists(filePath))
			{
				return false;
			}
			using (FileStream obj = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				act(obj);
			}
			return true;
		}

		public static void OpenWrite(string filePath, bool isAppend, Action<FileStream> act)
		{
			using (FileStream obj = new FileStream(filePath, (!isAppend) ? FileMode.Create : FileMode.Append))
			{
				act(obj);
			}
		}

		public static bool Read(string filePath, Action<StreamReader> act)
		{
			return OpenRead(filePath, (FileStream fs) =>
			{
				using (StreamReader obj = new StreamReader(fs))
				{
					act(obj);
				}
			});
		}

		public static void Write(string filePath, bool isAppend, Action<StreamWriter> act)
		{
			OpenWrite(filePath, isAppend, (FileStream fs) =>
			{
				using (StreamWriter obj = new StreamWriter(fs))
				{
					act(obj);
				}
			});
		}

		public static bool ReadCrypto(string filePath, Action<BinaryReader> act)
		{
			return OpenRead(filePath, (FileStream fs) =>
			{
				TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
				CryptoAssist cryptoAssist = new CryptoAssist();
				using (CryptoStream input = new CryptoStream(fs, tripleDESCryptoServiceProvider.CreateDecryptor(cryptoAssist.Key, cryptoAssist.IV), CryptoStreamMode.Read))
				{
					using (BinaryReader obj = new BinaryReader(input, Encoding.UTF8))
					{
						act(obj);
					}
				}
			});
		}

		public static void WriteCrypto(string filePath, bool isAppend, Action<BinaryWriter> act)
		{
			OpenWrite(filePath, isAppend, (FileStream fs) =>
			{
				TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
				CryptoAssist cryptoAssist = new CryptoAssist();
				using (CryptoStream output = new CryptoStream(fs, tripleDESCryptoServiceProvider.CreateEncryptor(cryptoAssist.Key, cryptoAssist.IV), CryptoStreamMode.Write))
				{
					using (BinaryWriter obj = new BinaryWriter(output, Encoding.UTF8))
					{
						act(obj);
					}
				}
			});
		}
	}
}
