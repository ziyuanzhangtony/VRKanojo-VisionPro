using System;
using System.Collections.Generic;

namespace Utility
{
	public class Enum<T> where T : struct
	{
		public class EnumerateEnum
		{
			public IEnumerator<T> GetEnumerator()
			{
				foreach (T value in Enum.GetValues(typeof(T)))
				{
					yield return value;
				}
			}
		}

		public static bool ContainsKey(string key)
		{
			string[] names = Enum.GetNames(typeof(T));
			foreach (string text in names)
			{
				if (key == text)
				{
					return true;
				}
			}
			return false;
		}

		public static T Cast(string key, bool isErrorCheck = false)
		{
			if (isErrorCheck && !ContainsKey(key))
			{
				Debug.LogError("enumの変換に失敗しました : " + key);
				return Cast(int.MaxValue);
			}
			return (T)Enum.Parse(typeof(T), key);
		}

		public static T Cast(int no, bool isErrorCheck = false)
		{
			Type typeFromHandle = typeof(T);
			if (isErrorCheck && !Enum.IsDefined(typeFromHandle, no))
			{
				Debug.LogError("enumの変換に失敗しました : " + no);
				no = int.MaxValue;
			}
			return (T)Enum.ToObject(typeFromHandle, no);
		}

		public static int Length()
		{
			return Enum.GetValues(typeof(T)).Length;
		}

		public static EnumerateEnum Enumerate()
		{
			return new EnumerateEnum();
		}
	}
}
