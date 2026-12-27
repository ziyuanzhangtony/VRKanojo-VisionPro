using System.Collections.Generic;
using UnityEngine;

public class AudioClipInfoCtrl
{
	public const string extPath = ".unity3d";

	public string SoundPath = "Sound/";

	protected Dictionary<string, AudioClipInfo> audioClips = new Dictionary<string, AudioClipInfo>();

	public int clipnum
	{
		get
		{
			return audioClips.Count;
		}
	}

	public AudioClipInfoCtrl(string path)
	{
		SoundPath = path;
	}

	public AudioClipInfo GetAudioClipInfo(string name)
	{
		return (!audioClips.ContainsKey(name)) ? null : audioClips[name];
	}

	public List<string> GetAudioClipInfoCategory(string category, bool emptyAdd = true)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, AudioClipInfo> audioClip in audioClips)
		{
			if (audioClip.Value.category == category)
			{
				list.Add(audioClip.Key);
			}
			else if (emptyAdd && audioClip.Value.category == string.Empty)
			{
				list.Add(audioClip.Key);
			}
		}
		return list;
	}

	public AudioClip LoadClipData(string fileName, ref AudioClipInfo info)
	{
		if (!audioClips.ContainsKey(fileName))
		{
			Debug.LogError("audioClips info missing");
			return null;
		}
		info = audioClips[fileName];
		if (info.clip == null)
		{
		}
		return info.clip;
	}

	public bool DeleteClipDataInfo(string fileName, bool isRemove)
	{
		if (!audioClips.ContainsKey(fileName))
		{
			return false;
		}
		AudioClipInfo audioClipInfo = audioClips[fileName];
		if (audioClipInfo.clip != null)
		{
			Resources.UnloadAsset(audioClipInfo.clip);
			Object.Destroy(audioClipInfo.clip);
		}
		audioClipInfo.clip = null;
		if (isRemove)
		{
			return audioClips.Remove(fileName);
		}
		return true;
	}

	public bool DeleteClipDataInfoCategory(string category, bool isRemove, bool emptyDelete = true)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, AudioClipInfo> audioClip in audioClips)
		{
			AudioClipInfo value = audioClip.Value;
			bool flag = false;
			if (value.category == category)
			{
				flag = true;
			}
			else if (emptyDelete && value.category == string.Empty)
			{
				flag = true;
			}
			if (flag)
			{
				if ((bool)value.clip)
				{
					Resources.UnloadAsset(value.clip);
					Object.Destroy(value.clip);
				}
				value.clip = null;
				if (isRemove)
				{
					list.Add(audioClip.Key);
				}
			}
		}
		if (isRemove)
		{
			foreach (string item in list)
			{
				audioClips.Remove(item);
			}
		}
		return true;
	}

	public void RegisterInfo(string fileName, AudioClipInfo regInfo, bool overWrite = true)
	{
		if (overWrite || !audioClips.ContainsKey(fileName))
		{
			audioClips[fileName] = regInfo;
		}
	}

	public void Add(Dictionary<string, AudioClipInfo> audioClips)
	{
		foreach (KeyValuePair<string, AudioClipInfo> audioClip in audioClips)
		{
			this.audioClips[audioClip.Key] = audioClip.Value;
		}
	}

	public bool RemoveInfo(string fileName)
	{
		return audioClips.Remove(fileName);
	}

	public void Clear()
	{
		foreach (KeyValuePair<string, AudioClipInfo> audioClip in audioClips)
		{
			DeleteClipDataInfo(audioClip.Key, false);
		}
		audioClips.Clear();
	}

	public void Load(string assetPath, string resName)
	{
		Dictionary<string, AudioClipInfo> dictionary = new Dictionary<string, AudioClipInfo>();
		Load(ref dictionary, assetPath, resName);
		Add(dictionary);
	}

	public void LoadExcelData(string assetPath, string resName)
	{
		Dictionary<string, AudioClipInfo> dictionary = new Dictionary<string, AudioClipInfo>();
		LoadExcelData(ref dictionary, assetPath, resName);
		Add(dictionary);
	}

	private void Load(ref Dictionary<string, AudioClipInfo> audioClips, string assetPath, string resName)
	{
	}

	private void LoadExcelData(ref Dictionary<string, AudioClipInfo> audioClips, string assetPath, string resName)
	{
	}
}
