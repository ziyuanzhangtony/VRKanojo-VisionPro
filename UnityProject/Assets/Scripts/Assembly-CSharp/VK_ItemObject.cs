using System;
using System.Collections.Generic;
using IllusionUtility.GetUtility;
using Manager;
using UnityEngine;

public class VK_ItemObject : MonoBehaviour
{
	[Serializable]
	public class ChildInfo
	{
		public GameObject objChild;

		public Transform oldParent;
	}

	[Serializable]
	public class Item
	{
		public GameObject objItem;

		public Animator animItem;

		public List<ChildInfo> lstChild = new List<ChildInfo>();
	}

	[Serializable]
	public class ParentInfo
	{
		public int numToWhomParent;

		public string nameParent;

		public string nameSelf;

		public bool isParentScale;
	}

	[Serializable]
	public class ListItem
	{
		public string nameManifest;

		public string pathAssetObject;

		public string nameObject;

		public string pathAssetAnimator;

		public string nameAnimator;

		public List<ParentInfo> lstParent = new List<ParentInfo>();
	}

	[SerializeField]
	private List<Item> lstItem = new List<Item>();

	[SerializeField]
	private List<ListItem> lstParent = new List<ListItem>();

	[SerializeField]
	private VK_HSceneFlagCtrl ctrlFlag;

	public bool Init(int _action, int _mode)
	{
		string text = GlobalMethod.LoadAllListText(ctrlFlag.strAssetListFolder, "HItemInfo_" + _action.ToString("00") + "_" + _mode.ToString("00"));
		string[,] data;
		GlobalMethod.GetListString(text, out data);
		int length = data.GetLength(0);
		int length2 = data.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			int num = 0;
			ListItem listItem = new ListItem();
			string text2 = data[i, num++];
			if (text2 == string.Empty)
			{
				break;
			}
			listItem.nameManifest = text2;
			listItem.pathAssetObject = data[i, num++];
			listItem.nameObject = data[i, num++];
			listItem.pathAssetAnimator = data[i, num++];
			listItem.nameAnimator = data[i, num++];
			do
			{
				ParentInfo parentInfo = new ParentInfo();
				text2 = data[i, num++];
				if (text2 == string.Empty)
				{
					break;
				}
				parentInfo.numToWhomParent = int.Parse(text2);
				parentInfo.nameParent = data[i, num++];
				parentInfo.nameSelf = data[i, num++];
				parentInfo.isParentScale = data[i, num++] == "1";
				listItem.lstParent.Add(parentInfo);
			}
			while (num < length2);
			lstParent.Add(listItem);
		}
		return true;
	}

	public bool LoadItem(GameObject _boneMale, GameObject _boneFemale, GameObject _objMap)
	{
		ReleaseItem();
		foreach (ListItem item2 in lstParent)
		{
			Item item = new Item();
			item.objItem = CommonLib.LoadAsset<GameObject>(item2.pathAssetObject, item2.nameObject, true, item2.nameManifest);
			Singleton<HSceneManager>.Instance.hashUseAssetBundle.Add(item2.pathAssetObject);
			LoadAnimation(item, item2);
			lstItem.Add(item);
		}
		for (int i = 0; i < lstParent.Count && lstItem.Count > i; i++)
		{
			if (lstItem[i].objItem == null)
			{
				continue;
			}
			foreach (ParentInfo item3 in lstParent[i].lstParent)
			{
				GameObject gameObject = null;
				if (item3.numToWhomParent == 0)
				{
					if ((bool)_boneMale)
					{
						gameObject = _boneMale.transform.FindLoop(item3.nameParent);
					}
				}
				else if (item3.numToWhomParent == 1)
				{
					if ((bool)_boneFemale)
					{
						gameObject = _boneFemale.transform.FindLoop(item3.nameParent);
					}
				}
				else if (item3.numToWhomParent == 2)
				{
					if ((bool)_objMap)
					{
						gameObject = _objMap.transform.FindLoop(item3.nameParent);
					}
				}
				else
				{
					int num = item3.numToWhomParent - 3;
					if (lstItem.Count > num && (bool)lstItem[num].objItem)
					{
						gameObject = lstItem[num].objItem.transform.FindLoop(item3.nameParent);
					}
				}
				GameObject gameObject2 = null;
				gameObject2 = ((!(item3.nameSelf != string.Empty)) ? lstItem[i].objItem : lstItem[i].objItem.transform.FindLoop(item3.nameSelf));
				if (!(gameObject == null) && !(gameObject2 == null))
				{
					ChildInfo childInfo = new ChildInfo();
					childInfo.objChild = gameObject2;
					childInfo.oldParent = gameObject2.transform.parent;
					lstItem[i].lstChild.Add(childInfo);
					gameObject2.transform.parent = gameObject.transform;
					gameObject2.transform.localPosition = Vector3.zero;
					gameObject2.transform.localRotation = Quaternion.identity;
					if (!item3.isParentScale)
					{
						Vector3 lossyScale = gameObject2.transform.lossyScale;
						Vector3 localScale = gameObject2.transform.localScale;
						gameObject2.transform.localScale = new Vector3(localScale.x / lossyScale.x, localScale.y / lossyScale.y, localScale.z / lossyScale.z);
					}
				}
			}
		}
		return true;
	}

	public bool ReleaseItem()
	{
		for (int i = 0; i < lstItem.Count; i++)
		{
			if (!(lstItem[i].objItem == null))
			{
				for (int j = 0; j < lstItem[i].lstChild.Count; j++)
				{
					ChildInfo childInfo = lstItem[i].lstChild[j];
					childInfo.objChild.transform.parent = childInfo.oldParent;
				}
				UnityEngine.Object.Destroy(lstItem[i].objItem);
				lstItem[i].objItem = null;
				lstItem[i].animItem = null;
			}
		}
		lstItem.Clear();
		return true;
	}

	public bool setTransform(Transform _transform)
	{
		if (_transform == null)
		{
			return false;
		}
		foreach (Item item in lstItem)
		{
			if (!(item.objItem == null) && !(item.objItem.transform.parent != null))
			{
				item.objItem.transform.position = _transform.position;
				item.objItem.transform.rotation = _transform.rotation;
			}
		}
		return true;
	}

	public void syncPlay(AnimatorStateInfo _ai, CharFemale _female)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.Play(_ai.shortNameHash, 0, _ai.normalizedTime);
			}
		}
	}

	public void syncPlay(int _nameHash, float _fnormalizedTime)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.Play(_nameHash, 0, _fnormalizedTime);
			}
		}
	}

	public void Update()
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.Update(0f);
			}
		}
	}

	public void setPlay(string _strAnmName, bool _isCross = true)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				if (_isCross)
				{
					item.animItem.CrossFadeInFixedTime(_strAnmName, 0.3f, 0, 0f);
				}
				else
				{
					item.animItem.Play(_strAnmName, 0);
				}
			}
		}
	}

	public bool setPlay(string _strAnmName, int _nObj, bool _isCross = true)
	{
		if (lstItem.Count <= _nObj)
		{
			return false;
		}
		if (lstItem[_nObj].animItem == null)
		{
			return false;
		}
		if (_isCross)
		{
			lstItem[_nObj].animItem.CrossFadeInFixedTime(_strAnmName, 0.3f, 0, 0f);
		}
		else
		{
			lstItem[_nObj].animItem.Play(_strAnmName, 0);
		}
		return true;
	}

	public void setAnimatorParamTrigger(string _strAnmName)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.SetTrigger(_strAnmName);
			}
		}
	}

	public void setAnimatorParamResetTrigger(string _strAnmName)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.ResetTrigger(_strAnmName);
			}
		}
	}

	public void setAnimatorParamBool(string _strAnmName, bool _bFlag)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.SetBool(_strAnmName, _bFlag);
			}
		}
	}

	public void setAnimatorParamFloat(string _strAnmName, float _fValue)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.SetFloat(_strAnmName, _fValue);
			}
		}
	}

	public GameObject GetItem()
	{
		if (lstItem.Count < 1)
		{
			return null;
		}
		return lstItem[0].objItem;
	}

	private bool LoadAnimation(Item _item, ListItem _info)
	{
		if (_item.objItem == null)
		{
			return false;
		}
		_item.animItem = _item.objItem.GetComponent<Animator>();
		if (_item.animItem == null)
		{
			_item.animItem = _item.objItem.GetComponentInChildren<Animator>();
			if (_item.animItem == null)
			{
				return false;
			}
		}
		if (_info.pathAssetAnimator.IsNullOrEmpty() || _info.nameAnimator.IsNullOrEmpty())
		{
			_item.animItem = null;
			return false;
		}
		_item.animItem.runtimeAnimatorController = CommonLib.LoadAsset<RuntimeAnimatorController>(_info.pathAssetAnimator, _info.nameAnimator, false, string.Empty);
		if (_item.animItem.runtimeAnimatorController == null)
		{
			_item.animItem = null;
		}
		return true;
	}
}
