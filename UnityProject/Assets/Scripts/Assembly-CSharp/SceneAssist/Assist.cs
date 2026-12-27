using System;
using System.IO;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace SceneAssist
{
	public class Assist
	{
		[Serializable]
		public class ButtonInfo
		{
			public Button button;

			public PointerEnterAction PEAction { get; set; }

			public void AddSelectSE()
			{
				if (PEAction == null && (bool)button)
				{
					PEAction = button.gameObject.AddComponent<PointerEnterAction>();
				}
				if ((bool)PEAction)
				{
					PEAction.listAction.Add(PlaySelectSE);
				}
			}

			public void PlaySelectSE()
			{
				if (button.interactable && !Singleton<Manager.Sound>.Instance.IsPlay(Manager.Sound.Type.SystemSE, "sse_00_02"))
				{
					Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, AssetBundleSystemSE, "sse_00_01", 0f);
				}
			}
		}

		public static string AssetBundleSystemSE
		{
			get
			{
				return "sound/data/systemse.unity3d";
			}
		}

		public static void PlaySelectSE()
		{
			if (!Singleton<Manager.Sound>.Instance.IsPlay(Manager.Sound.Type.SystemSE, "sse_00_02"))
			{
				Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, AssetBundleSystemSE, "sse_00_01", 0f);
			}
		}

		public static Transform PlayDecisionSE()
		{
			return Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, AssetBundleSystemSE, "sse_00_02", 0f);
		}

		public static Transform PlayCancelSE()
		{
			return Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.SystemSE, AssetBundleSystemSE, "sse_00_04", 0f);
		}

		public static bool FindFile(string _path, string _file, bool _sub = false)
		{
			if (!Directory.Exists(_path))
			{
				return false;
			}
			string[] files = Directory.GetFiles(_path, _file);
			if (files.Length > 0)
			{
				return true;
			}
			if (_sub)
			{
				string[] directories = Directory.GetDirectories(_path);
				for (int i = 0; i < directories.Length; i++)
				{
					if (FindFile(directories[i], _file, _sub))
					{
						return true;
					}
				}
			}
			return false;
		}

		public static void LoadAnimation(CharFemale _female)
		{
			ADV.AnimeInfo animeInfo = null;
			_female.LoadAnimation(animeInfo.assetbundle, animeInfo.file);
			_female.loadAnimeIKCtrlList(animeInfo.assetbundle, "AnimeIKInfo_adv_" + animeInfo.file, true, true);
		}

		public static void SetNowAnimationLookAt(CharFemale _female, string _name, bool dontLook_ = false)
		{
			Debug.Log("__SetNowAnimationLookAt__");
			if (!(_female == null) && dontLook_)
			{
				_female.ChangeLookEyesPtn(0);
				_female.ChangeLookNeckPtn(1);
			}
		}
	}
}
