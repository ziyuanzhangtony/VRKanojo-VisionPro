using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Manager;
using UnityEngine.SceneManagement;
using VRKanojo.Utils;

namespace ADVSystem
{
	public class CommandSceneChange : Command
	{
		public static string tag = "scene change";

		public string Tag
		{
			get
			{
				return tag;
			}
		}

		public bool IsBefore
		{
			get
			{
				return false;
			}
		}

		private IEnumerator ActivateButton(string sceneName)
		{
			if (!Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				if (Singleton<Manager.Scene>.Instance.VRCameraFade_._Fade != VRCameraFade.Fade.Out)
				{
					yield return CommandHelper.Instance.StartCoroutine(Singleton<Manager.Scene>.Instance.VRCameraFade_.BeginFadeOut(true));
				}
				if (Singleton<Map>.IsInstance())
				{
					Singleton<Map>.Instance.ReleaseMap();
				}
				SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
			}
		}

		public bool Func(Dictionary<string, string> _dic, int _line)
		{
			string sceneName = _dic["name"];
			if (Singleton<Manager.Scene>.Instance.VRCameraFade_.IsFading)
			{
				return false;
			}
			Singleton<Manager.Sound>.Instance.StopBGM(2f);
			Singleton<ADV>.Instance.interactiveAssetbundle = _dic["interactiveAssetbundle"];
			Singleton<ADV>.Instance.interactiveFile = _dic["interactiveFile"];
			Singleton<ADV>.Instance.interactiveFileNo = _dic["interactiveFileNo"];
			Singleton<ADV>.Instance.nextAssetbundle = _dic["nextAssetbundle"];
			Singleton<ADV>.Instance.nextFile = _dic["nextFile"];
			Singleton<ADV>.Instance.nextFileNo = _dic["nextFileNo"];
			CommandHelper.Instance.StartCoroutine(ActivateButton(sceneName));
			Singleton<CommandController>.Instance.Clear();
			return false;
		}

		public Dictionary<string, string> Analysis(List<string> _list)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int i = 0;
			dictionary.Add("Tag", _list[i++].Replace("@", string.Empty));
			dictionary.Add("name", _list[i++]);
			dictionary.Add("interactiveAssetbundle", _list[i++]);
			dictionary.Add("interactiveFile", _list[i++]);
			dictionary.Add("interactiveFileNo", _list[i++]);
			dictionary.Add("nextAssetbundle", _list[i++]);
			dictionary.Add("nextFile", _list[i++]);
			dictionary.Add("nextFileNo", _list[i++]);
			for (; i < _list.Count; i++)
			{
				Match match = Regex.Match(_list[i], "(\\S+\\d*)=(\\S*\\d*)");
				if (match.Success)
				{
					dictionary.Add(match.Groups[1].ToString(), match.Groups[2].ToString());
				}
			}
			return dictionary;
		}
	}
}
