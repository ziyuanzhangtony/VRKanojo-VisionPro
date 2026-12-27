using System;
using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;

public static class CheckLanguage
{
	[DllImport("kernel32.dll")]
	public static extern int GetUserDefaultLangID();

	public static CultureInfo GetUserDefaultLanguage()
	{
		int userDefaultLangID = GetUserDefaultLangID();
		return CultureInfo.GetCultureInfo(userDefaultLangID);
	}

	public static SystemLanguage GetSystemLanguage()
	{
		int userDefaultLangID = GetUserDefaultLangID();
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(userDefaultLangID);
		SystemLanguage systemLanguage = SystemLanguage.English;
		if (systemLanguage == SystemLanguage.Chinese)
		{
			string[] array = new string[2] { "zh-cn", "zh-sg" };
			for (int i = 0; i < array.Length; i++)
			{
				if (cultureInfo.Name.Equals(array[i], StringComparison.OrdinalIgnoreCase))
				{
					systemLanguage = SystemLanguage.ChineseSimplified;
					break;
				}
			}
			if (systemLanguage == SystemLanguage.Chinese)
			{
				systemLanguage = SystemLanguage.ChineseTraditional;
			}
		}
		return systemLanguage;
	}
}
