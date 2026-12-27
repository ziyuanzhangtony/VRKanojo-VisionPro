using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utility
{
	public static class String
	{
		public static string RemoveExtension(this string self)
		{
			return self.Substring(0, self.LastIndexOf("."));
		}

		public static string SetExtension(this string self, string extension)
		{
			return self.Substring(0, self.LastIndexOf(".")) + "." + extension;
		}

		public static string RemoveNewLine(this string self)
		{
			return self.Replace("\r", string.Empty).Replace("\n", string.Empty);
		}

		public static bool Compare(this string self, string str, bool ignoreCase = false)
		{
			return string.Compare(self, str, ignoreCase) == 0;
		}

		public static bool Compare(this string self, string str, StringComparison comparison)
		{
			return string.Compare(self, str, comparison) == 0;
		}

		public static bool CompareParts(this string self, string str, bool ignoreCase = false)
		{
			return ignoreCase ? (self.IndexOf(str, StringComparison.OrdinalIgnoreCase) != -1) : (self.IndexOf(str) != -1);
		}

		public static bool CompareParts(this string self, string str, StringComparison comparison)
		{
			return self.IndexOf(str, comparison) != -1;
		}

		public static string[] LastStringEmptyRemove(this string[] self)
		{
			int num = self.Length;
			while (--num >= 0 && self[num].IsNullOrEmpty())
			{
			}
			string[] array = new string[++num];
			Array.Copy(self, 0, array, 0, num);
			return array;
		}

		public static List<string> LastStringEmptyRemove(this List<string> self)
		{
			int num = self.Count;
			while (--num >= 0 && self[num].IsNullOrEmpty())
			{
			}
			return self.GetRange(0, num + 1);
		}

		public static string[] LastStringEmptySpaceRemove(this string[] self)
		{
			int num = self.Length;
			while (--num >= 0 && self[num].IsNullOrWhiteSpace())
			{
			}
			string[] array = new string[++num];
			Array.Copy(self, 0, array, 0, num);
			return array;
		}

		public static List<string> LastStringEmptySpaceRemove(this List<string> self)
		{
			int num = self.Count;
			while (--num >= 0 && self[num].IsNullOrWhiteSpace())
			{
			}
			return self.GetRange(0, num + 1);
		}

		public static string Coloring(this string self, string color)
		{
			return string.Format("<color={0}>{1}</color>", color, self);
		}

		public static string Size(this string self, int size)
		{
			return string.Format("<size={0}>{1}</size>", size, self);
		}

		public static string Bold(this string self)
		{
			return string.Format("<b>{0}</b>", self);
		}

		public static string Italic(this string self)
		{
			return string.Format("<i>{0}</i>", self);
		}

		public static Color GetColor(this string self)
		{
			Color result = Color.clear;
			if (self.IsNullOrEmpty())
			{
				return result;
			}
			string[] array = self.Split(',');
			Color color2;
			if (array.Length >= 3)
			{
				int num = 0;
				Color color = default(Color);
				float.TryParse(array.SafeGet(num++), out color.r);
				float.TryParse(array.SafeGet(num++), out color.g);
				float.TryParse(array.SafeGet(num++), out color.b);
				float.TryParse(array.SafeGet(num++), out color.a);
				for (int i = 0; i < num; i++)
				{
					if (color[i] > 1f)
					{
						color[i] = Mathf.InverseLerp(0f, 255f, color[i]);
					}
				}
				result = color;
			}
			else if (ColorUtility.TryParseHtmlString(self, out color2))
			{
				result = color2;
			}
			return result;
		}

		public static Vector3 GetVector3(this string self)
		{
			string[] array = self.Replace("(", string.Empty).Replace(")", string.Empty).Replace(" ", string.Empty)
				.Split(',');
			int num = 0;
			return new Vector3(float.Parse(array[num++]), float.Parse(array[num++]), float.Parse(array[num++]));
		}

		public static string RemoveAtLast(this string self, string value)
		{
			return self.Remove(self.LastIndexOf(value), value.Length);
		}
	}
}
