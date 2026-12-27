using System.Collections.Generic;
using IllusionUtility.GetUtility;
using UnityEngine;

public class ItemObject
{
	public class ChildInfo
	{
		public GameObject objChild;

		public Transform oldParent;
	}

	public class Item
	{
		public GameObject objItem;

		public Animator animItem;

		public List<ChildInfo> lstChild = new List<ChildInfo>();
	}

	public class ParentInfo
	{
		public int numToWhomParent;

		public string nameParent;

		public string nameSelf;

		public bool isParentScale;
	}

	public class ListItem
	{
		public string pathAssetObject;

		public string nameObject;

		public string pathAssetAnimator;

		public string nameAnimator;

		public List<ParentInfo> lstParent = new List<ParentInfo>();
	}

	public class ListInfo
	{
		public List<ListItem> lst = new List<ListItem>();

		public int id = -1;
	}

	private List<Item> lstItem = new List<Item>();

	private List<ListInfo>[] lstParent = new List<ListInfo>[4];

	private VK_HSceneFlagCtrl ctrlFlag;

	public bool Init(VK_HSceneFlagCtrl _ctrl)
	{
		ctrlFlag = _ctrl;
		lstParent[0] = new List<ListInfo>();
		lstParent[1] = new List<ListInfo>();
		lstParent[2] = new List<ListInfo>();
		lstParent[3] = new List<ListInfo>();
		for (int i = 0; i < 4; i++)
		{
			string text = GlobalMethod.LoadAllListText(ctrlFlag.strAssetListFolder, "HItemInfo_" + i.ToString("00"));
			string[,] data;
			GlobalMethod.GetListString(text, out data);
			int length = data.GetLength(0);
			int length2 = data.GetLength(1);
			for (int j = 0; j < length; j += 5)
			{
				ListInfo listInfo = new ListInfo();
				listInfo.id = int.Parse(data[j, 0]);
				for (int k = 0; k < 5; k++)
				{
					int num = 1;
					int num2 = j + k;
					ListItem listItem = new ListItem();
					string text2 = data[num2, num++];
					if (text2 == string.Empty)
					{
						break;
					}
					listItem.pathAssetObject = text2;
					listItem.nameObject = data[num2, num++];
					listItem.pathAssetAnimator = data[num2, num++];
					listItem.nameAnimator = data[num2, num++];
					do
					{
						ParentInfo parentInfo = new ParentInfo();
						text2 = data[num2, num++];
						if (text2 == string.Empty)
						{
							break;
						}
						parentInfo.numToWhomParent = int.Parse(text2);
						parentInfo.nameParent = data[num2, num++];
						parentInfo.nameSelf = data[num2, num++];
						parentInfo.isParentScale = data[num2, num++] == "1";
						listItem.lstParent.Add(parentInfo);
					}
					while (num < length2);
					listInfo.lst.Add(listItem);
				}
				lstParent[i].Add(listInfo);
			}
		}
		return true;
	}

	public bool LoadItem(int _mode, int _id, GameObject _boneMale, GameObject _boneFemale, GameObject _objMap)
	{
		ReleaseItem();
		List<ListItem> list = null;
		for (int i = 0; i < lstParent[_mode].Count; i++)
		{
			if (lstParent[_mode][i].id != _id)
			{
				continue;
			}
			list = lstParent[_mode][i].lst;
			foreach (ListItem item2 in list)
			{
				Item item = new Item();
				item.objItem = CommonLib.LoadAsset<GameObject>(item2.pathAssetObject, item2.nameObject, true, string.Empty);
				LoadAnimation(item, item2);
				lstItem.Add(item);
			}
			break;
		}
		if (list == null)
		{
			return false;
		}
		for (int j = 0; j < list.Count && lstItem.Count > j; j++)
		{
			if (lstItem[j].objItem == null)
			{
				continue;
			}
			foreach (ParentInfo item3 in list[j].lstParent)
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
				gameObject2 = ((!(item3.nameSelf != string.Empty)) ? lstItem[j].objItem : lstItem[j].objItem.transform.FindLoop(item3.nameSelf));
				if (!(gameObject == null) && !(gameObject2 == null))
				{
					ChildInfo childInfo = new ChildInfo();
					childInfo.objChild = gameObject2;
					childInfo.oldParent = gameObject2.transform.parent;
					lstItem[j].lstChild.Add(childInfo);
					gameObject2.transform.parent = gameObject.transform;
					gameObject2.transform.localPosition = Vector3.zero;
					gameObject2.transform.localRotation = Quaternion.identity;
					if (!item3.isParentScale)
					{
						Vector3 lossyScale = gameObject.transform.lossyScale;
						Vector3 localScale = gameObject.transform.localScale;
						gameObject.transform.localScale = new Vector3(localScale.x / lossyScale.x, localScale.y / lossyScale.y, localScale.z / lossyScale.z);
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
				Object.Destroy(lstItem[i].objItem);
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

	public void setPlay(string _strAnmName)
	{
		foreach (Item item in lstItem)
		{
			if (!(item.animItem == null))
			{
				item.animItem.Play(_strAnmName, 0);
			}
		}
	}

	public bool setPlay(string _strAnmName, int _nObj)
	{
		if (lstItem.Count <= _nObj)
		{
			return false;
		}
		if (lstItem[_nObj].animItem == null)
		{
			return false;
		}
		lstItem[_nObj].animItem.Play(_strAnmName, 0);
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
