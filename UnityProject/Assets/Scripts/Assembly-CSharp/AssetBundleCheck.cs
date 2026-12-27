using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public static class AssetBundleCheck
{
	public static bool IsSimulation
	{
		get
		{
			return false;
		}
	}

	public static string[] FindAllAssetName(string assetBundleName, string _regex, bool _WithExtension = true, RegexOptions _options = RegexOptions.None)
	{
		_regex = _regex.ToLower();
		string[] array = null;
		AssetBundle assetBundle = AssetBundle.LoadFromFile(AssetBundleManager.BaseDownloadingURL + assetBundleName);
		array = ((!_WithExtension) ? (from v in assetBundle.GetAllAssetNames()
			select Path.GetFileNameWithoutExtension(v) into v
			where CheckRegex(v, _regex, _options)
			select v).ToArray() : (from v in assetBundle.GetAllAssetNames()
			select Path.GetFileName(v) into v
			where CheckRegex(v, _regex, _options)
			select v).ToArray());
		assetBundle.Unload(true);
		return array;
	}

	private static bool CheckRegex(string _value, string _regex, RegexOptions _options)
	{
		Match match = Regex.Match(_value, _regex, _options);
		return match.Success;
	}

	public static bool IsFile(string assetBundleName, string fileName = "")
	{
		if (!File.Exists(AssetBundleManager.BaseDownloadingURL + assetBundleName))
		{
			return false;
		}
		return true;
	}

	public static string[] GetAllAssetName(string assetBundleName, bool _WithExtension = true)
	{
		string[] result = null;
		AssetBundle assetBundle = AssetBundle.LoadFromFile(AssetBundleManager.BaseDownloadingURL + assetBundleName);
		if (null != assetBundle)
		{
			result = ((!_WithExtension) ? (from file in assetBundle.GetAllAssetNames()
				select Path.GetFileNameWithoutExtension(file)).ToArray() : (from file in assetBundle.GetAllAssetNames()
				select Path.GetFileName(file)).ToArray());
			assetBundle.Unload(true);
		}
		return result;
	}
}
