using System.Collections.Generic;
using IllusionUtility.GetUtility;
using UnityEngine;

public class HitObjectCtrl
{
	public class CollisionInfo
	{
		public string nameAnimation = string.Empty;

		public List<bool> lstIsActive = new List<bool>();
	}

	public bool isInit;

	public bool isActive = true;

	private List<GameObject> lstObject = new List<GameObject>();

	private List<CollisionInfo> lstInfo = new List<CollisionInfo>();

	public bool Init(string _strAssetFolderPath, string _file, GameObject _objBody, CharCustom _custom)
	{
		if (_objBody == null)
		{
			return false;
		}
		Debug.Log("__HitObjectCtrl init:" + _strAssetFolderPath + ":" + _file);
		ReleaseObject();
		string text = GlobalMethod.LoadAllListText(_strAssetFolderPath, _file);
		if (text == string.Empty)
		{
			isInit = false;
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(1);
		for (int i = 0; i < length; i += 3)
		{
			GameObject gameObject = _objBody.transform.FindLoop(data[0, i]);
			string text2 = data[0, i + 1];
			Debug.Log("__pathAsset:" + text2 + ":" + data[0, i + 2] + ":" + data[0, i]);
			GameObject gameObject2 = CommonLib.LoadAsset<GameObject>(text2, data[0, i + 2], true, string.Empty);
			AssetBundleManager.UnloadAssetBundle(text2, false);
			EliminateScale[] componentsInChildren = gameObject2.GetComponentsInChildren<EliminateScale>(true);
			EliminateScale[] array = componentsInChildren;
			foreach (EliminateScale eliminateScale in array)
			{
				eliminateScale.custom = _custom;
			}
			if (gameObject != null && gameObject2 != null)
			{
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localRotation = Quaternion.identity;
			}
			lstObject.Add(gameObject2);
		}
		isInit = true;
		return true;
	}

	public bool LoadText(string _assetpath, string _file)
	{
		lstInfo.Clear();
		if (_file == string.Empty)
		{
			return false;
		}
		TextAsset textAsset = GlobalMethod.LoadAllFolderInOneFile<TextAsset>(_assetpath, _file);
		if (textAsset == null || textAsset.text == string.Empty)
		{
			return false;
		}
		string[,] data;
		GlobalMethod.GetListString(textAsset.text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			CollisionInfo collisionInfo = new CollisionInfo();
			collisionInfo.nameAnimation = data[i, 0];
			for (int j = 1; j < length2; j++)
			{
				collisionInfo.lstIsActive.Add(data[i, j] == "1");
			}
			lstInfo.Add(collisionInfo);
		}
		return true;
	}

	public bool ReleaseObject()
	{
		for (int i = 0; i < lstObject.Count; i++)
		{
			if (!(lstObject[i] == null))
			{
				Object.Destroy(lstObject[i]);
			}
		}
		lstObject.Clear();
		isInit = false;
		isActive = true;
		return true;
	}

	public bool Proc(Animator _anim)
	{
		if (_anim == null || _anim.runtimeAnimatorController == null)
		{
			Visible(false);
			return false;
		}
		AnimatorStateInfo currentAnimatorStateInfo = _anim.GetCurrentAnimatorStateInfo(0);
		for (int i = 0; i < lstInfo.Count; i++)
		{
			if (!currentAnimatorStateInfo.IsName(lstInfo[i].nameAnimation))
			{
				continue;
			}
			isActive = true;
			for (int j = 0; j < lstObject.Count; j++)
			{
				if (lstObject[j].activeSelf != lstInfo[i].lstIsActive[j])
				{
					lstObject[j].SetActive(lstInfo[i].lstIsActive[j]);
				}
			}
			return true;
		}
		Visible(false);
		return false;
	}

	private bool Visible(bool _visible)
	{
		if (isActive == _visible)
		{
			return false;
		}
		for (int i = 0; i < lstObject.Count; i++)
		{
			lstObject[i].SetActive(_visible);
		}
		isActive = _visible;
		return false;
	}
}
