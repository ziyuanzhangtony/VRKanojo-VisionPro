using System;
using System.Collections.Generic;
using IllusionUtility.GetUtility;
using IllusionUtility.SetUtility;
using Manager;
using UnityEngine;

public class VK_HSeCtrl : MonoBehaviour
{
	private class KeyInfo
	{
		public float key;

		public bool isLoop;

		public int loopSwitch;

		public string nameSE;

		public int sex;

		public string nameParent;
	}

	[Serializable]
	private class Info
	{
		public delegate bool IsCheck<T0, T1, T2>(T0 arg0, T1 arg1, T2 arg2);

		public string nameAnimation;

		public List<KeyInfo> key = new List<KeyInfo>();

		public List<KeyInfo> IsKey(float _old, float _now)
		{
			IsCheck<float, float, float>[] array = new IsCheck<float, float, float>[2] { IsKeyLoop, IsKeyNormal };
			List<KeyInfo> list = new List<KeyInfo>();
			int num = ((!(_old > _now)) ? 1 : 0);
			for (int i = 0; i < key.Count; i++)
			{
				if (array[num](_old, _now, key[i].key))
				{
					list.Add(key[i]);
				}
			}
			return list;
		}

		private bool IsKeyLoop(float _old, float _now, float _key)
		{
			return _old < _key || _now > _key;
		}

		private bool IsKeyNormal(float _old, float _now, float _key)
		{
			return _old <= _key && _key < _now;
		}
	}

	[SerializeField]
	private VK_HSceneFlagCtrl ctrlFlag;

	[SerializeField]
	private List<Info> lstInfo = new List<Info>();

	private Dictionary<string, Transform> dicLoop = new Dictionary<string, Transform>();

	private int oldnameHash;

	private float oldNormalizeTime;

	public bool Load(string _strAssetFolder, string _file)
	{
		lstInfo.Clear();
		dicLoop.Clear();
		oldnameHash = 0;
		oldNormalizeTime = 0f;
		Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D);
		if (_file == string.Empty)
		{
			return false;
		}
		TextAsset textAsset = GlobalMethod.LoadAllFolderInOneFile<TextAsset>(_strAssetFolder, _file);
		if (textAsset == null || textAsset.text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(textAsset.text, out data);
		int length = data.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			string nameAnim = data[i, 0];
			KeyInfo keyInfo = new KeyInfo();
			keyInfo.key = float.Parse(data[i, 1]);
			keyInfo.isLoop = data[i, 2] == "1";
			keyInfo.loopSwitch = ((data[i, 3] == "1") ? 1 : 0);
			keyInfo.nameSE = data[i, 4];
			keyInfo.sex = int.Parse(data[i, 5]);
			keyInfo.nameParent = data[i, 6];
			Info info = lstInfo.Find((Info info2) => info2.nameAnimation == nameAnim);
			if (info == null)
			{
				info = new Info();
				info.nameAnimation = nameAnim;
				info.key.Add(keyInfo);
				lstInfo.Add(info);
			}
			else
			{
				info.key.Add(keyInfo);
			}
		}
		return true;
	}

	public bool Proc(AnimatorStateInfo _ai, CharFemale _female, CharMale _male)
	{
		if (_female == null)
		{
			return false;
		}
		if (oldnameHash != _ai.shortNameHash)
		{
			oldNormalizeTime = 0f;
		}
		float now = _ai.normalizedTime % 1f;
		for (int i = 0; i < lstInfo.Count; i++)
		{
			if (!_female.nowMotionName.Equals(lstInfo[i].nameAnimation))
			{
				continue;
			}
			List<KeyInfo> list = lstInfo[i].IsKey(oldNormalizeTime, now);
			for (int j = 0; j < list.Count; j++)
			{
				string nameSE = list[j].nameSE;
				if (list[j].isLoop)
				{
					if (list[j].loopSwitch == 0)
					{
						if (dicLoop.ContainsKey(nameSE))
						{
							Singleton<Manager.Sound>.Instance.Stop(Manager.Sound.Type.GameSE3D, dicLoop[nameSE]);
							dicLoop.Remove(nameSE);
						}
					}
					else if (!dicLoop.ContainsKey(nameSE))
					{
						Transform transform = Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, ctrlFlag.strAssetSE, nameSE, 0f, null, true, 1, false);
						Transform findTransform = getFindTransform(list[j].sex, list[j].nameParent, _female, _male);
						if ((bool)findTransform)
						{
							transform.CopyPosRotScl(findTransform);
						}
						dicLoop.Add(nameSE, transform);
					}
				}
				else
				{
					Transform dst = Singleton<Manager.Sound>.Instance.Play(Manager.Sound.Type.GameSE3D, ctrlFlag.strAssetSE, nameSE, 0f, null, true, -1, false);
					Transform findTransform2 = getFindTransform(list[j].sex, list[j].nameParent, _female, _male);
					if ((bool)findTransform2)
					{
						dst.CopyPosRotScl(findTransform2);
					}
				}
			}
			break;
		}
		oldNormalizeTime = now;
		oldnameHash = _ai.shortNameHash;
		return true;
	}

	private Transform getFindTransform(int _sex, string _strTarget, CharFemale _female, CharMale _male)
	{
		GameObject gameObject = null;
		if (_sex == 0)
		{
			if (_male == null)
			{
				return null;
			}
			if (_male.chaBody == null)
			{
				return null;
			}
			if (_male.chaBody.objBone == null)
			{
				return null;
			}
			gameObject = _male.chaBody.objBone.transform.FindLoop(_strTarget);
		}
		else
		{
			if (_female.chaBody == null)
			{
				return null;
			}
			if (_female.chaBody.objBone == null)
			{
				return null;
			}
			gameObject = _female.chaBody.objBone.transform.FindLoop(_strTarget);
		}
		return (!gameObject) ? null : gameObject.transform;
	}
}
