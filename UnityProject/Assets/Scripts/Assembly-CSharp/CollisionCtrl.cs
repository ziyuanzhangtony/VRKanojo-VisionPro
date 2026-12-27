using System;
using System.Collections.Generic;
using UnityEngine;

public class CollisionCtrl : MonoBehaviour
{
	[Serializable]
	public class CollisionInfo
	{
		public string nameAnimation = string.Empty;

		public List<bool> lstIsActive = new List<bool>();
	}

	public List<CollisionInfo> lstInfo = new List<CollisionInfo>();

	public List<GameObject> lstObj = new List<GameObject>();

	public CharFemale chaFemale;

	[DisabledGroup("表示")]
	public bool isActive = true;

	private void Update()
	{
		if ((bool)chaFemale)
		{
			Proc(chaFemale.getAnimatorStateInfo(0), chaFemale);
		}
	}

	public bool Init(CharFemale _female, GameObject _objHitHead, GameObject _objHitBody)
	{
		Release();
		chaFemale = _female;
		List<GameObject> headCollisionComponent = GetHeadCollisionComponent(_objHitHead);
		if (headCollisionComponent != null)
		{
			lstObj.AddRange(headCollisionComponent);
		}
		else
		{
			lstObj.Add(null);
		}
		if ((bool)_objHitBody)
		{
			HitCollision componentInChildren = _objHitBody.GetComponentInChildren<HitCollision>();
			if ((bool)componentInChildren)
			{
				lstObj.AddRange(componentInChildren.lstObj);
			}
		}
		return true;
	}

	private List<GameObject> GetHeadCollisionComponent(GameObject _objHitHead)
	{
		if (_objHitHead == null)
		{
			return null;
		}
		HitCollision componentInChildren = _objHitHead.GetComponentInChildren<HitCollision>();
		if (componentInChildren == null)
		{
			return null;
		}
		if (componentInChildren.lstObj.Count == 0)
		{
			return null;
		}
		return componentInChildren.lstObj;
	}

	public void Release()
	{
		lstObj.Clear();
		lstInfo.Clear();
		isActive = true;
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

	private bool Proc(AnimatorStateInfo _ai, CharFemale _female)
	{
		for (int i = 0; i < lstInfo.Count; i++)
		{
			if (!_female.nowMotionName.Equals(lstInfo[i].nameAnimation))
			{
				continue;
			}
			Visible(true);
			for (int j = 0; j < lstObj.Count; j++)
			{
				if (!(lstObj[j] == null) && lstObj[j].activeSelf != lstInfo[i].lstIsActive[j])
				{
					lstObj[j].SetActive(lstInfo[i].lstIsActive[j]);
				}
			}
			return true;
		}
		Visible(false);
		return false;
	}

	private void Visible(bool _visible)
	{
		if (isActive == _visible)
		{
			return;
		}
		for (int i = 0; i < lstObj.Count; i++)
		{
			if ((bool)lstObj[i])
			{
				lstObj[i].SetActive(_visible);
			}
		}
		isActive = _visible;
	}
}
